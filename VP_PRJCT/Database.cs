using System;
using System.Data.SQLite;
using System.IO;
using System.Security.Cryptography;

namespace VP_PRJCT
{
    public static class Database
    {
        public static string DbPath => Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "dorm.db");
        public static string ConnectionString =>
            $"Data Source={DbPath};Version=3;Pooling=False;Busy Timeout=5000;";

        public static SQLiteConnection OpenConnection()
        {
            var conn = new SQLiteConnection(ConnectionString);
            conn.Open();

            using (var pragma = new SQLiteCommand(
                "PRAGMA foreign_keys = ON; PRAGMA journal_mode = WAL; PRAGMA synchronous = NORMAL;", conn))
            {
                pragma.ExecuteNonQuery();
            }
            return conn;
        }

        public static void Initialize()
        {
            using (var conn = OpenConnection())
            {
                string ddl = @"
                CREATE TABLE IF NOT EXISTS Users (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Username TEXT NOT NULL UNIQUE,
                    PasswordHash TEXT NOT NULL,
                    Role TEXT NOT NULL CHECK (Role IN ('Admin', 'Warden', 'Student')),
                    FullName TEXT NOT NULL,
                    IsActive INTEGER NOT NULL DEFAULT 1
                );

                CREATE TABLE IF NOT EXISTS Students (
                    StudentNumber TEXT PRIMARY KEY,
                    UserId INTEGER REFERENCES Users(Id) ON DELETE SET NULL,
                    FullName TEXT NOT NULL,
                    Department TEXT NOT NULL,
                    Level INTEGER NOT NULL,
                    Phone TEXT
                );

                CREATE TABLE IF NOT EXISTS Rooms (
                    RoomNumber TEXT PRIMARY KEY,
                    Building TEXT NOT NULL,
                    Capacity INTEGER NOT NULL CHECK (Capacity > 0),
                    OccupiedCount INTEGER NOT NULL DEFAULT 0,
                    MonthlyFee REAL NOT NULL DEFAULT 0,
                    Status TEXT NOT NULL DEFAULT 'Available' CHECK (Status IN ('Available', 'Full', 'Maintenance'))
                );

                CREATE TABLE IF NOT EXISTS Allocations (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    StudentNumber TEXT NOT NULL REFERENCES Students(StudentNumber),
                    RoomNumber TEXT NOT NULL REFERENCES Rooms(RoomNumber),
                    CheckInDate TEXT NOT NULL,
                    CheckOutDate TEXT,
                    Status TEXT NOT NULL DEFAULT 'Active' CHECK (Status IN ('Active', 'Transferred', 'CheckedOut'))
                );

                CREATE TABLE IF NOT EXISTS MaintenanceRequests (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    RoomNumber TEXT NOT NULL REFERENCES Rooms(RoomNumber),
                    ReportedByUserId INTEGER NOT NULL REFERENCES Users(Id),
                    Title TEXT NOT NULL,
                    Description TEXT,
                    Priority TEXT NOT NULL DEFAULT 'Medium',
                    Status TEXT NOT NULL DEFAULT 'Open',
                    CreatedAt TEXT NOT NULL
                );";

                using (var cmd = new SQLiteCommand(ddl, conn))
                {
                    cmd.ExecuteNonQuery();
                }

                SeedAdmin(conn);
            }
        }

        private static void SeedAdmin(SQLiteConnection conn)
        {
            using (var check = new SQLiteCommand("SELECT COUNT(*) FROM Users WHERE Username = 'admin';", conn))
            {
                if (Convert.ToInt32(check.ExecuteScalar()) > 0) return;
            }

            string hash = HashPassword("Admin123!");
            using (var insert = new SQLiteCommand(
                "INSERT INTO Users (Username, PasswordHash, Role, FullName) VALUES (@u, @p, 'Admin', 'System Admin');", conn))
            {
                insert.Parameters.AddWithValue("@u", "admin");
                insert.Parameters.AddWithValue("@p", hash);
                insert.ExecuteNonQuery();
            }
        }

        public static string HashPassword(string password)
        {
            byte[] salt = new byte[16];
            using (var rng = RandomNumberGenerator.Create()) rng.GetBytes(salt);
            using (var pbkdf2 = new Rfc2898DeriveBytes(password, salt, 100_000, HashAlgorithmName.SHA256))
            {
                return Convert.ToBase64String(salt) + ":" + Convert.ToBase64String(pbkdf2.GetBytes(32));
            }
        }

        public static bool VerifyPassword(string password, string stored)
        {
            var parts = stored.Split(':');
            if (parts.Length != 2) return false;

            byte[] salt = Convert.FromBase64String(parts[0]);
            byte[] expected = Convert.FromBase64String(parts[1]);

            using (var pbkdf2 = new Rfc2898DeriveBytes(password, salt, 100_000, HashAlgorithmName.SHA256))
            {
                byte[] actual = pbkdf2.GetBytes(32);
                return FixedTimeEqualsBytes(actual, expected);
            }
        }

        private static bool FixedTimeEqualsBytes(byte[] a, byte[] b)
        {
            if (a == null || b == null || a.Length != b.Length) return false;
            int diff = 0;
            for (int i = 0; i < a.Length; i++) diff |= a[i] ^ b[i];
            return diff == 0;
        }
    }
}
using System;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace VP_PRJCT
{
    public class MainShellForm : Form
    {
        
        private readonly int _userId;
        private readonly string _fullName;
        private readonly string _role;

        private readonly Panel _content = new Panel { Dock = DockStyle.Fill, Padding = new Padding(24), BackColor = Theme.BgApp };
        private Button _activeNav;

        public MainShellForm(int userId, string fullName, string role)
        {
            _userId = userId;
            _fullName = fullName;
            _role = role;

            Text = $"DormDesk — {_fullName} ({_role})";
            Size = new Size(1180, 740);
            MinimumSize = new Size(980, 620);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Theme.BgApp;
            DoubleBuffered = true;
            typeof(Panel).InvokeMember("DoubleBuffered",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.SetProperty,
                null, _content, new object[] { true });
            var icoPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "business.ico");
            if (File.Exists(icoPath)) Icon = new Icon(icoPath);

            var sidebar = new Panel { Dock = DockStyle.Left, Width = 225, BackColor = Theme.Sidebar };
            var brand = new Label
            {
                Text = "DORMDESK",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 15f, FontStyle.Bold),
                Location = new Point(22, 22),
                AutoSize = true
            };
            var roleLbl = new Label
            {
                Text = $"{_fullName} • {_role}",
                ForeColor = Color.FromArgb(148, 163, 184),
                Font = new Font("Segoe UI", 8.5f),
                Location = new Point(22, 52),
                AutoSize = true
            };
            sidebar.Controls.AddRange(new Control[] { brand, roleLbl });

            string[] navItems = { "Dashboard", "Students", "Rooms", "Allocations", "Lookup", "Maintenance", "Reports" };
            int y = 92;
            foreach (var item in navItems)
            {
                if (_role == "Student" && (item == "Students" || item == "Reports")) continue;

                var btn = new Button
                {
                    Tag = item,
                    Text = "   " + item,
                    Size = new Size(225, 44),
                    Location = new Point(0, y),
                    FlatStyle = FlatStyle.Flat,
                    ForeColor = Color.FromArgb(203, 213, 225),
                    BackColor = Theme.Sidebar,
                    TextAlign = ContentAlignment.MiddleLeft,
                    Font = new Font("Segoe UI", 10f),
                    Cursor = Cursors.Hand
                };
                btn.FlatAppearance.BorderSize = 0;
                btn.Click += (s, e) => SelectNav(btn);
                sidebar.Controls.Add(btn);
                y += 48;
            }

            Controls.Add(_content);
            Controls.Add(sidebar);

            if (sidebar.Controls.Count > 2)
                SelectNav((Button)sidebar.Controls[2]);
        }

        private void SelectNav(Button btn)
        {
            if (_activeNav != null)
                _activeNav.BackColor = Theme.Sidebar;

            _activeNav = btn;
            _activeNav.BackColor = Theme.SidebarActive;

            string section = btn.Tag.ToString();
            _content.Controls.Clear();

            switch (section)
            {
                case "Dashboard": BuildDashboard(); break;
                case "Students": BuildStudentsModule(); break;
                case "Rooms": BuildRoomsModule(); break;
                case "Allocations": BuildAllocationsModule(); break;
                case "Lookup": BuildLookupModule(); break;
                case "Maintenance": BuildMaintenanceModule(); break;
                case "Reports": BuildReportsModule(); break;
            }
        }

        private void LockGrid(DataGridView grid)
        {
            Theme.StyleGrid(grid);
            grid.BorderStyle = BorderStyle.None;
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grid.GridColor = Color.FromArgb(226, 232, 240);
            grid.RowHeadersVisible = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.MultiSelect = false;
            grid.RowTemplate.Height = 32;
            grid.ColumnHeadersHeight = 38;
            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);

            grid.AllowUserToResizeColumns = false;
            grid.AllowUserToResizeRows = false;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            grid.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.DisableResizing;

            grid.DataBindingComplete += (s, e) =>
            {
                foreach (DataGridViewColumn col in grid.Columns)
                {
                    col.Resizable = DataGridViewTriState.False;
                    if (col.Name == "Capacity" || col.Name == "OccupiedCount" || col.Name == "Level" || col.Name == "FreeBeds")
                        col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    if (col.Name == "MonthlyFee")
                    {
                        col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                        col.DefaultCellStyle.Format = "N2";
                    }
                }
                foreach (DataGridViewRow row in grid.Rows)
                    row.Resizable = DataGridViewTriState.False;
            };
        }

        private TableLayoutPanel MakePageLayout(int topPanelHeight)
        {
            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 3,
                BackColor = Theme.BgApp
            };
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 52));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, topPanelHeight));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            return layout;
        }

        private Label MakeHeader(string text)
        {
            return new Label
            {
                Text = text,
                UseMnemonic = false,
                Font = new Font("Segoe UI", 20f, FontStyle.Bold),
                ForeColor = Theme.TextDark,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft
            };
        }

        private Control MakeField(string label, Control input)
        {
            var panel = new Panel { Dock = DockStyle.Fill, Margin = new Padding(0, 0, 12, 0) };
            var lbl = new Label
            {
                Text = label,
                Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                ForeColor = Theme.TextMuted,
                Dock = DockStyle.Top,
                Height = 20
            };
            input.Dock = DockStyle.Top;
            input.Font = new Font("Segoe UI", 10f);
            panel.Controls.Add(input);
            panel.Controls.Add(lbl);
            return panel;
        }

        private Button MakeDangerButton(string text, int width, int height, bool enabled)
        {
            var btn = new Button
            {
                Text = text,
                Size = new Size(width, height),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(220, 38, 38),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Enabled = enabled
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        // ==================== 1. DASHBOARD ====================
        private void BuildDashboard()
        {
            var layout = MakePageLayout(118);
            layout.Controls.Add(MakeHeader("Dashboard"), 0, 0);

            var kpiGrid = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 4,
                RowCount = 1,
                Margin = new Padding(0, 6, 0, 14)
            };
            for (int i = 0; i < 4; i++)
                kpiGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));

            long students = ScalarLong("SELECT COUNT(*) FROM Students;");
            long rooms = ScalarLong("SELECT COUNT(*) FROM Rooms;");
            long activeAlloc = ScalarLong("SELECT COUNT(*) FROM Allocations WHERE Status = 'Active';");
            long openMaint = ScalarLong("SELECT COUNT(*) FROM MaintenanceRequests WHERE Status != 'Resolved';");

            kpiGrid.Controls.Add(MakeKpiCard("Students", students.ToString()), 0, 0);
            kpiGrid.Controls.Add(MakeKpiCard("Rooms", rooms.ToString()), 1, 0);
            kpiGrid.Controls.Add(MakeKpiCard("Active Stays", activeAlloc.ToString()), 2, 0);
            kpiGrid.Controls.Add(MakeKpiCard("Open Repairs", openMaint.ToString()), 3, 0);

            var grid = new DataGridView { Dock = DockStyle.Fill, Margin = new Padding(0) };
            LockGrid(grid);
            grid.DataSource = QueryTable(@"
                SELECT RoomNumber, Building, Capacity, OccupiedCount, MonthlyFee, Status
                FROM Rooms ORDER BY Building, RoomNumber;");

            layout.Controls.Add(kpiGrid, 0, 1);
            layout.Controls.Add(grid, 0, 2);
            _content.Controls.Add(layout);
        }

        private Panel MakeKpiCard(string title, string value)
        {
            var p = new Panel { Dock = DockStyle.Fill, BackColor = Theme.Card, Margin = new Padding(0, 0, 12, 0), Padding = new Padding(16) };
            p.Controls.Add(new Label { Text = value, ForeColor = Theme.TextDark, Font = new Font("Segoe UI", 22f, FontStyle.Bold), Dock = DockStyle.Fill, TextAlign = ContentAlignment.BottomLeft });
            p.Controls.Add(new Label { Text = title, ForeColor = Theme.TextMuted, Font = new Font("Segoe UI", 9.5f), Dock = DockStyle.Top, Height = 22 });

            var accent = new Panel { Dock = DockStyle.Top, Height = 3, BackColor = Color.FromArgb(37, 99, 235) };
            p.Controls.Add(accent);
            return p;
        }

        // ==================== 2. STUDENTS ====================
        private void BuildStudentsModule()
        {
            bool canEdit = _role == "Admin" || _role == "Warden";
            var layout = MakePageLayout(146);
            layout.Controls.Add(MakeHeader("Students"), 0, 0);

            var card = new Panel { Dock = DockStyle.Fill, BackColor = Theme.Card, Padding = new Padding(16), Margin = new Padding(0, 4, 0, 14) };
            var fields = new TableLayoutPanel { Dock = DockStyle.Top, Height = 54, ColumnCount = 5 };
            fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 18));
            fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 28));
            fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 24));
            fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 12));
            fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 18));

            var txtNum = new TextBox();
            var txtName = new TextBox();
            var txtDept = new TextBox();
            var txtLevel = new TextBox();
            var txtPhone = new TextBox();

            fields.Controls.Add(MakeField("Student ID", txtNum), 0, 0);
            fields.Controls.Add(MakeField("Full Name", txtName), 1, 0);
            fields.Controls.Add(MakeField("Department", txtDept), 2, 0);
            fields.Controls.Add(MakeField("Level (1-4)", txtLevel), 3, 0);
            fields.Controls.Add(MakeField("Phone", txtPhone), 4, 0);

            var bar = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 40, WrapContents = false, Padding = new Padding(0, 4, 0, 0) };
            var txtSearch = new TextBox { Width = 220, Font = new Font("Segoe UI", 10f), Margin = new Padding(0, 3, 8, 0) };
            var btnSearch = Theme.MakePrimaryButton("Search", 90, 32);
            var btnAdd = Theme.MakePrimaryButton("Add", 90, 32); btnAdd.Enabled = canEdit; btnAdd.Margin = new Padding(16, 0, 8, 0);
            var btnUpdate = Theme.MakePrimaryButton("Update", 90, 32); btnUpdate.Enabled = canEdit; btnUpdate.Margin = new Padding(0, 0, 8, 0);
            var btnDelete = MakeDangerButton("Delete", 90, 32, canEdit);
            bar.Controls.AddRange(new Control[] { txtSearch, btnSearch, btnAdd, btnUpdate, btnDelete });

            card.Controls.Add(bar);
            card.Controls.Add(fields);

            var grid = new DataGridView { Dock = DockStyle.Fill };
            LockGrid(grid);

            void Reload()
            {
                grid.DataSource = QueryTable(@"
                    SELECT StudentNumber, FullName, Department, Level, Phone
                    FROM Students
                    WHERE @q = '' OR FullName LIKE @like OR StudentNumber LIKE @like
                    ORDER BY StudentNumber;",
                    ("@q", txtSearch.Text.Trim()),
                    ("@like", "%" + txtSearch.Text.Trim() + "%"));
            }

            grid.SelectionChanged += (s, e) =>
            {
                if (grid.CurrentRow == null) return;
                txtNum.Text = Convert.ToString(grid.CurrentRow.Cells["StudentNumber"].Value);
                txtName.Text = Convert.ToString(grid.CurrentRow.Cells["FullName"].Value);
                txtDept.Text = Convert.ToString(grid.CurrentRow.Cells["Department"].Value);
                txtLevel.Text = Convert.ToString(grid.CurrentRow.Cells["Level"].Value);
                txtPhone.Text = Convert.ToString(grid.CurrentRow.Cells["Phone"].Value);
            };

            btnSearch.Click += (s, e) => Reload();

            btnAdd.Click += (s, e) =>
            {
                if (!TryParseLevel(txtLevel.Text, out int level) || string.IsNullOrWhiteSpace(txtNum.Text) || string.IsNullOrWhiteSpace(txtName.Text))
                {
                    MessageBox.Show("Enter Student ID, Full Name, and Level (1-4).");
                    return;
                }
                try
                {
                    Exec(@"INSERT INTO Students (StudentNumber, FullName, Department, Level, Phone)
                          VALUES (@num, @name, @dept, @lvl, @phone);",
                        ("@num", txtNum.Text.Trim()),
                        ("@name", txtName.Text.Trim()),
                        ("@dept", string.IsNullOrWhiteSpace(txtDept.Text) ? "General" : txtDept.Text.Trim()),
                        ("@lvl", level),
                        ("@phone", txtPhone.Text.Trim()));
                    Reload();
                    txtNum.Clear(); txtName.Clear(); txtDept.Clear(); txtLevel.Clear(); txtPhone.Clear();
                }
                catch (Exception ex) { MessageBox.Show("Save failed: " + ex.Message); }
            };

            btnUpdate.Click += (s, e) =>
            {
                if (grid.CurrentRow == null || !TryParseLevel(txtLevel.Text, out int level)) return;
                string num = Convert.ToString(grid.CurrentRow.Cells["StudentNumber"].Value);
                try
                {
                    Exec(@"UPDATE Students SET FullName=@name, Department=@dept, Level=@lvl, Phone=@phone WHERE StudentNumber=@num;",
                        ("@name", txtName.Text.Trim()), ("@dept", txtDept.Text.Trim()),
                        ("@lvl", level), ("@phone", txtPhone.Text.Trim()), ("@num", num));
                    Reload();
                }
                catch (Exception ex) { MessageBox.Show("Update failed: " + ex.Message); }
            };

            btnDelete.Click += (s, e) =>
            {
                if (grid.CurrentRow == null) return;
                string num = Convert.ToString(grid.CurrentRow.Cells["StudentNumber"].Value);
                if (MessageBox.Show("Delete selected student?", "Confirm", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
                try { Exec(@"DELETE FROM Allocations WHERE StudentNumber=@num;
                    DELETE FROM Students WHERE StudentNumber=@num;", ("@num", num)); Reload(); }
                catch (Exception ex) { MessageBox.Show("Delete failed: " + ex.Message); }
            };

            layout.Controls.Add(card, 0, 1);
            layout.Controls.Add(grid, 0, 2);
            _content.Controls.Add(layout);
            Reload();
        }

        // ==================== 3. ROOMS ====================
        private void BuildRoomsModule()
        {
            bool canEdit = _role == "Admin" || _role == "Warden";
            var layout = MakePageLayout(146);
            layout.Controls.Add(MakeHeader("Rooms & Capacity"), 0, 0);

            var card = new Panel { Dock = DockStyle.Fill, BackColor = Theme.Card, Padding = new Padding(16), Margin = new Padding(0, 4, 0, 14) };
            var fields = new TableLayoutPanel { Dock = DockStyle.Top, Height = 54, ColumnCount = 5 };
            for (int i = 0; i < 5; i++) fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20));

            var txtRoom = new TextBox();
            var txtBuilding = new TextBox();
            var txtCap = new TextBox();
            var txtFee = new TextBox();
            var cmbStatus = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
            cmbStatus.Items.AddRange(new object[] { "Available", "Full", "Maintenance" });
            cmbStatus.SelectedIndex = 0;

            fields.Controls.Add(MakeField("Room No", txtRoom), 0, 0);
            fields.Controls.Add(MakeField("Building", txtBuilding), 1, 0);
            fields.Controls.Add(MakeField("Capacity", txtCap), 2, 0);
            fields.Controls.Add(MakeField("Monthly Fee", txtFee), 3, 0);
            fields.Controls.Add(MakeField("Status", cmbStatus), 4, 0);

            var bar = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 40, WrapContents = false, Padding = new Padding(0, 4, 0, 0) };
            var btnAdd = Theme.MakePrimaryButton("Add Room", 110, 32); btnAdd.Enabled = canEdit; btnAdd.Margin = new Padding(0, 0, 8, 0);
            var btnUpdate = Theme.MakePrimaryButton("Update", 100, 32); btnUpdate.Enabled = canEdit; btnUpdate.Margin = new Padding(0, 0, 8, 0);
            var btnDelete = MakeDangerButton("Delete", 95, 32, canEdit);
            bar.Controls.AddRange(new Control[] { btnAdd, btnUpdate, btnDelete });

            card.Controls.Add(bar);
            card.Controls.Add(fields);

            var grid = new DataGridView { Dock = DockStyle.Fill };
            LockGrid(grid);

            void Reload()
            {
                grid.DataSource = QueryTable("SELECT RoomNumber, Building, Capacity, OccupiedCount, MonthlyFee, Status FROM Rooms ORDER BY Building, RoomNumber;");
            }

            grid.SelectionChanged += (s, e) =>
            {
                if (grid.CurrentRow == null) return;
                txtRoom.Text = Convert.ToString(grid.CurrentRow.Cells["RoomNumber"].Value);
                txtBuilding.Text = Convert.ToString(grid.CurrentRow.Cells["Building"].Value);
                txtCap.Text = Convert.ToString(grid.CurrentRow.Cells["Capacity"].Value);
                txtFee.Text = Convert.ToString(grid.CurrentRow.Cells["MonthlyFee"].Value);
                cmbStatus.SelectedItem = Convert.ToString(grid.CurrentRow.Cells["Status"].Value) ?? "Available";
            };

            btnAdd.Click += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtRoom.Text) || !int.TryParse(txtCap.Text, out int cap) || cap <= 0 || !double.TryParse(txtFee.Text, out double fee))
                {
                    MessageBox.Show("Enter Room No, Capacity (> 0), and numeric Fee.");
                    return;
                }
                try
                {
                    Exec(@"INSERT INTO Rooms (RoomNumber, Building, Capacity, OccupiedCount, MonthlyFee, Status)
                          VALUES (@r, @b, @c, 0, @f, @st);",
                        ("@r", txtRoom.Text.Trim()), ("@b", txtBuilding.Text.Trim()), ("@c", cap), ("@f", fee), ("@st", cmbStatus.SelectedItem.ToString()));
                    Reload();
                    txtRoom.Clear(); txtBuilding.Clear(); txtCap.Clear(); txtFee.Clear(); cmbStatus.SelectedIndex = 0;
                }
                catch (Exception ex) { MessageBox.Show("Add room failed: " + ex.Message); }
            };

            btnUpdate.Click += (s, e) =>
            {
                if (grid.CurrentRow == null || !int.TryParse(txtCap.Text, out int cap) || !double.TryParse(txtFee.Text, out double fee)) return;
                string roomNum = Convert.ToString(grid.CurrentRow.Cells["RoomNumber"].Value);
                try
                {
                    Exec(@"UPDATE Rooms SET Building=@b, Capacity=@c, MonthlyFee=@f, Status=@st WHERE RoomNumber=@r;",
                        ("@b", txtBuilding.Text.Trim()), ("@c", cap), ("@f", fee), ("@st", cmbStatus.SelectedItem.ToString()), ("@r", roomNum));
                    Reload();
                }
                catch (Exception ex) { MessageBox.Show("Update room failed: " + ex.Message); }
            };

            btnDelete.Click += (s, e) =>
            {
                if (grid.CurrentRow == null) return;
                string roomNum = Convert.ToString(grid.CurrentRow.Cells["RoomNumber"].Value);
                try { Exec(@"DELETE FROM MaintenanceRequests WHERE RoomNumber=@r;
                DELETE FROM Allocations WHERE RoomNumber=@r;
                DELETE FROM Rooms WHERE RoomNumber=@r;", ("@r", roomNum)); Reload(); }
                catch (Exception ex) { MessageBox.Show("Delete failed: " + ex.Message); }
            };

            layout.Controls.Add(card, 0, 1);
            layout.Controls.Add(grid, 0, 2);
            _content.Controls.Add(layout);
            Reload();
        }

        // ==================== 4. ALLOCATIONS (TRANSACTION) ====================
        private void BuildAllocationsModule()
        {
            bool canEdit = _role == "Admin" || _role == "Warden";
            var layout = MakePageLayout(146);
            layout.Controls.Add(MakeHeader("Room Allocations"), 0, 0);

            var card = new Panel { Dock = DockStyle.Fill, BackColor = Theme.Card, Padding = new Padding(16), Margin = new Padding(0, 4, 0, 14) };
            var fields = new TableLayoutPanel { Dock = DockStyle.Top, Height = 54, ColumnCount = 3 };
            fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38));
            fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38));
            fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 24));

            var cmbStudent = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
            var cmbRoom = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
            var dtpIn = new DateTimePicker { Format = DateTimePickerFormat.Short };

            fields.Controls.Add(MakeField("Student", cmbStudent), 0, 0);
            fields.Controls.Add(MakeField("Available Room", cmbRoom), 1, 0);
            fields.Controls.Add(MakeField("Check-In Date", dtpIn), 2, 0);

            var bar = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 40, WrapContents = false, Padding = new Padding(0, 4, 0, 0) };
            var btnAssign = Theme.MakePrimaryButton("Check In Student", 145, 32); btnAssign.Enabled = canEdit; btnAssign.Margin = new Padding(0, 0, 8, 0);
            var btnOut = MakeDangerButton("Check Out Selected", 155, 32, canEdit);
            bar.Controls.AddRange(new Control[] { btnAssign, btnOut });

            card.Controls.Add(bar);
            card.Controls.Add(fields);

            var grid = new DataGridView { Dock = DockStyle.Fill };
            LockGrid(grid);

            void LoadDropdowns()
            {
                cmbStudent.DataSource = QueryTable("SELECT StudentNumber, StudentNumber || ' — ' || FullName AS Label FROM Students ORDER BY FullName;");
                cmbStudent.DisplayMember = "Label"; cmbStudent.ValueMember = "StudentNumber";

                cmbRoom.DataSource = QueryTable("SELECT RoomNumber, Building || ' ' || RoomNumber || ' (' || OccupiedCount || '/' || Capacity || ')' AS Label FROM Rooms WHERE Status = 'Available' ORDER BY Building, RoomNumber;");
                cmbRoom.DisplayMember = "Label"; cmbRoom.ValueMember = "RoomNumber";
            }

            void Reload()
            {
                LoadDropdowns();
                grid.DataSource = QueryTable(@"
                    SELECT a.Id, a.StudentNumber, s.FullName AS Student,
                           a.RoomNumber, r.Building, a.CheckInDate, a.CheckOutDate, a.Status
                    FROM Allocations a
                    JOIN Students s ON s.StudentNumber = a.StudentNumber
                    JOIN Rooms r ON r.RoomNumber = a.RoomNumber
                    ORDER BY a.Id DESC;");
            }

            btnAssign.Click += (s, e) =>
            {
                if (cmbStudent.SelectedValue == null || cmbRoom.SelectedValue == null)
                {
                    MessageBox.Show("Add at least one student and one Available room first.");
                    return;
                }
                string studentNum = Convert.ToString(cmbStudent.SelectedValue);
                string roomNum = Convert.ToString(cmbRoom.SelectedValue);

                try
                {
                    using (var con = Database.OpenConnection())
                    using (var tx = con.BeginTransaction())
                    {
                        using (var ins = new SQLiteCommand(@"INSERT INTO Allocations (StudentNumber, RoomNumber, CheckInDate, Status) VALUES (@sid, @rid, @d, 'Active');", con, tx))
                        {
                            ins.Parameters.AddWithValue("@sid", studentNum);
                            ins.Parameters.AddWithValue("@rid", roomNum);
                            ins.Parameters.AddWithValue("@d", dtpIn.Value.ToString("yyyy-MM-dd"));
                            ins.ExecuteNonQuery();
                        }
                        using (var upd = new SQLiteCommand(@"
                            UPDATE Rooms
                            SET OccupiedCount = OccupiedCount + 1,
                                Status = CASE WHEN OccupiedCount + 1 >= Capacity THEN 'Full' ELSE 'Available' END
                            WHERE RoomNumber = @rid;", con, tx))
                        {
                            upd.Parameters.AddWithValue("@rid", roomNum);
                            upd.ExecuteNonQuery();
                        }
                        tx.Commit();
                    }
                    Reload();
                }
                catch (Exception ex) { MessageBox.Show("Check-in failed: " + ex.Message); }
            };

            btnOut.Click += (s, e) =>
            {
                if (grid.CurrentRow == null) return;
                if (Convert.ToString(grid.CurrentRow.Cells["Status"].Value) != "Active")
                {
                    MessageBox.Show("Only Active allocations can be checked out.");
                    return;
                }
                int allocId = Convert.ToInt32(grid.CurrentRow.Cells["Id"].Value);
                string roomNum = Convert.ToString(grid.CurrentRow.Cells["RoomNumber"].Value);

                try
                {
                    using (var con = Database.OpenConnection())
                    using (var tx = con.BeginTransaction())
                    {
                        using (var updA = new SQLiteCommand("UPDATE Allocations SET Status='CheckedOut', CheckOutDate=@d WHERE Id=@id;", con, tx))
                        {
                            updA.Parameters.AddWithValue("@d", DateTime.Today.ToString("yyyy-MM-dd"));
                            updA.Parameters.AddWithValue("@id", allocId);
                            updA.ExecuteNonQuery();
                        }
                        using (var updR = new SQLiteCommand(@"
                            UPDATE Rooms
                            SET OccupiedCount = CASE WHEN OccupiedCount > 0 THEN OccupiedCount - 1 ELSE 0 END,
                                Status = 'Available'
                            WHERE RoomNumber = @rid;", con, tx))
                        {
                            updR.Parameters.AddWithValue("@rid", roomNum);
                            updR.ExecuteNonQuery();
                        }
                        tx.Commit();
                    }
                    Reload();
                }
                catch (Exception ex) { MessageBox.Show("Check-out failed: " + ex.Message); }
            };

            layout.Controls.Add(card, 0, 1);
            layout.Controls.Add(grid, 0, 2);
            _content.Controls.Add(layout);
            Reload();
        }

        // ==================== 5. STUDENT ROOM LOOKUP ====================
        private void BuildLookupModule()
        {
            var layout = MakePageLayout(110);
            layout.Controls.Add(MakeHeader("Student Room Lookup"), 0, 0);

            var card = new Panel { Dock = DockStyle.Fill, BackColor = Theme.Card, Padding = new Padding(16), Margin = new Padding(0, 4, 0, 14) };
            var bar = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false };
            var txtQuery = new TextBox { Width = 280, Font = new Font("Segoe UI", 10.5f), Margin = new Padding(0, 4, 10, 0) };
            var btnFind = Theme.MakePrimaryButton("Find Room", 120, 34);
            var lblResult = new Label
            {
                Text = "Type a Student ID or Name and click Find Room.",
                ForeColor = Theme.TextMuted,
                Font = new Font("Segoe UI", 10f),
                AutoSize = true,
                Margin = new Padding(14, 10, 0, 0)
            };
            bar.Controls.AddRange(new Control[] { txtQuery, btnFind, lblResult });
            card.Controls.Add(bar);

            var grid = new DataGridView { Dock = DockStyle.Fill };
            LockGrid(grid);

            void RunLookup()
            {
                string q = txtQuery.Text.Trim();
                var dt = QueryTable(@"
                    SELECT s.StudentNumber, s.FullName, s.Department, s.Level,
                           a.RoomNumber, r.Building, a.CheckInDate, a.Status
                    FROM Students s
                    LEFT JOIN Allocations a ON a.StudentNumber = s.StudentNumber AND a.Status = 'Active'
                    LEFT JOIN Rooms r ON r.RoomNumber = a.RoomNumber
                    WHERE @q = '' OR s.StudentNumber LIKE @like OR s.FullName LIKE @like
                    ORDER BY s.StudentNumber;",
                    ("@q", q),
                    ("@like", "%" + q + "%"));

                grid.DataSource = dt;
                if (dt.Rows.Count == 0)
                {
                    lblResult.Text = "No matching student found.";
                }
                else
                {
                    var row = dt.Rows[0];
                    string room = Convert.ToString(row["RoomNumber"]);
                    string bldg = Convert.ToString(row["Building"]);
                    lblResult.Text = string.IsNullOrWhiteSpace(room)
                        ? $"{row["FullName"]} ({row["StudentNumber"]}) — Not currently in a room."
                        : $"{row["FullName"]} ({row["StudentNumber"]}) — Room {room} ({bldg})";
                }
            }

            btnFind.Click += (s, e) => RunLookup();
            txtQuery.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; RunLookup(); } };

            layout.Controls.Add(card, 0, 1);
            layout.Controls.Add(grid, 0, 2);
            _content.Controls.Add(layout);
            RunLookup();
        }

        // ==================== 6. MAINTENANCE ====================
        private void BuildMaintenanceModule()
        {
            var layout = MakePageLayout(146);
            layout.Controls.Add(MakeHeader("Maintenance Requests"), 0, 0);

            var card = new Panel { Dock = DockStyle.Fill, BackColor = Theme.Card, Padding = new Padding(16), Margin = new Padding(0, 4, 0, 14) };
            var fields = new TableLayoutPanel { Dock = DockStyle.Top, Height = 54, ColumnCount = 4 };
            fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 22));
            fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 28));
            fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32));
            fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 18));

            var cmbRoom = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
            var txtTitle = new TextBox();
            var txtDesc = new TextBox();
            var cmbPrio = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
            cmbPrio.Items.AddRange(new object[] { "Low", "Medium", "High" });
            cmbPrio.SelectedIndex = 1;

            fields.Controls.Add(MakeField("Room", cmbRoom), 0, 0);
            fields.Controls.Add(MakeField("Issue Title", txtTitle), 1, 0);
            fields.Controls.Add(MakeField("Description", txtDesc), 2, 0);
            fields.Controls.Add(MakeField("Priority", cmbPrio), 3, 0);

            var bar = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 40, WrapContents = false, Padding = new Padding(0, 4, 0, 0) };
            var btnSubmit = Theme.MakePrimaryButton("Submit Ticket", 130, 32); btnSubmit.Margin = new Padding(0, 0, 8, 0);
            var btnResolve = Theme.MakePrimaryButton("Mark Resolved", 135, 32); btnResolve.Enabled = (_role == "Admin" || _role == "Warden");
            bar.Controls.AddRange(new Control[] { btnSubmit, btnResolve });

            card.Controls.Add(bar);
            card.Controls.Add(fields);

            var grid = new DataGridView { Dock = DockStyle.Fill };
            LockGrid(grid);

            void Reload()
            {
                cmbRoom.DataSource = QueryTable("SELECT RoomNumber, Building || ' ' || RoomNumber AS Label FROM Rooms ORDER BY Building, RoomNumber;");
                cmbRoom.DisplayMember = "Label"; cmbRoom.ValueMember = "RoomNumber";

                grid.DataSource = QueryTable(@"
                    SELECT m.Id, m.RoomNumber, r.Building, m.Title, m.Description,
                           m.Priority, m.Status, m.CreatedAt
                    FROM MaintenanceRequests m
                    JOIN Rooms r ON r.RoomNumber = m.RoomNumber
                    ORDER BY m.Id DESC;");
            }

            btnSubmit.Click += (s, e) =>
            {
                if (cmbRoom.SelectedValue == null || string.IsNullOrWhiteSpace(txtTitle.Text))
                {
                    MessageBox.Show("Select a room and enter an issue title.");
                    return;
                }
                try
                {
                    Exec(@"INSERT INTO MaintenanceRequests (RoomNumber, ReportedByUserId, Title, Description, Priority, Status, CreatedAt)
                          VALUES (@rid, @uid, @t, @d, @p, 'Open', @c);",
                        ("@rid", Convert.ToString(cmbRoom.SelectedValue)), ("@uid", _userId),
                        ("@t", txtTitle.Text.Trim()), ("@d", txtDesc.Text.Trim()),
                        ("@p", cmbPrio.SelectedItem.ToString()), ("@c", DateTime.Now.ToString("yyyy-MM-dd HH:mm")));
                    txtTitle.Clear(); txtDesc.Clear();
                    Reload();
                }
                catch (Exception ex) { MessageBox.Show("Submit failed: " + ex.Message); }
            };

            btnResolve.Click += (s, e) =>
            {
                if (grid.CurrentRow == null) return;
                int id = Convert.ToInt32(grid.CurrentRow.Cells["Id"].Value);
                try { Exec("UPDATE MaintenanceRequests SET Status='Resolved' WHERE Id=@id;", ("@id", id)); Reload(); }
                catch (Exception ex) { MessageBox.Show("Update failed: " + ex.Message); }
            };

            layout.Controls.Add(card, 0, 1);
            layout.Controls.Add(grid, 0, 2);
            _content.Controls.Add(layout);
            Reload();
        }

        // ==================== 7. REPORTS ====================
        private void BuildReportsModule()
        {
            var layout = MakePageLayout(56);
            layout.Controls.Add(MakeHeader("Reports & CSV Export"), 0, 0);

            var bar = new FlowLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(0, 6, 0, 0) };
            var btnExport = Theme.MakePrimaryButton("Export Occupancy CSV", 190, 36);
            bar.Controls.Add(btnExport);

            var grid = new DataGridView { Dock = DockStyle.Fill };
            LockGrid(grid);
            var dt = QueryTable(@"
                SELECT RoomNumber, Building, Capacity, OccupiedCount,
                       (Capacity - OccupiedCount) AS FreeBeds, MonthlyFee, Status
                FROM Rooms ORDER BY Building, RoomNumber;");
            grid.DataSource = dt;

            btnExport.Click += (s, e) =>
            {
                using (var dlg = new SaveFileDialog { Filter = "CSV Files (*.csv)|*.csv", FileName = "dorm_occupancy.csv" })
                {
                    if (dlg.ShowDialog() != DialogResult.OK) return;
                    var sb = new StringBuilder();
                    for (int i = 0; i < dt.Columns.Count; i++)
                    {
                        if (i > 0) sb.Append(",");
                        sb.Append(dt.Columns[i].ColumnName);
                    }
                    sb.AppendLine();
                    foreach (DataRow row in dt.Rows)
                    {
                        for (int i = 0; i < dt.Columns.Count; i++)
                        {
                            if (i > 0) sb.Append(",");
                            sb.Append("\"" + row[i].ToString().Replace("\"", "\"\"") + "\"");
                        }
                        sb.AppendLine();
                    }
                    File.WriteAllText(dlg.FileName, sb.ToString(), Encoding.UTF8);
                    MessageBox.Show("CSV exported—open it in Excel.");
                }
            };

            layout.Controls.Add(bar, 0, 1);
            layout.Controls.Add(grid, 0, 2);
            _content.Controls.Add(layout);
        }

        // ==================== DB HELPERS ====================
        private static bool TryParseLevel(string text, out int level) =>
            int.TryParse(text.Trim(), out level) && level >= 1 && level <= 4;

        private static long ScalarLong(string sql)
        {
            try
            {
                using (var con = Database.OpenConnection())
                using (var cmd = new SQLiteCommand(sql, con))
                    return Convert.ToInt64(cmd.ExecuteScalar() ?? 0);
            }
            catch { return 0; }
        }

        private static DataTable QueryTable(string sql, params (string name, object val)[] p)
        {
            var dt = new DataTable();
            try
            {
                using (var con = Database.OpenConnection())
                using (var cmd = new SQLiteCommand(sql, con))
                {
                    foreach (var (name, val) in p) cmd.Parameters.AddWithValue(name, val);
                    using (var ad = new SQLiteDataAdapter(cmd)) ad.Fill(dt);
                }
            }
            catch (Exception ex) { MessageBox.Show("Query error: " + ex.Message); }
            return dt;
        }

        private static void Exec(string sql, params (string name, object val)[] p)
        {
            using (var con = Database.OpenConnection())
            using (var cmd = new SQLiteCommand(sql, con))
            {
                foreach (var (name, val) in p) cmd.Parameters.AddWithValue(name, val);
                cmd.ExecuteNonQuery();
            }
        }
    }
}
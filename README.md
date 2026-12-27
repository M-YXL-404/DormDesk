# DormDesk — Dormitory Management System

A desktop **Dormitory Management System** built with **C# WinForms (.NET Framework 4.8)** and **SQLite**. It provides a dashboard and full CRUD workflows for managing students, rooms, allocations, student room lookups, maintenance tickets, and CSV occupancy reports.

## Default Login
| Field | Value |
| :--- | :--- |
| **Username** | `admin` |
| **Password** | `Admin123!` |

*(If you changed the seeded password in `Database.cs`, update this table to match.)*

## Features
- **Dashboard:** Live KPI overview of total students, rooms, active stays, and open maintenance requests.
- **Students:** Add, search, update, and delete student records using `StudentNumber` as the primary key.
- **Rooms & Capacity:** Manage room numbers, buildings, capacities, monthly fees, and availability status.
- **Allocations:** Transactional check-in and check-out workflow that automatically updates room occupancy and status.
- **Student Room Lookup:** Quickly search by Student ID or Name to see which room a student is currently assigned to.
- **Maintenance Requests:** Submit and resolve room maintenance tickets with priority levels.
- **Reports:** View occupancy summaries and export them to CSV for Excel.

## Tech Stack
- **Language / Framework:** C# / .NET Framework 4.8 (Windows Forms)
- **Database:** SQLite (`System.Data.SQLite`) with `WAL` mode, `Busy Timeout=5000`, `Pooling=False`, and `PRAGMA foreign_keys = ON`
- **Security:** Salted PBKDF2-SHA256 password hashing

## Getting Started

### Prerequisites
- Visual Studio (with **.NET desktop development** workload)
- .NET Framework 4.8

### Run Locally
1. Clone the repository:
   ```bash
   git clone [https://github.com/](https://github.com/)<your-username>/<your-repo>.git

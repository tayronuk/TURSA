# TURSA – Go-Kart Track & Ride Management

TURSA is a Windows desktop application for running a go-kart track. Staff plan rides, assign karts to drivers, record laps live and track kart maintenance. Drivers log in with their phone number to see their own rides, lap times and monthly ranking.

![Login screen](docs/login.png)

## Features

**Admin side**
- **Overview dashboard**: daily and monthly totals with column charts.
- **Ride preparation**: pick a track and a lap count, then assign karts to drivers.
- **Live ride**: lap times are recorded automatically from simulated transponder signals (the `KartSinyal` library), or by hand with the *Save Lap* button.
- **Ride results & history**: per-driver lap times, best lap, amount charged.
- **Monthly ranking** of drivers.
- **Kart management** and **maintenance records**: each kart has a maintenance interval in laps, and the app warns when a kart is due.
- **Track management**: length, capacity, minimum participants, price per lap, open/closed.
- **User management** and **business settings**.
- **Reports**: filter by date range and export to PDF (`PrintDocument`) or CSV.

**Driver side**
- Phone number login. A pre-registered driver sets a password on first login.
- Personal summary, ride history and account settings.

**Security**
- Passwords are stored as salted PBKDF2 hashes (100,000 iterations).
- User input reaches SQL only through query parameters (`MySqlCommand.Parameters`).

## Tech Stack

| | |
|---|---|
| Language | C# |
| UI | Windows Forms (.NET Framework 4.8), `System.Windows.Forms.DataVisualization` charts |
| Database | MySQL 8 via `MySql.Data` (NuGet) |
| Extra project | `KartSinyal`: a class library that simulates lap signals from karts crossing the finish line |

## Database

Nine tables: `yoneticiler` (admins), `kullanicilar` (drivers), `pistler` (tracks), `kartlar` (karts), `suruslar` (rides), `katilimcilar` (ride participants), `turlar` (laps), `bakimlar` (maintenance), `isletme_ayarlari` (business settings).

![Entity relationship diagram](docs/er-diagram.png)

## Getting Started

**Requirements:** Windows, Visual Studio 2022 (".NET desktop development" workload), MySQL Server 8.

1. Clone the repository:
   ```bash
   git clone https://github.com/tayronuk/TURSA.git
   ```
2. Create the database (schema only, no data):
   ```bash
   mysql -u root -p < database/tursa_schema.sql
   ```
3. *(Optional)* Load the fictional demo data:
   ```bash
   mysql -u root -p < TURSA_demo_veriler.sql
   ```
   Demo logins: admin `demo` / `1234`, driver `05990000001` / `1234`.
4. Set the MySQL root password as an environment variable. The app reads it at startup and never stores it in code:
   ```powershell
   setx TURSA_DB_PASSWORD "your-mysql-password"
   ```
   The connection settings (server `localhost`, port `3306`, database `tursa_db`, user `root`) are in `TURSA/Veritabani.cs`.
5. Open `TURSA.sln` in Visual Studio, let NuGet restore the packages, and press **F5**.

## Project Structure

```text
TURSA.sln
├── TURSA/                 # Windows Forms app (one *Kontrol.cs UserControl per screen)
│   ├── Veritabani.cs      # MySQL connection helper
│   ├── Guvenlik.cs        # PBKDF2 password hashing
│   └── Sorgular.cs        # shared SQL queries
├── KartSinyal/            # lap-signal simulator class library
├── database/tursa_schema.sql
└── TURSA_demo_veriler.sql # fictional demo data
```

> The UI and code identifiers are in Turkish.

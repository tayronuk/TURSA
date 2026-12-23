# Karting Management System (TURSA)

[Türkçe](README.tr.md)

A Windows desktop app for running a go-kart track. I wrote it in C# with Windows Forms and MySQL. Staff plan rides, give karts to drivers, record laps and keep track of kart maintenance. Drivers can log in with their phone number and see their own lap times.

The interface and the code are in Turkish.

![Login screen](docs/login.png)

![Admin overview](docs/dashboard.png)

![A ride in progress, with laps coming in from simulated kart signals](docs/live-ride.png)

![Result of a finished ride](docs/ride-result.png)

(The names and numbers in the screenshots come from the made-up demo data.)

## What it does

For staff:

- Prepare a ride: pick a track and a lap count, then assign karts to drivers
- Record laps during the ride, either by hand or from simulated kart signals (the `KartSinyal` project)
- See past rides, best laps and the monthly driver ranking
- Get a warning when a kart has done enough laps to need maintenance
- Manage tracks, karts, users and prices
- Export reports to PDF or CSV

For drivers:

- Log in with a phone number and set a password on the first login
- See their rides, lap times and account

Passwords are stored as salted PBKDF2 hashes.

## Running it

You need Windows, Visual Studio 2022 with the ".NET desktop development" workload, and MySQL 8.

1. Clone the repo and create the database:
   ```bash
   git clone https://github.com/tayronuk/karting-management-system.git
   cd karting-management-system
   mysql -u root -p < database/tursa_schema.sql
   ```
2. If you want some made-up data to look at:
   ```bash
   mysql -u root -p < TURSA_demo_veriler.sql
   ```
   Then you can log in as admin `demo` / `1234` or as driver `05990000001` / `1234`.
3. Put your MySQL password in an environment variable. The other connection settings are in `TURSA/Veritabani.cs`.
   ```powershell
   setx TURSA_DB_PASSWORD "your-mysql-password"
   ```
4. Open `TURSA.sln` in Visual Studio and press F5.

## Database

There are nine tables:

![Tables and relations](docs/er-diagram.png)

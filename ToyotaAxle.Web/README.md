# Toyota Axle Web (.NET 10)

The ASP.NET Core MVC application reads the migrated SQLite database and supports searching and authenticated axle editing. It uses parameterized SQL, cookie authentication, password hashing, validation, antiforgery protection and Razor output encoding.

## Setup

1. Install the .NET 10 SDK. The default database is `Database\ta.db`, resolved relative to the application content root. Set `ConnectionStrings__ToyotaAxle` to a SQLite connection string with a `Data Source` to use another file. The file must already exist and be writable for editing; the app will not create an empty database.
2. Back up the SQLite database. To enable login and editing, apply `Database\auth.sqlite.sql` to it using a SQLite client. This adds only an application account table; it does not change migrated axle records. For example, from this project directory with Python installed:

   ```powershell
   python -c "import sqlite3,pathlib; c=sqlite3.connect('Database/ta.db'); c.executescript(pathlib.Path('Database/auth.sqlite.sql').read_text()); c.close()"
   ```

3. Set `BootstrapAdmin__UserName` and `BootstrapAdmin__Password` in the environment or a secure configuration store, then run `dotnet run`. The app adds that editor if it does not already exist. Remove the bootstrap settings afterwards; an existing password is not reset. No legacy plaintext passwords are imported. Without the account table, anonymous browsing works but login is unavailable until the script is applied.
4. For deployment, copy the database to a protected, writable location outside the web root and configure its path explicitly. Back up the live database using SQLite's backup facilities, including any journal/WAL as appropriate. Do not deploy credentials in configuration files.

The migrated database does not include legacy user names. Audit history therefore displays legacy IDs as `User #<id>`; new application accounts use negative IDs to keep them distinct. Dates from the old database are displayed as stored, avoiding an assumption about their locale or time zone.


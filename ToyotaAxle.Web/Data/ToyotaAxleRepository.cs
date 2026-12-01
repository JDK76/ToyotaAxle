using System.Globalization;
using Microsoft.Data.Sqlite;
using ToyotaAxle.Web.Models;

namespace ToyotaAxle.Web.Data;

public sealed class ToyotaAxleRepository
{
    private readonly string _connectionString;

    public ToyotaAxleRepository(IConfiguration configuration, IWebHostEnvironment environment)
    {
        var configured = configuration.GetConnectionString("ToyotaAxle");
        var builder = new SqliteConnectionStringBuilder(configured)
        {
            Mode = SqliteOpenMode.ReadWrite,
            ForeignKeys = true
        };
        if (configured is null)
            builder.DataSource = Path.Combine("Database", "ta.db");
        if (!Path.IsPathRooted(builder.DataSource))
            builder.DataSource = Path.GetFullPath(builder.DataSource, environment.ContentRootPath);
        _connectionString = builder.ToString();
    }

    private SqliteConnection CreateConnection() => new(_connectionString);

    public async Task<SearchIndexViewModel> GetSearchIndexAsync(CancellationToken cancellationToken) => new()
    {
        Models = await GetLookupAsync("Model", "ModelID", "ModelDesc", "ModelID", true, cancellationToken),
        AxleTypes = await GetLookupAsync("AxleType", "AxleTypeID", "AxleTypeDesc", "AxleTypeID", true, cancellationToken),
        StudPatterns = await GetLookupAsync("StudPattern", "PatternID", "PatternDesc", "StudPatternID", true, cancellationToken),
        Series = await GetSeriesAsync(cancellationToken)
    };

    public Task<IReadOnlyList<LookupItem>> GetModelsAsync(CancellationToken ct) => GetLookupAsync("Model", "ModelID", "ModelDesc", "ModelID", false, ct);
    public Task<IReadOnlyList<LookupItem>> GetAxleTypesAsync(CancellationToken ct) => GetLookupAsync("AxleType", "AxleTypeID", "AxleTypeDesc", "AxleTypeID", false, ct);
    public Task<IReadOnlyList<LookupItem>> GetStudPatternsAsync(CancellationToken ct) => GetLookupAsync("StudPattern", "PatternID", "PatternDesc", "StudPatternID", false, ct);
    public Task<IReadOnlyList<LookupItem>> GetBrakeTypesAsync(CancellationToken ct) => GetLookupAsync("BrakeType", "BrakeTypeID", "BrakeTypeDesc", "BrakeTypeID", false, ct);

    private async Task<IReadOnlyList<LookupItem>> GetLookupAsync(string table, string id, string name, string foreignKey, bool onlyUsed, CancellationToken ct)
    {
        var sql = $"SELECT l.{id}, l.{name}, COUNT(a.AxleID) FROM {table} l LEFT JOIN Axle a ON a.{foreignKey} = l.{id} GROUP BY l.{id}, l.{name}" + (onlyUsed ? " HAVING COUNT(a.AxleID) > 0" : "") + $" ORDER BY l.{name}";
        await using var connection = CreateConnection();
        await connection.OpenAsync(ct);
        await using var command = new SqliteCommand(sql, connection);
        await using var reader = await command.ExecuteReaderAsync(ct);
        var result = new List<LookupItem>();
        while (await reader.ReadAsync(ct))
            result.Add(new LookupItem { Id = reader.GetInt32(0), Name = reader.GetString(1), Count = reader.GetInt32(2) });
        return result;
    }

    private async Task<IReadOnlyList<LookupItem>> GetSeriesAsync(CancellationToken ct)
    {
        const string sql = "SELECT s.SeriesCode, s.CWDiameter, s.UOM, COUNT(DISTINCT ac.AxleID) FROM AxleSeries s JOIN AxleAxleCode ac ON substr(ac.AxleCode, 1, 1) = s.SeriesCode GROUP BY s.SeriesCode, s.CWDiameter, s.UOM ORDER BY s.SeriesCode";
        await using var connection = CreateConnection();
        await connection.OpenAsync(ct);
        await using var command = new SqliteCommand(sql, connection);
        await using var reader = await command.ExecuteReaderAsync(ct);
        var result = new List<LookupItem>();
        while (await reader.ReadAsync(ct))
        {
            var code = reader.GetString(0);
            var diameter = reader.IsDBNull(1) ? "" : reader.GetDouble(1).ToString("0.##", CultureInfo.InvariantCulture);
            var unit = reader.IsDBNull(2) ? "" : UnitName(reader.GetInt32(2));
            result.Add(new LookupItem { Code = code, Name = $"{code} ({diameter} {unit})", Count = reader.GetInt32(3) });
        }
        return result;
    }

    private static string UnitName(int unit) => unit switch { 1 => "mm", 2 => "in", _ => $"unit {unit}" };

    private const string AxleSelect = "SELECT a.AxleID, a.ModelID, a.ModelCode, a.AxleTypeID, a.StudPatternID, a.Width, a.BrakeTypeID, a.CaliperInfo, a.Comments, m.ModelDesc, t.AxleTypeDesc, p.PatternDesc, b.BrakeTypeDesc, a.CreatedBy, a.CreatedDate, a.UpdatedBy, a.UpdatedDate FROM Axle a JOIN Model m ON m.ModelID = a.ModelID JOIN AxleType t ON t.AxleTypeID = a.AxleTypeID JOIN StudPattern p ON p.PatternID = a.StudPatternID JOIN BrakeType b ON b.BrakeTypeID = a.BrakeTypeID";

    public async Task<IReadOnlyList<AxleSummary>> GetAxlesAsync(AxleFilter filter, CancellationToken ct)
    {
        string condition;
        string? parameter = null;
        object? value = null;
        if (filter.ModelId is > 0) { condition = " WHERE a.ModelID = @value"; parameter = "@value"; value = filter.ModelId.Value; }
        else if (!string.IsNullOrWhiteSpace(filter.SeriesCode)) { condition = " WHERE EXISTS (SELECT 1 FROM AxleAxleCode ac WHERE ac.AxleID = a.AxleID AND substr(ac.AxleCode, 1, 1) = @value)"; parameter = "@value"; value = filter.SeriesCode; }
        else if (filter.AxleTypeId is > 0) { condition = " WHERE a.AxleTypeID = @value"; parameter = "@value"; value = filter.AxleTypeId.Value; }
        else if (filter.StudPatternId is > 0) { condition = " WHERE a.StudPatternID = @value"; parameter = "@value"; value = filter.StudPatternId.Value; }
        else condition = "";
        return await QueryAxlesAsync(condition + " ORDER BY m.ModelDesc, a.ModelCode, a.AxleID", parameter, value, ct);
    }

    public async Task<AxleSummary?> GetAxleAsync(int axleId, CancellationToken ct) =>
        (await QueryAxlesAsync(" WHERE a.AxleID = @value", "@value", axleId, ct)).SingleOrDefault();

    private async Task<IReadOnlyList<AxleSummary>> QueryAxlesAsync(string suffix, string? parameter, object? value, CancellationToken ct)
    {
        await using var connection = CreateConnection();
        await connection.OpenAsync(ct);
        await using var command = new SqliteCommand(AxleSelect + suffix, connection);
        if (parameter is not null) command.Parameters.AddWithValue(parameter, value!);
        var result = new List<AxleSummary>();
        await using (var reader = await command.ExecuteReaderAsync(ct))
        {
            while (await reader.ReadAsync(ct))
            {
                result.Add(new AxleSummary
                {
                    AxleId = reader.GetInt32(0), ModelId = reader.GetInt32(1), ModelCode = reader.IsDBNull(2) ? "" : reader.GetString(2),
                    AxleTypeId = reader.GetInt32(3), StudPatternId = reader.GetInt32(4), Width = reader.IsDBNull(5) ? 0 : reader.GetInt32(5),
                    BrakeTypeId = reader.GetInt32(6), CaliperInfo = reader.IsDBNull(7) ? null : reader.GetString(7),
                    Comments = reader.IsDBNull(8) ? null : reader.GetString(8), ModelDescription = reader.GetString(9),
                    AxleTypeDescription = reader.GetString(10), StudPatternDescription = reader.GetString(11), BrakeTypeDescription = reader.GetString(12),
                    CreatedByName = reader.IsDBNull(13) ? "Unknown" : $"User #{reader.GetInt32(13)}",
                    CreatedDateText = reader.IsDBNull(14) ? null : reader.GetString(14),
                    UpdatedByName = reader.IsDBNull(15) || reader.GetInt32(15) == 0 ? null : $"User #{reader.GetInt32(15)}",
                    UpdatedDateText = reader.IsDBNull(16) ? null : reader.GetString(16)
                });
            }
        }
        const string codesSql = "SELECT ac.AxleID, ac.AxleCode, s.CWDiameter, s.UOM, r.Ratio, d.PinionCount, l.LSDTypeDesc FROM AxleAxleCode ac LEFT JOIN AxleSeries s ON s.SeriesCode = substr(ac.AxleCode, 1, 1) LEFT JOIN AxleRatio r ON r.RatioCode = CAST(substr(ac.AxleCode, 2, 2) AS INTEGER) LEFT JOIN DiffCentreType d ON d.CentreCode = CAST(substr(ac.AxleCode, 4, 1) AS INTEGER) LEFT JOIN LSDType l ON l.LSDTypeID = d.LSDTypeID ORDER BY ac.AxleCode";
        var byId = result.ToDictionary(x => x.AxleId);
        await using var codesCommand = new SqliteCommand(codesSql, connection);
        await using var codes = await codesCommand.ExecuteReaderAsync(ct);
        while (await codes.ReadAsync(ct))
        {
            if (!byId.TryGetValue(codes.GetInt32(0), out var axle)) continue;
            axle.Codes.Add(new AxleCodeDetail
            {
                Code = codes.GetString(1), CwDiameter = codes.IsDBNull(2) ? null : Convert.ToDecimal(codes.GetDouble(2)),
                Units = codes.IsDBNull(3) ? null : UnitName(codes.GetInt32(3)), Ratio = codes.IsDBNull(4) ? null : Convert.ToDecimal(codes.GetDouble(4)),
                PinionCount = codes.IsDBNull(5) ? null : codes.GetInt32(5), LsdTypeDescription = codes.IsDBNull(6) ? null : codes.GetString(6)
            });
        }
        return result;
    }

    public async Task<bool> AreValidLookupValuesAsync(AxleEditInput input, CancellationToken ct)
    {
        const string sql = "SELECT EXISTS(SELECT 1 FROM Model WHERE ModelID=@model), EXISTS(SELECT 1 FROM AxleType WHERE AxleTypeID=@type), EXISTS(SELECT 1 FROM StudPattern WHERE PatternID=@pattern), EXISTS(SELECT 1 FROM BrakeType WHERE BrakeTypeID=@brake)";
        await using var connection = CreateConnection();
        await connection.OpenAsync(ct);
        await using var command = new SqliteCommand(sql, connection);
        command.Parameters.AddWithValue("@model", input.ModelId); command.Parameters.AddWithValue("@type", input.AxleTypeId);
        command.Parameters.AddWithValue("@pattern", input.StudPatternId); command.Parameters.AddWithValue("@brake", input.BrakeTypeId);
        await using var reader = await command.ExecuteReaderAsync(ct);
        return await reader.ReadAsync(ct) && reader.GetBoolean(0) && reader.GetBoolean(1) && reader.GetBoolean(2) && reader.GetBoolean(3);
    }

    public async Task SaveAxleAsync(AxleEditInput input, int userId, CancellationToken ct)
    {
        await using var connection = CreateConnection();
        await connection.OpenAsync(ct);
        using var transaction = connection.BeginTransaction();
        var sql = input.AxleId is null
            ? "INSERT INTO Axle (ModelID, ModelCode, AxleTypeID, StudPatternID, Width, BrakeTypeID, CaliperInfo, Comments, CreatedBy, CreatedDate) VALUES (@model, @code, @type, @pattern, @width, @brake, @caliper, @comments, @user, @now); SELECT last_insert_rowid();"
            : "UPDATE Axle SET ModelID=@model, ModelCode=@code, AxleTypeID=@type, StudPatternID=@pattern, Width=@width, BrakeTypeID=@brake, CaliperInfo=@caliper, Comments=@comments, UpdatedBy=@user, UpdatedDate=@now WHERE AxleID=@id";
        await using var command = new SqliteCommand(sql, connection, transaction);
        command.Parameters.AddWithValue("@model", input.ModelId); command.Parameters.AddWithValue("@code", input.ModelCode?.Trim() ?? "");
        command.Parameters.AddWithValue("@type", input.AxleTypeId); command.Parameters.AddWithValue("@pattern", input.StudPatternId);
        command.Parameters.AddWithValue("@width", input.Width); command.Parameters.AddWithValue("@brake", input.BrakeTypeId);
        command.Parameters.AddWithValue("@caliper", (object?)input.CaliperInfo?.Trim() ?? DBNull.Value);
        command.Parameters.AddWithValue("@comments", (object?)input.Comments?.Trim() ?? DBNull.Value);
        command.Parameters.AddWithValue("@user", userId); command.Parameters.AddWithValue("@now", DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture));
        int axleId;
        if (input.AxleId is null) axleId = Convert.ToInt32(await command.ExecuteScalarAsync(ct), CultureInfo.InvariantCulture);
        else
        {
            axleId = input.AxleId.Value; command.Parameters.AddWithValue("@id", axleId);
            if (await command.ExecuteNonQueryAsync(ct) == 0) throw new KeyNotFoundException($"Axle {axleId} does not exist.");
        }
        await using var delete = new SqliteCommand("DELETE FROM AxleAxleCode WHERE AxleID=@id", connection, transaction);
        delete.Parameters.AddWithValue("@id", axleId);
        await delete.ExecuteNonQueryAsync(ct);
        foreach (var code in (input.AxleCodes ?? "").Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries).Distinct(StringComparer.OrdinalIgnoreCase))
        {
            await using var insert = new SqliteCommand("INSERT INTO AxleAxleCode (AxleID, AxleCode) VALUES (@id, @code)", connection, transaction);
            insert.Parameters.AddWithValue("@id", axleId); insert.Parameters.AddWithValue("@code", code);
            await insert.ExecuteNonQueryAsync(ct);
        }
        transaction.Commit();
    }

    public async Task<ApplicationUser?> GetUserAsync(string userName, CancellationToken ct)
    {
        await using var connection = CreateConnection();
        await connection.OpenAsync(ct);
        await using var command = new SqliteCommand("SELECT user_id, user_name, password_hash, failed_login_count, lockout_until_utc FROM app_users WHERE user_name=@name COLLATE NOCASE", connection);
        command.Parameters.AddWithValue("@name", userName.Trim());
        await using var reader = await command.ExecuteReaderAsync(ct);
        if (!await reader.ReadAsync(ct)) return null;
        return new ApplicationUser { Id = reader.GetInt32(0), UserName = reader.GetString(1), PasswordHash = reader.GetString(2), FailedLoginCount = reader.GetInt32(3), LockoutUntilUtc = reader.IsDBNull(4) ? null : DateTime.Parse(reader.GetString(4), CultureInfo.InvariantCulture, DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal) };
    }

    public async Task RecordFailedLoginAsync(int userId, CancellationToken ct)
    {
        await using var connection = CreateConnection();
        await connection.OpenAsync(ct);
        await using var command = new SqliteCommand("UPDATE app_users SET failed_login_count = CASE WHEN lockout_until_utc IS NOT NULL AND lockout_until_utc <= @now THEN 1 ELSE failed_login_count + 1 END, lockout_until_utc = CASE WHEN lockout_until_utc IS NOT NULL AND lockout_until_utc <= @now THEN NULL WHEN failed_login_count + 1 >= 5 THEN @until ELSE lockout_until_utc END WHERE user_id=@id", connection);
        command.Parameters.AddWithValue("@id", userId); command.Parameters.AddWithValue("@now", DateTime.UtcNow.ToString("O", CultureInfo.InvariantCulture)); command.Parameters.AddWithValue("@until", DateTime.UtcNow.AddMinutes(15).ToString("O", CultureInfo.InvariantCulture));
        await command.ExecuteNonQueryAsync(ct);
    }

    public async Task ResetLoginFailuresAsync(int userId, CancellationToken ct)
    {
        await using var connection = CreateConnection(); await connection.OpenAsync(ct);
        await using var command = new SqliteCommand("UPDATE app_users SET failed_login_count=0, lockout_until_utc=NULL WHERE user_id=@id", connection);
        command.Parameters.AddWithValue("@id", userId); await command.ExecuteNonQueryAsync(ct);
    }

    public async Task EnsureBootstrapUserAsync(string userName, string passwordHash, CancellationToken ct)
    {
        await using var connection = CreateConnection(); await connection.OpenAsync(ct);
        await using var command = new SqliteCommand("INSERT INTO app_users (user_id, user_name, password_hash) SELECT COALESCE(MIN(user_id), 0)-1, @name, @hash FROM app_users WHERE NOT EXISTS (SELECT 1 FROM app_users WHERE user_name=@name COLLATE NOCASE) HAVING NOT EXISTS (SELECT 1 FROM app_users WHERE user_name=@name COLLATE NOCASE)", connection);
        command.Parameters.AddWithValue("@name", userName.Trim()); command.Parameters.AddWithValue("@hash", passwordHash); await command.ExecuteNonQueryAsync(ct);
    }
}

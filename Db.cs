using System.Data;
using System.Security.Cryptography;
using Microsoft.Data.Sqlite;

namespace BloodBankMS;

/// <summary>
/// SQLite storage + all business rules (accounts, donors, stock, issuing).
/// The database lives in %LOCALAPPDATA%\BloodBankMS so every account that signs in
/// to this machine works on the same shared data, even after the app is restarted.
/// </summary>
public static class Db
{
    public static string DbPath { get; } = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "BloodBankMS", "bloodbank.db");

    static string ConnStr => "Data Source=" + DbPath;

    public static string CurrentUser = "";
    public static string CurrentRole = "Administrator";
    public static bool IsAdmin => string.Equals(CurrentRole, "Administrator", StringComparison.OrdinalIgnoreCase);
    public static string Today => DateTime.Today.ToString("yyyy-MM-dd");

    /// <summary>Raised after any write so the shell can refresh its notification badge.</summary>
    public static event Action DataChanged;

    public static void NotifyChanged() => DataChanged?.Invoke();

    /// <summary>Recipient group -> donor groups that can be given (exact match first).</summary>
    public static readonly Dictionary<string, string[]> Compatible = new()
    {
        ["A+"] = new[] { "A+", "A-", "O+", "O-" },
        ["A-"] = new[] { "A-", "O-" },
        ["B+"] = new[] { "B+", "B-", "O+", "O-" },
        ["B-"] = new[] { "B-", "O-" },
        ["AB+"] = new[] { "AB+", "AB-", "A+", "A-", "B+", "B-", "O+", "O-" },
        ["AB-"] = new[] { "AB-", "A-", "B-", "O-" },
        ["O+"] = new[] { "O+", "O-" },
        ["O-"] = new[] { "O-" },
    };

    // ---------- plumbing ----------
    static SqliteConnection Open()
    {
        var c = new SqliteConnection(ConnStr);
        c.Open();
        using var cmd = c.CreateCommand();
        cmd.CommandText = "PRAGMA foreign_keys = ON; PRAGMA busy_timeout = 5000;";
        cmd.ExecuteNonQuery();
        return c;
    }

    static void Bind(SqliteCommand cmd, (string name, object value)[] p)
    {
        foreach (var (n, v) in p) cmd.Parameters.AddWithValue(n, v ?? DBNull.Value);
    }

    public static int Exec(string sql, params (string name, object value)[] p)
    {
        using var c = Open();
        using var cmd = c.CreateCommand();
        cmd.CommandText = sql;
        Bind(cmd, p);
        int n = cmd.ExecuteNonQuery();
        if (n > 0) NotifyChanged();
        return n;
    }

    public static object Scalar(string sql, params (string name, object value)[] p)
    {
        using var c = Open();
        using var cmd = c.CreateCommand();
        cmd.CommandText = sql;
        Bind(cmd, p);
        return cmd.ExecuteScalar();
    }

    public static int Int(string sql, params (string name, object value)[] p)
    {
        var v = Scalar(sql, p);
        return v == null || v == DBNull.Value ? 0 : Convert.ToInt32(v);
    }

    public static DataTable Query(string sql, params (string name, object value)[] p)
    {
        using var c = Open();
        using var cmd = c.CreateCommand();
        cmd.CommandText = sql;
        Bind(cmd, p);
        using var rd = cmd.ExecuteReader();
        var dt = new DataTable();
        dt.Load(rd);
        return dt;
    }

    // ---------- schema ----------
    public static void Init()
    {
        Directory.CreateDirectory(Path.GetDirectoryName(DbPath)!);
        Exec(@"
CREATE TABLE IF NOT EXISTS Users(
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Username TEXT NOT NULL COLLATE NOCASE UNIQUE,
    Hash TEXT NOT NULL, Salt TEXT NOT NULL,
    Role TEXT NOT NULL DEFAULT 'Staff',
    CreatedAt TEXT NOT NULL);

CREATE TABLE IF NOT EXISTS Donors(
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Name TEXT NOT NULL, Age INTEGER NOT NULL, Gender TEXT NOT NULL,
    BloodGroup TEXT NOT NULL, Phone TEXT NOT NULL, City TEXT, Address TEXT,
    Weight INTEGER NOT NULL DEFAULT 55,
    Hemoglobin REAL NOT NULL DEFAULT 12.5,
    Diseases TEXT NOT NULL DEFAULT 'None',
    Eligible INTEGER NOT NULL DEFAULT 1,
    LastDonation TEXT, RegDate TEXT NOT NULL);

CREATE TABLE IF NOT EXISTS Receivers(
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Name TEXT NOT NULL, Age INTEGER NOT NULL, Gender TEXT NOT NULL,
    BloodGroup TEXT NOT NULL, Phone TEXT NOT NULL, City TEXT,
    Hospital TEXT, Reason TEXT,
    AltGroup TEXT,
    RegDate TEXT NOT NULL);

CREATE TABLE IF NOT EXISTS Donations(
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    DonorId INTEGER NOT NULL REFERENCES Donors(Id),
    BloodGroup TEXT NOT NULL, Units INTEGER NOT NULL, UnitsLeft INTEGER NOT NULL,
    DonationDate TEXT NOT NULL, ExpiryDate TEXT NOT NULL);

CREATE TABLE IF NOT EXISTS Requests(
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    ReceiverId INTEGER NOT NULL REFERENCES Receivers(Id),
    BloodGroup TEXT NOT NULL, Units INTEGER NOT NULL, RequestDate TEXT NOT NULL,
    Status TEXT NOT NULL, Priority TEXT NOT NULL DEFAULT 'Normal',
    Issued TEXT, ApprovedAt TEXT);
");
        AddColumnIfMissing("Donors", "Weight", "Weight INTEGER NOT NULL DEFAULT 55");
        AddColumnIfMissing("Donors", "Hemoglobin", "Hemoglobin REAL NOT NULL DEFAULT 12.5");
        AddColumnIfMissing("Donors", "Diseases", "Diseases TEXT NOT NULL DEFAULT 'None'");
        AddColumnIfMissing("Donors", "Eligible", "Eligible INTEGER NOT NULL DEFAULT 1");
        AddColumnIfMissing("Receivers", "AltGroup", "AltGroup TEXT");
        AddColumnIfMissing("Requests", "Priority", "Priority TEXT NOT NULL DEFAULT 'Normal'");
        AddColumnIfMissing("Requests", "Issued", "Issued TEXT");
        AddColumnIfMissing("Requests", "ApprovedAt", "ApprovedAt TEXT");

        // Existing databases created before the Hb feature keep all their donors.
        // Newly added columns receive safe defaults instead of replacing/deleting data.
        Exec("UPDATE Donors SET Hemoglobin=12.5 WHERE Hemoglobin IS NULL");
        Exec("UPDATE Donors SET Weight=55 WHERE Weight IS NULL OR Weight<=0");
        Exec("UPDATE Donors SET Diseases='None' WHERE Diseases IS NULL OR TRIM(Diseases)='' ");

        SeedAsync();
    }

    static void AddColumnIfMissing(string table, string column, string ddl)
    {
        // Do not silently swallow migration errors. Older installations already have
        // a Donors table, so every newly introduced column must be added before any
        // screen queries it.
        using var c = Open();
        using var check = c.CreateCommand();
        check.CommandText = $"PRAGMA table_info({table})";

        bool found = false;
        using (var rd = check.ExecuteReader())
        {
            while (rd.Read())
            {
                if (string.Equals(rd[1]?.ToString(), column, StringComparison.OrdinalIgnoreCase))
                {
                    found = true;
                    break;
                }
            }
        }

        if (!found)
        {
            using var alter = c.CreateCommand();
            alter.CommandText = $"ALTER TABLE {table} ADD COLUMN {ddl}";
            alter.ExecuteNonQuery();
        }

        // Verify the migration actually succeeded. This prevents the application
        // from opening a screen and later failing with 'no such column'.
        using var verify = c.CreateCommand();
        verify.CommandText = $"PRAGMA table_info({table})";
        using var vr = verify.ExecuteReader();
        while (vr.Read())
        {
            if (string.Equals(vr[1]?.ToString(), column, StringComparison.OrdinalIgnoreCase))
                return;
        }

        throw new InvalidOperationException($"Database migration failed: column '{column}' is missing from table '{table}'.");
    }

    static void SeedAsync()
    {
        if (Int("SELECT COUNT(*) FROM Users") == 0)
            CreateUser("admin", "admin123", "Administrator", out _);

        if (Int("SELECT COUNT(*) FROM Donors") == 0)
            SeedSampleData();
    }

    /// <summary>Demo data, inserted only once (on a brand new database).</summary>
    static void SeedSampleData()
    {
        string today = Today;
        string ago(int days) => DateTime.Today.AddDays(-days).ToString("yyyy-MM-dd");

        var donors = new (string name, int age, string gender, string group, string phone, string city, string address, int weight, int regDaysAgo)[]
        {
            ("Ahmed Raza",    28, "Male",   "B+",  "0300-1234567", "Karachi",   "Gulshan-e-Iqbal, Block 13", 78, 140),
            ("Sana Fatima",   24, "Female", "O+",  "0321-7654321", "Karachi",   "North Nazimabad, Block H",  58, 120),
            ("Bilal Hussain", 35, "Male",   "A-",  "0333-9876543", "Lahore",    "Johar Town, Phase 2",       72, 90),
            ("Ayesha Khan",   30, "Female", "AB+", "0345-2468135", "Islamabad", "F-10 Markaz",               55, 65),
            ("Usman Ali",     41, "Male",   "O-",  "0311-5558899", "Rawalpindi", "Satellite Town",           66, 55),
            ("Hira Shahid",   27, "Female", "A+",  "0332-2223344", "Multan",    "Cantt, Block C",            61, 32),
        };
        foreach (var d in donors)
            Exec(@"INSERT INTO Donors(Name,Age,Gender,BloodGroup,Phone,City,Address,Weight,Diseases,Eligible,RegDate)
                   VALUES(@n,@a,@g,@b,@p,@c,@ad,@w,'None',1,@r)",
                ("@n", d.name), ("@a", d.age), ("@g", d.gender), ("@b", d.group),
                ("@p", d.phone), ("@c", d.city), ("@ad", d.address), ("@w", d.weight), ("@r", ago(d.regDaysAgo)));

        var receivers = new (string name, int age, string gender, string group, string phone, string city, string hospital, string reason, int regDaysAgo)[]
        {
            ("Imran Siddiqui", 45, "Male",   "B+",  "0301-1112223", "Karachi",   "Aga Khan Hospital", "Heart surgery",     12),
            ("Zainab Ali",     12, "Female", "O+",  "0322-4445556", "Karachi",   "Indus Hospital",    "Thalassemia",       8),
            ("Hamza Tariq",    29, "Male",   "A-",  "0334-7778889", "Lahore",    "Shaukat Khanum",    "Accident / trauma", 5),
            ("Maryam Noor",    52, "Female", "AB+", "0346-9990001", "Islamabad", "PIMS Hospital",     "Cancer treatment",  3),
        };
        foreach (var r in receivers)
            Exec(@"INSERT INTO Receivers(Name,Age,Gender,BloodGroup,Phone,City,Hospital,Reason,RegDate)
                   VALUES(@n,@a,@g,@b,@p,@c,@h,@rs,@r)",
                ("@n", r.name), ("@a", r.age), ("@g", r.gender), ("@b", r.group), ("@p", r.phone),
                ("@c", r.city), ("@h", r.hospital), ("@rs", r.reason), ("@r", ago(r.regDaysAgo)));

        // usable stock (units that are still available)
        var stock = new (int donor, string group, int units, int daysAgo)[]
        {
            (1, "B+", 3, 20),
            (2, "O+", 2, 10),
            (3, "A-", 3, 6),
            (4, "AB+", 2, 2),
            (5, "O-", 2, 15),
            (6, "A+", 4, 30),
        };
        foreach (var s in stock)
        {
            var d = DateTime.Today.AddDays(-s.daysAgo);
            Exec(@"INSERT INTO Donations(DonorId,BloodGroup,Units,UnitsLeft,DonationDate,ExpiryDate)
                   VALUES(@d,@g,@u,@u,@dt,@ex)",
                ("@d", s.donor), ("@g", s.group), ("@u", s.units),
                ("@dt", d.ToString("yyyy-MM-dd")), ("@ex", d.AddDays(35).ToString("yyyy-MM-dd")));
            Exec("UPDATE Donors SET LastDonation=@l WHERE Id=@i",
                ("@l", d.ToString("yyyy-MM-dd")), ("@i", s.donor));
        }

        // older, already consumed collections -> gives the monthly chart some history
        var history = new (int donor, string group, int units, int daysAgo)[]
        {
            (1, "B+", 2, 165), (2, "O+", 2, 150), (3, "A-", 2, 135), (4, "AB+", 1, 120),
            (5, "O-", 2, 105), (6, "A+", 2, 95),  (1, "B+", 2, 82),  (2, "O+", 3, 70),
            (3, "A-", 1, 61),  (4, "AB+", 2, 52), (5, "O-", 1, 44),  (6, "A+", 3, 36),
        };
        foreach (var h in history)
        {
            var d = DateTime.Today.AddDays(-h.daysAgo);
            Exec(@"INSERT INTO Donations(DonorId,BloodGroup,Units,UnitsLeft,DonationDate,ExpiryDate)
                   VALUES(@d,@g,@u,0,@dt,@ex)",
                ("@d", h.donor), ("@g", h.group), ("@u", h.units),
                ("@dt", d.ToString("yyyy-MM-dd")), ("@ex", d.AddDays(35).ToString("yyyy-MM-dd")));
        }

        // open requests (first two are urgent so the bell badge has something to show)
        var pending = new (int receiver, string group, int units, string priority, int daysAgo)[]
        {
            (2, "O+", 2, "Urgent", 0),
            (4, "AB+", 1, "Urgent", 0),
            (1, "B+", 1, "Normal", 1),
        };
        foreach (var p in pending)
            Exec(@"INSERT INTO Requests(ReceiverId,BloodGroup,Units,RequestDate,Status,Priority)
                   VALUES(@r,@g,@u,@d,'Pending',@p)",
                ("@r", p.receiver), ("@g", p.group), ("@u", p.units),
                ("@d", ago(p.daysAgo)), ("@p", p.priority));

        // issued history (used by Reports)
        var issued = new (int receiver, string group, int units, int daysAgo, string from)[]
        {
            (1, "B+", 2, 158, "2 x B+"),
            (4, "AB+", 1, 136, "1 x AB+"),
            (3, "A-", 2, 118, "2 x A-"),
            (2, "O+", 2, 96, "2 x O+"),
            (1, "B+", 1, 74, "1 x B+"),
            (3, "A-", 1, 55, "1 x A-"),
            (4, "AB+", 1, 30, "1 x AB+"),
        };
        foreach (var i in issued)
            Exec(@"INSERT INTO Requests(ReceiverId,BloodGroup,Units,RequestDate,Status,Priority,Issued,ApprovedAt)
                   VALUES(@r,@g,@u,@d,'Approved','Normal',@f,@d)",
                ("@r", i.receiver), ("@g", i.group), ("@u", i.units), ("@d", ago(i.daysAgo)), ("@f", i.from));

    }

    // ---------- accounts ----------
    static string HashPwd(string pwd, byte[] salt) =>
        Convert.ToBase64String(Rfc2898DeriveBytes.Pbkdf2(pwd, salt, 100_000, HashAlgorithmName.SHA256, 32));

    public static bool UserExists(string username) =>
        Int("SELECT COUNT(*) FROM Users WHERE Username=@u COLLATE NOCASE", ("@u", username)) > 0;

    public static bool CreateUser(string username, string password, string role, out string error)
    {
        username = (username ?? "").Trim();
        error = "";
        if (username.Length < 3 || username.Contains(' ')) { error = "Username must be at least 3 characters and contain no spaces."; return false; }
        if ((password ?? "").Length < 6) { error = "Password must be at least 6 characters."; return false; }
        if (UserExists(username)) { error = "That username is already taken."; return false; }

        var salt = RandomNumberGenerator.GetBytes(16);
        Exec("INSERT INTO Users(Username,Hash,Salt,Role,CreatedAt) VALUES(@u,@h,@s,@r,@c)",
            ("@u", username), ("@h", HashPwd(password, salt)), ("@s", Convert.ToBase64String(salt)),
            ("@r", role), ("@c", DateTime.Now.ToString("yyyy-MM-dd HH:mm")));
        return true;
    }

    public static bool Verify(string user, string pwd)
    {
        var dt = Query("SELECT Username, Hash, Salt, Role FROM Users WHERE Username=@u COLLATE NOCASE", ("@u", user?.Trim() ?? ""));
        if (dt.Rows.Count == 0) return false;
        var r = dt.Rows[0];
        var salt = Convert.FromBase64String((string)r["Salt"]);
        bool passOk = CryptographicOperations.FixedTimeEquals(
            Convert.FromBase64String(HashPwd(pwd ?? "", salt)), Convert.FromBase64String((string)r["Hash"]));
        if (passOk)
        {
            CurrentUser = (string)r["Username"];
            CurrentRole = (string)r["Role"];
        }
        return passOk;
    }

    public static bool ChangeCredentials(string currentPassword, string newUsername, string newPassword, out string error)
    {
        error = "";
        if (!Verify(CurrentUser, currentPassword)) { error = "Your current password is incorrect."; return false; }
        newUsername = (newUsername ?? "").Trim();
        if (newUsername.Length < 3 || newUsername.Contains(' ')) { error = "Username must be at least 3 characters and contain no spaces."; return false; }
        if ((newPassword ?? "").Length < 6) { error = "New password must be at least 6 characters."; return false; }
        if (!string.Equals(newUsername, CurrentUser, StringComparison.OrdinalIgnoreCase) && UserExists(newUsername))
        { error = "That username is already taken."; return false; }

        var salt = RandomNumberGenerator.GetBytes(16);
        Exec("UPDATE Users SET Username=@u, Hash=@h, Salt=@s WHERE Username=@old COLLATE NOCASE",
            ("@u", newUsername), ("@h", HashPwd(newPassword, salt)), ("@s", Convert.ToBase64String(salt)),
            ("@old", CurrentUser));
        CurrentUser = newUsername;
        return true;
    }

    public static DataTable Users() =>
        Query("SELECT Id, Username, Role, CreatedAt AS [Created] FROM Users ORDER BY Id");

    // ---------- donor eligibility ----------
    /// <summary>Returns a blocking reason when a person cannot be registered as a donor, else null.</summary>
    public static string DonorBlockReason(int age, int weight, double hemoglobin, IEnumerable<string> diseases)
    {
        if (weight < 50) return "Donor weight must be at least 50 kg for a safe donation.";
        if (hemoglobin < 12.5) return "Donor hemoglobin must be at least 12.5 g/dL for a safe donation.";
        if (age < 18) return "Donors must be at least 18 years old.";
        if (age > 65) return "Donors above 65 years cannot donate.";
        var list = diseases?.Where(d => !string.IsNullOrWhiteSpace(d) && d != "None").ToList() ?? new List<string>();
        if (list.Count > 0)
            return "A person with a medical condition (" + string.Join(", ", list) + ") cannot donate blood.";
        return null;
    }

    public static int DaysUntilEligible(string lastDonation)
    {
        if (string.IsNullOrWhiteSpace(lastDonation)) return 0;
        if (!DateTime.TryParse(lastDonation, out var last)) return 0;
        var next = last.Date.AddDays(90);
        return Math.Max(0, (next - DateTime.Today).Days);
    }

    // ---------- stock ----------
    public static int ExactStock(string group) =>
        Int("SELECT IFNULL(SUM(UnitsLeft),0) FROM Donations WHERE UnitsLeft>0 AND ExpiryDate>=@d AND BloodGroup=@g",
            ("@d", Today), ("@g", group ?? ""));

    public static int CompatibleStock(string group)
    {
        if (string.IsNullOrWhiteSpace(group) || !Compatible.TryGetValue(group, out var list)) return 0;
        var names = string.Join(",", list.Select(g => "'" + g.Replace("'", "''") + "'"));
        return Int($"SELECT IFNULL(SUM(UnitsLeft),0) FROM Donations WHERE UnitsLeft>0 AND ExpiryDate>=@d AND BloodGroup IN ({names})",
            ("@d", Today));
    }

    /// <summary>Falls back to the first compatible group that actually has stock.</summary>
    public static string AlternativeGroup(string requested, int units = 1)
    {
        if (string.IsNullOrWhiteSpace(requested) || !Compatible.TryGetValue(requested, out var list)) return null;
        foreach (var g in list)
        {
            if (string.Equals(g, requested, StringComparison.OrdinalIgnoreCase)) continue;
            if (ExactStock(g) >= units) return g;
        }
        return null;
    }

    public static Dictionary<string, int> StockByGroup()
    {
        var result = UI.Groups.ToDictionary(g => g, _ => 0);
        foreach (DataRow r in Query(
            "SELECT BloodGroup, SUM(UnitsLeft) AS U FROM Donations WHERE UnitsLeft>0 AND ExpiryDate>=@d GROUP BY BloodGroup",
            ("@d", Today)).Rows)
        {
            var g = r["BloodGroup"]?.ToString();
            if (g != null && result.ContainsKey(g)) result[g] = Convert.ToInt32(r["U"]);
        }
        return result;
    }

    public static int PendingCount => Int("SELECT COUNT(*) FROM Requests WHERE Status='Pending'");
    public static int UrgentPendingCount => Int("SELECT COUNT(*) FROM Requests WHERE Status='Pending' AND Priority='Urgent'");
    public static int TodayIssuedUnits => Int(
        "SELECT IFNULL(SUM(Units),0) FROM Requests WHERE Status='Approved' AND DATE(ApprovedAt)=@d", ("@d", Today));

    /// <summary>Approve a pending request: deducts stock FIFO (earliest expiry first), exact group first then compatible groups.</summary>
    public static bool Approve(int reqId, out string result)
    {
        using var c = Open();
        using var tx = c.BeginTransaction();

        string reqGroup, priority;
        int units;
        using (var q = c.CreateCommand())
        {
            q.Transaction = tx;
            q.CommandText = "SELECT BloodGroup, Units, Status, Priority FROM Requests WHERE Id=@i";
            q.Parameters.AddWithValue("@i", reqId);
            using var rd = q.ExecuteReader();
            if (!rd.Read()) { result = "Request not found."; return false; }
            if (rd.GetString(2) != "Pending") { result = "This request has already been processed."; return false; }
            reqGroup = rd.GetString(0);
            units = rd.GetInt32(1);
            priority = rd.IsDBNull(3) ? "Normal" : rd.GetString(3);
        }

        if (!Compatible.ContainsKey(reqGroup))
        {
            result = $"Unknown blood group '{reqGroup}'.";
            return false;
        }

        var plan = new List<(long id, int take, string grpName)>();
        int need = units;
        foreach (var g in Compatible[reqGroup])
        {
            if (need == 0) break;
            using var cmd = c.CreateCommand();
            cmd.Transaction = tx;
            cmd.CommandText = @"SELECT Id, UnitsLeft FROM Donations
                                WHERE BloodGroup=@g AND UnitsLeft>0 AND ExpiryDate>=@d
                                ORDER BY ExpiryDate, Id";
            cmd.Parameters.AddWithValue("@g", g);
            cmd.Parameters.AddWithValue("@d", Today);
            using var rd = cmd.ExecuteReader();
            while (need > 0 && rd.Read())
            {
                int take = Math.Min(rd.GetInt32(1), need);
                plan.Add((rd.GetInt64(0), take, g));
                need -= take;
            }
        }

        if (need > 0)
        {
            result = $"Insufficient stock: only {units - need} of {units} unit(s) can be covered for {reqGroup}.";
            tx.Rollback();
            return false;
        }

        foreach (var p in plan)
        {
            using var u = c.CreateCommand();
            u.Transaction = tx;
            u.CommandText = "UPDATE Donations SET UnitsLeft = UnitsLeft - @t WHERE Id=@i";
            u.Parameters.AddWithValue("@t", p.take);
            u.Parameters.AddWithValue("@i", p.id);
            u.ExecuteNonQuery();
        }

        result = string.Join(", ", plan.GroupBy(x => x.grpName).Select(x => $"{x.Sum(y => y.take)} x {x.Key}"));
        using (var u2 = c.CreateCommand())
        {
            u2.Transaction = tx;
            u2.CommandText = "UPDATE Requests SET Status='Approved', Issued=@n, ApprovedAt=@a WHERE Id=@i";
            u2.Parameters.AddWithValue("@n", result);
            u2.Parameters.AddWithValue("@a", DateTime.Now.ToString("yyyy-MM-dd HH:mm"));
            u2.Parameters.AddWithValue("@i", reqId);
            u2.ExecuteNonQuery();
        }
        tx.Commit();
        NotifyChanged();
        return true;
    }

    // ---------- reporting helpers ----------
    public static DataTable MonthlyActivity(int months = 6)
    {
        var rows = new List<(string key, string label, int collected, int issued)>();
        var today = DateTime.Today;
        for (int i = months - 1; i >= 0; i--)
        {
            var m = new DateTime(today.Year, today.Month, 1).AddMonths(-i);
            rows.Add((m.ToString("yyyy-MM"), m.ToString("MMM"), 0, 0));
        }

        foreach (DataRow r in Query(
            @"SELECT substr(DonationDate,1,7) AS M, SUM(Units) AS U FROM Donations
              WHERE DonationDate >= @from GROUP BY M", ("@from", rows[0].key + "-01")).Rows)
        {
            int idx = rows.FindIndex(x => x.key == r["M"]?.ToString());
            if (idx >= 0) rows[idx] = (rows[idx].key, rows[idx].label, Convert.ToInt32(r["U"]), rows[idx].issued);
        }

        foreach (DataRow r in Query(
            @"SELECT substr(ApprovedAt,1,7) AS M, SUM(Units) AS U FROM Requests
              WHERE Status='Approved' AND ApprovedAt IS NOT NULL AND substr(ApprovedAt,1,7) >= @from
              GROUP BY M", ("@from", rows[0].key)).Rows)
        {
            int idx = rows.FindIndex(x => x.key == r["M"]?.ToString());
            if (idx >= 0) rows[idx] = (rows[idx].key, rows[idx].label, rows[idx].collected, Convert.ToInt32(r["U"]));
        }

        var dt = new DataTable();
        dt.Columns.Add("Month", typeof(string));
        dt.Columns.Add("Collected", typeof(int));
        dt.Columns.Add("Issued", typeof(int));
        foreach (var r in rows) dt.Rows.Add(r.label, r.collected, r.issued);
        return dt;
    }
}

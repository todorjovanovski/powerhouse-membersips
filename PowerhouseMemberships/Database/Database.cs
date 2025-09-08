using System.IO;
using System.Windows;
using Microsoft.Data.Sqlite;

namespace PowerhouseMemberships.Database;

public class Member
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Surname { get; set; } = "";
    public string StartDate { get; set; } = "";
    public int MembershipMonths { get; set; }

    public string ExpirationDate =>
        DateTime.Parse(StartDate).AddMonths(MembershipMonths).ToLongDateString();

    public string Status =>
        DateTime.Parse(ExpirationDate) < DateTime.Today ? "Expired" : "Active";
}



public static class Database
{
    private const string ConnectionString = "Data Source=gym.db";
    private static string DbFilePath => Path.Combine(Directory.GetCurrentDirectory(), "gym.db");

    // Set your backup folder here (can be a Google Drive or OneDrive path)
    private static readonly string BackupPath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
        "GymAppBackup", "gym.db");

    public static void Initialize()
    {
        using var connection = new SqliteConnection(ConnectionString);
        connection.Open();

        var tableCmd = connection.CreateCommand();
        tableCmd.CommandText =
            tableCmd.CommandText =
                @"CREATE TABLE IF NOT EXISTS Members (
                Id INTEGER PRIMARY KEY,
                Name TEXT NOT NULL,
                Surname TEXT NOT NULL,
                StartDate TEXT NOT NULL,
                MembershipMonths INTEGER NOT NULL);";
        
        tableCmd.ExecuteNonQuery();
    }

    public static void AddMember(int id, string name, string surname, string startDate, int months)
    {
        using var connection = new SqliteConnection(ConnectionString);
        connection.Open();

        var insertCmd = connection.CreateCommand();
        insertCmd.CommandText =
            "INSERT INTO Members (Id, Name, Surname, StartDate, MembershipMonths) " +
            "VALUES ($id, $n, $s, $d, $m)";
        insertCmd.Parameters.AddWithValue("$id", id);
        insertCmd.Parameters.AddWithValue("$n", name);
        insertCmd.Parameters.AddWithValue("$s", surname);
        insertCmd.Parameters.AddWithValue("$d", startDate);
        insertCmd.Parameters.AddWithValue("$m", months);

        insertCmd.ExecuteNonQuery();
    }



    public static List<Member> GetMembers()
    {
        var members = new List<Member>();

        using var connection = new SqliteConnection(ConnectionString);
        connection.Open();

        var selectCmd = connection.CreateCommand();
        selectCmd.CommandText = "SELECT * FROM Members";

        using var reader = selectCmd.ExecuteReader();
        while (reader.Read())
        {
            members.Add(new Member
            {
                Id = reader.GetInt32(0),
                Name = reader.GetString(1),
                Surname = reader.GetString(2),
                StartDate = reader.GetString(3),
                MembershipMonths = reader.GetInt32(4)
            });
        }

        return members;
    }
    
    public static void UpdateMembership(int id, string newStartDate, int months)
    {
        using var connection = new SqliteConnection(ConnectionString);
        connection.Open();

        var cmd = connection.CreateCommand();
        cmd.CommandText = "UPDATE Members SET StartDate=$d, MembershipMonths=$m WHERE Id=$id";
        cmd.Parameters.AddWithValue("$d", newStartDate);
        cmd.Parameters.AddWithValue("$m", months);
        cmd.Parameters.AddWithValue("$id", id);

        cmd.ExecuteNonQuery();
    }
    
    public static void DeleteMember(int id)
    {
        using var connection = new SqliteConnection(ConnectionString);
        connection.Open();

        var cmd = connection.CreateCommand();
        cmd.CommandText = "DELETE FROM Members WHERE Id=$id";
        cmd.Parameters.AddWithValue("$id", id);
        cmd.ExecuteNonQuery();
    }

    public static void BackupDatabase()
    {
        try
        {
            var folder = Path.GetDirectoryName(BackupPath);
            if (!Directory.Exists(folder))
                Directory.CreateDirectory(folder!);

            File.Copy(DbFilePath, BackupPath, overwrite: true);
        }
        catch (Exception ex)
        {
            // You may log this instead of showing a popup
            MessageBox.Show($"Backup failed: {ex.Message}");
        }
    }
}

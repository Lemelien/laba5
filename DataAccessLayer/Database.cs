using Dapper;
using Microsoft.Data.Sqlite;
using Model;

namespace DataAccessLayer
{
    public static class Database
    {
        public static string ConnectionString()
        {
            string folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "ZZZAgentArchive");
            Directory.CreateDirectory(folder);
            return new SqliteConnectionStringBuilder
            {
                DataSource = Path.Combine(folder, "agents.db")
            }.ToString();
        }

        public static void InitializeEf()
        {
            using (DBContext context = new DBContext())
            {
                if (context.Database.EnsureCreated())
                {
                    context.Agents.AddRange(Seed.Create());
                    context.SaveChanges();
                }
            }
        }

        public static void InitializeDapper(string connection)
        {
            using (SqliteConnection db = new SqliteConnection(connection))
            {
                db.Open();
                using (SqliteTransaction transaction = db.BeginTransaction())
                {
                    if (db.ExecuteScalar<long>("SELECT COUNT(*) FROM sqlite_master WHERE type='table' AND name='Agents'", transaction: transaction) == 0)
                    {
                        db.Execute("CREATE TABLE Agents (Id INTEGER PRIMARY KEY AUTOINCREMENT, Name TEXT NOT NULL, Faction TEXT NOT NULL, Attribute TEXT NOT NULL, Specialty TEXT NOT NULL, Rank TEXT NOT NULL, ImageFile TEXT NOT NULL)", transaction: transaction);
                        db.Execute("INSERT INTO Agents (Id,Name,Faction,Attribute,Specialty,Rank,ImageFile) VALUES (@Id,@Name,@Faction,@Attribute,@Specialty,@Rank,@ImageFile)", Seed.Create(), transaction);
                    }
                    transaction.Commit();
                }
            }
        }
    }
}

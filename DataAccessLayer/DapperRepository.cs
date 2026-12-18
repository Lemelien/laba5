using Dapper;
using Microsoft.Data.Sqlite;
using Model;

namespace DataAccessLayer
{
    public class DapperRepository<T> : IRepository<T> where T : Agent
    {
        private readonly string _connectionString;

        public DapperRepository()
        {
            _connectionString = Database.ConnectionString();
            Database.InitializeDapper(_connectionString);
        }

        public void Add(T agent)
        {
            using (SqliteConnection db = new SqliteConnection(_connectionString))
            {
                db.Open();
                db.Execute("INSERT INTO Agents (Name,Faction,Attribute,Specialty,Rank,ImageFile) VALUES (@Name,@Faction,@Attribute,@Specialty,@Rank,@ImageFile)", agent);
                agent.Id = db.QuerySingle<int>("SELECT last_insert_rowid()");
            }
        }

        public void Delete(int id)
        {
            using (SqliteConnection db = new SqliteConnection(_connectionString))
            {
                db.Execute("DELETE FROM Agents WHERE Id=@id", new { id });
            }
        }

        public List<T> ReadAll()
        {
            using (SqliteConnection db = new SqliteConnection(_connectionString))
            {
                return new List<T>(db.Query<T>("SELECT * FROM Agents ORDER BY Id"));
            }
        }

        public T? ReadById(int id)
        {
            using (SqliteConnection db = new SqliteConnection(_connectionString))
            {
                return db.QuerySingleOrDefault<T>("SELECT * FROM Agents WHERE Id=@id", new { id });
            }
        }

        public void Update(T agent)
        {
            using (SqliteConnection db = new SqliteConnection(_connectionString))
            {
                db.Execute("UPDATE Agents SET Name=@Name,Faction=@Faction,Attribute=@Attribute,Specialty=@Specialty,Rank=@Rank,ImageFile=@ImageFile WHERE Id=@Id", agent);
            }
        }
    }
}

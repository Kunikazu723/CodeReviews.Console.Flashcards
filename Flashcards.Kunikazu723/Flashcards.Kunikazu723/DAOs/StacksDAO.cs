using Dapper;
using Flashcards.Kunikazu723.DAOs.Interfaces;
using Flashcards.Kunikazu723.Models;
using Microsoft.Data.SqlClient;

namespace Flashcards.Kunikazu723.DAOs
{
    public class StacksDao : IDatabaseReader<Stack>
    {
        private readonly string _connectionString;
        public StacksDao(string connectionString)
        {
            _connectionString = connectionString;
        }

        internal int InsertItem(Stack stack)
        {
            var sql = "INSERT INTO Stacks (Name) OUTPUT INSERTED.Id VALUES (@Name)";
            using var connection = new SqlConnection(_connectionString);
            return connection.ExecuteScalar<int>(sql, stack);
        }

        public List<Stack> GetAllItems()
        {
            var sql = "SELECT * FROM Stacks";
            using var connection = new SqlConnection(_connectionString);
            return connection.Query<Stack>(sql).ToList();
        }

        internal int UpdateItem(Stack newItem)
        {
            var sql = "UPDATE Stacks SET Name = @Name WHERE Id = @Id";
            using var connection = new SqlConnection(_connectionString);
            return connection.Execute(sql, newItem);
        }

        internal int DeleteItemByName(Stack stackToBeDeleted)
        {
            var sql = "DELETE FROM Stacks WHERE Name = @Name";
            using var connection = new SqlConnection(_connectionString);
            return connection.Execute(sql, stackToBeDeleted);
        }

        public int GetStackCount()
        {
            var sql = "SELECT COUNT(*) AS StackCount FROM Stacks";
            using var connection = new SqlConnection(_connectionString);
            return connection.ExecuteScalar<int>(sql);
        }
    }
}

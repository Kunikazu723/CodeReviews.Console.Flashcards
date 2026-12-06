using Dapper;
using Flashcards.Kunikazu723.Models;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace Flashcards.Kunikazu723.DAOs
{
    internal class StacksDAO
    {
        private readonly string _connectionString;
        public StacksDAO(string connectionString)
        {
            _connectionString = connectionString;
        }

        internal void InsertItem(Stack stack)
        {
            var sql = "INSERT INTO Stacks (Name) VALUES (@Name)";
            using var connection = new SqlConnection(_connectionString);
            connection.Execute(sql, stack);
        }

        internal Stack? GetItemByName(string stackName)
        {
            var sql = "SELECT * FROM Stacks WHERE Name = @Name";
            using var connection = new SqlConnection(_connectionString);
            return connection.QuerySingleOrDefault<Stack>(sql, new { Name = stackName });
        }

        internal List<Stack> GetAllItems()
        {
            var sql = "SELECT * FROM Stacks";
            using var connection = new SqlConnection(_connectionString);
            return connection.Query<Stack>(sql).ToList();
        }

        internal void UpdateItem(Stack newItem)
        {
            var sql = "UPDATE Stacks SET Name = @Name WHERE Id = @Id";
            using var connection = new SqlConnection(_connectionString);
            connection.Execute(sql, newItem);
        }

        internal void DeleteItemByName(Stack stackToBeDeleted)
        {
            var sql = "DELETE FROM Stacks WHERE Name = @Name";
            using var connection = new SqlConnection(_connectionString);
            connection.Execute(sql, stackToBeDeleted);
        }
    }
}

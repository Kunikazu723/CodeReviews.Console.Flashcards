using Dapper;
using Flashcards.Kunikazu723.DAOs.Interfaces;
using Flashcards.Kunikazu723.DTO;
using Flashcards.Kunikazu723.Models;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace Flashcards.Kunikazu723.DAOs
{
    public class FlashcardsDao
    {
        private readonly string _connectionString;
        public FlashcardsDao(string connectionString)
        {
            _connectionString = connectionString;
        }

        public int InsertItem(Flashcard flashcard)
        {
            var sql = "INSERT INTO Flashcards (StackId, Front, Back) OUTPUT INSERTED.Id VALUES (@StackId, @Front, @Back)";
            using var connection = new SqlConnection(_connectionString);
            return connection.ExecuteScalar<int>(sql, flashcard);
        }

        public List<FlashcardDto> GetAllItems()
        {
            var sql = "SELECT f.Id, f.Front, f.Back, s.Name AS StackName FROM Flashcards AS f JOIN Stacks AS s ON f.StackId = s.Id;";
            using var connection = new SqlConnection(_connectionString);
            return connection.Query<FlashcardDto>(sql).ToList();
        }

        public int DeleteItem(FlashcardDto flashcardDto)
        {
            var sql = "DELETE FROM Flashcards WHERE Id = @Id";
            using var connection = new SqlConnection(_connectionString);
            return connection.Execute(sql, flashcardDto);
        }
    }
}

using Dapper;
using Flashcards.Kunikazu723.DAOs.Interfaces;
using Flashcards.Kunikazu723.Models;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace Flashcards.Kunikazu723.DAOs
{
    internal class FlashcardsDao
    {
        private readonly string _connectionString;
        public FlashcardsDao(string connectionString)
        {
            _connectionString = connectionString;
        }

        internal int InsertItem(Flashcard flashcard)
        {
            var sql = "INSERT INTO Flashcards (StackId, Front, Back) OUTPUT INSERTED.Id VALUES (@StackId, @Front, @Back)";
            using var connection = new SqlConnection(_connectionString);
            return connection.ExecuteScalar<int>(sql, flashcard);
        }
    }
}

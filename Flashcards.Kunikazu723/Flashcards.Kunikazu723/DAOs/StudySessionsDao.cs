using Dapper;
using Flashcards.Kunikazu723.DAOs.Interfaces;
using Flashcards.Kunikazu723.DTO;
using Flashcards.Kunikazu723.Models;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Text;

namespace Flashcards.Kunikazu723.DAOs
{
    public class StudySessionsDao : IDatabaseReader<StudySession>
    {
        private readonly string _connectionString;

        public StudySessionsDao(string connectionString)
        {
            _connectionString = connectionString;
        }

        public List<StudySession> GetAllItems()
        {
            var sql = "SELECT * FROM StudySessions";
            using var connection = new SqlConnection(_connectionString);
            return connection.Query<StudySession>(sql).ToList();
        }

        public int InsertItem(StudySession studySession)
        {
            var sql = "INSERT INTO StudySessions (StackId, Score) OUTPUT INSERTED.Id VALUES (@StackId, @Score)";
            using var connection = new SqlConnection(_connectionString);
            return connection.ExecuteScalar<int>(sql, studySession);
        }

        public List<StudySessionDto> GetAllDtos()
        {
            var sql = "SELECT s.Name AS StackName, ss.Id, ss.CreatedAt, ss.Score FROM StudySessions AS ss JOIN Stacks AS s ON s.Id = ss.StackId";
            using var connection = new SqlConnection(_connectionString);
            return connection.Query<StudySessionDto>(sql).ToList();
        }
    }
}

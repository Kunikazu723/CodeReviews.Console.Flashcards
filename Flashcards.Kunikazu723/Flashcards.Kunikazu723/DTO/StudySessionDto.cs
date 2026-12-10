using System;
using System.Collections.Generic;
using System.Text;

namespace Flashcards.Kunikazu723.DTO
{
    public class StudySessionDto
    {
        public int Id { get; set; }
        public int StackId { get; set; }
        public string StackName { get; set; } = string.Empty;
        public decimal Score { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}

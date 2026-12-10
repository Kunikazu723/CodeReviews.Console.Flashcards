using System;
using System.Collections.Generic;
using System.Text;

namespace Flashcards.Kunikazu723.Models
{
    public class StudySession
    {
        public int Id { get; set; }
        public int StackId { get; set; }
        public decimal Score { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.Text;

namespace Flashcards.Kunikazu723.Models
{
    internal class StudySession
    {
        public int Id { get; set; }
        public int StackId { get; set; }
        public int Score { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}

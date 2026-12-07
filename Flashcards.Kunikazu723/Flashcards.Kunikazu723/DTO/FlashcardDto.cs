using System;
using System.Collections.Generic;
using System.Text;

namespace Flashcards.Kunikazu723.DTO
{
    public class FlashcardDto
    {
        public int Id { get; set; }     
        public int StackId { get; set; }
        public int PresentationId { get; set; }
        public string StackName { get; set; } = string.Empty;
        public string Front { get; set; } = string.Empty;
        public string Back { get; set; } = string.Empty;
    }
}

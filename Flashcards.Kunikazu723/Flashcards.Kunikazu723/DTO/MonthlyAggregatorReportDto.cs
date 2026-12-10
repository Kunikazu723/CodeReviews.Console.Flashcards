using System;
using System.Collections.Generic;
using System.Text;

namespace Flashcards.Kunikazu723.DTO
{
    public class MonthlyAggregatorReportDto
    {
        public required string StackName { get; set; }
        public required string Jan { get; set; }
        public required string Feb { get; set; }
        public required string Mar { get; set; }
        public required string Apr { get; set; }
        public required string May { get; set; }
        public required string Jun { get; set; }
        public required string Jul { get; set; }
        public required string Aug { get; set; }
        public required string Sep { get; set; }
        public required string Oct { get; set; }
        public required string Nov { get; set; }
        public required string Dec { get; set; }
    }
}

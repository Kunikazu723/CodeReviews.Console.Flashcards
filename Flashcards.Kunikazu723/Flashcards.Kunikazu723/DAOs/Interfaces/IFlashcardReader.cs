using Flashcards.Kunikazu723.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Flashcards.Kunikazu723.DAOs.Interfaces
{
    public interface IFlashcardReader
    {
        List<Flashcard> GetFlashcardsByStackId(int stackId);
    }
}

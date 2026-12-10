using Flashcards.Kunikazu723.Models;

namespace Flashcards.Kunikazu723.DAOs.Interfaces
{
    public interface IFlashcardReader
    {
        List<Flashcard> GetFlashcardsByStackId(int stackId);
    }
}

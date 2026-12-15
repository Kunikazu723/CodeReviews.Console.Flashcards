namespace Flashcards.Kunikazu723.Dao.Interfaces;

public interface IDatabaseReader<T> where T : class
{
    public List<T> GetAllItems();
}

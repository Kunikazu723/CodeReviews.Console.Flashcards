using System;
using System.Collections.Generic;
using System.Text;

namespace Flashcards.Kunikazu723.DAOs.Interfaces
{
    public interface IDatabaseReader<T> where T : class
    {
        public T? GetItemByName(string itemName);
        public List<T> GetAllItems();
    }
}

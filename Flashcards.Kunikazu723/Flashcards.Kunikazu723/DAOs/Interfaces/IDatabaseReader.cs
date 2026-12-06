using System;
using System.Collections.Generic;
using System.Text;

namespace Flashcards.Kunikazu723.DAOs.Interfaces
{
    internal interface IDatabaseReader<T> where T : class
    {
        internal T? GetItemByName(string itemName);
        internal List<T> GetAllItems();
    }
}

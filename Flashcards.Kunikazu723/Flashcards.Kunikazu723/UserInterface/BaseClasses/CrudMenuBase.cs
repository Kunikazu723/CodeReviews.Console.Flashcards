using Flashcards.Kunikazu723.UserInterface.Enums;
using Spectre.Console;
using System;
using System.Collections.Generic;
using System.Text;

namespace Flashcards.Kunikazu723.UserInterface.BaseClasses
{
    public abstract class CrudMenuBase<T> : BaseMenu<CrudMenuOptions> where T: class
    {
        public abstract void ItemInsertion();
        public abstract void ItemDeletion();
        public abstract void ItemUpdating();
        public abstract List<T>? ItemViewing();
        protected override bool RunOperation(CrudMenuOptions option)
        {
            switch (option)
            {
                case Enums.CrudMenuOptions.Insert:
                    ItemInsertion();
                    break;
                case Enums.CrudMenuOptions.GetAll:
                    ItemViewing();
                    break;
                case Enums.CrudMenuOptions.Update:
                    ItemUpdating();
                    break;
                case Enums.CrudMenuOptions.Delete:
                    ItemDeletion();
                    break;
                case Enums.CrudMenuOptions.Cancel:
                    return false;
                default:
                    AnsiConsole.MarkupLine("[bold red]Invalid Option[/]");
                    break;
            }
            return true;
        }
    }
}

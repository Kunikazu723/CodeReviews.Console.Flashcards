using Flashcards.Kunikazu723.UserInterface.Enums;
using Spectre.Console;
using System;
using System.Collections.Generic;
using System.Text;

namespace Flashcards.Kunikazu723.UserInterface.BaseClasses
{
    public abstract class CrudMenuBase<T> : BaseMenu<CrudOptions> where T: class
    {
        public abstract void ItemInsertion();
        public abstract void ItemDeletion();
        public abstract void ItemUpdating();
        public abstract List<T>? ItemViewing();
        protected override bool RunOperation(CrudOptions option)
        {
            switch (option)
            {
                case Enums.CrudOptions.Insert:
                    ItemInsertion();
                    break;
                case Enums.CrudOptions.GetAll:
                    ItemViewing();
                    break;
                case Enums.CrudOptions.Update:
                    ItemUpdating();
                    break;
                case Enums.CrudOptions.Delete:
                    ItemDeletion();
                    break;
                case Enums.CrudOptions.Cancel:
                    return false;
                default:
                    AnsiConsole.MarkupLine("[bold red]Invalid Option[/]");
                    break;
            }
            WaitPrompt();
            return true;
        }
    }
}

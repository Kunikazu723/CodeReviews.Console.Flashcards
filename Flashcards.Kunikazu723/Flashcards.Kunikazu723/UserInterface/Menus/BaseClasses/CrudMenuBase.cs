using Flashcards.Kunikazu723.UserInterface.Enums;
using Spectre.Console;
using System;
using System.Collections.Generic;
using System.Text;

namespace Flashcards.Kunikazu723.UserInterface.Menus.Interfaces
{
    public abstract class CrudMenuBase
    {
        public abstract string BannerText { get; }
        public abstract void ItemInsertion();
        public abstract void ItemDeletion();
        public abstract void ItemUpdating();
        public abstract void ItemViewing();
        public CrudOptions GetUserOption()
        {
            return AnsiConsole.Prompt(
                new SelectionPrompt<CrudOptions>()
                .AddChoices(Enum.GetValues<CrudOptions>())
                .UseConverter(GetLabel));
        }
        public abstract string GetLabel(CrudOptions option);
    }
}

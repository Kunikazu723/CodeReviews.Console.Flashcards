using Flashcards.Kunikazu723.UserInterface.Enums;
using Spectre.Console;
using System;
using System.Collections.Generic;
using System.Text;

namespace Flashcards.Kunikazu723.UserInterface.Menus.BaseClasses
{
    public abstract class BaseMenu<TEnum> where TEnum : struct, Enum
    {
        protected abstract string GetLabel(TEnum option);
        
        public TEnum GetUserOption()
        {
            return AnsiConsole.Prompt(
                new SelectionPrompt<TEnum>()
                    .AddChoices(Enum.GetValues<TEnum>())
                    .UseConverter(GetLabel));
        }
    }
}

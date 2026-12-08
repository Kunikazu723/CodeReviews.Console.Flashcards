using Flashcards.Kunikazu723.UserInterface.Enums;
using Spectre.Console;
using System;
using System.Collections.Generic;
using System.Text;

namespace Flashcards.Kunikazu723.UserInterface.Menus.BaseClasses
{
    public abstract class BaseMenu<TEnum> where TEnum : struct, Enum
    {
        protected static readonly Style ErrorStyle = new Style(
            foreground: Color.Red,
            decoration: Decoration.Bold
            );

        protected static readonly Style PromptStyle = new Style(
            foreground: Color.Yellow,
            decoration: Decoration.Bold
            );

        protected static readonly Style HintStyle = new Style(
            foreground: Color.Grey
            );

        protected static readonly Style SucessStyle = new Style(
            foreground: Color.Green,
            decoration: Decoration.Bold
            );

        protected void DisplayMessage(string message, Style style)
        {
            AnsiConsole.Write(new Text(message + '\n', style));
        }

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

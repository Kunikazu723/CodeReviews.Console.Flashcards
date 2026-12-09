using Flashcards.Kunikazu723.UserInterface.Enums;
using Spectre.Console;
using System;
using System.Collections.Generic;
using System.Text;

namespace Flashcards.Kunikazu723.UserInterface.BaseClasses
{
    public abstract class BaseMenu<TEnum> where TEnum : struct, Enum
    {
        public abstract string BannerText { get; }
        protected virtual bool PauseAfterOperation => true;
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

        protected abstract bool RunOperation(TEnum option);
        public void Run()
        {
            bool isRunning = true;
            while (isRunning)
            {
                Console.Clear();
                DisplayBanner(BannerText);
                var option = GetUserOption();
                isRunning = RunOperation(option);
                if (isRunning && PauseAfterOperation)
                {
                    WaitPrompt();
                }
            }
        }

        private void WaitPrompt()
        {
            AnsiConsole.MarkupLine("[grey]Press Any Key to Continue[/]");
            Console.ReadKey();
        }

        public void DisplayBanner(string text)
        {
            var banner = new FigletText(text)
                .Color(Color.Aqua);
            AnsiConsole.Write(banner);
        }

    }
}

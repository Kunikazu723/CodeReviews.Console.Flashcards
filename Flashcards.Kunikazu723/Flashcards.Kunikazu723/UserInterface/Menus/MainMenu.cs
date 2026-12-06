using Flashcards.Kunikazu723.UserInterface.Enums;
using Spectre.Console;
using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace Flashcards.Kunikazu723.UserInterface.Menus
{
    internal class MainMenu
    {
        private static string GetLabel(MainMenuOptions option) => option switch
        {
            MainMenuOptions.StudySession => "Study Session Area",
            MainMenuOptions.ManageStacks => "Manage Stacks",
            MainMenuOptions.ManageFlashcards => "Manage Flashcards",
            MainMenuOptions.Exit => "Exit App",
            _ => throw new NotImplementedException()
        };
       

        public MainMenuOptions GetUserOption()
        {
            return AnsiConsole.Prompt(
                new SelectionPrompt<MainMenuOptions>()
                .AddChoices(Enum.GetValues<MainMenuOptions>())
                .UseConverter(GetLabel));
        }
    }
}

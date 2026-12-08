using Flashcards.Kunikazu723.UserInterface.Enums;
using Flashcards.Kunikazu723.UserInterface.Menus.BaseClasses;
using Spectre.Console;
using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace Flashcards.Kunikazu723.UserInterface.Menus
{
    internal class MainMenu : BaseMenu<MainMenuOptions>
    {
        public override string BannerText => throw new NotImplementedException();

        protected override bool RunOperation(MainMenuOptions option)
        {
            throw new NotImplementedException();
        }

        protected override string GetLabel(MainMenuOptions option) => option switch
        {
            MainMenuOptions.StudySession => "Study Session Area",
            MainMenuOptions.ManageStacks => "Manage Stacks",
            MainMenuOptions.ManageFlashcards => "Manage Flashcards",
            MainMenuOptions.Exit => "Exit App",
            _ => throw new NotImplementedException()
        };
    }
}

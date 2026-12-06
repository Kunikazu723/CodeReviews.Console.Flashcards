using Flashcards.Kunikazu723.UserInterface.Menus;
using Spectre.Console;
using System;
using System.Collections.Generic;
using System.Text;

namespace Flashcards.Kunikazu723.UserInterface
{
    internal class UserInterface
    {
        private readonly MainMenu _mainMenu;
        private readonly StacksMenu _stacksMenu;
        private readonly FlashcardsMenu _flashcardsMenu;
        private readonly StudyMenu _studyMenu;
        public UserInterface(MainMenu mainMenu, StacksMenu stacksMenu, FlashcardsMenu flashcardsMenu, StudyMenu studyMenu)
        {
            _mainMenu = mainMenu;
            _stacksMenu = stacksMenu;
            _flashcardsMenu = flashcardsMenu;
            _studyMenu = studyMenu;
        }
        internal void MainMenu()
        {
            while (true)
            {
                Console.Clear();
                DisplayBanner("Flashcards");

                AnsiConsole.MarkupLine("[bold green]Welcome to Flashcards!![/]");
                var mainMenuOption = _mainMenu.GetUserOption();
                try
                {
                    switch (mainMenuOption)
                    {
                        case Enums.MainMenuOptions.StudySession:
                            StudyArea();
                            break;
                        case Enums.MainMenuOptions.ManageStacks:
                            ManageStacks();
                            break;
                        case Enums.MainMenuOptions.ManageFlashcards:
                            ManageFlashcards();
                            break;
                        case Enums.MainMenuOptions.Exit:
                            return;
                    }
                }
                catch (NotImplementedException)
                {
                    AnsiConsole.MarkupLine("[bold yellow]Feature not yet implemented[/]");
                    AnsiConsole.MarkupLine("[grey]Press Any Key to Continue[/]");
                    Console.ReadKey();
                }

            }
        }

        private void DisplayBanner(string text)
        {
            Console.Clear();
            var banner = new FigletText(text)
                .Color(Color.Aqua);
            AnsiConsole.Write(banner);
        }

        private void ManageFlashcards()
        {
            throw new NotImplementedException();
        }

        private void StudyArea()
        {
            throw new NotImplementedException();
        }

        private void ManageStacks()
        {
            while (true)
            {
                Console.Clear();
                DisplayBanner("Manage Stacks");

                var stacksMenuOption = _stacksMenu.GetUserOption();
                switch (stacksMenuOption)
                {
                    case Enums.CrudOptions.Insert:
                        _stacksMenu.InsertNewStack();
                        break;
                    case Enums.CrudOptions.GetAll:
                        _stacksMenu.DisplayAllStacks();
                        break;
                    case Enums.CrudOptions.Update:
                        _stacksMenu.UpdateStack();
                        break;
                    case Enums.CrudOptions.Delete:
                        _stacksMenu.DeleteStackByName();
                        break;
                    case Enums.CrudOptions.Cancel:
                        return;
                    default:
                        AnsiConsole.MarkupLine("[bold red]Invalid Option[/]");
                        break;
                }
                AnsiConsole.MarkupLine("[grey]Press Any Key to Continue[/]");
                Console.ReadKey();
            }

        }
    }
}

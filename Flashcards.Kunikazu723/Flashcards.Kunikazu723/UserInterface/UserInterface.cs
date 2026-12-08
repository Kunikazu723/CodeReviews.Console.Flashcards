using Flashcards.Kunikazu723.UserInterface.Menus;
using Flashcards.Kunikazu723.UserInterface.Menus.Interfaces;
using Microsoft.Data.SqlClient;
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
                _mainMenu.DisplayBanner("Flashcards");

                AnsiConsole.MarkupLine("[bold green]Welcome to Flashcards!![/]");
                var mainMenuOption = _mainMenu.GetUserOption();
                try
                {
                    switch (mainMenuOption)
                    {
                        case Enums.MainMenuOptions.StudySession:
                            _studyMenu.Run();
                            break;
                        case Enums.MainMenuOptions.ManageStacks:
                            _stacksMenu.Run();
                            break;
                        case Enums.MainMenuOptions.ManageFlashcards:
                            _flashcardsMenu.Run();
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
                catch (SqlException)
                {
                    AnsiConsole.MarkupLine("[bold red]Could not reach the database. Check that SQL Server is running and try again.[/]");
                    AnsiConsole.MarkupLine("[grey]Press Any Key to Continue[/]");
                    Console.ReadKey();
                }
            }
        }
    }
}

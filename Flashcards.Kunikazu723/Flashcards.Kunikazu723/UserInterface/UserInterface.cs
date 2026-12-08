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
                            CrudMenu(_stacksMenu);
                            break;
                        case Enums.MainMenuOptions.ManageFlashcards:
                            CrudMenu(_flashcardsMenu);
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




        private void CrudMenu<T>(CrudMenuBase<T> subMenu) where T : class
        {
            while (true)
            {
                Console.Clear();
                DisplayBanner(subMenu.BannerText);

                var crudMenuOption = subMenu.GetUserOption();
                switch (crudMenuOption)
                {
                    case Enums.CrudOptions.Insert:
                        subMenu.ItemInsertion();
                        break;
                    case Enums.CrudOptions.GetAll:
                        subMenu.ItemViewing();
                        break;
                    case Enums.CrudOptions.Update:
                        subMenu.ItemUpdating();
                        break;
                    case Enums.CrudOptions.Delete:
                        subMenu.ItemDeletion();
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
        private void StudyArea()
        {
            while (true)
            {
                Console.Clear();
                DisplayBanner("Study Area");
                var option = _studyMenu.GetUserOption();
                switch (option)
                {
                    case Enums.StudyAreaOptions.StudyStacks:
                        _studyMenu.StudyStacks();
                        break;
                    case Enums.StudyAreaOptions.SeeStudyHistory:
                        _studyMenu.DisplayHistory();
                        break;
                    case Enums.StudyAreaOptions.Exit:
                        return;
                    default:
                        throw new NotImplementedException();
                }

                AnsiConsole.MarkupLine("[grey]Press Any Key to Continue[/]");
                Console.ReadKey();
            }
        }

        private void DisplayBanner(string text)
        {
            Console.Clear();
            var banner = new FigletText(text)
                .Color(Color.Aqua);
            AnsiConsole.Write(banner);
        }

    }
}

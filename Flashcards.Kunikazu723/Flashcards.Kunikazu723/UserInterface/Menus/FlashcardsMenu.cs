using Flashcards.Kunikazu723.DAOs;
using Flashcards.Kunikazu723.DAOs.Interfaces;
using Flashcards.Kunikazu723.Models;
using Spectre.Console;
using System;
using System.Collections.Generic;
using System.Text;

namespace Flashcards.Kunikazu723.UserInterface.Menus
{
    internal class FlashcardsMenu
    {
        private readonly FlashcardsDao _flashcardsDao;
        private readonly IDatabaseReader<Stack> _stacksReader;

        public FlashcardsMenu(FlashcardsDao flashcardsDao, IDatabaseReader<Stack> stacksReader)
        {
            _flashcardsDao = flashcardsDao;
            _stacksReader = stacksReader;
        }

        private Stack? GetTargetStack()
        {
            List<Stack> availableStacks = _stacksReader.GetAllItems();
            
            string chosenStackName = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("Which Stack will it belong to?")
                    .AddChoices(
                        availableStacks.Select(stack => stack.Name)));

            return availableStacks.FirstOrDefault(stack => stack.Name == chosenStackName);

        }

        internal void InsertNewFlashcard()
        {
            Stack? targetStack = GetTargetStack();
            if (targetStack is null) 
            {
                AnsiConsole.MarkupLine("[bold red]No stacks available, please create one before adding flashcards[/]");
                return;
            }

            var front = AnsiConsole.Ask<string>("Flashcard's Front");
            var back = AnsiConsole.Ask<string>("Flashcard's Back");

            var flashcard = new Flashcard()
            {
                StackId = targetStack.Id,
                Front = front,
                Back = back
            };

            int rowsAffected = _flashcardsDao.InsertItem(flashcard);
            if (rowsAffected > 0)
            {
                AnsiConsole.MarkupLine($"[bold green]Flashcard successfully added to {targetStack.Name}[/]");
            }
            else
            {
                AnsiConsole.MarkupLine($"[bold red]Something went wrong. No changes were made[/]");
            }
        }

        internal void DeleteFlashcard()
        {

        }

        internal void UpdateFlashcard()
        {

        }

        internal void DisplayAllFlashcards()
        {

        }
    }
}

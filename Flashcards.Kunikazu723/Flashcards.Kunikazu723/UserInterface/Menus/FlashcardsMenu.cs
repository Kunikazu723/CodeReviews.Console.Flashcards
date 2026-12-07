using Flashcards.Kunikazu723.DAOs;
using Flashcards.Kunikazu723.DAOs.Interfaces;
using Flashcards.Kunikazu723.DTO;
using Flashcards.Kunikazu723.Models;
using Flashcards.Kunikazu723.UserInterface.Enums;
using Flashcards.Kunikazu723.UserInterface.Menus.Interfaces;
using Spectre.Console;
using System;
using System.Collections.Generic;
using System.Net.Sockets;
using System.Text;

namespace Flashcards.Kunikazu723.UserInterface.Menus
{
    public class FlashcardsMenu : CrudMenuBase
    {
        private readonly FlashcardsDao _flashcardsDao;
        private readonly IDatabaseReader<Stack> _stacksReader;

        public override string BannerText { get; } = "Manage Flashcards";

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
                    .Title("Which Stack will it belongs to?")
                    .AddChoices(
                        availableStacks.Select(stack => stack.Name)));

            return availableStacks.FirstOrDefault(stack => stack.Name == chosenStackName);

        }

        public override void ItemInsertion()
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

        public override void ItemDeletion()
        {
            throw new NotImplementedException();
        }

        public override void ItemUpdating()
        {
            throw new NotImplementedException();
        }

        public override void ItemViewing()
        {
            List<FlashcardDto> flashcardsDtos = _flashcardsDao.GetAllItems()
                .OrderBy(flashcardDto => flashcardDto.StackName)
                .ToList();

            var table = new Table()
                .Title("Flashcards")
                .AddColumns("Id", "Front", "Back", "Stack")
                .ShowRowSeparators();
            for ( int i = 0; i < flashcardsDtos.Count(); i++)
            {
                flashcardsDtos[i].PresentationId = i + 1;
                table.AddRow(flashcardsDtos[i].PresentationId.ToString(), flashcardsDtos[i].Front, flashcardsDtos[i].Back, flashcardsDtos[i].StackName);
            }
            AnsiConsole.Write(table);
        }

        public override string GetLabel(CrudOptions option) => option switch
        {
            CrudOptions.Insert => "Insert New Flashcard",
            CrudOptions.GetAll => "View All Flashcards",
            CrudOptions.Update => "Update existing Flashcard",
            CrudOptions.Delete => "Delete a Flashcard",
            CrudOptions.Cancel => "Main Menu",
            _ => throw new NotImplementedException(),
        };
    }
}

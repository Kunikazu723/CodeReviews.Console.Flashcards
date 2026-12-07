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
    public class FlashcardsMenu : CrudMenuBase<FlashcardDto>
    {
        private readonly FlashcardsDao _flashcardsDao;
        private readonly IDatabaseReader<Stack> _stacksReader;

        public override string BannerText { get; } = "Manage Flashcards";

        public FlashcardsMenu(FlashcardsDao flashcardsDao, IDatabaseReader<Stack> stacksReader)
        {
            _flashcardsDao = flashcardsDao;
            _stacksReader = stacksReader;
        }

        private Stack? PromptForStack()
        {
            List<Stack> availableStacks = _stacksReader.GetAllItems();
            if (availableStacks.Count == 0) 
            {
                AnsiConsole.MarkupLine("[bold red]No stacks available, please create one before adding flashcards[/]");
                return null;
            }
            
            string chosenStackName = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("Which Stack will it belongs to?")
                    .AddChoices(
                        availableStacks.Select(stack => stack.Name)));

            return availableStacks.FirstOrDefault(stack => stack.Name == chosenStackName);

        }

        public override void ItemInsertion()
        {
            Stack? targetStack = PromptForStack();
            if (targetStack is null) 
            {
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

        public override List<FlashcardDto> ItemViewing()
        {
            List<FlashcardDto> flashcardsDtos = _flashcardsDao.GetAllItems()
                .OrderBy(flashcardDto => flashcardDto.StackName)
                .ToList();

            var table = GenerateFlashCardDtoTable();
            for (int i = 0; i < flashcardsDtos.Count(); i++)
            {
                flashcardsDtos[i].PresentationId = i + 1;
                table.AddRow(flashcardsDtos[i].PresentationId.ToString(), flashcardsDtos[i].Front, flashcardsDtos[i].Back, flashcardsDtos[i].StackName);
            }
            AnsiConsole.Write(table);
            return flashcardsDtos;
        }

        private FlashcardDto? GetUserFlashcardDtoById()
        {
            List<FlashcardDto> flashcardDtos = ItemViewing();
            var selectedId = AnsiConsole.Ask<int>("Enter the Id from the flashcard to select it");
            
            FlashcardDto? selectedDto = flashcardDtos.FirstOrDefault(flashcardDto => flashcardDto.PresentationId == selectedId);
            if (selectedDto is null)
            {
                AnsiConsole.MarkupLine($"[bold red]Flashcard with ID {selectedId} not found[/]");
            }
            return selectedDto;
        }

        public override void ItemDeletion()
        {
            FlashcardDto? selectedFlashcardDto = GetUserFlashcardDtoById();
            if (selectedFlashcardDto is null)
            {
                return;
            }

            var table = GenerateFlashCardDtoTable()
                .Title("Flashcard To Be Deleted")
                .AddRow(selectedFlashcardDto.PresentationId.ToString(), selectedFlashcardDto.Front, selectedFlashcardDto.Back, selectedFlashcardDto.StackName);
            AnsiConsole.Write(table);

            bool confirmDeletion = AnsiConsole.Confirm("Do you wish to delete permanently this flashcard?", false);
            if (!confirmDeletion)
            {
                AnsiConsole.MarkupLine("[red]Action cancelled, nothing was deleted[/]");
                return;
            }

            int rowsAffected = _flashcardsDao.DeleteItem(selectedFlashcardDto);
            if (rowsAffected > 0)
            {
                AnsiConsole.MarkupLine("[green]Flashcard successfully deleted[/]");
            }
            else
            {
                AnsiConsole.MarkupLine("[red]Something went wrong, no changes were made[/]");
            }
        }

        public override void ItemUpdating()
        {
            FlashcardDto? currentFlashcardDto = GetUserFlashcardDtoById();
            if (currentFlashcardDto is null)
            {
                return;
            }
            var newFlashcard = new Flashcard
            {
                Id = currentFlashcardDto.Id
            };
            AnsiConsole.MarkupLine("[bold yellow]TIP: Just press Enter without typing anything to keep it as it is[/]");
            newFlashcard.Front = AnsiConsole.Ask<string>("Enter new Front for flashcard.", currentFlashcardDto.Front);
            newFlashcard.Back = AnsiConsole.Ask<string>("Enter new Front for flashcard.", currentFlashcardDto.Back);
            bool changeStack = AnsiConsole.Confirm("Put this flashcard in another Stack?", false);
            if (changeStack)
            {
                Stack? targetStack = PromptForStack();
                if (targetStack is null)
                {
                    throw new InvalidOperationException("No stacks found. Cannot edit a flashcard since every flashcard must belong to a stack. The flashcard should not even exist");
                }
                newFlashcard.StackId = targetStack.Id;
            }
            else
            {
                newFlashcard.StackId = currentFlashcardDto.StackId;
            }

            int affectedRows = _flashcardsDao.UpdateItem(newFlashcard);
            if (affectedRows > 0)
            {
                AnsiConsole.MarkupLine("[green]Flashcard updated successfully![/]");
            }
            else
            {
                AnsiConsole.MarkupLine("[red]Something went wrong, no changes were made");
            }
        }

        private Table GenerateFlashCardDtoTable()
        {
            var table = new Table()
                .Title("Flashcards")
                .AddColumns("Id", "Front", "Back", "Stack")
                .ShowRowSeparators();
            return table;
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

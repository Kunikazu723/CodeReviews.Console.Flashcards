using Flashcards.Kunikazu723.DAOs;
using Flashcards.Kunikazu723.DAOs.Interfaces;
using Flashcards.Kunikazu723.DTO;
using Flashcards.Kunikazu723.Models;
using Flashcards.Kunikazu723.UserInterface.BaseClasses;
using Flashcards.Kunikazu723.UserInterface.Enums;
using Flashcards.Kunikazu723.UserInterface.Menus.Selectors;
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
        private readonly StackSelector _stackSelector;

        public override string BannerText { get; } = "Flashcards Manager";

        public FlashcardsMenu(FlashcardsDao flashcardsDao, StackSelector stackSelector)
        {
            _flashcardsDao = flashcardsDao;
            _stackSelector = stackSelector;
        }

  
        public override void ItemInsertion()
        {
            Stack? targetStack = _stackSelector.PromptForStack();
            if (targetStack is null) 
            {
                return;
            }

            var front = AnsiConsole.Ask<string>($"[{PromptStyle.ToMarkup()}]Flashcard's Front[/]");
            var back = AnsiConsole.Ask<string>($"[{PromptStyle.ToMarkup()}]Flashcard's Back[/]");

            var flashcard = new Flashcard()
            {
                StackId = targetStack.Id,
                Front = front,
                Back = back
            };

            _flashcardsDao.InsertItem(flashcard);
            DisplayMessage("Flashcard created Successfully", SucessStyle);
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
            var selectedId = AnsiConsole.Ask<int>($"[{PromptStyle.ToMarkup()}]Enter the Id from the flashcard to select it[/]");
            
            FlashcardDto? selectedDto = flashcardDtos.FirstOrDefault(flashcardDto => flashcardDto.PresentationId == selectedId);
            if (selectedDto is null)
            {
                DisplayMessage("Flashcard with ID {selectedId} not found", ErrorStyle);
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

            bool confirmDeletion = AnsiConsole.Confirm($"[{PromptStyle.ToMarkup()}]Do you wish to delete permanently this flashcard?[/]", false);
            if (!confirmDeletion)
            {
                DisplayMessage("Action cancelled, nothing was deleted", ErrorStyle);
                return;
            }

            int rowsAffected = _flashcardsDao.DeleteItem(selectedFlashcardDto);
            if (rowsAffected > 0)
            {
                DisplayMessage("Flashcard successfully deleted", SucessStyle);

                AnsiConsole.MarkupLine("[green][/]");
            }
            else
            {
                DisplayMessage("Something went wrong, no changes were made", ErrorStyle);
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

            AnsiConsole.MarkupLine($"[{HintStyle.ToMarkup()}]TIP: Just press Enter without typing anything to keep it as it is[/]");
            newFlashcard.Front = AnsiConsole.Ask<string>($"[{PromptStyle.ToMarkup()}]Enter new Front for flashcard.[/]", currentFlashcardDto.Front);
            newFlashcard.Back = AnsiConsole.Ask<string>($"[{PromptStyle.ToMarkup()}]Enter new Back for flashcard.[/]", currentFlashcardDto.Back);
            bool changeStack = AnsiConsole.Confirm($"[{PromptStyle.ToMarkup()}]Put this flashcard in another Stack?[/]", false);
            if (changeStack)
            {
                Stack? targetStack = _stackSelector.PromptForStack();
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
                DisplayMessage("Flashcard updated successfully!", SucessStyle);
            }
            else
            {
                DisplayMessage("Something went wrong, no changes were made", ErrorStyle);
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

        protected override string GetLabel(CrudMenuOptions option) => option switch
        {
            CrudMenuOptions.Insert => "Insert New Flashcard",
            CrudMenuOptions.GetAll => "View All Flashcards",
            CrudMenuOptions.Update => "Update existing Flashcard",
            CrudMenuOptions.Delete => "Delete a Flashcard",
            CrudMenuOptions.Cancel => "Main Menu",
            _ => throw new NotImplementedException(),
        };


    }
}

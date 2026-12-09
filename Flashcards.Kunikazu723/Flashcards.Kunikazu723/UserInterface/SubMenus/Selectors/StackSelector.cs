using Flashcards.Kunikazu723.DAOs;
using Flashcards.Kunikazu723.DAOs.Interfaces;
using Flashcards.Kunikazu723.Models;
using Spectre.Console;
using System;
using System.Collections.Generic;
using System.Text;

namespace Flashcards.Kunikazu723.UserInterface.Menus.Selectors
{
    public class StackSelector
    {
        private readonly IDatabaseReader<Stack> _stacksReader;

        public StackSelector(IDatabaseReader<Stack> stacksDao)
        {
            _stacksReader = stacksDao;
        }

        public Stack? PromptForStack()
        {
            List<Stack> availableStacks = _stacksReader.GetAllItems();
            if (availableStacks.Count == 0)
            {
                AnsiConsole.MarkupLine("[bold red]No stacks available, please create one before adding flashcards[/]");
                return null;
            }

            string chosenStackName = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("Which Stack will it belong to?")
                    .AddChoices(
                        availableStacks.Select(stack => stack.Name)));

            return availableStacks.FirstOrDefault(stack => stack.Name == chosenStackName);
        }

    }
}

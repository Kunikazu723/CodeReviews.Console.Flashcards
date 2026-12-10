using Flashcards.Kunikazu723.DAOs.Interfaces;
using Flashcards.Kunikazu723.Models;
using Spectre.Console;

namespace Flashcards.Kunikazu723.UserInterface.SubMenus.Selectors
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
                    .Title("Select a stack")
                    .AddChoices(
                        availableStacks.Select(stack => stack.Name)));

            return availableStacks.FirstOrDefault(stack => stack.Name == chosenStackName);
        }

    }
}

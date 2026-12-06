using Flashcards.Kunikazu723.DAOs;
using Flashcards.Kunikazu723.UserInterface.Enums;
using Spectre.Console;
using Flashcards.Kunikazu723.Models;
using System.Collections.Generic;
using System.Text;
using Microsoft.Data.SqlClient;

namespace Flashcards.Kunikazu723.UserInterface.Menus
{
    internal class StacksMenu
    {
        private readonly StacksDAO _stacksDao;

        public StacksMenu(StacksDAO stacksDao)
        {
            _stacksDao = stacksDao;
        }

        private static string GetLabel(CrudOptions option) => option switch
        {
            CrudOptions.Insert => "Create new Stack",
            CrudOptions.GetAll => "Show All Stacks",
            CrudOptions.Update => "Update Stack",
            CrudOptions.Delete => "Delete Stack",
            CrudOptions.Cancel => "Main Menu",
            _ => throw new NotImplementedException()
        };

        internal CrudOptions GetUserOption()
        {
            return AnsiConsole.Prompt(
                new SelectionPrompt<CrudOptions>()
                .AddChoices(Enum.GetValues<CrudOptions>())
                .UseConverter(GetLabel));
        }

        internal void InsertNewStack()
        {
            var stackName = AnsiConsole.Ask<string>("[bold yellow]Enter new stack name[/]");
            try
            {
                _stacksDao.InsertItem(
                new Stack()
                {
                    Name = stackName,
                });
                AnsiConsole.MarkupLine($"[bold green]Stack [bold blue]{stackName}[/] Inserted Successfully![/]");
            }
            catch (SqlException sqlEx) when (sqlEx.Number is 2627 or 2601)
            {
                DisplayColoredMessage("ERROR: Name must be UNIQUE\n", Color.Red);
            }
        }
        internal void DisplayAllStacks()
            {
            var stacks = _stacksDao
                .GetAllItems()
                .OrderByDescending(stack => stack.CreatedAt);

            var table = new Table()
                .Title("Available stacks")
                .AddColumns("Name", "Created At");
            foreach (Stack stack in stacks)
            {
                table.AddRow(stack.Name, stack.CreatedAt.ToString());
            }
            AnsiConsole.Write(table);
        }
            
            
        }
        internal void DisplayAllStacks()
        {
            var stacks = _stacksDao.GetAllItems();
            foreach (var stack in stacks)
            {
                DisplayColoredMessage(stack.Name, Color.Cyan);
            }
        }

        internal void DeleteStack()
        {
            throw new NotImplementedException();
        }
        internal void UpdateStack()
        {
            throw new NotImplementedException();
        }

        internal void DisplayColoredMessage(string message, Color color)
        {
            AnsiConsole.Write(new Text(message+"\n", color));
        }
    }
}

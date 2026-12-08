using Flashcards.Kunikazu723.DAOs;
using Flashcards.Kunikazu723.UserInterface.Enums;
using Spectre.Console;
using Flashcards.Kunikazu723.Models;
using System.Collections.Generic;
using System.Text;
using Microsoft.Data.SqlClient;
using Flashcards.Kunikazu723.UserInterface.Menus.Interfaces;

namespace Flashcards.Kunikazu723.UserInterface.Menus
{
    public class StacksMenu : CrudMenuBase<Stack>
    {
        public override string BannerText { get; } = "Manage Stacks";
        private readonly StacksDao _stacksDao;

        public StacksMenu(StacksDao stacksDao)
        {
            _stacksDao = stacksDao;
        }

        protected override string GetLabel(CrudOptions option) => option switch
        {
            CrudOptions.Insert => "Create new Stack",
            CrudOptions.GetAll => "Show All Stacks",
            CrudOptions.Update => "Update Stack",
            CrudOptions.Delete => "Delete Stack",
            CrudOptions.Cancel => "Main Menu",
            _ => throw new NotImplementedException()
        };

        public override void ItemInsertion()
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
        public override List<Stack>? ItemViewing()
        {
            var stacks = _stacksDao
                .GetAllItems()
                .OrderByDescending(stack => stack.CreatedAt);
            if (stacks.Count() == 0)
            {
                DisplayColoredMessage("No stacks available", Color.Yellow);
                return null;
            }

            var table = new Table()
                .Title("Available stacks")
                .AddColumns("Name", "Created At");
            foreach (Stack stack in stacks)
            {
                table.AddRow(stack.Name, stack.CreatedAt.ToString());
            }
            AnsiConsole.Write(table);
            return stacks.ToList();
        }

        public override void ItemDeletion()
        {
            List<Stack>? stacks = ItemViewing();
            if (stacks is null)
            {
                return;
            }
            var stackName = AnsiConsole.Ask<string>("[yellow]Enter the stack [blue]Name[/] you wish to [bold red]delete[/][/]");
            Stack? stackToBeDeleted = stacks.FirstOrDefault(stack => stack.Name == stackName);

            if (stackToBeDeleted is null)
            {
                DisplayColoredMessage($"Stack by the name {stackName} not found", Color.Red);
                return;
            }

            var table = new Table()
                .Title("Stack to be deleted")
                .AddColumns("Name", "Created At")
                .AddRow(stackToBeDeleted.Name, stackToBeDeleted.CreatedAt.ToString());
            AnsiConsole.Write(table);
            bool confirmDeletion = AnsiConsole.Confirm("Delete this stack permanently?", false);
            if (!confirmDeletion)
            {
                DisplayColoredMessage("Deletion cancelled", Color.Red);
                return;
            }

            var rowsAffected = _stacksDao.DeleteItemByName(stackToBeDeleted);
            if (rowsAffected > 0)
                DisplayColoredMessage($"Stack {stackName} permanently deleted", Color.Green);
            else
                DisplayColoredMessage($"Something went wrong\nNo changes were made", Color.Red);

        }
        public override void ItemUpdating()
        {
            List<Stack>? stacks = ItemViewing();
            if (stacks is null)
            {
                return;
            }

            var stackName = AnsiConsole.Ask<string>("Which stack do you wish to update?");
            var stack = stacks.FirstOrDefault(stack => stack.Name == stackName);

            if (stack is null)
            {
                DisplayColoredMessage($"{stackName} is not found", Color.Red);
                return;
            }

            var newName = AnsiConsole.Ask<string>("Enter new Name");
            while (stacks.FirstOrDefault(stack => stack.Name == newName) is not null)
            {
                newName = AnsiConsole.Ask<string>($"[red]{newName} is taken. Please enter an [bold blue]unique name[/][/]");
            }

            var table = new Table()
                .Title("Update differences")
                .AddColumns("Current Name", "New Name")
                .AddRow(stack.Name, newName);

            AnsiConsole.Write(table);

            bool confirmUpdate = AnsiConsole.Confirm("Apply changes?", false);
            if (!confirmUpdate)
            {
                DisplayColoredMessage("Operation cancelled", Color.Red);
                return;
            }
            stack.Name = newName;
            _stacksDao.UpdateItem(stack);
            DisplayColoredMessage("Stack Updated successfully", Color.Green);
        }

        public void DisplayColoredMessage(string message, Color color)
        {
            AnsiConsole.Write(new Text(message + "\n", color));
        }
    }
}

using Flashcards.Kunikazu723.DAOs;
using Flashcards.Kunikazu723.UserInterface.Enums;
using Spectre.Console;
using Flashcards.Kunikazu723.Models;
using Microsoft.Data.SqlClient;
using Flashcards.Kunikazu723.UserInterface.BaseClasses;

namespace Flashcards.Kunikazu723.UserInterface.SubMenus
{
    public class StacksMenu : CrudMenuBase<Stack>
    {
        public override string BannerText { get; } = "Stacks Manager";
        private readonly StacksDao _stacksDao;

        public StacksMenu(StacksDao stacksDao)
        {
            _stacksDao = stacksDao;
        }

        protected override string GetLabel(CrudMenuOptions option) => option switch
        {
            CrudMenuOptions.Insert => "Create new Stack",
            CrudMenuOptions.GetAll => "Show All Stacks",
            CrudMenuOptions.Update => "Update Stack",
            CrudMenuOptions.Delete => "Delete Stack",
            CrudMenuOptions.Cancel => "Main Menu",
            _ => throw new NotImplementedException()
        };

        private Stack? PromptStackByName(List<Stack> stacks)
        {
            var cancelDeletionOption = "CANCEL";

            var chosenStackName = AnsiConsole.Prompt(
                new TextPrompt<string>("")
                    .PromptStyle(PromptStyle)
                    .DefaultValue(cancelDeletionOption)
                    .DefaultValueStyle(ErrorStyle)
                    .AddChoices(stacks.Select(stack => stack.Name))
                    .HideChoices());
            if (chosenStackName == cancelDeletionOption)
            {
                DisplayMessage("Operation Cancelled", SucessStyle);
                return null;
            }
            return stacks.First(stack => stack.Name == chosenStackName);
        }

        public override void ItemInsertion()
        {
            var stackName = AnsiConsole.Ask<string>($"[{PromptStyle.ToMarkup()}]Enter new stack name[/]");
            try
            {
                _stacksDao.InsertItem(
                new Stack()
                {
                    Name = stackName,
                });
                DisplayMessage($"Stack {stackName} Inserted Successfully!", SucessStyle);
            }
            catch (SqlException sqlEx) when (sqlEx.Number is 2627 or 2601)
            {
                DisplayMessage("Name must be UNIQUE", ErrorStyle);
            }
        }
        public override List<Stack>? ItemViewing()
        {
            var stacks = _stacksDao
                .GetAllItems()
                .OrderByDescending(stack => stack.CreatedAt);
            if (stacks.Count() == 0)
            {
                DisplayMessage("No stacks available", ErrorStyle);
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

            Stack? stackToBeDeleted = PromptStackByName(stacks);
            if (stackToBeDeleted is null)
            {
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
                DisplayMessage("Deletion cancelled", ErrorStyle);
                return;
            }

            var rowsAffected = _stacksDao.DeleteItemByName(stackToBeDeleted);
            if (rowsAffected > 0)
                DisplayMessage($"Stack {stackToBeDeleted.Name} permanently deleted", SucessStyle);
            else
                DisplayMessage($"Something went wrong\nNo changes were made", ErrorStyle);

        }
        public override void ItemUpdating()
        {
            List<Stack>? stacks = ItemViewing();
            if (stacks is null)
            {
                return;
            }

            var stackName = AnsiConsole.Ask<string>($"[{PromptStyle.ToMarkup()}]Which stack do you wish to update?[/]");
            var stack = stacks.FirstOrDefault(stack => stack.Name == stackName);

            if (stack is null)
            {
                DisplayMessage($"{stackName} is not found", ErrorStyle);
                return;
            }

            var newName = AnsiConsole.Ask<string>($"[{PromptStyle.ToMarkup()}]Enter new Name[/]");
            while (stacks.FirstOrDefault(stack => stack.Name == newName) is not null)
            {
                newName = AnsiConsole.Ask<string>($"[{ErrorStyle.ToMarkup()}]{newName} is taken. Please enter an [bold blue]unique name[/][/]");
            }

            var table = new Table()
                .Title("Update differences")
                .AddColumns("Current Name", "New Name")
                .AddRow(stack.Name, newName);

            AnsiConsole.Write(table);

            bool confirmUpdate = AnsiConsole.Confirm($"[{PromptStyle.ToMarkup()}]Apply changes?[/]", false);
            if (!confirmUpdate)
            {
                DisplayMessage("Operation cancelled", ErrorStyle);
                return;
            }
            stack.Name = newName;
            _stacksDao.UpdateItem(stack);
            DisplayMessage("Stack Updated successfully", SucessStyle);
        }
    }
}

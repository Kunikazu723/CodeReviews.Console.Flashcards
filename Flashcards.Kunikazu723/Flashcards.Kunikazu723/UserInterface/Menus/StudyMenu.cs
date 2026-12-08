using Flashcards.Kunikazu723.DAOs;
using Flashcards.Kunikazu723.DAOs.Interfaces;
using Flashcards.Kunikazu723.DTO;
using Flashcards.Kunikazu723.Models;
using Flashcards.Kunikazu723.UserInterface.Enums;
using Spectre.Console;
using System;
using System.Collections.Generic;
using System.Text;

namespace Flashcards.Kunikazu723.UserInterface.Menus
{
    public class StudyMenu
    {
        private readonly StudySessionsDao _studySessionDao;
        private readonly IDatabaseReader<Stack> _stacksReader;
        private readonly IFlashcardReader _flashcardReader;
        public StudyMenu(StudySessionsDao studySessionDao, IDatabaseReader<Stack> stacksReader, IFlashcardReader flashcardReader)
        {
            _studySessionDao = studySessionDao;
            _stacksReader = stacksReader;
            _flashcardReader = flashcardReader;
        }

        public StudyAreaOptions GetUserOption()
        {
            return AnsiConsole.Prompt(
                new SelectionPrompt<StudyAreaOptions>()
                    .AddChoices(Enum.GetValues<StudyAreaOptions>())
                    .UseConverter(GetLabel));
        }
        public string GetLabel(StudyAreaOptions option) => option switch
        {
            StudyAreaOptions.StudyStacks => "Study Stacks",
            StudyAreaOptions.SeeStudyHistory => "See previous study results",
            StudyAreaOptions.Exit => "Main Menu",
            _ => throw new NotImplementedException(),
        };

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
                    .Title("Which Stack do you wish to study?")
                    .AddChoices(
                        availableStacks.Select(stack => stack.Name)));

            return availableStacks.FirstOrDefault(stack => stack.Name == chosenStackName);
        }

        public void StudyStacks()
        {
            List<Stack> stacks = _stacksReader.GetAllItems();
            Stack? chosenStack = PromptForStack();
            if (chosenStack is null)
            {
                return;
            }

            List<Flashcard> flashcards = _flashcardReader.GetFlashcardsByStackId(chosenStack.Id);
            if (flashcards.Count  == 0)
            {
                AnsiConsole.MarkupLine($"[bold red]No flashcards available for stack {chosenStack.Name}[/]");
                return;
            }
            var shuffledFlashcards = flashcards.Shuffle().ToList();
            int score = 0;
            foreach ( Flashcard flashcard in shuffledFlashcards)
            {
                var (left, top) = Console.GetCursorPosition();


                var panel = new Panel(flashcard.Front)
                    .Header("Front");
                AnsiConsole.Write(panel);

                AnsiConsole.MarkupLine("[grey]Pess Enter to reveal the answer[/]");
                Console.ReadKey();

                panel = new Panel(flashcard.Back)
                    .Header("Back");
                AnsiConsole.Write(panel);

                bool incrementScore = AnsiConsole.Confirm("Remembered correctly?");
                if (incrementScore) 
                    score++;

                Console.SetCursorPosition(left, top);
                Console.Write("\x1b[0J"); 
            }


            int rowsAffected = _studySessionDao.InsertItem(
                new StudySession()
                {
                    Score = score,
                    StackId = chosenStack.Id
                });

            AnsiConsole.MarkupLine($"[bold yellow]Final Score [/] -> [bold blue]{score}[/]");
            if (score == shuffledFlashcards.Count)
            {
                AnsiConsole.MarkupLine($"[bold green]You aced it!! Good Job!!![/]");
            }

            if (rowsAffected == 0)
            {
                AnsiConsole.MarkupLine("[bold red]An error have occured, this session's results won't be saved. Sorry![/]");
            }
        }

        public void DisplayHistory()
        {
            List<StudySessionDto> sessions = _studySessionDao.GetAllDtos()
                .OrderByDescending(session => session.CreatedAt)
                .ToList();
            if (sessions.Count == 0)
            {
                AnsiConsole.MarkupLine("[bold red]No sessions available[/]");
                return;
            }

            var table = new Table()
                .Title("Study History")
                .AddColumns("Stack", "Date", "Score");
            foreach (StudySessionDto studySession in sessions)
            {
                table.AddRow(studySession.StackName, studySession.CreatedAt.ToString(), studySession.Score.ToString());
            }
            AnsiConsole.Write(table);
        }
    }
}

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
using System.Text;

namespace Flashcards.Kunikazu723.UserInterface.Menus
{
    public class StudyMenu : BaseMenu<StudyAreaOptions>
    {
        private readonly StudySessionsDao _studySessionDao;
        private readonly IFlashcardReader _flashcardReader;
        private readonly StackSelector _stackSelector;

        public override string BannerText => "Study Area";

        public StudyMenu(StudySessionsDao studySessionDao, StackSelector stackSelector, IFlashcardReader flashcardReader)
        {
            _studySessionDao = studySessionDao;
            _flashcardReader = flashcardReader;
            _stackSelector = stackSelector;
        }

        protected override string GetLabel(StudyAreaOptions option) => option switch
        {
            StudyAreaOptions.StudyStacks => "Study Stacks",
            StudyAreaOptions.SeeStudyHistory => "See previous study results",
            StudyAreaOptions.Exit => "Main Menu",
            _ => throw new NotImplementedException(),
        };

        public void StudyStacks()
        {
            Stack? chosenStack = _stackSelector.PromptForStack();
            if (chosenStack is null)
            {
                return;
            }

            List<Flashcard> flashcards = _flashcardReader.GetFlashcardsByStackId(chosenStack.Id);
            if (flashcards.Count  == 0)
            {
                DisplayMessage($"No flashcards available for stack {chosenStack.Name}", ErrorStyle);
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

                AnsiConsole.MarkupLine($"[{HintStyle.ToMarkup()}]Press Enter to reveal the answer[/]");
                Console.ReadKey();

                panel = new Panel(flashcard.Back)
                    .Header("Back");
                AnsiConsole.Write(panel);

                bool incrementScore = AnsiConsole.Confirm($"[{PromptStyle.ToMarkup()}]Remembered correctly?[/]");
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
                DisplayMessage("You Aced it! Congratulations!", SucessStyle);
            }

            if (rowsAffected == 0)
            {
                DisplayMessage("An error have occured, this session's results won't be saved. Sorry!", ErrorStyle);
            }
        }

        public void DisplayHistory()
        {
            List<StudySessionDto> sessions = _studySessionDao.GetAllDtos()
                .OrderByDescending(session => session.CreatedAt)
                .ToList();
            if (sessions.Count == 0)
            {
                DisplayMessage("No sessions available", ErrorStyle);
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

        protected override bool RunOperation(StudyAreaOptions option)
        {
            switch (option)
            {
                case StudyAreaOptions.StudyStacks:
                    StudyStacks();
                    break;
                case StudyAreaOptions.SeeStudyHistory:
                    DisplayHistory();
                    break;
                case StudyAreaOptions.Exit:
                    return false;
                default:
                    throw new NotImplementedException();
            }
            WaitPrompt();
            return true;
        }
    }
}

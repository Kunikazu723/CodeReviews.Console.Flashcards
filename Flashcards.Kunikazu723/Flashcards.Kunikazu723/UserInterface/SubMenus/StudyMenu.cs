using Flashcards.Kunikazu723.Dao;
using Flashcards.Kunikazu723.Dao.Interfaces;
using Flashcards.Kunikazu723.DTO;
using Flashcards.Kunikazu723.Models;
using Flashcards.Kunikazu723.UserInterface.BaseClasses;
using Flashcards.Kunikazu723.UserInterface.Enums;
using Flashcards.Kunikazu723.UserInterface.SubMenus.Selectors;
using Spectre.Console;

namespace Flashcards.Kunikazu723.UserInterface.SubMenus;

public class StudyMenu : BaseMenu<StudyAreaOptions>
{
    private readonly StudySessionsDao _studySessionDao;
    private readonly IFlashcardReader _flashcardReader;
    private readonly StackSelector _stackSelector;
    private readonly ReportsMenu _reportsMenu;

    public override string BannerText => "Study Area";

    public StudyMenu(StudySessionsDao studySessionDao, StackSelector stackSelector, IFlashcardReader flashcardReader, ReportsMenu reportsMenu)
    {
        _studySessionDao = studySessionDao;
        _flashcardReader = flashcardReader;
        _stackSelector = stackSelector;
        _reportsMenu = reportsMenu;
    }

    protected override string GetLabel(StudyAreaOptions option) => option switch
    {
        StudyAreaOptions.StudyStacks => "Study Stacks",
        StudyAreaOptions.SeeStudyHistory => "See previous study results",
        StudyAreaOptions.ReportsMenu => "Generate Reports",
        StudyAreaOptions.Exit => "Main Menu",
        _ => throw new NotImplementedException(),
    };

    protected override bool RunOperationAndStayAtMenu(StudyAreaOptions option)
    {
        bool stayAtMenu = true;
        switch (option)
        {
            case StudyAreaOptions.StudyStacks:
                StudyStacks();
                break;
            case StudyAreaOptions.SeeStudyHistory:
                DisplayHistory();
                break;
            case StudyAreaOptions.ReportsMenu:
                _reportsMenu.Run();
                stayAtMenu = false;
                break;
            case StudyAreaOptions.Exit:
                stayAtMenu = false;
                break;
            default:
                throw new NotImplementedException();
        }
        return stayAtMenu;
    }

    public void StudyStacks()
    {
        Stack? chosenStack = _stackSelector.PromptForStack();
        if (chosenStack is null)
        {
            return;
        }

        List<Flashcard> flashcards = _flashcardReader.GetFlashcardsByStackId(chosenStack.Id);
        if (flashcards.Count == 0)
        {
            DisplayMessage($"No flashcards available for stack {chosenStack.Name}", ErrorStyle);
            return;
        }
        var shuffledFlashcards = flashcards.Shuffle().ToList();
        int correctAnswers = 0;
        int totalQuestions = shuffledFlashcards.Count;

        foreach (Flashcard flashcard in shuffledFlashcards)
        {
            var (left, top) = Console.GetCursorPosition();


            var panel = new Panel(flashcard.Front)
                .Header("Front");
            AnsiConsole.Write(panel);

            DisplayMessage("Press Enter to reveal the answer", HintStyle);
            Console.ReadKey();

            panel = new Panel(flashcard.Back)
                .Header("Back");
            AnsiConsole.Write(panel);

            bool incrementScore = AnsiConsole.Confirm($"[{PromptStyle.ToMarkup()}]Remembered correctly?[/]");
            if (incrementScore)
                correctAnswers++;

            Console.SetCursorPosition(left, top);
            Console.Write("\x1b[0J");
        }

        decimal finalScore = CalculateFinalScore(correctAnswers, totalQuestions);
        int rowsAffected = _studySessionDao.InsertItem(
            new StudySession()
            {
                Score = finalScore,
                StackId = chosenStack.Id
            });

        AnsiConsole.MarkupLine($"[bold yellow]Correct[/] -> [bold blue]{correctAnswers}[/] out of [bold blue]{shuffledFlashcards.Count}[/]");
        AnsiConsole.MarkupLine($"[bold yellow]Final Score -> {finalScore}%[/]");
        if (correctAnswers == totalQuestions)
        {
            DisplayMessage("You Aced it! Congratulations!", SuccessStyle);
        }

        if (rowsAffected == 0)
        {
            DisplayMessage("An error have occured, this session's results won't be saved. Sorry!", ErrorStyle);
        }
    }

    public decimal CalculateFinalScore(int correctAnswers, int allAnswers)
    {
        return decimal.Round(((decimal)correctAnswers / allAnswers) * 100, 2, MidpointRounding.AwayFromZero);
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

        

        int currentPage = 1;
        int itemsPerPage = 10;
        int totalPages = (int)Math.Ceiling(sessions.Count / (double)itemsPerPage);
        var cursorPos = Console.GetCursorPosition();
        while (true)
        {
            var table = new Table()
                .Title("Study History")
                .AddColumns("Stack", "Date")
                .AddColumn("Score", col => col.RightAligned());

            IEnumerable<StudySessionDto> paginatedHistory = sessions
                .Skip((currentPage - 1)* itemsPerPage)
                .Take(itemsPerPage);
            foreach (StudySessionDto studySession in paginatedHistory)
            {
                table.AddRow(studySession.StackName, studySession.CreatedAt.ToString(), studySession.Score.ToString());
            }
            Console.SetCursorPosition(cursorPos.Left, cursorPos.Top);
            Console.Write("\x1b[0J");

            AnsiConsole.Write(table);
            DisplayMessage("ESC to Leave\nLEFT and RIGHT arrows to navigate", HintStyle);
            var key = Console.ReadKey(intercept: true).Key;
            if (key == ConsoleKey.LeftArrow && currentPage > 1)
            {
                currentPage--;
            }
            else if (key == ConsoleKey.RightArrow && currentPage < totalPages)
            {
                currentPage++;
            }
            else if (key == ConsoleKey.Escape)
            {
                return;
            }

        }
    }


}

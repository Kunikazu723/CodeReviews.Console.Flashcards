using Flashcards.Kunikazu723.DAOs;
using Flashcards.Kunikazu723.DTO;
using Flashcards.Kunikazu723.UserInterface.BaseClasses;
using Flashcards.Kunikazu723.UserInterface.Enums;
using Spectre.Console;

namespace Flashcards.Kunikazu723.UserInterface.SubMenus
{
    public class ReportsMenu : BaseMenu<ReportMenuOptions>
    {
        private readonly ReportsDao _reportsDao;
        public ReportsMenu(ReportsDao reportsDao)
        {
            _reportsDao = reportsDao;
        }
        public override string BannerText => "Report Area";

        protected override string GetLabel(ReportMenuOptions option) => option switch
        {
            ReportMenuOptions.SessionsPerMonthPerStack => "View amount of sessions per Month per Stack",
            ReportMenuOptions.AvgScorePerMonthPerStack => "View average Score per Month per Stack",
            ReportMenuOptions.Exit => "Main Menu",
            _ => throw new NotImplementedException(),
        };

        protected override bool RunOperationAndStayAtMenu(ReportMenuOptions option)
        {
            switch (option)
            {
                case ReportMenuOptions.SessionsPerMonthPerStack:
                    RunAmountSessionsPerMonthPerStack();
                    break;
                case ReportMenuOptions.AvgScorePerMonthPerStack:
                    RunAvgScorePerMonthPerStack();
                    break;
                case ReportMenuOptions.Exit:
                    return false;
            }
            return true;
        }

        private int? PromptForYear()
        {
            List<int> availableYears = _reportsDao.GetAvailableSessionYears();
            if (!availableYears.Any())
            {
                return null;
            }
            return AnsiConsole.Prompt(
                new SelectionPrompt<int>()
                        .AddChoices(availableYears)
                        .Title("Choose a year"));
        }
        private Table BuildTable<T>(List<T> instances, string title) where T : class
        {
            var properties = typeof(T).GetProperties();
            var columns = properties
                .Select(p => p.Name)
                .ToArray();
            var table = new Table()
                .AddColumns(columns)
                .Title(title);
            foreach (var report in instances)
            {
                var cellValues = properties
                    .Select(p => p.GetValue(report)?.ToString() ?? "N/A")
                    .ToArray();

                table.AddRow(cellValues);
            }
            return table;
        }
        private void RunAmountSessionsPerMonthPerStack()
        {
            int? chosenYear = PromptForYear();
            if (chosenYear is null)
            {
                DisplayMessage("No available years. Partake in at least one study session before generating reports", ErrorStyle);
                return;
            }
            List<AmountSessionPerMonthReportDto> reportRows = _reportsDao.GetAmounSessionPerMonthReport(chosenYear.Value);


            var table = BuildTable(reportRows, $"Amount of Sessions in {chosenYear}");

            AnsiConsole.Write(table);
        }
        private void RunAvgScorePerMonthPerStack()
        {
            int? chosenYear = PromptForYear();
            if (chosenYear is null)
            {
                DisplayMessage("No available years. Partake in at least one study session before generating reports", ErrorStyle);
                return;
            }
            List<AvgScorePerMonthReportDto> reportRows = _reportsDao.GetAvgScorePerMonthPerStackReport(chosenYear.Value);


            var table = BuildTable(reportRows, $"Average Score of Sessions in {chosenYear}");

            AnsiConsole.Write(table);
        }
    }
}

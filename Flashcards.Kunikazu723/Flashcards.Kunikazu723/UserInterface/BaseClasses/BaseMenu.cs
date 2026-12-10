using Spectre.Console;

namespace Flashcards.Kunikazu723.UserInterface.BaseClasses
{
    public abstract class BaseMenu<TEnumOptions> where TEnumOptions : struct, Enum
    {
        public abstract string BannerText { get; }
        protected virtual string BannerFontFile => "epic.flf";
        protected virtual bool PauseAfterOperation => true;
        protected static readonly Style ErrorStyle = new Style(
            foreground: Color.Red,
            decoration: Decoration.Bold
            );

        protected static readonly Style PromptStyle = new Style(
            foreground: Color.Yellow,
            decoration: Decoration.Bold
            );

        protected static readonly Style HintStyle = new Style(
            foreground: Color.Grey
            );

        protected static readonly Style SucessStyle = new Style(
            foreground: Color.Green,
            decoration: Decoration.Bold
            );

        protected void DisplayMessage(string message, Style style)
        {
            AnsiConsole.Write(new Text(message + '\n', style));
        }

        protected abstract string GetLabel(TEnumOptions option);
        public TEnumOptions GetUserOption()
        {
            return AnsiConsole.Prompt(
                new SelectionPrompt<TEnumOptions>()
                    .AddChoices(Enum.GetValues<TEnumOptions>())
                    .UseConverter(GetLabel));
        }

        protected abstract bool RunOperationAndStayAtMenu(TEnumOptions option);
        public void Run()
        {
            bool satyAtMenu = true;
            while (satyAtMenu)
            {
                Console.Clear();
                DisplayBanner(BannerText);
                var option = GetUserOption();
                try
                {
                    satyAtMenu = RunOperationAndStayAtMenu(option);

                }
                catch (Exception ex)
                {
                    DisplayMessage($"An error has occured:\n\t{ex.Message}", ErrorStyle);
                }
                if (satyAtMenu && PauseAfterOperation)
                {
                    WaitPrompt();
                }
            }
        }

        private void WaitPrompt()
        {
            DisplayMessage("Press Any Key to Continue", HintStyle);
            Console.ReadKey();
        }

        public void DisplayBanner(string text)
        {
            var fontFilePath = Path.Combine(AppContext.BaseDirectory, "UserInterface", "FigletFonts", BannerFontFile);
            FigletFont font;
            try
            {
                font = FigletFont.Load(fontFilePath);
            }
            catch (FileNotFoundException)
            {
                AnsiConsole.MarkupLine($"[{ErrorStyle.ToMarkup()}]Warning: Figlet Font file [{HintStyle.ToMarkup()}]{fontFilePath}[/] not found, dispalying default font[/]");
                font = FigletFont.Default;
            }
            
            var banner = new FigletText(font, text)
                .Color(Color.Aqua);
            AnsiConsole.Write(banner);
        }

    }
}

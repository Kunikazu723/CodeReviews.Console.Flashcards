using Flashcards.Kunikazu723.UserInterface.BaseClasses;
using Flashcards.Kunikazu723.UserInterface.Enums;
using Flashcards.Kunikazu723.UserInterface.SubMenus;

namespace Flashcards.Kunikazu723.UserInterface
{
    internal class MainMenu : BaseMenu<MainMenuOptions>
    {
        private readonly StacksMenu _stacksMenu;
        private readonly FlashcardsMenu _flashcardsMenu;
        private readonly StudyMenu _studyMenu;
        public MainMenu(StacksMenu stacksMenu, FlashcardsMenu flashcardsMenu, StudyMenu studyMenu)
        {
            _stacksMenu = stacksMenu;
            _flashcardsMenu = flashcardsMenu;
            _studyMenu = studyMenu;
        }

        public override string BannerText => "Flashcards";
        protected override bool PauseAfterOperation => false;

        protected override bool RunOperationAndStayAtMenu(MainMenuOptions option)
        {
            switch (option)
            {
                case Enums.MainMenuOptions.StudySession:
                    _studyMenu.Run();
                    break;
                case Enums.MainMenuOptions.ManageStacks:
                    _stacksMenu.Run();
                    break;
                case Enums.MainMenuOptions.ManageFlashcards:
                    _flashcardsMenu.Run();
                    break;
                case Enums.MainMenuOptions.Exit:
                    return false;
            }
            return true;
        }

        protected override string GetLabel(MainMenuOptions option) => option switch
        {
            MainMenuOptions.StudySession => "Study Session Area",
            MainMenuOptions.ManageStacks => "Manage Stacks",
            MainMenuOptions.ManageFlashcards => "Manage Flashcards",
            MainMenuOptions.Exit => "Exit App",
            _ => throw new NotImplementedException()
        };
    }
}

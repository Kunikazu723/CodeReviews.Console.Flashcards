using Flashcards.Kunikazu723.DAOs;
using Flashcards.Kunikazu723.UserInterface;
using Flashcards.Kunikazu723.UserInterface.Menus;
using Flashcards.Kunikazu723.UserInterface.Menus.Selectors;
using Microsoft.Extensions.Configuration;

var config = new ConfigurationBuilder()
    .SetBasePath(AppContext.BaseDirectory)
    .AddJsonFile("appsettings.json")
    .Build();

string connectionString = config.GetConnectionString("DefaultConnection") 
    ?? throw new ArgumentException("Connection string is null");

var stacksDao = new StacksDao(connectionString);
var flashcardsDao = new FlashcardsDao(connectionString);
var studySessionsDao = new StudySessionsDao(connectionString);

var stackSelector = new StackSelector(stacksDao);

var mainMenu = new MainMenu();
var stacksMenu = new StacksMenu(stacksDao);
var flashcardsMenu = new FlashcardsMenu(flashcardsDao, stackSelector);
var studyMenu = new StudyMenu(studySessionsDao, stackSelector, flashcardsDao);

var userInteface = new UserInterface(mainMenu, stacksMenu, flashcardsMenu, studyMenu);
userInteface.MainMenu();
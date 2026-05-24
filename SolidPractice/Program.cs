using SolidPractice.Configuration;
using SolidPractice.Implementations;
using SolidPractice.Interfaces;

GameSettings settings = new()
{
    MinNumber = 1,
    MaxNumber = 100,
    MaxAttempts = 10
};

INumberGenerator numberGenerator =
    new RandomNumberGenerator();

IUserInputService inputService =
    new ConsoleInputService();

IMessageService messageService =
    new ConsoleMessageService();

IGame game = new GuessGame(
    settings,
    numberGenerator,
    inputService,
    messageService);

game.Start();

Console.ReadLine();
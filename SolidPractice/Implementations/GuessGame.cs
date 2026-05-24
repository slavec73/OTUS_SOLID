using SolidPractice.Configuration;
using SolidPractice.Interfaces;

namespace SolidPractice.Implementations
{
    public class GuessGame : IGame
    {
        private readonly GameSettings _settings;

        private readonly INumberGenerator _numberGenerator;

        private readonly IUserInputService _inputService;

        private readonly IMessageService _messageService;

        public GuessGame(
            GameSettings settings,
            INumberGenerator numberGenerator,
            IUserInputService inputService,
            IMessageService messageService)
        {
            _settings = settings;
            _numberGenerator = numberGenerator;
            _inputService = inputService;
            _messageService = messageService;
        }

        public void Start()
        {
            int secretNumber =
                _numberGenerator.Generate(
                    _settings.MinNumber,
                    _settings.MaxNumber);

            int attempts = 0;

            _messageService.ShowMessage(
                $"Guess number from {_settings.MinNumber} to {_settings.MaxNumber}");

            while (attempts < _settings.MaxAttempts)
            {
                attempts++;

                _messageService.ShowMessage(
                    $"Attempt {attempts} of {_settings.MaxAttempts}");

                int userNumber =
                    _inputService.ReadNumber();

                if (userNumber == secretNumber)
                {
                    _messageService.ShowMessage(
                        "You win!");

                    return;
                }

                if (userNumber < secretNumber)
                {
                    _messageService.ShowMessage(
                        "Secret number is bigger");
                }
                else
                {
                    _messageService.ShowMessage(
                        "Secret number is smaller");
                }
            }

            _messageService.ShowMessage(
                $"You lose. Secret number: {secretNumber}");
        }
    }
}

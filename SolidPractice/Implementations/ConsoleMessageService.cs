using SolidPractice.Interfaces;

namespace SolidPractice.Implementations
{
    public class ConsoleMessageService :
    IMessageService
    {
        public void ShowMessage(string message)
        {
            Console.WriteLine(message);
        }
    }
}

using SolidPractice.Interfaces;

namespace SolidPractice.Implementations
{
    public class ConsoleInputService :
    IUserInputService
    {
        public int ReadNumber()
        {
            while (true)
            {
                Console.Write("Input number: ");

                string? input =
                    Console.ReadLine();

                if (int.TryParse(input, out int result))
                {
                    return result;
                }

                Console.WriteLine(
                    "Incorrect input");
            }
        }
    }
}

namespace FindMissingNumber.Services;
internal class ConsoleInputParser : IInputParser
{
    public int[] ParseInput()
    {
        int[] nums;
            
        Console.WriteLine("Input Constraints: An array of integers number where nums contains n distinct numbers from the range 0 to n.");
        Console.WriteLine("Please enter numbers separated by comma or space:");

        var input = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(input))
        {
            throw new ArgumentException("Input cannot be empty or null or only whitespace characters");
        }
        var inputParts = input.Split([',', ' '], StringSplitOptions.RemoveEmptyEntries);
            
        nums = inputParts.Select(x => int.Parse(x.Trim())).ToArray();
            
        return nums;
    }
}


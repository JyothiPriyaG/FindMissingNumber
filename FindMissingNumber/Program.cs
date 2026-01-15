using FindMissingNumber.Services;

Console.WriteLine("Description: Given an array containing numbers taken from the range 0 to n, find the one number that is missing from the array.");
Console.WriteLine();

IInputParser inputParser = new ConsoleInputParser();
IMissingNumberFinder findMissingNumber = new XorMissingNumberFinder();

int[] nums;
try
{
    nums = inputParser.ParseInput();
}
catch (Exception ex)
{
    Console.WriteLine($"Invalid input: {ex.Message}");
    return;
}

var result = findMissingNumber.FindMissingNumber(nums);

Console.WriteLine(result);
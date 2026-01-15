namespace FindMissingNumber.Services;

internal class XorMissingNumberFinder: IMissingNumberFinder
{
    public int FindMissingNumber(int[] nums)
    {
        var res = nums.Length;
        for(int i = 0; i < nums.Length; i++)
        {
            res ^= i ^ nums[i];
        }
        return res;
    }
}


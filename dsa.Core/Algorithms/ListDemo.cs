namespace dsa.Core;

public class ListDemo
{
    public static void Run()
    {
        List<int> nums = new List<int>()
        {
            1, 3, 4, 5, 6, 11, 6
        };
        
        nums.Sort();
        Console.WriteLine(nums.ToString());
    }
    
    
}
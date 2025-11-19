public class ParameterDemo
{
    // 1. Increase using ref
    public void Increase(ref int number)
    {
        number += 10;
    }

    // 2. Full name using out
    public void GetFullName(out string fullname)
    {
        fullname = "Sudish Karki";   // you can put your full name here
    }

    // 3. SumAll using params
    public int SumAll(params int[] numbers)
    {
        int sum = 0;
        foreach (int num in numbers)
        {
            sum += num;
        }
        return sum;
    }
}

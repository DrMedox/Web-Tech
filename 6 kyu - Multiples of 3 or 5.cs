// Codewars: Multiples of 3 or 5
// Difficulty: 6 kyu
// Language: C#

public static class Kata
{
    public static int Solution(int value)
    {
        int sum = 0;
        if (value < 0)
        {
            return 0;
        }
        else
        {
            for (int i = 0; i < value; i++)
            {
                if (i % 3 == 0 && i % 5 == 0)
                {
                    sum += i;
                    continue;
                }
                if (i % 3 == 0)
                {
                    sum += i;
                }
                if (i % 5 == 0)
                {
                    sum += i;
                }
            }
            return sum;
        }
    }
}

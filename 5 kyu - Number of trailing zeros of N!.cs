// Codewars: Number of trailing zeros of N!
// Difficulty: 5 kyu
// Language: C#

using System;

public static class Kata
{
    public static int TrailingZeros(int n)
    {
        int result = 0;
        while (n > 0)
        {
            n = n / 5;
            result += n;
        }
        return result;
    }
}

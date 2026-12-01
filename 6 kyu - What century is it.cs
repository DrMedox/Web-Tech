// Codewars: What century is it?
// Difficulty: 6 kyu
// Language: C#

public class Kata
{
    public static string WhatCentury(string year)
    {
        int number = int.Parse(year);
        int century = number / 100;
        if (number % 100 != 0)
        {
            century++;
        }
        if (century >= 11 && century <= 13)
        {
            return string.Format("{0}th", century);
        }
        switch (century % 10)
        {
            case 1: return string.Format("{0}st", century);
            case 2: return string.Format("{0}nd", century);
            case 3: return string.Format("{0}rd", century);
            default: return string.Format("{0}th", century);
        }
    }
}

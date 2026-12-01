// Codewars: Write Number in Expanded Form
// Difficulty: 6 kyu
// Language: C#

using System;
using System.Collections.Generic;

public static class Kata
{
    public static string ExpandedForm(long num)
    {
        List<string> list = new List<string>();
        long multiplier = 10;
        while (num > 0)
        {
            if (num % multiplier != 0)
            {
                list.Add(Convert.ToString(num % multiplier));
                num -= num % multiplier;
            }
            multiplier *= 10;
        }
        list.Reverse();
        return string.Join(" + ", list);
    }
}

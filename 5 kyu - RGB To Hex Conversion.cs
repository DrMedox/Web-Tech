// Codewars: RGB To Hex Conversion
// Difficulty: 5 kyu
// Language: C#

using System;
using System.Collections.Generic;

public class Kata
{
    public static string ConversToHex(int number)
    {
        List<string> temp = new List<string>();
        int abc;
        if (number <= 0)
        {
            return "00";
        }
        if (number > 255)
        {
            return "FF";
        }
        while (number > 0)
        {
            abc = number % 16;
            switch (abc)
            {
                case 10: temp.Add("A"); break;
                case 11: temp.Add("B"); break;
                case 12: temp.Add("C"); break;
                case 13: temp.Add("D"); break;
                case 14: temp.Add("E"); break;
                case 15: temp.Add("F"); break;
                default: temp.Add(Convert.ToString(abc)); break;
            }
            number /= 16;
        }
        temp.Reverse();
        return string.Join("", temp).PadLeft(2, '0');
    }

    public static string Rgb(int r, int g, int b)
    {
        return ConversToHex(r) + ConversToHex(g) + ConversToHex(b);
    }
}

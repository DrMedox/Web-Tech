// Codewars: Find the missing term in an Arithmetic Progression
// Difficulty: 6 kyu
// Language: C#

using System;
using System.Collections.Generic;

public class Kata
{
    public static int FindMissing(List<int> list)
    {
        for (int i = 0; i < list.Count - 1; i++)
        {
            if (i < list.Count - 2)
            {
                if ((list[i + 1] - list[i]) == (list[i + 2] - list[i + 1]))
                {
                    continue;
                }
                if (Math.Abs(list[i + 1] - list[i]) < Math.Abs(list[i + 2] - list[i + 1]))
                {
                    return list[i + 2] - (list[i + 1] - list[i]);
                }
                else
                {
                    return list[i] + (list[i + 2] - list[i + 1]);
                }
            }
        }
        return list[0];
    }
}

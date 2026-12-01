// Codewars: Perimeter of squares in a rectangle
// Difficulty: 5 kyu
// Language: C#

using System;
using System.Numerics;

public class SumFct
{
    public static BigInteger perimeter(BigInteger n)
    {
        BigInteger a = 1;
        BigInteger b = 1;
        BigInteger temp = 0;
        BigInteger sum = 0;
        for (BigInteger i = 0; i <= n; i++)
        {
            sum += a;
            temp = a + b;
            a = b;
            b = temp;
        }
        return sum * 4;
    }
}

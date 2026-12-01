// Codewars: Last digit of a large number
// Difficulty: 5 kyu
// Language: C#

namespace Solution
{
    using System.Numerics;

    class LastDigit
    {
        public static int GetLastDigit(BigInteger n1, BigInteger n2)
        {
            int lastDigit = (int)(n1 % 10);
            if (n2 == 0)
            {
                return 1;
            }
            switch (lastDigit)
            {
                case 0:
                    return 0;
                case 1:
                    return 1;
                case 2:
                    if (n2 % 4 == 1) { return 2; }
                    else if (n2 % 4 == 2) { return 4; }
                    else if (n2 % 4 == 3) { return 8; }
                    else if (n2 % 4 == 0) { return 6; }
                    break;
                case 3:
                    if (n2 % 4 == 1) { return 3; }
                    else if (n2 % 4 == 2) { return 9; }
                    else if (n2 % 4 == 3) { return 7; }
                    else if (n2 % 4 == 0) { return 1; }
                    break;
                case 4:
                    if (n2 % 2 == 1) { return 4; }
                    else if (n2 % 2 == 0) { return 6; }
                    break;
                case 5:
                    return 5;
                case 6:
                    return 6;
                case 7:
                    if (n2 % 4 == 1) { return 7; }
                    else if (n2 % 4 == 2) { return 9; }
                    else if (n2 % 4 == 3) { return 3; }
                    else if (n2 % 4 == 0) { return 1; }
                    break;
                case 8:
                    if (n2 % 4 == 1) { return 8; }
                    else if (n2 % 4 == 2) { return 4; }
                    else if (n2 % 4 == 3) { return 2; }
                    else if (n2 % 4 == 0) { return 6; }
                    break;
                case 9:
                    if (n2 % 2 == 1) { return 9; }
                    else if (n2 % 2 == 0) { return 1; }
                    break;
            }
            return -1;
        }
    }
}

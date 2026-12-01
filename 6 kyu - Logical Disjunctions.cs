// Codewars: Logical Disjunctions
// Difficulty: 6 kyu
// Language: C#

public static class Kata
{
    public static bool Disjunction(bool[] operands, bool isExclusive = false)
    {
        bool intermediateCalculations = false;
        for (int i = 0; i < operands.Length; i++)
        {
            if (isExclusive)
            {
                intermediateCalculations = intermediateCalculations ^ operands[i];
            }
            else
            {
                intermediateCalculations = intermediateCalculations || operands[i];
            }
        }
        return intermediateCalculations;
    }
}

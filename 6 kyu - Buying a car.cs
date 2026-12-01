// Codewars: Buying a car
// Difficulty: 6 kyu
// Language: C#

using System;

public class BuyCar
{
    public static int[] nbMonths(int startPriceOld, int startPriceNew, int savingPerMonth, double percentLossByMonth)
    {
        int bank = 0;
        int timer = 0;
        double priceNew = Convert.ToDouble(startPriceNew);
        double priceOld = Convert.ToDouble(startPriceOld);
        while (bank < (priceNew - priceOld))
        {
            timer += 1;
            Console.WriteLine(timer);
            bank += savingPerMonth;
            priceNew = priceNew - (priceNew * percentLossByMonth / 100);
            priceOld = priceOld - (priceOld * percentLossByMonth / 100);
            if (timer % 2 != 0)
            {
                percentLossByMonth += 0.5;
            }
        }
        int[] mass = new int[] { timer, Convert.ToInt32(bank + priceOld - priceNew) };
        return mass;
    }
}

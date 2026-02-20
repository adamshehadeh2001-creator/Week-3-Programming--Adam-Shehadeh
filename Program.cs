// See https://aka.ms/new-console-template for more information
// Name: Adam Shehadeh
// Date: 02/20/2026

using System;
using System.IO;

class Program
{
    const double GRAND_MEAN = 57.3;

    static void Main()
    {
        string[] months = new string[12];
        double[,] data = new double[12, 5];

        LoadData("trend.txt", months, data);

        Console.WriteLine("TREND-SEASONAL-NOISE ANALYSIS\n");

        PrintMonthlyAnalysis(months, data);
        PrintYearlyAnalysis(data);

        Console.ReadLine();
    }

    // ==========================
    // LOAD FILE DATA
    // ==========================
    static void LoadData(string filename, string[] months, double[,] data)
    {
        string[] lines = File.ReadAllLines(filename);

        for (int i = 0; i < lines.Length; i++)
        {
            string[] parts = lines[i].Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

            months[i] = parts[0];

            for (int j = 0; j < 5; j++)
            {
                data[i, j] = double.Parse(parts[j + 1]);
            }
        }
    }

    // ==========================
    // MONTHLY AVERAGE
    // ==========================
    static double CalculateMonthlyAverage(double[,] data, int month)
    {
        double sum = 0;

        for (int year = 0; year < 5; year++)
            sum += data[month, year];

        return sum / 5;
    }

    // ==========================
    // YEARLY AVERAGE
    // ==========================
    static double CalculateYearlyAverage(double[,] data, int year)
    {
        double sum = 0;

        for (int month = 0; month < 12; month++)
            sum += data[month, year];

        return sum / 12;
    }

    // ==========================
    // DEVIATION
    // ==========================
    static double CalculateDeviation(double average)
    {
        return Math.Pow(GRAND_MEAN - average, 2);
    }

    // ==========================
    // QUARTERLY AVERAGE
    // ==========================
    static double CalculateQuarterlyAverage(double[,] data, int startMonth, int year)
    {
        double sum = 0;

        for (int i = 0; i < 3; i++)
            sum += data[startMonth + i, year];

        return sum / 3;
    }

    // ==========================
    // PRINT MONTHLY + QUARTERLY
    // ==========================
    static void PrintMonthlyAnalysis(string[] months, double[,] data)
    {
        Console.WriteLine("Month   2020  2021  2022  2023  2024   Avg     Dev");

        for (int i = 0; i < 12; i++)
        {
            double monthlyAvg = CalculateMonthlyAverage(data, i);
            double monthlyDev = CalculateDeviation(monthlyAvg);

            Console.Write($"{months[i],-6}");

            for (int j = 0; j < 5; j++)
                Console.Write($"{data[i, j],6}");

            Console.Write($"{monthlyAvg,8:F2}{monthlyDev,8:F2}");
            Console.WriteLine();
        }

        Console.WriteLine("\nQuarterly Deviations");

        for (int year = 0; year < 5; year++)
        {
            Console.WriteLine($"\nYear {2020 + year}");

            for (int q = 0; q < 4; q++)
            {
                int startMonth = q * 3;
                double qAvg = CalculateQuarterlyAverage(data, startMonth, year);
                double qDev = CalculateDeviation(qAvg);

                Console.WriteLine($"Q{q + 1} Avg: {qAvg:F2}   Dev: {qDev:F2}");
            }
        }
    }

    // ==========================
    // PRINT YEARLY
    // ==========================
    static void PrintYearlyAnalysis(double[,] data)
    {
        Console.WriteLine("\nYearly Analysis");

        for (int year = 0; year < 5; year++)
        {
            double yearlyAvg = CalculateYearlyAverage(data, year);
            double yearlyDev = CalculateDeviation(yearlyAvg);

            Console.WriteLine($"{2020 + year}  Avg: {yearlyAvg:F2}   Dev: {yearlyDev:F2}");
        }
    }
}

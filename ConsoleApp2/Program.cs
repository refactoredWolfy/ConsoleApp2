using System;
using System.Collections.Generic;

public class TennisCourt
{
    private const int MaxHours = 12;

    public int CourtNumber { get; }
    public decimal HourlyRate { get; }
    public int BookedHours { get; private set; }

    public TennisCourt(int courtNumber, decimal hourlyRate)
    {
        if (courtNumber <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(courtNumber),
                "Court number must be positive.");
        }

        if (hourlyRate <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(hourlyRate),
                "Hourly rate must be positive.");
        }

        CourtNumber = courtNumber;
        HourlyRate = hourlyRate;
    }

    public bool Book(int hours)
    {
        ValidateHours(hours);

        if (hours > MaxHours - BookedHours)
        {
            return false;
        }

        BookedHours += hours;
        return true;
    }

    public bool Cancel(int hours)
    {
        ValidateHours(hours);

        if (hours > BookedHours)
        {
            return false;
        }

        BookedHours -= hours;
        return true;
    }

    public decimal GetRevenue()
    {
        return BookedHours * HourlyRate;
    }

    private static void ValidateHours(int hours)
    {
        if (hours <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(hours),
                "Hours must be positive.");
        }
    }
}

public class Program
{
    public static void Main(string[] args)
    {
        Exercise1();
        Exercise2();
        Exercise3();
    }

    private static void Exercise1()
    {
        Console.WriteLine("---Exercise 1---");

        int number;

        while (true)
        {
            Console.Write("Enter a number: ");

            string input = Console.ReadLine();

            if (int.TryParse(input, out number))
            {
                break;
            }

            Console.WriteLine("Invalid input.");
        }

        if (number == 0)
        {
            Console.WriteLine("Zero");
        }
        else if (number < 0)
        {
            Console.WriteLine("Negative");
        }
        else
        {
            Console.WriteLine("Positive");
        }

        if (number % 2 == 0)
        {
            Console.WriteLine("Even");
        }
        else
        {
            Console.WriteLine("Odd");
        }

        Console.WriteLine();
    }

    private static void Exercise2()
    {
        Console.WriteLine("---Exercise 2---");

        List<int> points = new List<int>
        {
            120, 450, 80, 320, 600, 150
        };

        List<int> qualifiedPlayers = new List<int>();

        int total = 0;
        int highest = points[0];

        foreach (int point in points)
        {
            total += point;

            if (point > highest)
            {
                highest = point;
            }

            if (point >= 300)
            {
                qualifiedPlayers.Add(point);
            }
        }

        double average = (double)total / points.Count;

        qualifiedPlayers.Sort();
        qualifiedPlayers.Reverse();

        Console.WriteLine($"Total: {total}");
        Console.WriteLine($"Average: {average:F2}");
        Console.WriteLine($"Highest: {highest}");
        Console.WriteLine(
            $"Qualified players: {string.Join(", ", qualifiedPlayers)}");

        Console.WriteLine();
    }

    private static void Exercise3()
    {
        Console.WriteLine("---Exercise 3---");

        TennisCourt court = new TennisCourt(1, 25m);

        Console.WriteLine(court.Book(5));
        Console.WriteLine(court.Book(8));
        Console.WriteLine(court.Cancel(2));
        Console.WriteLine(court.Cancel(4));
        Console.WriteLine(court.GetRevenue());
    }
}

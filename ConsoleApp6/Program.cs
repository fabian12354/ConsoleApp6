using System;
public class Program
{
    public static bool wymiary(int s,int w)
    {
        return s > w;

    }
    public static void Main (string[] args)
    {
        Console.WriteLine($"westowanie funkcji");
        Console.WriteLine($"wymiary(800,600):{wymiary(800, 600)}");
        Console.WriteLine($"wymiary(600,800):{wymiary(600, 800)}");
        Console.WriteLine($"wymiary(800,600):{wymiary(500, 500)}");
        Console.WriteLine($"wymiary(800,600):{wymiary(1920, 1080)}");
        Console.WriteLine($"wymiary(800,600):{wymiary(1080, 1920)}");
    }
}
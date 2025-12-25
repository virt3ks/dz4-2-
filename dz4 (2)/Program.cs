using System;
using System.Diagnostics;
using System.IO;
using System.Text.RegularExpressions;

class Program
{
    static void Main(string[] args)
    {
        if (args.Length == 1)
        {
            RunAsChild(args[0]);
            return;
        }

        RunAsParent();
    }

    static void RunAsParent()
    {
        Console.Write("Введіть шлях до файлу: ");
        string filePath = Console.ReadLine();

        string exePath = Process.GetCurrentProcess().MainModule.FileName;

        ProcessStartInfo psi = new ProcessStartInfo
        {
            FileName = exePath,
            Arguments = $"\"{filePath}\"",
            UseShellExecute = false
        };

        Process.Start(psi);
    }

    static void RunAsChild(string filePath)
    {
        const string word = "bicycle";

        if (!File.Exists(filePath))
        {
            Console.WriteLine("Файл не знайдено.");
            return;
        }

        string text = File.ReadAllText(filePath);

        int count = Regex.Matches(
            text,
            $@"\b{word}\b",
            RegexOptions.IgnoreCase
        ).Count;

        Console.WriteLine($"Слово \"{word}\" зустрічається у файлі {count} раз(и).");
    }
}

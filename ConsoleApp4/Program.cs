using System;
using System.Diagnostics;
using System.IO;
using System.Threading;

class Program
{
    static void Main()
    {
        string chrome = @"C:\Program Files\Google\Chrome\Application\chrome.exe";
        string edge = @"C:\Program Files (x86)\Microsoft\Edge\Application\msedge.exe";
        string firefox = @"C:\Program Files\Mozilla Firefox\firefox.exe";

        Console.WriteLine("Browsers found on your computer:");

        if (File.Exists(chrome))
            Console.WriteLine("1 - Chrome");

        if (File.Exists(edge))
            Console.WriteLine("2 - Edge");

        if (File.Exists(firefox))
            Console.WriteLine("3 - Firefox");

        Console.Write("\nChoose a browser: ");
        string choice = Console.ReadLine();

        string browserPath = "";

        if (choice == "1")
            browserPath = chrome;
        else if (choice == "2")
            browserPath = edge;
        else if (choice == "3")
            browserPath = firefox;
        else
        {
            Console.WriteLine("Wrong choice!");
            return;
        }

        Process.Start(new ProcessStartInfo
        {
            FileName = browserPath,
            Arguments = "https://google.com",
            UseShellExecute = true
        });

        Console.WriteLine("Google has been opened.");
        Console.WriteLine("Closing browsers every second...\n");

        while (true)
        {
            CloseBrowser("chrome");
            CloseBrowser("msedge");
            CloseBrowser("firefox");

            Thread.Sleep(1000);
        }
    }

    static void CloseBrowser(string name)
    {
        Process[] processes = Process.GetProcessesByName(name);

        foreach (Process process in processes)
        {
            try
            {
                process.Kill();
                Console.WriteLine("Closed: " + process.ProcessName);
            }
            catch
            {
            }
        }
    }
}
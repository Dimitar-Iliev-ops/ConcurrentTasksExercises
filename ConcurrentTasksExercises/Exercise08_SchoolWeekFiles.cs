using System;
using System.IO;
using System.Threading.Tasks;

namespace Exercise08
{
    class Program
    {
        static async Task Main()
        {
            string monday = Path.Combine(AppContext.BaseDirectory, "monday.txt");
            string tuesday = Path.Combine(AppContext.BaseDirectory, "tuesday.txt");
            string wednesday = Path.Combine(AppContext.BaseDirectory, "wednesday.txt");

            Task writeMonday = File.WriteAllTextAsync(monday, "Math, Programming");
            Task writeTuesday = File.WriteAllTextAsync(tuesday, "English, History");
            Task writeWednesday = File.WriteAllTextAsync(wednesday, "PE, Physics");
            await Task.WhenAll(writeMonday, writeTuesday, writeWednesday);
            Console.WriteLine("3 files saved.");

            Task<string> readMonday = File.ReadAllTextAsync(monday);
            Task<string> readTuesday = File.ReadAllTextAsync(tuesday);
            Task<string> readWednesday = File.ReadAllTextAsync(wednesday);
            string[] days = await Task.WhenAll(readMonday, readTuesday, readWednesday);

            Console.WriteLine($"Monday: {days[0]}");
            Console.WriteLine($"Tuesday: {days[1]}");
            Console.WriteLine($"Wednesday: {days[2]}");
        }
    }
}

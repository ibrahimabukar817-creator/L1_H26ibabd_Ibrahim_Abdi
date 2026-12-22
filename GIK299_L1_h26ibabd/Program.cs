using System.Globalization;

namespace GIK299_L1_h26ibabd;

class Program
{
    static void Main(string[] args)
    {
        // Bool-variabel som styr om programmet ska fortsätta köras i while-loopen
        bool keepRunning = true;

        while (keepRunning)
        {
            Console.WriteLine();
            Console.WriteLine("=== Wind chill-kalkylator ===");
            Console.WriteLine("1. Beräkna Wind chill-faktor");
            Console.WriteLine("2. Avsluta");
            Console.Write("Välj ett alternativ: ");

            string? menuChoice = Console.ReadLine();

            switch (menuChoice)
            {
                case "1":
                    CalculateWindChill();
                    break;

                case "2":
                    // Avslutar while-loopen efter ett avslutande meddelande
                    keepRunning = false;
                    Console.WriteLine();
                    Console.WriteLine("Programmet avslutas. Tack för att du använde Wind chill-kalkylatorn!");
                    break;

                default:
                    // Hanterar ogiltiga menyval och ger användaren ett nytt försök
                    Console.WriteLine();
                    Console.WriteLine("Ogiltigt val. Ange 1 för att beräkna eller 2 för att avsluta.");
                    break;
            }
        }
    }

    static void CalculateWindChill()
    {
        // Variabler av typen double för temperatur, vindhastighet (i km/h) och WCT
        double temperature = ReadDouble("Ange utetemperaturen i grader Celsius (t.ex. -10 eller -10,5): ");
        string unit = ReadWindUnit();
        double windInput = ReadDouble($"Ange vindhastigheten i {unit} (t.ex. 20 eller 5,5): ");

        // Omvandlar vindhastigheten från m/s till km/h eftersom formeln kräver km/h
        double windSpeedKmh = unit == "m/s" ? windInput * 3.6 : windInput;

        // Beräknar Wind Chill Temperature (WCT) enligt formeln med Math.Pow
        double wct = 13.12
                     + 0.6215 * temperature
                     - 11.37 * Math.Pow(windSpeedKmh, 0.16)
                     + 0.3965 * temperature * Math.Pow(windSpeedKmh, 0.16);

        // Bestämmer klassificering med en sammanlänkad if-else-kedja
        string classification;
        if (wct > -25)
        {
            classification = "Kallt";
        }
        else if (wct >= -35)
        {
            classification = "Mycket kallt";
        }
        else if (wct >= -60)
        {
            classification = "Risk för frostskada";
        }
        else
        {
            classification = "Stor risk för frostskada";
        }

        // Presenterar resultatet tydligt med en decimal
        Console.WriteLine();
        Console.WriteLine($"    Wind chill-faktorn är {wct.ToString("F1")} grader.");
        Console.WriteLine($"    Klassificering: {classification}");
    }

    static double ReadDouble(string prompt)
    {
        while (true)
        {
            Console.WriteLine();
            Console.Write(prompt);
            string? input = Console.ReadLine()?.Trim();

            if (!string.IsNullOrEmpty(input))
            {
                // Hanterar både kommatecken och punkt som decimaltecken
                string normalized = input.Replace('.', ',');
                if (double.TryParse(normalized, NumberStyles.Float, new CultureInfo("sv-SE"), out double value))
                {
                    return value;
                }
            }

            Console.WriteLine("Ogiltig inmatning. Skriv ett giltigt tal (t.ex. -12 eller 4,5).");
        }
    }

    static string ReadWindUnit()
    {
        while (true)
        {
            Console.WriteLine();
            Console.Write("Vill du ange vindhastigheten i km/h eller m/s? (skriv km/h eller m/s): ");
            string? unit = Console.ReadLine()?.Trim().ToLowerInvariant();

            if (unit == "km/h" || unit == "m/s")
            {
                return unit;
            }

            Console.WriteLine("Ogiltig enhet. Skriv antingen km/h eller m/s.");
        }
    }
}
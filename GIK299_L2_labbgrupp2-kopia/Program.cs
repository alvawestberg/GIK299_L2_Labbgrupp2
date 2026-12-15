namespace GIK299_L2_labbgrupp2_kopia
{

    using System;

    internal class Program
    {
        static void Main()
        {
            TemperaturAnalys analys = new TemperaturAnalys();

            while (true)
            {
                SkrivMeny();
                string? menyval = Console.ReadLine();

                switch (menyval)
                {
                    case "1":
                        analys.VisaAllaTemperaturer();
                        break;

                    case "2":
                        Console.WriteLine($"Medeltemperatur i maj: {analys.BeraknaMedeltemperatur(): F2} °C");
                        break;

                    case "3":
                        analys.VisaVarmasteDagar();
                        break;

                    case "4":
                        analys.VisaKallasteDagar();
                        break;

                    case "5":
                        Console.WriteLine($"Mediantemperatur i maj: {analys.BeraknaMediantemperatur(): 0.##} °C");
                        break;

                    case "6":
                        int? ordning = LasHeltalISpann("1 = stigande, 2 = fallande: ", 1, 2);
                        if (ordning == null)
                        {
                            return;
                        }

                        analys.VisaSorterat(stigande: ordning == 1);
                        break;

                    case "7":
                        int? troskel = LasHeltalISpann("Ange tröskelvärdet i hela grader: ", int.MinValue, int.MaxValue);
                        if (troskel == null)
                        {
                            return;
                        }
                        analys.VisaDagarOverTroskel(troskel.Value);
                        break;

                    case "8":
                        int? dag = LasHeltalISpann($"Ange en dag i maj (1-{analys.AntalDagar}): ", 1, analys.AntalDagar);
                        if (dag == null)
                        {
                            return;
                        }
                        analys.VisaDagMedGrannar(dag.Value);
                        break;

                    case "9":
                        analys.VisaVanligasteTemperaturer();
                        break;

                    case "0":
                    case null:
                        return;

                    default:
                        Console.WriteLine("Ogiligt menyval. Välj ett nummer mellan 0 och 9.");
                        break;
                }
            }
        }

        private static void SkrivMeny()
        {
            Console.WriteLine();
            Console.WriteLine("Disas temperaturanalys - maj");
            Console.WriteLine("1. Visa alla temperaturer");
            Console.WriteLine("2. Visa medeltemperatur");
            Console.WriteLine("3. Visa varmaste dagarna");
            Console.WriteLine("4. Visa kallaste dagarna");
            Console.WriteLine("5. Visa mediantemperatur");
            Console.WriteLine("6. Sortera temperaturerna");
            Console.WriteLine("7. Visa dagar över tröskelvärde");
            Console.WriteLine("8. Visa en dag och dess granndagar");
            Console.WriteLine("9. Visa vanligaste temperaturerna");
            Console.WriteLine("0. Avsluta");
            Console.WriteLine("Ditt val: ");
        }

        private static int? LasHeltalISpann(string uppmaning, int min, int max)
        {
            while (true)
            {
                Console.Write(uppmaning);
                string? inmatning = Console.ReadLine();

                if (inmatning == null)
                {
                    return null;
                }

                if (int.TryParse(inmatning, out int tal) && tal >= min && tal <= max)
                {
                    return tal;
                }

                Console.WriteLine("Ogiltig inmatning. Försök igen.");
            }
        }
    }
}
namespace GIK299_L2_labbgrupp2_kopia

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
                    int? ordning = LasheltalISpann("1 = stigande, 2 = fallande: ", 1, 2);
                    if (ordning == null)
                    {
                        return;
                    }

                    analys.VisaSorterat(stigande: ordning == 1);
                    break;

                case "7":
                    int? troskel = LasHeltalISpann("Ange tröskelvärdet i hela grader: ", int.MinValue, int MaxValue);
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
using System;
using System.Runtime.CompilerServices;


namespace GIK299_L2_labbgrupp2_kopia
{
    internal class TemperaturAnalys
    {
        // Fasta exempelvärden gör att vi kan testa samma resultat varje gång.
        // Index 0 motsvarar 1 maj, index 1 motsvarar 2 maj och så vidare.
        private readonly int[] temperaturer =
        {
            11,12,12,9,10,13,14,15,14,13,9,13,17,18,16,15,14,15,17,18,19,21,20,19,17,21,20,18,16,15,14
        };

        public int AntalDagar => temperaturer.Length;

        public void VisaAllaTemperaturer()
        {
            for (int dag = 1; dag <= AntalDagar; dag++)
            {
                SkrivDagOchTemperatur(dag);
            }

        }

        public double BeraknaMedeltemperatur()
        {
            int summa = 0;

            foreach (int temperatur in temperaturer)
            {
                summa += temperatur;
            }

            // Omvandlingen till double gör att divisionen behåller decimalerna.
            return (double)summa / AntalDagar;

        }

        public void VisaVarmasteDagar()
        {
            Console.WriteLine("Varmaste dagar i maj:");
            VisaExtremdagar(hogsta: true);

        }

        public void VisaKallasteDagar()
        {
            Console.WriteLine("Kallaste dagar i maj");
            VisaExtremdagar(hogsta: false);

        }

        private void VisaExtremdagar(bool hogsta)
        {
            int extremtemperatur = temperaturer[0];

            foreach (int temperatur in temperaturer)
            {
                if ((hogsta && temperatur > extremtemperatur) ||
                    (!hogsta && temperatur < extremtemperatur))
                {
                    extremtemperatur = temperatur;
                }
            }

            // En andra loop visar alla dagar som delar samma extremtemperatur.
            for (int dag = 1; dag <= AntalDagar; dag++)
            {
                if (HamtaTemperatur(dag) == extremtemperatur)
                {
                    SkrivDagOchTemperatur(dag);
                }
            }
        }

        public double BeraknaMediantemperatur()
        {
            int[] sorteradeDagar = SorteraDagar(stigande: true);
            int mitten = sorteradeDagar.Length / 2;
            int temperaturIHograMitten = HamtaTemperatur(sorteradeDagar[mitten]);

            // Vid ett udda antal värden är medianen det mittersta värdet.
            if (sorteradeDagar.Length % 2 == 1)
            {
                return temperaturIHograMitten;
            }

            int temperaturILagreMitten = HamtaTemperatur(sorteradeDagar[mitten - 1]);
            return (temperaturILagreMitten + temperaturIHograMitten) / 2.0;
        }

        public void VisaSorterat(bool stigande)
        {
            int[] sorteradeDagar = SorteraDagar(stigande);

            foreach (int dag in sorteradeDagar)
            {
                SkrivDagOchTemperatur(dag);
            }
        }

        private int[] SorteraDagar(bool stigande)
        {
            // Varje plats i denna array innehåller ett dagnummer.
            // Vi flyttar dagnumren så att temperaturarrayen behåller datumordningen.
            int[] dagar = new int[AntalDagar];

            for (int index = 0; index < dagar.Length; index++)
            {
                dagar[index] = index + 1;
            }

            // Bubbelsortering jämför två grannar och byter plats på dem vid behov.
            for (int sista = dagar.Length - 1; sista > 0; sista--)
            {
                for (int index = 0; index < sista; index++)
                {
                    int vansterTemperatur = HamtaTemperatur(dagar[index]);
                    int hogarTemperatur = HamtaTemperatur(dagar[index + 1]);

                    bool skaByta = stigande
                        ? vansterTemperatur > hogarTemperatur
                        : vansterTemperatur < hogarTemperatur;

                    if (skaByta)
                    {
                        int tillfalligDag = dagar[index];
                        dagar[index] = dagar[index + 1];
                        dagar[index + 1] = tillfalligDag;
                    }
                }
            }

            return dagar;
        }

        public void VisaDagarOverTroskel(int troskel)
        {
            bool hittadeDag = false;

            for (int dag = 1; dag <= AntalDagar; dag++)
            {
                if (HamtaTemperatur(dag) > troskel)
                {
                    SkrivDagOchTemperatur(dag);
                    hittadeDag = true;
                }
            }


            if (!hittadeDag)
            {
                Console.WriteLine($"Ingen dag hade en temperatur över {troskel} °C. ");
            }
        }

        public void VisaDagMedGrannar(int dag)
        {
            if (dag == 1)
            {
                Console.WriteLine("Dagen före 1 maj ligger utanför maj.");
            }
            else
            {
                Console.WriteLine("Dagen före - ");
                SkrivDagOchTemperatur(dag - 1);
            }

            Console.Write("Vald dag - ");
            SkrivDagOchTemperatur(dag);

            if (dag == AntalDagar)
            {
                Console.WriteLine("Dagen efter 31 maj ligger utanför maj.");
            }
            else
            {
                Console.Write("Dagen efter - ");
                SkrivDagOchTemperatur(dag + 1);
            }
        }

        public void VisaVanligasteTemperaturer()
        {
            int[] antalPerTemperatur = new int[AntalDagar];
            int hogstaAntal = 0;

            for (int index = 0; index < AntalDagar; index++)
            {
                int temperatur = temperaturer[index];

                // Räkna varje temperatur en gång. Dubbletternas platser behåller 0.
                if (HarVisatsTidigare(index))
                {
                    continue;
                }

                foreach (int varde in temperaturer)
                {
                    if (varde == temperatur)
                    {
                        antalPerTemperatur[index]++;
                    }
                }

                if (antalPerTemperatur[index] > hogstaAntal)
                {
                    hogstaAntal = antalPerTemperatur[index];
                }
            }

            if (hogstaAntal <= 1)
            {
                Console.WriteLine("Ingen temperatur förekom mer än en gång.");
                return;
            }

            // Visa samtliga temperaturer som delar den högsta frekvensen. 
            for (int index = 0; index < AntalDagar; index++)
            {
                if (antalPerTemperatur[index] == hogstaAntal)
                {
                    Console.WriteLine($"{temperaturer[index]} °C förekom {hogstaAntal} gånger.");
                }
            }
        }

        private bool HarVisatsTidigare(int index)
        {
            for (int tidigare = 0; tidigare < index; tidigare++)
            {
                if (temperaturer[tidigare] == temperaturer[index])
                {
                    return false;
                }
            }

            return false;
        }

        private int HamtaTemperatur(int dag)
        {
            return temperaturer[dag - 1];
        }
        private void SkrivDagOchTemperatur(int dag)
        {
            Console.WriteLine($"{dag} maj - {HamtaTemperatur(dag)} °C");
        }
    }
}
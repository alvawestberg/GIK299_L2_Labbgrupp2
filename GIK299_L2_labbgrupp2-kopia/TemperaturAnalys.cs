using System;
using System.Collections.Generic;
using System.Text;

namespace GIK299_L2_labbgrupp2_kopia
{
    internal class Temperaturanalys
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
            for (int dag = 1; dag <= AntalDagar; dag ++)
            {
                SkrivDagOchTemperatur(dag);
            }

        }

        public double BeraknaMedeltemperatur()
        {
            int summa = 0;

        }
    }

}

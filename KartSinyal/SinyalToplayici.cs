using System;
using System.Collections.Generic;

namespace KartSinyal
{
    public class SinyalToplayici
    {
        private Random rastgele = new Random();
        private Dictionary<string, long> sonrakiGecis = new Dictionary<string, long>();

        public int EnKisaTurMs = 20000;
        public int EnUzunTurMs = 30000;

        public void KartEkle(string kartNo, long simdikiZamanMs)
        {
            sonrakiGecis[kartNo] = simdikiZamanMs + RastgeleTurSuresi();
        }

        public void KartCikar(string kartNo)
        {
            sonrakiGecis.Remove(kartNo);
        }

        public List<TurSinyali> SinyalleriTopla(long simdikiZamanMs)
        {
            List<TurSinyali> sinyaller = new List<TurSinyali>();
            List<string> kartlar = new List<string>(sonrakiGecis.Keys);

            foreach (string kartNo in kartlar)
            {
                long gecisZamani = sonrakiGecis[kartNo];
                if (simdikiZamanMs >= gecisZamani)
                {
                    sinyaller.Add(new TurSinyali(kartNo, gecisZamani));
                    sonrakiGecis[kartNo] = gecisZamani + RastgeleTurSuresi();
                }
            }
            return sinyaller;
        }

        private int RastgeleTurSuresi()
        {
            return rastgele.Next(EnKisaTurMs, EnUzunTurMs + 1);
        }
    }
}

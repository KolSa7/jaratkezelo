using System.ComponentModel.Design;

namespace jaratkezelo
{
    public class JaratKezelo
    {
        List<Jarat> jaratok;

        public JaratKezelo()
        {
            this.jaratok = new List<Jarat>();
        }

        internal void keses(string jaratSzam, int keses)
        {
            Jarat jarat=this.getJaratById(jaratSzam);
            if( jarat.Keses+keses < 0)
            {
                throw new InvalidOperationException("Nem indulhat hamarabb a repülő.");
            }
            jarat.Keses += keses;
        }

        internal void UjJarat(string jaratszam, string honnan, string hova, DateTime indulas)
        {
            foreach (Jarat jarat in this.jaratok) 
            { 
                if (jarat.JaratSzam == jaratszam)
                {
                    throw new InvalidOperationException("Már létezik ez a járat");
                }
            }
            if (honnan == hova)
            {
                throw new ArgumentException("Nem tud körbe repülni egy repülő");
            }
            if (indulas < DateTime.Now) 
            {
                throw new IndexOutOfRangeException("Nem tud a múltban elindulni egy repülő");
            }
            jaratok.Add(new Jarat(jaratszam, honnan,hova, indulas));
        }

        internal Jarat getJaratById(string id) 
        {
            Jarat output= null;
            foreach (var jarat in jaratok) 
            { 
                if(jarat.JaratSzam == id)
                {
                    output = jarat;
                }
            }
            if (output == null)
            {
                throw new ArgumentException("Nincs ilyen járat");
            }
            return output;
        }

        internal DateTime MikorIndul(string jaratszam)
        {
            Jarat jarat = this.getJaratById(jaratszam);
            return jarat.Indulas.AddMinutes(jarat.Keses);
        }

        internal List<string> JaratokRepuloterrol(string repter)
        {
            List<string> output = new List<string>();
            foreach (var jarat in jaratok) 
            {
                if(jarat.HonnanRepter == repter)
                {
                    output.Add(jarat.JaratSzam);
                }
            }
            if (output.Count == 0) 
            {
                throw new ArgumentException("Nem repül semmi erről a reptérről");
            }
            return output;
        }
    }
}

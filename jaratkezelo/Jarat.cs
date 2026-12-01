using System;
using System.Collections.Generic;
using System.Text;

namespace jaratkezelo
{
    internal class Jarat
    {
        string jaratSzam;
        string honnanRepter;
        string hovarepter;
        DateTime indulas;
        int keses;

        public Jarat(string jaratSzam, string honnanRepter, string hovarepter, DateTime indulas, int keses=0)
        {
            this.JaratSzam = jaratSzam;
            this.HonnanRepter = honnanRepter;
            this.Hovarepter = hovarepter;
            this.Indulas = indulas;
            this.Keses = keses;
        }

        public string JaratSzam { get => jaratSzam; set => jaratSzam = value; }
        public string HonnanRepter { get => honnanRepter; set => honnanRepter = value; }
        public string Hovarepter { get => hovarepter; set => hovarepter = value; }
        public DateTime Indulas { get => indulas; set => indulas = value; }
        public int Keses { get => keses; set => keses = value; }
    }
}

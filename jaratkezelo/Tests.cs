using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Text;

namespace jaratkezelo
{
    internal class Tests
    {
        JaratKezelo kezelo;
        [SetUp]
        public void SetUp()
        {
            kezelo=new JaratKezelo();
        }

        [Test]
        public void joUjJarat()
        {
            Assert.That(()=> kezelo.UjJarat("01234", "JFK", "Dubai", new DateTime(2026, 12, 2, 12, 30, 00)),Throws.Nothing);
        }
        [Test]
        public void ugyanoda()
        {
            Assert.That(() => kezelo.UjJarat("01234", "JFK", "JFK", new DateTime(2026, 12, 2, 12, 30, 00)), Throws.TypeOf<ArgumentException>());
        }
        [Test]
        public void LetezoJaratSzam()
        {
            kezelo.UjJarat("01234", "JFK", "Dubai", new DateTime(2026, 12, 2, 12, 30, 00));
            Assert.That(() => kezelo.UjJarat("01234", "JFK", "Dubai", new DateTime(2026, 12, 2, 12, 30, 00)), Throws.TypeOf<InvalidOperationException>());
        }
        [Test]
        public void TegnapRepult()
        {
            Assert.That(() => kezelo.UjJarat("01234", "JFK", "Dubai", new DateTime(2026, 11, 30, 12, 30, 00)), Throws.TypeOf<IndexOutOfRangeException>());
        }


        [Test]
        public void JoJaratById()
        {
            kezelo.UjJarat("01234", "JFK", "Dubai", new DateTime(2026, 12, 2, 12, 30, 00));
            Assert.That(kezelo.getJaratById("01234").JaratSzam, Is.EqualTo("01234"));
        }
        [Test]
        public void NoJaratById()
        {
            kezelo.UjJarat("01234", "JFK", "Dubai", new DateTime(2026, 12, 2, 12, 30, 00));
            Assert.That(()=> kezelo.getJaratById("0123"), Throws.TypeOf <ArgumentException>());
        }




        [Test]
        public void joKeses()
        {
            kezelo.UjJarat("01234", "JFK", "Dubai", new DateTime(2026, 12, 2, 12, 30, 00));
            kezelo.keses("01234", 100);
            Assert.That(kezelo.getJaratById("01234").Keses, Is.EqualTo(100));
        }
        [Test]
        public void rosszIdKeses()
        {
            kezelo.UjJarat("01234", "JFK", "Dubai", new DateTime(2026, 12, 2, 12, 30, 00));
            kezelo.keses("01234", 100);
            Assert.That(()=> kezelo.getJaratById("01235").Keses, Throws.TypeOf<ArgumentException>());
        }
        [Test]
        public void TobbKeses()
        {
            kezelo.UjJarat("01234", "JFK", "Dubai", new DateTime(2026, 12, 2, 12, 30, 00));
            kezelo.keses("01234", 100);
            kezelo.keses("01234", 100);
            Assert.That(kezelo.getJaratById("01234").Keses, Is.EqualTo(200));
        }
        [Test]
        public void behozza()
        {
            kezelo.UjJarat("01234", "JFK", "Dubai", new DateTime(2026, 12, 2, 12, 30, 00));
            kezelo.keses("01234", 100);
            kezelo.keses("01234", -100);
            Assert.That(kezelo.getJaratById("01234").Keses, Is.EqualTo(0));
        }
        [Test]
        public void korabbanIndulna()
        {
            kezelo.UjJarat("01234", "JFK", "Dubai", new DateTime(2026, 12, 2, 12, 30, 00));
            Assert.That(()=> kezelo.keses("01234",-100), Throws.TypeOf<InvalidOperationException>());
        }




        [Test]
        public void EkkorIndul()
        {
            kezelo.UjJarat("01234", "JFK", "Dubai", new DateTime(2026, 12, 2, 12, 30, 00));
            kezelo.keses("01234", 100);
            Assert.That(kezelo.MikorIndul("01234"), Is.EqualTo(new DateTime(2026, 12, 2, 14, 10, 00)));
        }
        [Test]
        public void RosszJaratIdIndulas()
        {
            kezelo.UjJarat("01234", "JFK", "Dubai", new DateTime(2026, 12, 2, 12, 30, 00));
            kezelo.keses("01234", 100);
            Assert.That(()=> kezelo.MikorIndul("01235"), Throws.TypeOf<ArgumentException>());
        }



        [Test]
        public void JFKrepterrol()
        {
            kezelo.UjJarat("01334", "JFK", "Dubai", new DateTime(2026, 12, 2, 12, 30, 00));
            kezelo.UjJarat("01434", "JFK", "Dubai", new DateTime(2026, 12, 2, 12, 30, 00));
            kezelo.UjJarat("01534", "JFK", "Dubai", new DateTime(2026, 12, 2, 12, 30, 00));

            Assert.That(kezelo.JaratokRepuloterrol("JFK"), Is.EquivalentTo(new List<string> { "01334", "01434", "01534" }));
        }

        [Test]
        public void Dubairepterrol()
        {
            kezelo.UjJarat("01334", "JFK", "Dubai", new DateTime(2026, 12, 2, 12, 30, 00));
            kezelo.UjJarat("01434", "JFK", "Dubai", new DateTime(2026, 12, 2, 12, 30, 00));
            kezelo.UjJarat("01534", "JFK", "Dubai", new DateTime(2026, 12, 2, 12, 30, 00));

            Assert.That(() => kezelo.JaratokRepuloterrol("Dubai"), Throws.TypeOf<ArgumentException>());
        }


    }
}

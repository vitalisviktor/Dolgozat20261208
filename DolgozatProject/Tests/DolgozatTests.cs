using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Text;

namespace DolgozatProject.Tests
{

    [TestFixture]
    internal class DolgozatTests
    {
        public Dolgozat d;
        [SetUp]

        public void Setup()
        {
            d = new Dolgozat();
        }

        [Test]

        public void AddElement()
        {
            d.PontFelvesz(50);
            Assert.That(d.pontok.Count, Is.EqualTo(1));
        }

        [Test]

        public void AddNegativeOne()
        {
            d.PontFelvesz(-1);
            Assert.That(d.pontok.Count, Is.EqualTo(1));
        }

        [Test]

        public void AddOneHundred()
        {
            d.PontFelvesz(100);
            Assert.That(d.pontok.Count, Is.EqualTo(1));
        }

        [Test]

        public void AddMany()
        {
            for (int i = 0; i < 1000; i++)
            {
                d.PontFelvesz(100);
            }
            Assert.That(d.pontok.Count, Is.EqualTo(1000));

        }


        [Test]

        public void AddNegative()
        {
            Assert.That(() => d.PontFelvesz(-25), Throws.ArgumentException);
        }

        [Test]

        public void AddBiggerThanHundred()
        {
            Assert.That(() => d.PontFelvesz(101), Throws.ArgumentException);
        }

        [Test]

        public void MindenkiMegirta()
        {
            d.PontFelvesz(100);
            d.PontFelvesz(100);
            d.PontFelvesz(100);
            d.PontFelvesz(100);
            d.PontFelvesz(100);

            Assert.That(d.MindenkiMegirta(), Is.True);
        }


        [Test]

        public void MindenkiMegirtaZeroStudents()
        {
            Assert.That(() => d.MindenkiMegirta(), Throws.InvalidOperationException);
        }

        [Test]

        public void NotMindenkiMegirta()
        {
            d.PontFelvesz(100);
            d.PontFelvesz(-1);
            d.PontFelvesz(100);
            d.PontFelvesz(100);
            d.PontFelvesz(100);

            Assert.That(d.MindenkiMegirta(), Is.False);


        }

        [Test]

        public void MindenkiMegirtaOne()
        {
            d.PontFelvesz(-1);
            Assert.That(d.MindenkiMegirta(), Is.False);

        }
        [Test]
        public void MindenkiMegirtaHundred()
        {
            for (int i = 0; i < 100; i++)
            {
            d.PontFelvesz(100);

            }
            d.PontFelvesz(-1);
            for (int i = 0; i < 100; i++)
            {
                d.PontFelvesz(100);

            }
            Assert.That(d.MindenkiMegirta(), Is.False);

        }


    }
}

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

        public void AddNegative()
        {
            Assert.That(() => d.PontFelvesz(-25), Throws.ArgumentException);
        }

        [Test]

        public void AddBiggerThanHundred()
        {
            Assert.That(() => d.PontFelvesz(101), Throws.ArgumentException);
        }

    }
}

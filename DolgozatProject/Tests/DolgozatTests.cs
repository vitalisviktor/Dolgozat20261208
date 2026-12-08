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

        [Test]

        public void BukasZero()
        {
            Assert.That(() => d.Bukas, Throws.InvalidOperationException);

        }

        [Test]
        public void BukasOne(){
        d.PontFelvesz(10);
        Assert.That(d.Bukas, Is.EqualTo(1));
        }

        [Test]

        public void BukasTobb()
        {
            d.PontFelvesz(-1);
            d.PontFelvesz(0);
            d.PontFelvesz(25);
            d.PontFelvesz(49);
            d.PontFelvesz(50);
            Assert.That(d.Bukas, Is.EqualTo(3));
        }
        [Test]

        public void ElegsegesZero()
        {
            Assert.That(() => d.Elegseges, Throws.InvalidOperationException);

        }

        [Test]
        public void ElegsegsOne(){
        d.PontFelvesz(55);
        Assert.That(d.Elegseges, Is.EqualTo(1));
        }

        [Test]

        public void ElegsegesTobb()
        {
            d.PontFelvesz(49);
            d.PontFelvesz(50);
            d.PontFelvesz(55);
            d.PontFelvesz(60);
            d.PontFelvesz(61);
            Assert.That(d.Elegseges, Is.EqualTo(3));
        }

        [Test]

        public void KozepesZero()
        {
            Assert.That(() => d.Kozepes, Throws.InvalidOperationException);

        }

        [Test]
        public void KozepesOne()
        {
            d.PontFelvesz(65);
            Assert.That(d.Kozepes, Is.EqualTo(1));
        }

        [Test]

        public void KozepesTobb()
        {
            d.PontFelvesz(60);
            d.PontFelvesz(61);
            d.PontFelvesz(65);
            d.PontFelvesz(70);
            d.PontFelvesz(71);
            Assert.That(d.Kozepes, Is.EqualTo(3));
        }

        [Test]

        public void JoZero()
        {
            Assert.That(() => d.Jo, Throws.InvalidOperationException);

        }

        [Test]
        public void JoOne(){
        d.PontFelvesz(75);
        Assert.That(d.Jo, Is.EqualTo(1));
        }

        [Test]

        public void JoTobb()
        {
            d.PontFelvesz(70);
            d.PontFelvesz(71);
            d.PontFelvesz(75);
            d.PontFelvesz(80);
            d.PontFelvesz(81);
            Assert.That(d.Jo, Is.EqualTo(3));
        }

        [Test]

        public void JelesZero()
        {
            Assert.That(() => d.Jeles, Throws.InvalidOperationException);

        }

        [Test]
        public void JelesOne(){
        d.PontFelvesz(90);
        Assert.That(d.Jeles, Is.EqualTo(1));
        }

        [Test]

        public void JelesTobb()
        {
            d.PontFelvesz(80);
            d.PontFelvesz(81);
            d.PontFelvesz(90);
            d.PontFelvesz(100);
            Assert.That(d.Jeles, Is.EqualTo(3));
        }

        [Test]

        public void Gyanus()
        {
            d.PontFelvesz(100);
            d.PontFelvesz(100);
            d.PontFelvesz(100);
            d.PontFelvesz(100);
            d.PontFelvesz(100);

            Assert.That(d.Gyanus(4), Is.True);
        }

        [Test]

        public void NoGyanus()
        {
            d.PontFelvesz(100);
            d.PontFelvesz(100);
            d.PontFelvesz(100);
            d.PontFelvesz(100);
            d.PontFelvesz(100);

            Assert.That(d.Gyanus(5), Is.False);
        }

        [Test]

        public void OneGyanus()
        {
            d.PontFelvesz(100);
            Assert.That(d.Gyanus(0), Is.True);

        }


        [Test]

        public void HundredGyanus()
        {
            for(int i =  0; i < 100; i++)
            {
            d.PontFelvesz(100);

            }

            Assert.That(d.Gyanus(100), Is.False);
        }

        [Test]

        public void NegativeGyanus()
        {
            d.PontFelvesz(100);

            Assert.That(() => d.Gyanus(-1), Throws.ArgumentException);

        }

        [Test]

        public void UresGyanus()
        {
            Assert.That(() => d.Gyanus(5), Throws.InvalidOperationException);

        }

        [Test]

        public void Ervenytelen()
        {
            d.PontFelvesz(100);
            d.PontFelvesz(100);
            d.PontFelvesz(100);
            d.PontFelvesz(100);
            d.PontFelvesz(100);

            d.PontFelvesz(-1);
            d.PontFelvesz(-1);
            d.PontFelvesz(-1);
            d.PontFelvesz(-1);
            d.PontFelvesz(-1);


            Assert.That(d.Ervenytelen, Is.True);

        }

        [Test]

        public void NotErvenytelen()
        {
            d.PontFelvesz(100);
            d.PontFelvesz(100);
            d.PontFelvesz(100);
            d.PontFelvesz(100);
            d.PontFelvesz(100);
            d.PontFelvesz(100);

            d.PontFelvesz(-1);
            d.PontFelvesz(-1);
            d.PontFelvesz(-1);
            d.PontFelvesz(-1);

            Assert.That(d.Ervenytelen, Is.False);

        }

        [Test]

        public void EmptyErvenytelen()
        {
            Assert.That(() => d.Ervenytelen, Throws.InvalidOperationException);

        }

        [Test]

        public void ErvenytelenHalfNotInt()
        {
            d.PontFelvesz(100);
            d.PontFelvesz(100);
            d.PontFelvesz(100);
            d.PontFelvesz(100);

            d.PontFelvesz(-1);
            d.PontFelvesz(-1);
            d.PontFelvesz(-1);

            Assert.That(d.Ervenytelen, Is.False);

        }


    }
}

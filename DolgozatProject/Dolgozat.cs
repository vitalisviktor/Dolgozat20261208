using System.Runtime.InteropServices;

namespace DolgozatProject
{

    
    public class Dolgozat
    {
        internal List<int> pontok;

        public Dolgozat()
        {
            pontok = new List<int>();
        }


        public void PontFelvesz(int x)
        {
            if(x < -1)
            {
                throw new ArgumentException("A pontszám nem lehet negatív, és nem -1");
            }
            else if (x > 100)
            {
                throw new ArgumentException("A pontszám nem lehet nagyobb 100-nál");
            }
            else
            {
                pontok.Add(x);
            }
        }

        public bool MindenkiMegirta()
        {
            if(pontok.Count == 0)
            {
                throw new InvalidOperationException();
            }

            bool mindenki = true;

            foreach(int x in pontok)
            {
                if (x == -1)
                {
                    mindenki = false;
                }
            }


            return mindenki;

        }

        public bool Gyanus(int kivalok)
        {
            return false;
        }


        public int Bukas { get { return 0; } }
        public int Elegseges { get { return 0; } }
        public int Kozepes { get { return 0; } }
        public int Jo { get { return 0; } }
        public int Jeles { get { return 0; } }
        public bool Ervenytelen { get { return false; } }
    }
}

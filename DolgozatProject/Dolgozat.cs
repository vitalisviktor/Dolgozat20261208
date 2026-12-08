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
            if (x < -1)
            {
                throw new ArgumentException("A pontszám nem lehet negatív, és nem -1.");
            }
            else if (x > 100)
            {
                throw new ArgumentException("A pontszám nem lehet nagyobb 100-nál.");
            }
            else
            {
                pontok.Add(x);
            }
        }

        public bool MindenkiMegirta()
        {
            if (pontok.Count == 0)
            {
                throw new InvalidOperationException("A pontok lista üres.");
            }

            bool mindenki = true;

            foreach (int x in pontok)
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
            if (pontok.Count == 0)
            {
                throw new InvalidOperationException("A pontok lista üres.");
            }

            if (kivalok < 0)
            {
                throw new ArgumentException("A kiválók száma nem lehet negatív.");
            }
            int x = 0;
            foreach (int i in pontok)
            {
                if (i >= 81)
                {
                    x++;
                }
            }

            return x > kivalok;

        }


        public int Bukas
        {
            get
            {
                if (pontok.Count == 0)
                {
                    throw new InvalidOperationException("A pontok lista üres.");
                }
                int x = 0;
                foreach (int i in pontok)
                {
                    if (i > -1 && i < 50)
                    {
                        x++;
                    }
                }
                return x;
            }
        }
        public int Elegseges
        {
            get
            {
                if (pontok.Count == 0)
                {
                    throw new InvalidOperationException("A pontok lista üres.");
                }
                int x = 0;
                foreach (int i in pontok)
                {
                    if (i >= 50 && i <= 60)
                    {
                        x++;
                    }
                }
                return x;
            }
        }
        public int Kozepes
        {
            get
            {
                if (pontok.Count == 0)
                {
                    throw new InvalidOperationException("A pontok lista üres.");
                }
                int x = 0;
                foreach (int i in pontok)
                {
                    if (i >= 61 && i <= 70)
                    {
                        x++;
                    }
                }
                return x;
            }
        }
        public int Jo
        {
            get
            {
                if (pontok.Count == 0)
                {
                    throw new InvalidOperationException("A pontok lista üres.");
                }
                int x = 0;
                foreach (int i in pontok)
                {
                    if (i >= 71 && i <= 80)
                    {
                        x++;
                    }
                }
                return x;
            }
        }
        public int Jeles
        {
            get
            {
                if (pontok.Count == 0)
                {
                    throw new InvalidOperationException("A pontok lista üres.");
                }
                int x = 0;
                foreach (int i in pontok)
                {
                    if (i >= 81)
                    {
                        x++;
                    }
                }
                return x;

            }
        }
        public bool Ervenytelen
        {
            get
            {
                int x = 0;
                if (pontok.Count == 0)
                {
                    throw new InvalidOperationException("A pontok lista üres.");
                }

                foreach (int i in pontok)
                {
                    if (i == -1)
                    {
                        x++;
                    }
                }
                return x >= pontok.Count / 2.0;

            }
        }
    }
}

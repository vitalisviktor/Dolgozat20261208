using System.Runtime.InteropServices;

namespace DolgozatProject
{

    
    public class Dolgozat
    {
        public List<int> pontok;

        public Dolgozat()
        {
            pontok = new List<int>();
        }


        public void PontFelvesz(int x)
        {

        }

        public bool MindenkiMegirta()
        {
            return true;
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

using System.Runtime.InteropServices;

namespace DolgozatProject
{

    
    public class Dolgozat
    {
        private List<int> pontok;

        public Dolgozat()
        {
            pontok = new List<int>();
        }


        void PontFelvesz(int x)
        {

        }

        bool MindenkiMegirta()
        {
            return true;
        }

        bool Gyanus(int kivalok)
        {
            return false;
        }


        int Bukas { get { return 0; } }
        int Elegseges { get { return 0; } }
        int Kozepes { get { return 0; } }
        int Jo { get { return 0; } }
        int Jeles { get { return 0; } }
        bool Ervenytelen { get { return false; } }
    }
}

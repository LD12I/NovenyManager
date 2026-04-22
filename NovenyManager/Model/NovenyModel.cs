using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NovenyManager.Model
{
    public class NovenyModel
    {
        private List<Noveny> _novenyek;
        public List<Noveny> Novenyek => _novenyek;
        public EventHandler<NovenyEventArgs> NovenyHozzaadva;
        public NovenyModel()
        {
            _novenyek = new List<Noveny>();
            AdatokBetoltese();
        }
        private void AdatokBetoltese()
        {
            using (StreamReader reader = new StreamReader("Model/novenyei.txt"))
            {
                while (!reader.EndOfStream)
                {
                    string line = reader.ReadLine();
                    string[] temp = line.Split(';');
                    Noveny newnoveny = new Noveny(temp[0], temp[1], int.Parse(temp[2]), DateTime.Parse(temp[3]));
                    _novenyek.Add(newnoveny);
                }
            }
        }

        public void Locsol(Noveny noveny)
        {
            noveny.UtolsoLocsolas = DateTime.Today;
        }
        public void NovenyHozzaad(Noveny noveny)
        {
            _novenyek.Add(noveny);
            NovenyHozzaadva?.Invoke(this, new NovenyEventArgs(noveny));
        }
    }
}

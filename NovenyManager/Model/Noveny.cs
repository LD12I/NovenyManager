using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.Input;
using NovenyManager.ViewModel;

namespace NovenyManager.Model
{
    public class Noveny : ViewModelBase
    {
        private string _nev;
        private string _faj;
        private int _locsolasiIdoKoz;
        private DateTime _utolsoLocsolas;

        public bool LocsolasraVar
        {
            get
            {
                if ((DateTime.Today - _utolsoLocsolas).Days >= _locsolasiIdoKoz)
                    return true;
                else
                    return false;
            }
        }
        public string Nev
        {
            get { return _nev; }
            set
            {
                if(_nev != value)
                {
                    _nev = value;
                    OnPropertyChanged(nameof(Nev));
                }
            }
        }
        public string Faj
        {
            get { return _faj; }
            set
            {
                if (_faj != value)
                {
                    _faj = value;
                    OnPropertyChanged(nameof(Faj));
                }
            }
        }
        public int LocsolasiIdoKoz
        {
            get { return _locsolasiIdoKoz; }
            set
            {
                if (_locsolasiIdoKoz != value)
                {
                    _locsolasiIdoKoz = value;
                    OnPropertyChanged(nameof(LocsolasiIdoKoz));
                }
            }
        }
        public DateTime UtolsoLocsolas
        {
            get { return _utolsoLocsolas; }
            set
            {
                if (_utolsoLocsolas != value)
                {
                    _utolsoLocsolas = value;
                    OnPropertyChanged(nameof(UtolsoLocsolas));
                    OnPropertyChanged(nameof(LocsolasraVar));
                }
            }
        }


        public Noveny(string nev, string faj, int locsidokoz, DateTime utolsolocs)
        {
            Nev = nev;
            Faj = faj;
            LocsolasiIdoKoz = locsidokoz;
            UtolsoLocsolas = utolsolocs;
        }
    }
}

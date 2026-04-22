using NovenyManager.Model;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.Input;

namespace NovenyManager.ViewModel
{
    public class NovenyViewModel : ViewModelBase
    {
        private NovenyModel _model;
        private string _ujnev;
        private string _ujfaj;
        private int _ujlocsolasiIdoKoz;

        public string UjNev
        {
            get { return _ujnev; }
            set
            {
                if(_ujnev != value)
                {
                    _ujnev = value;
                    OnPropertyChanged(nameof(UjNev));
                }
            }
        }
        public string UjFaj
        {
            get { return _ujfaj; }
            set
            {
                if (_ujfaj != value)
                {
                    _ujfaj = value;
                    OnPropertyChanged(nameof(UjFaj));
                }
            }
        }
        public int UjLocsolasiIdoKoz
        {
            get { return _ujlocsolasiIdoKoz; }
            set
            {
                if (_ujlocsolasiIdoKoz != value)
                {
                    _ujlocsolasiIdoKoz = value;
                    OnPropertyChanged(nameof(UjLocsolasiIdoKoz));
                }
            }
        }

        public ObservableCollection<Noveny> Novenyekk { get; set; }
        public RelayCommand<Noveny> LocsolCommand { get; set; }
        public RelayCommand NovenyHozzaadCommand { get; set; }
        public NovenyViewModel(NovenyModel model)
        {
            _model = model;
            UjLocsolasiIdoKoz = 7;
            UjNev = string.Empty;
            UjFaj = string.Empty;
            Novenyekk = new ObservableCollection<Noveny>(_model.Novenyek);
            LocsolCommand = new RelayCommand<Noveny>(Locsol);
            NovenyHozzaadCommand = new RelayCommand(() => { if (UjLocsolasiIdoKoz  > 0 && UjNev != string.Empty && UjFaj != string.Empty)
                {
                    Noveny newnoveny = new Noveny(UjNev,UjFaj,UjLocsolasiIdoKoz,DateTime.Today);
                    _model.NovenyHozzaad(newnoveny);
                    UjNev = string.Empty;
                    UjFaj = string.Empty;
                    UjLocsolasiIdoKoz = 0;
                }
            });
        }

        public void Locsol(Noveny param)
        {
            _model.Locsol(param);
            OnPropertyChanged(nameof(Novenyekk));
        }

    }
}

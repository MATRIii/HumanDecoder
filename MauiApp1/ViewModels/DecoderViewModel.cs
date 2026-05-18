using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Text;

namespace MauiApp1.ViewModels
{
    //  to dodane wszystko CommunityToolkit.Mvvm bo nie zadziała
    public partial class DecoderViewModel : ObservableObject
    {
        Dekoder Dekoduj = new Dekoder();
        [ObservableProperty]
        string plec;
        [ObservableProperty]
        string data;
        [ObservableProperty]
        string wiek;
        [ObservableProperty]
        string dourodzin;
        [ObservableProperty]
        string pesel;
        [ObservableProperty]
        string czy_poprawny = "nie";

        [RelayCommand]
        public async Task dekoduj(){
            try
            {
                Human Czlowiek = Dekoduj.Dekoduj(pesel);
                string dzien = Czlowiek.Urodziny.Day.ToString();
                string miesac = Czlowiek.Urodziny.Month.ToString();
                string rok = Czlowiek.Urodziny.Year.ToString();
                if (Czlowiek.Urodziny.Day < 10)
                {
                    dzien = "0" + dzien;
                }
                if (Czlowiek.Urodziny.Month < 10)
                {
                    miesac = "0" + miesac;
                }
                Data = dzien + "." + miesac + "." + rok;
                Plec = Czlowiek.Plec.ToString();
                int rok_d = DateTime.Now.Year;
                int dzien_d = DateTime.Now.Day;
                int miesac_d = DateTime.Now.Month;
                int wiek = rok_d - int.Parse(rok);
                DateTime data_n = new DateTime(rok_d, int.Parse(miesac), int.Parse(dzien));
                int dourodzin = (data_n - DateTime.Now).Days + 1;
                if (dourodzin < 0)
                {
                    dourodzin += 365;
                }
                Dourodzin = dourodzin.ToString() + " Dni";
                if (miesac_d <= int.Parse(miesac))
                {
                    wiek -= 1;
                }
                if(dzien_d < int.Parse(dzien) && miesac_d == int.Parse(miesac))
                {
                    wiek -= 1;
                }
                if(Czlowiek.Czy_poprawny == true)
                {
                    Czy_poprawny = "";
                }
                else
                {
                    Czy_poprawny = "nie";
                }
                Wiek = wiek.ToString() + " Lat";
                //Shell.Current.DisplayAlert("dekodowanie", pesel, "OK");
            }
            catch (Exception ex)
            {
                Shell.Current.DisplayAlert("Błąd", ex.Message, "OK");
            }
        }

    }
}

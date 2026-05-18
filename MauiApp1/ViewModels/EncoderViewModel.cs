using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace MauiApp1.ViewModels
{
    public partial class EncoderViewModel : ObservableObject
    {
        Dekoder Koder = new Dekoder();
        [ObservableProperty]
        DateTime data;
        [ObservableProperty]
        Sex plec;
        [ObservableProperty]
        string pesel = "";

        [RelayCommand]
        public async Task koduj()
        {
            //Shell.Current.DisplayAlert("dupa", "dziła koduj", "OK");
            Pesel = Koder.Koduj(Data,Plec);

        }
        [RelayCommand]
        public async Task kopiuj()
        {
            Clipboard.SetTextAsync(pesel);
            Shell.Current.DisplayAlert("", "PESEL skopiowano do schowka", "Okej");
        }
    }
}
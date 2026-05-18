using System;
using System.Collections.Generic;
using System.Text;

namespace MauiApp1
{
    public class Human
    {
        public DateTime Urodziny {  get; set; }
        public Sex Plec {  get; set; }
        public bool Czy_poprawny { get; set; }

        public Human (DateTime urodziny, Sex plec , bool czy_poprawny)
        {
            Urodziny = urodziny;
            Plec = plec;
            Czy_poprawny = czy_poprawny;
        }
    }
}

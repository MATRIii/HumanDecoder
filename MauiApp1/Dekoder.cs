
using System;
using System.Collections.Generic;
using System.Text;

namespace MauiApp1
{
    public class Dekoder
    {
        public Human Dekoduj(string pesel)
            {
            if(pesel.Length != 11)
                {
                    throw new InvalidPeselLengthException(pesel.Length);
                }
            try
            {
                string rok_s = pesel[0].ToString() + pesel[1].ToString();
                string miesiac_s = pesel[2].ToString() + pesel[3].ToString();
                string dzien_s = pesel[4].ToString() + pesel[5].ToString();
                string plec_s = pesel[9].ToString();
                int rok_i = int.Parse(rok_s);
                int miesiac_i = int.Parse(miesiac_s);
                int dzien_i = int.Parse(dzien_s);
                int plec_i = int.Parse(plec_s);
                Sex plec;
                bool cz_poprawny = false;
                int kontrolna = int.Parse(pesel[10].ToString());

                if (miesiac_i > 12)
                {
                    miesiac_i -= 20;
                    rok_i += 2000;
                }
                else
                {
                    rok_i += 1900;
                }
                if (plec_i % 2 == 1)
                {
                    plec = Sex.Meżczyzna;
                }
                else
                {
                    plec = Sex.Kobieta;
                }

                DateTime data = new DateTime(rok_i, miesiac_i, dzien_i);
                //            string data = dzien_s + "." + miesiac_i.ToString()+ "." + rok_i.ToString();
                List<int> lista = new List<int>();
                List<int> wagi = new List<int> { 1, 3, 7, 9, 1, 3, 7, 9, 1, 3 };
                int suma = 0;
                for (int i = 0; i < 10; i++)
                {
                    lista.Add(int.Parse(pesel[i].ToString()));
                    lista[i] *= wagi[i];
                    if (lista[i] > 9)
                    {
                        lista[i] %= 10;
                    }
                    suma += lista[i];

                }
                suma %= 10;
                if(suma == kontrolna)
                {
                    cz_poprawny = true;
                }
                Human Czlowiek = new Human(data, plec, cz_poprawny);
                return Czlowiek;
            }
            catch (Exception e)
            {
                throw new InvalidPeselException();
                return null;
            }

        }

        public string Koduj(DateTime data, Sex plec)
        {
            string pesel="";
            string rok_c = data.Year.ToString();
            pesel += rok_c[2].ToString() + rok_c[3];
            string miesac = data.Month.ToString();
            int miesiac_i = int.Parse(miesac);
            int rok_i = int.Parse(rok_c);


            if (rok_i > 2000)
            {
                miesiac_i += 20;
            }
  
            if(miesiac_i < 10)
            {
                pesel += "0" + miesiac_i.ToString();
            }
            else
            {
                pesel += miesiac_i.ToString();
            }
            int dzien = data.Day;
            if(dzien < 10)
            {
                pesel += ("0" + dzien).ToString();
            }
            else
            {
                pesel += dzien.ToString();
            }
            Random kasyno = new Random();
            for(int i = 0; i < 3; i++)
            {
                pesel +=kasyno.Next(10);
            }
            if (plec == Sex.Meżczyzna)
            {
                int ruleta = kasyno.Next(1, 6);
                switch (ruleta)
                {
                    case 1:
                        pesel += 1;
                        break;
                    case 2:
                        pesel += 3;
                        break;
                    case 3:
                        pesel += 5;
                        break;
                    case 4:
                        pesel += 7;
                        break;
                    case 5:
                        pesel += 9;
                        break;

                }
            }
            else
            {
                int ruleta = kasyno.Next(1, 6);
                switch (ruleta)
                {
                    case 1:
                        pesel += 0;
                        break;
                    case 2:
                        pesel += 2;
                        break;
                    case 3:
                        pesel += 4;
                        break;
                    case 4:
                        pesel += 6;
                        break;
                    case 5:
                        pesel += 8;
                        break;

                }
            }
            List<int> lista = new List<int>();
            List<int> wagi = new List<int> { 1,3,7,9,1,3,7,9,1,3};
            int suma = 0;
            for(int i = 0; i < 10; i++)
            {
                lista.Add(int.Parse(pesel[i].ToString()));
                lista[i] *= wagi[i];
                if(lista[i] > 9)
                {
                    lista[i] %= 10;
                }
                suma += lista[i];
                
            }
            suma %= 10;
            pesel += suma.ToString();


                return pesel;
        }
    }

}

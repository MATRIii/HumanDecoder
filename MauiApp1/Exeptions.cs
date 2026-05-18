using System;
using System.Collections.Generic;
using System.Text;

namespace MauiApp1
{
    public class InvalidPeselException : Exception
    {
        public InvalidPeselException() : base("Niespodziwany błąd przy dekodowaniu PESEL") { }
    }

    public class InvalidPeselLengthException : Exception
    {
        public int Length { get; }

        public InvalidPeselLengthException(int length)
            : base($"PESEL ma błędną długość: {length}\nOczekiwano: 11")
        {
            Length = length;
        }
    }
}

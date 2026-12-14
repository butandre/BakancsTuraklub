using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace BakancsTúraklub
{
    internal class Tour
    {
        //Nev,Hegyseg,Datum,Tav_km,Szint_m,Letszam,Vezeto//

        public string Name { get; set; }
        public string Mountain { get; set; }
        public DateTime Date { get; set; }
        public double Distance { get; set; }
        public int Height { get; set; }
        public int Number { get; set; }
        public string Leader { get; set; }

        public override string ToString() => $"{Name}, {Mountain}, {Date:yyyy.MM.dd.}, {Distance:0.0}km, {Height}, {Number},  {Leader}";

        public Tour(string line)
        {
            string[] parts = line.Split(',');
            Name = parts[0];
            Mountain = parts[1];
            Date = DateTime.Parse(parts[2]);
            Distance = double.Parse(parts[3], CultureInfo.InvariantCulture);
            Height = int.Parse(parts[4]);
            Number = int.Parse(parts[5]);
            Leader = parts[6];

        }
    }
}

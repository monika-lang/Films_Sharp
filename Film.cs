using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Films
{
    internal class Film : IDisposable
    {
        public string Title { get; set; } = string.Empty;
        public string Studio_Name { get; set; } = string.Empty;
        public string Genre { get; set; } = string.Empty;
        public double Length_In_Hours { get; set; } = 0.0;
        public int Release_Year { get; set; } = 0;
        private bool _Disposed = false;
        public Film()
        {
            Title = string.Empty;
            Studio_Name = string.Empty;
            Genre = string.Empty;
            Length_In_Hours = 0.0;
            Release_Year = 0;
        }

        public Film(string title, string studio_name, string genre, double length_in_hours,  int release_year)
        {
            Title = title;
            Studio_Name = studio_name;
            Genre = genre;
            Length_In_Hours = length_in_hours;
            Release_Year = release_year;
        }



        public void Print()
        {
            Console.WriteLine("----------FILM INFO----------\n{0}", ToString());
        }

        public override string ToString()
        {
            string result = $"Title: {Title}\n";

            result += $"Studio name: {Studio_Name}\n";

            result += $"Genre: {Genre}\n";

            result += $"Length: {Length_In_Hours} hours\n";

            result += $"Release year: {Release_Year}\n";

            return result;
        }



        public void Dispose()
        {
            if (!_Disposed)
            {
                _Disposed = true;
                Console.WriteLine("Woops look like you have to put the CD into the Disk Slot!");
            }
        }

        ~Film()
        {

            Dispose();
            
        }
    }
}

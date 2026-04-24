using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interfaces_Myers_Joseph
{
    internal class Movie : IGenre // sets movie parametersa
    {
        public string ESRB { get; set; }
        public string Genre { get; set; }
        public string Title { get; set; }

        public Movie(string esrbParam, string genreParam, string titleParam)
        {

            ESRB = esrbParam;
            Genre = genreParam;
            Title = titleParam;

        }

        public void PlayMovie() // Prints the parameters to console
        {
            Console.WriteLine($"{Title} is starting, Sigma emoji");
        }

        public string Describe()
        {
            return $"{Title} is a {Genre} move, rated {ESRB}";
        }
    }
}

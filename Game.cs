using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interfaces_Myers_Joseph
{
    internal class Game : IGenre // Sets get set and its parameters 
    {
        public string ESRB { get; set; }
        public string Genre { get; set; }
        public string Title { get; set; }
        
        public Game(string esrbParam, string genreParam, string titleParam)
        {

            ESRB = esrbParam;
            Genre = genreParam;
            Title = titleParam;

        }

        public void PlayGame() // Prints the parameters to console
        {
            Console.WriteLine($"{Title} is booting up! Time to sigma!");
        }

        public string Describe()
        {
        
            return $"{Title} is a {Genre} game, rated {ESRB}!";
        
        }
    }
}

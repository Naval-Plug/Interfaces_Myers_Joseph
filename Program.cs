namespace Interfaces_Myers_Joseph
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Game myGame = new Game("E", "Simulation", "Sigma Simulator");
            Console.WriteLine(myGame.Describe());
            myGame.PlayGame();

            Movie myMovie = new Movie("R", "Western/Action", "Django Unchained");
            Console.WriteLine(myMovie.Describe());
            myMovie.PlayMovie();
        }
    }
}

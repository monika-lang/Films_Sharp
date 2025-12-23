namespace Films
{
    internal class Program
    {
        static void Main(string[] args)
        {
            

            

            using (Film film = new("FNAF 2", "Blumhouse PRoductions", "Horror", 1.73, 2025))
            {
                Console.WriteLine(film);

                film.Print();
            }



            Console.WriteLine("\nHello Everybodymy name is Markiplier.");
        }
    }
}
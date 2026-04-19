namespace Dog
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using (new DogGame().Run()) { }
        }
    }
}

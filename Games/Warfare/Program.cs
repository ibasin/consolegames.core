namespace Warfare
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //https://en.wikipedia.org/wiki/List_of_Unicode_characters

            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("ᐸ ᐱ ᐳ ᐸ"); //armor
            Console.WriteLine("ᐁ ᐃ ᐅ ᐊ"); //fortified armor

            Console.WriteLine("ᑌ ᑎ ᑐ ᑕ"); //infantry
            Console.WriteLine("ᗜ ᗝ ᗞ ᗡ"); //fortified infantry

            Console.WriteLine("ᗐ ᗑ ᗒ ᗕ"); //air force
            
            Console.WriteLine("ᗄ ᗅ ᗆ ᗉ"); //artillery

            //cursor - inverted color

            Console.ReadLine();
        }
    }
}
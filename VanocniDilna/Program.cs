namespace VanocniDilna;

class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.WriteLine("Veselé Vánoce!");

        List<string> darecky = new List<string>();

        NactiDarecky(darecky);

        Console.ReadLine();
    }

    static void NactiDarecky(List<string> seznam)
    {
        Console.WriteLine("Copak nám letos Ježíšek nadělí?");

        string odpoved = Console.ReadLine();
        while (!string.IsNullOrEmpty(odpoved))
        {
            seznam.Add(odpoved);
            Console.WriteLine("Dárek: " + odpoved + " byl přidán do seznamu!");
            odpoved = Console.ReadLine();
        }
    }

  
}
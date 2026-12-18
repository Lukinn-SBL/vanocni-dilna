namespace VanocniDilna;

class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.WriteLine("Veselé Vánoce!");

        List<string> darecky = new List<string>();

        NactiDarecky(darecky);
        VypisDarku(darecky);
        VypisPocet(darecky);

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

    static void VypisDarku(List<string> darecky)
    {
        Console.WriteLine("Zde jsou tvoje darecky:");
        for (int i = 0; i < darecky.Count ; i++)
        {
            Console.WriteLine(i+1 + "." + darecky[i]);
        }
    }

    static void VypisPocet(List<string> seznam)
    {
        Console.WriteLine("\nDohromady jich máš: " + seznam.Count);
    }
    
}
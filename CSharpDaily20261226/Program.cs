namespace CSharpDaily20261226
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<PirateShip> pirateFleet = new List<PirateShip>();
            PirateShip purplePearl = new PirateShip("Purple Pearl", "Captain Dino", 75);
            PirateShip theFlyingUnicorn = new PirateShip("The Flying Unicorn", "Captain Musegøj", 15);
            pirateFleet.Add(purplePearl);
            pirateFleet.Add(theFlyingUnicorn);
            Console.WriteLine(pirateFleet[1].Name);
            Console.WriteLine(pirateFleet.Count);
            for (int i = 0; i < pirateFleet.Count; i++)
            {
                Console.WriteLine(pirateFleet[i].Name);
            }
        }
    }
}

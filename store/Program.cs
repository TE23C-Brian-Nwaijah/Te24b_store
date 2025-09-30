int pengar = 100;

while (pengar > 0)
{
    Console.WriteLine($"du har {pengar} kr kvar");
    Console.WriteLine("Vad vill du köpa?");
    Console.WriteLine("1. Bronsmedalj (10kr)");
    Console.WriteLine("2. silvermedalj (20kr)");
    Console.WriteLine("3. Guldmedalj (30kr)");

    string val = "";
    while (val != "1" && val != "2" && val != "3")
        val = Console.ReadLine();

    int pris = val == "1" ? 10 : val == "2" ? 20 : 30;

    Console.WriteLine("Hur många vill du köpa?");
    int antal = 0;
    while (antal == 0 && !int.TryParse(Console.ReadLine(), out antal))
        Console.WriteLine("du måste skriva en siffra");
    int kostnad = pris * antal;
    if (kostnad <= pengar)
    {
        Console.WriteLine("Ja det går bra");
        pengar -= kostnad;
    }
    else
    {
        Console.WriteLine("Nej, det har du inte råd med!");
    }
}

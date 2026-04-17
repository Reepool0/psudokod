bool running = true;
while (running == true)
{
   int r = Random.Shared.Next(10);
    int nummr = int.Parse(Console.ReadLine());

    

    if (nummr < r)
    {
        Console.WriteLine("Du måste gissa ett högre tal");
    }
    if (nummr > r)
    {
        Console.WriteLine("Du måste gissa ett lägre tal");
    }

    if (nummr == r)
    {
        Console.WriteLine("D-u har svarat korrekt!");
        running = false;
    }

}


Console.ReadLine();
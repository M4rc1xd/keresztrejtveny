var keresztrejtveny1 = new KeresztrejtvenyRacs("kr1.txt");
var keresztrejtveny2 = new KeresztrejtvenyRacs("kr2.txt");

Console.WriteLine(keresztrejtveny1.sorokDb);
Console.WriteLine(keresztrejtveny1.oszlopDb);

Console.WriteLine(keresztrejtveny2.sorokDb);
Console.WriteLine(keresztrejtveny2.oszlopDb);

    Console.WriteLine();
for (int i = 0; i < keresztrejtveny1.sorokDb+2; i++)
{
    for (int j = 0; j < keresztrejtveny1.oszlopDb+2; j++)
    {
        if (keresztrejtveny1.Racs[i, j] == '#')
        {
            Console.Write("##");
        }
        else
        {
            Console.Write("[]");
        }
    }
    Console.WriteLine();
}

    Console.WriteLine();
for (int i = 0; i < keresztrejtveny2.sorokDb+2; i++)
{
    for (int j = 0; j < keresztrejtveny2.oszlopDb+2; j++)
    {
        if (keresztrejtveny2.Racs[i, j] == '#')
        {
            Console.Write("##");
        }
        else
        {
            Console.Write("[]");
        }
    }
    Console.WriteLine();
}
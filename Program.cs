var keresztrejtveny1 = new KeresztrejtvenyRacs("kr1.txt");
var keresztrejtveny2 = new KeresztrejtvenyRacs("kr2.txt");

Console.WriteLine(keresztrejtveny1.sorokDb);
Console.WriteLine(keresztrejtveny1.oszlopDb);

Console.WriteLine(keresztrejtveny2.sorokDb);
Console.WriteLine(keresztrejtveny2.oszlopDb);

for (int i = 0; i < keresztrejtveny1.sorokDb; i++)
{
    for (int j = 0; j < keresztrejtveny1.oszlopDb; j++)
    {
        Console.Write(keresztrejtveny1.Racs[i, j]);
    }
    Console.WriteLine();
}

for (int i = 0; i < keresztrejtveny2.sorokDb; i++)
{
    for (int j = 0; j < keresztrejtveny2.oszlopDb; j++)
    {
        Console.Write(keresztrejtveny2.Racs[i, j]);
    }
    Console.WriteLine();
}
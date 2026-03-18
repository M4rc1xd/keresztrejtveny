var keresztrejtveny1 = new KeresztrejtvenyRacs("kr1.txt");
var keresztrejtveny2 = new KeresztrejtvenyRacs("kr2.txt");

Console.WriteLine(keresztrejtveny1.sorokDb);
Console.WriteLine(keresztrejtveny1.oszlopDb);

Console.WriteLine(keresztrejtveny2.sorokDb);
Console.WriteLine(keresztrejtveny2.oszlopDb);

Console.WriteLine();
keresztrejtveny1.KiirRacs();

Console.WriteLine();
keresztrejtveny2.KiirRacs();

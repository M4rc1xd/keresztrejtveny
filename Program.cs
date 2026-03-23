var keresztrejtveny1 = new KeresztrejtvenyRacs("kr1.txt");
var keresztrejtveny2 = new KeresztrejtvenyRacs("kr2.txt");

Console.WriteLine("Otos feladat:");
Console.WriteLine($"Elso keresztrejtveny: {keresztrejtveny1.sorokDb} x {keresztrejtveny1.oszlopDb}");

Console.WriteLine($"Masodik keresztrejtveny: {keresztrejtveny2.sorokDb} x {keresztrejtveny2.oszlopDb}");

Console.WriteLine("Hatos feladat: ");
keresztrejtveny1.KiirRacs();

Console.WriteLine();
keresztrejtveny2.KiirRacs();

Console.WriteLine("Hetes feladat: ");
Console.WriteLine($"Elso keresztrejtveny: {keresztrejtveny1.LegHosszabbFuggolegeSzo()}");
Console.WriteLine($"Masodik keresztrejtveny: {keresztrejtveny2.LegHosszabbFuggolegeSzo()}");

Console.WriteLine("Nyolcadik feladat: ");
Console.Write("Elso keresztrejtveny: ");
keresztrejtveny1.VizszintesSzavakOsszefoglalasa();
Console.Write("Masodik keresztrejtveny: ");
keresztrejtveny2.VizszintesSzavakOsszefoglalasa();

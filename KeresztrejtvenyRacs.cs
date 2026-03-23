using System.Runtime.InteropServices;

public class KeresztrejtvenyRacs
{
    public string Nev;
    public List<string> Adatsorok;
    public int sorokDb;
    public int oszlopDb;

    public char[,] Racs;
    public int[,] Sorszamok;

    public KeresztrejtvenyRacs(string nev){
        Nev = nev;
        Adatsorok = new List<string>();
        beolvasAdatsorok(nev);

        sorokDb = Adatsorok.Count;
        oszlopDb = Adatsorok[0].Length;

        Racs = new char [sorokDb+2, oszlopDb+2];
        Sorszamok = new int [sorokDb+2, oszlopDb+2];

        feltoltRacs();
    }
    private void beolvasAdatsorok(string fajlNev){
        foreach (var sor in File.ReadAllLines(fajlNev))
        {
            Adatsorok.Add(sor);
        }
    }

    private void feltoltRacs(){
        for (int i = 0; i < sorokDb; i++)
        {
            for (int j = 0; j < oszlopDb; j++)
            {
                Racs[i+1,j+1] = Adatsorok[i][j];
            }
        }
    }

    public void KiirRacs()
    {
        for (int i = 0; i < sorokDb + 2; i++)
        {
            for (int j = 0; j < oszlopDb + 2; j++)
            {
                if (Racs[i, j] == '#')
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
    }

    public int LegHosszabbFuggolegeSzo()
    {
        int maxHossz = 0;
        
        for (int j = 1; j < oszlopDb + 1; j++)
        {
            int aktualisHossz = 0;
            
            for (int i = 1; i < sorokDb + 2; i++)
            {
                if (i < sorokDb + 1 && Racs[i, j] != '#')
                {
                    aktualisHossz++;
                }
                else
                {
                    if (aktualisHossz > maxHossz)
                    {
                        maxHossz = aktualisHossz;
                    }
                    aktualisHossz = 0;
                }
            }
        }
        
        return maxHossz;
    }

    public void VizszintesSzavakOsszefoglalasa()
    {
        Dictionary<int, int> szavakHosszAlapjan = new Dictionary<int, int>();
        
        for (int i = 1; i < sorokDb + 1; i++)
        {
            int aktualisHossz = 0;
            
            for (int j = 1; j < oszlopDb + 2; j++)
            {
                if (j < oszlopDb + 1 && Racs[i, j] != '#')
                {
                    aktualisHossz++;
                }
                else
                {
                    if (aktualisHossz > 0)
                    {
                        if (!szavakHosszAlapjan.ContainsKey(aktualisHossz))
                        {
                            szavakHosszAlapjan[aktualisHossz] = 0;
                        }
                        szavakHosszAlapjan[aktualisHossz]++;
                    }
                    aktualisHossz = 0;
                }
            }
        }
        
        foreach (var hossz in szavakHosszAlapjan.Keys.OrderBy(x => x))
        {
            Console.Write($"{hossz} betus: {szavakHosszAlapjan[hossz]}");
            if (hossz != szavakHosszAlapjan.Keys.Max())
            {
                Console.Write(", ");
            }
        }
        Console.WriteLine();
    }
}
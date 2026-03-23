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
}
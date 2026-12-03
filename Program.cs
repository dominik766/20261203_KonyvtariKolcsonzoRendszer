using KonyvtariKolcsonzo;

List<Konyv> konyvek = new List<Konyv>();

if (File.Exists("konyvek.txt")){
    foreach (string sor in File.ReadAllLines("konyvek.txt")){
        konyvek.Add(new Konyv(sor));
    }
} else Console.WriteLine("[hiba] forrásfájl nem található");
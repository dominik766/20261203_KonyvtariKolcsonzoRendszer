using KonyvtariKolcsonzo;

List<Konyv> konyvek = new List<Konyv>();

if (File.Exists("konyvek.txt"))
{
    Console.WriteLine("--- könyvtári kínálat ---");

    foreach (string sor in File.ReadAllLines("konyvek.txt"))
    {
        if (string.IsNullOrWhiteSpace(sor)) continue;
        else 
        { 
            Konyv aktkonyv = new Konyv(sor); 
            konyvek.Add(new Konyv(sor));
            Console.WriteLine(aktkonyv);
        }
    }
} else Console.WriteLine("[hiba] forrásfájl nem található");

//linq-muveletek:
Console.WriteLine("könyvtári statisztikák: ");

//OSSZES KOLCSONZES SZAMA
int ossz = konyvek.Sum(x => x.KolcsonzesekSzama);
Console.WriteLine($"összes kölcsönzés száma: {ossz} alkalom");

//ATLAGOS OLDALSZAM
double atlag = konyvek.Average(x => x.Oldalszam);
Console.WriteLine($"átlagos oldalszám: {atlag:F1} oldal");

//LEGROVIDEBB KONYV ADATAI
//method 1
//csak a legkisebb oldalszamot kapom meg
int oldal = konyvek.Min(x => x.Oldalszam);
Console.WriteLine($"legrövidebb könyv oldalszáma: {oldal}");
//method 2
//az egesz legkisebb oldalszamu peldanyt megkapom.
Konyv oldalk = konyvek.MinBy(x => x.Oldalszam);
Console.WriteLine($"legrövidebb könyv: {oldalk.Cim} ({oldalk.Oldalszam} oldal)");

// LEGTOBBSZOR KIKOLCSONZOTT KONYV
int maxkolcsonz = konyvek.Max(x => x.KolcsonzesekSzama);
Console.WriteLine($"legtöbbször kikölcsönzött könyv: {maxkolcsonz} alkalom");

//SCI-FI MUFAJ
int db = konyvek.Count(x => x.Mufaj == "Sci-fi");
Console.WriteLine($"sci-fi könyvek száma: {db}");

// 1000 OLDALNAL TOBB KONYV
bool tobbmintezer = konyvek.Any(x => x.Oldalszam > 1000);
Console.WriteLine($"van e ezer oldalnál hosszabb könyv a piacon? - {(tobbmintezer ? "igen" : "nem")}");

// INTERACTIVE RESZ
Console.WriteLine($"\nolvasási idő kalkulátor");
Console.Write($"milyen műfajt keresel? ");
string keresett = Console.ReadLine();
Console.Write($"hány oldalt olvasol el egy óra alatt? ");
if(int.TryParse(Console.ReadLine(), out int oldalperora) && oldalperora > 0)
{
    bool talalat = false;
    foreach (Konyv k in konyvek)
    {
        if(k.Mufaj == keresett)
        {
            talalat = true;
            Console.WriteLine($"- {k.Szerzo}: {k.Cim} ({k.Oldalszam} oldal) -> becsült idő: {k.BecsultOlvasasiIdoPercben(oldalperora)} perc");
        }
    }
    if (talalat == false)
    {
        Console.WriteLine("nincs ilyen műfajú könyv :(");
    }
}
// SZURES - FAJLBAIRAS
List<string> kiir = new List<string>;
foreach (Konyv k in konyvek)
{
    if (k.KolcsonzesekSzama > 40)
    {
        kiir.Add(k.ToString());
    }
}
int kiirdb = kiir.Count();
if (kiirdb > 0) File.WriteAllLines("nepszeru_konyvek.txt", kiir);
Console.WriteLine($"\nsikeresen elmentve {kiirdb} db népszerű könyv a 'nepszeru_konyvek.txt' fájlba.");
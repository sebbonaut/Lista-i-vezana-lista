using Lista1;

List<Artikl> artikli = new()
{
    new("jabuke", 1.19), // artikli[0]
    new("mandarine", 0.79) // artikli[1]
};

// NE: artikli.Capacity = 1;
artikli.TrimExcess();

Console.WriteLine(artikli.Count
    + " " + artikli.Capacity);

artikli.Add(new("kivi", 1.49));
artikli.Insert(1, new("orah jezgra 500g", 4.99));

artikli.RemoveAt(0); // izbacimo prvi
artikli.Remove(new("orah jezgra 500g", 4.99));

foreach (Artikl artikl in artikli)
{
    Console.WriteLine(artikl);
}

// u artikli ostali mandarine i kivi

Kosarica kosarica = new(artikli);
foreach (Artikl artikl in kosarica)
{
    Console.WriteLine(artikl);
}

List<Artikl> novi = new()
{
    new("avokado", 0.99),
    new("donut", 0.55)
};
Kosarica nova = new(novi);
artikli.AddRange(nova);
artikli.Reverse();
Console.WriteLine("Novi sadrzaj artikala:");
foreach (var artikl in artikli)
{
    Console.WriteLine(artikl);
}

Console.WriteLine(kosarica);
Console.WriteLine(nova);

/* Console.WriteLine("Nakon uklanjanja preskupih:");
kosarica.UkloniPreskupe(1);
Console.WriteLine(kosarica); */

// budget x - ukloniti sto manje proizvoda
// tako da ukupna vrijednost kosarice bude <= x
/* Console.Write("Unesite budget: ");
double budget = Convert.ToDouble(Console.ReadLine());
kosarica.UkloniVisak(budget);
Console.WriteLine(kosarica); */

Console.WriteLine("Tri najjeftinija artikla:");
foreach (var artikl in kosarica.TriNajjeftinija)
{
    Console.WriteLine(artikl);
}

// VEZANA LISTA

LinkedList<Artikl> listaArtikala = new();
listaArtikala.AddFirst(new Artikl("ketchup", 1.99));
if (listaArtikala.First is not null)
    listaArtikala.AddAfter(listaArtikala.First,
        new Artikl("jogurt jagoda", 0.6));
listaArtikala.AddBefore(listaArtikala.First!.Next!,
    new Artikl("vocni pire", 0.89));

Console.WriteLine("Broj elemenata: " 
    + listaArtikala.Count);
Console.WriteLine("Elementi vezane liste:");
foreach(Artikl artikl in listaArtikala)
    Console.WriteLine(artikl);

Artikl a = new("jogurt jagoda", 0.6);
if(listaArtikala.Contains(a))
{
    LinkedListNode<Artikl>? cvor = listaArtikala.Find(a);
    Console.WriteLine(cvor);
    Console.WriteLine(cvor!.Value);
    listaArtikala.Remove(cvor);
    listaArtikala.AddFirst(cvor);
}
Console.WriteLine("Elementi v. liste nakon promjene:");
foreach (var artikl in listaArtikala)
{
    Console.WriteLine(artikl);
}
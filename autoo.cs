using System;
using System.Collections.Generic;

public class Auto
{
    public string Marka { get; set; }
    public string Model { get; set; }
    public int Rok { get; set; }
    public int Przebieg { get; set; }
    public int Cena { get; set; }

    public Auto(string marka, string model, int rok, int przebieg, int cena)
    {
        Marka = marka; Model = model; Rok = rok; Przebieg = przebieg; Cena = cena;
    }

    public void Prowadz() { Przebieg += 10; Console.WriteLine($"{Marka} jedzie (+10 km)."); }
    public void Zatrzymaj() { Console.WriteLine($"{Marka} zatrzymane."); }
    public void Opisz() { Console.WriteLine($"{Marka} {Model}, {Rok}r., {Przebieg} km, {Cena} zł"); }
    public void Promocja(int rabat) { Cena -= rabat; Console.WriteLine($"Nowa cena: {Cena} zł"); }
}

class Program
{
    static List<Auto> auta = new List<Auto>();

    static void Main()
    {
        while (true)
        {
            Console.WriteLine("\n1.Dodaj 2.Lista 3.Prowadź 4.Zatrzymaj 5.Promocja 0.Wyjdź");
            string w = Console.ReadLine();

            if (w == "1") DodajAuto();
            else if (w == "2") for (int i = 0; i < auta.Count; i++) { Console.Write($"{i}: "); auta[i].Opisz(); }
            else if (w == "3") auta[Wybierz()].Prowadz();
            else if (w == "4") auta[Wybierz()].Zatrzymaj();
            else if (w == "5") { int nr = Wybierz(); Console.Write("Rabat: "); auta[nr].Promocja(int.Parse(Console.ReadLine())); }
            else if (w == "0") break;
        }
    }

    static int Wybierz() { Console.Write("Nr auta: "); return int.Parse(Console.ReadLine()); }

    static void DodajAuto()
    {
        Console.Write("Marka, model, rok, przebieg, cena (po Enterze):\n");
        auta.Add(new Auto(Console.ReadLine(), Console.ReadLine(), int.Parse(Console.ReadLine()), int.Parse(Console.ReadLine()), int.Parse(Console.ReadLine())));
    }
}

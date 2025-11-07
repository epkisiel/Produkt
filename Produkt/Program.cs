public class Produkt
{
    private string nazwa;
    public string Nazwa { get { return nazwa; } set {
            if (value != null && value != "")
            {
                nazwa = value;
            }
        }
    }
    private decimal cena;
    public decimal Cena { get { return cena; } set
        {
            if (value > 0)
            {
                cena = value;
            }
        } 
    }
    private int iloscNaMagazynie;
    public int IloscNaMagazynie { get { return iloscNaMagazynie; } set
        {
            if(value >= 0)
            {
                iloscNaMagazynie = value;
            }
        } }

    public Produkt(string nazwa, decimal cena, int iloscNaMagazynie)
    {
        this.nazwa = nazwa;
        this.cena = cena;
        this.iloscNaMagazynie=iloscNaMagazynie;
    }
    public decimal ObliczCenePoRabacie(decimal procentRabatu)
    {
        if(procentRabatu >= 0 && procentRabatu <= 100)
        {
            return cena - (cena * procentRabatu / 100);
        }
        return 0;
    }
    public bool CzyDostepny()
    {
        return IloscNaMagazynie > 0;
    }
    public bool SprzedajSztuki(int ilosc)
    {
        if (iloscNaMagazynie >= ilosc)
        {
            IloscNaMagazynie -= ilosc;
            return true;
        }
        return false;
    }
}
public class Program
{
    private static void Main(string[] args)
    {
        var produkt = new Produkt("Notebook",5,100);
        Console.WriteLine(produkt.Nazwa + ", cena: "+produkt.Cena+", ilość na magazynie: "+produkt.IloscNaMagazynie);

        Console.WriteLine("Cena po rabacie: " + produkt.ObliczCenePoRabacie(10));
        if (produkt.CzyDostepny())
        {
            Console.WriteLine("Dostępny");
        }
        else
        {
            Console.WriteLine("Niedostępny");
        }

        produkt.SprzedajSztuki(30);
        Console.WriteLine("Ilość po sprzedaży: " + produkt.IloscNaMagazynie);
    }
}
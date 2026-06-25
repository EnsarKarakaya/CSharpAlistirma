public class Kitap
{
    public string Ad { get; set; }
    public string Yazar { get; set; }
    public int SayfaSayisi { get; set; }

    public Kitap(string ad, string yazar, int sayfaSayisi)
    {
        Ad = ad;
        Yazar = yazar;
        SayfaSayisi = sayfaSayisi;
    }
}
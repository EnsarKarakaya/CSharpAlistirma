public class EKitap : Kitap
{
    public string DosyaFormati { get; set; }
    public decimal DosyaBoyutuMB { get; set; }

    public EKitap(string ad, string yazar, int sayfaSayisi, string dosyaFormati, decimal dosyaBoyutuMB)
        : base(ad, yazar, sayfaSayisi)
    {
        DosyaFormati = dosyaFormati;
        DosyaBoyutuMB = dosyaBoyutuMB;
    }
}
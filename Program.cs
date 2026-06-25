int yas=27;
string ad="Muhammet Ensar Karakaya";
bool ogrenciMi=false;
Console.WriteLine("Ad: " + ad);
Console.WriteLine("Yaş: " + yas);
Console.WriteLine("Öğrenci mi: " + ogrenciMi);

var kitap1 = new Kitap("Sefiller", "Victor Hugo", 1232);
var kitap2 = new Kitap("Suç ve Ceza", "Fyodor Dostoyevski", 671);
var kitap3 = new Kitap("1984", "George Orwell", 228);
var eKitap = new EKitap("Clean Code", "Robert C. Martin", 464, "PDF", 5.8m);
var kitaplar = new List<Kitap> { kitap1, kitap2, kitap3, eKitap };

Console.WriteLine("Kitaplar:");

var uzunKitaplar = kitaplar
	.Where(kitap => kitap.SayfaSayisi > 300)
	.Select(kitap => $"{kitap.Ad} uzun kitap");

Console.WriteLine(string.Join(Environment.NewLine, uzunKitaplar));

var alfabetikKitaplar = kitaplar
	.OrderBy(kitap => kitap.Ad)
	.Select(kitap => kitap.Ad);

Console.WriteLine("Alfabetik sıralı kitaplar:");
Console.WriteLine(string.Join(Environment.NewLine, alfabetikKitaplar));

var binSayfadanFazlaVarMi = kitaplar.Any(kitap => kitap.SayfaSayisi > 1000);
Console.WriteLine($"Listede 1000 sayfadan fazla kitap var mı? {binSayfadanFazlaVarMi}");

var yazaraGoreGruplar = kitaplar.GroupBy(kitap => kitap.Yazar);

Console.WriteLine("Yazara göre kitap sayıları:");
foreach (var grup in yazaraGoreGruplar)
{
	Console.WriteLine($"{grup.Key}: {grup.Count()} kitap");
}

Console.WriteLine($"{eKitap.Ad} bir e-kitap ve formatı {eKitap.DosyaFormati}, boyutu {eKitap.DosyaBoyutuMB} MB");

await Bekle();
await PostGetir();

async Task Bekle()
{
	await Task.Delay(1000);
	Console.WriteLine("1 saniye geçti!");
}

async Task PostGetir()
{
	try
	{
		using var httpClient = new HttpClient();
		var json = await httpClient.GetStringAsync("https://jsonplaceholder.typicode.com/posts/1x");
		Console.WriteLine(json);
	}
	catch (HttpRequestException)
	{
		Console.WriteLine("Veri çekilemedi. URL yanlış olabilir veya internet bağlantısı yok.");
	}
}


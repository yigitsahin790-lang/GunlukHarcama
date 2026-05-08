namespace HarcamaTakip.Models;

public class Harcama
{
    public int HarcamaID { get; set; }
    public string HarcamaAdi { get; set; } = string.Empty;
    public decimal Tutar { get; set; }
    public DateTime Tarih { get; set; }
    public int? KategoriID { get; set; }
    public string? Aciklama { get; set; }
    public string? OdemeYontemi { get; set; }
    public DateTime OlusturmaTarihi { get; set; }
    public string? KategoriAdi { get; set; }
}

public class Kategori
{
    public int KategoriID { get; set; }
    public string KategoriAdi { get; set; } = string.Empty;
    public string? Aciklama { get; set; }
}

public class HarcamaRaporu
{
    public string KategoriAdi { get; set; } = string.Empty;
    public decimal ToplamTutar { get; set; }
    public int HarcamaSayisi { get; set; }
}

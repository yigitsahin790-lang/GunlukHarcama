using Dapper;
using HarcamaTakip.Classes;
using HarcamaTakip.Models;

namespace HarcamaTakip.Repositories;

public class HarcamaRepository
{
    public List<Harcama> GetAll()
    {
        using var conn = DatabaseConnection.GetConnection();
        string query = @"
            SELECT h.*, k.KategoriAdi 
            FROM Harcamalar h 
            LEFT JOIN Kategoriler k ON h.KategoriID = k.KategoriID 
            ORDER BY h.Tarih DESC";
        return conn.Query<Harcama>(query).ToList();
    }

    public List<Harcama> GetByDateRange(DateTime baslangic, DateTime bitis)
    {
        using var conn = DatabaseConnection.GetConnection();
        string query = @"
            SELECT h.*, k.KategoriAdi 
            FROM Harcamalar h 
            LEFT JOIN Kategoriler k ON h.KategoriID = k.KategoriID 
            WHERE h.Tarih BETWEEN @Baslangic AND @Bitis
            ORDER BY h.Tarih DESC";
        return conn.Query<Harcama>(query, new { Baslangic = baslangic, Bitis = bitis }).ToList();
    }

    public Harcama? GetById(int id)
    {
        using var conn = DatabaseConnection.GetConnection();
        string query = @"
            SELECT h.*, k.KategoriAdi 
            FROM Harcamalar h 
            LEFT JOIN Kategoriler k ON h.KategoriID = k.KategoriID 
            WHERE h.HarcamaID = @Id";
        return conn.QueryFirstOrDefault<Harcama>(query, new { Id = id });
    }

    public int Add(Harcama harcama)
    {
        using var conn = DatabaseConnection.GetConnection();
        string query = @"
            INSERT INTO Harcamalar (HarcamaAdi, Tutar, Tarih, KategoriID, Aciklama, OdemeYontemi)
            VALUES (@HarcamaAdi, @Tutar, @Tarih, @KategoriID, @Aciklama, @OdemeYontemi);
            SELECT CAST(SCOPE_IDENTITY() as int)";
        return conn.ExecuteScalar<int>(query, harcama);
    }

    public void Update(Harcama harcama)
    {
        using var conn = DatabaseConnection.GetConnection();
        string query = @"
            UPDATE Harcamalar 
            SET HarcamaAdi = @HarcamaAdi, 
                Tutar = @Tutar, 
                Tarih = @Tarih, 
                KategoriID = @KategoriID, 
                Aciklama = @Aciklama, 
                OdemeYontemi = @OdemeYontemi
            WHERE HarcamaID = @HarcamaID";
        conn.Execute(query, harcama);
    }

    public void Delete(int id)
    {
        using var conn = DatabaseConnection.GetConnection();
        string query = "DELETE FROM Harcamalar WHERE HarcamaID = @Id";
        conn.Execute(query, new { Id = id });
    }

    public decimal GetToplamHarcama(DateTime? baslangic = null, DateTime? bitis = null)
    {
        using var conn = DatabaseConnection.GetConnection();
        string query;
        
        if (baslangic.HasValue && bitis.HasValue)
        {
            query = "SELECT ISNULL(SUM(Tutar), 0) FROM Harcamalar WHERE Tarih BETWEEN @Baslangic AND @Bitis";
            return conn.ExecuteScalar<decimal>(query, new { Baslangic = baslangic, Bitis = bitis });
        }
        else
        {
            query = "SELECT ISNULL(SUM(Tutar), 0) FROM Harcamalar";
            return conn.ExecuteScalar<decimal>(query);
        }
    }

    public List<HarcamaRaporu> GetKategoriRaporu(DateTime? baslangic = null, DateTime? bitis = null)
    {
        using var conn = DatabaseConnection.GetConnection();
        string query;
        
        if (baslangic.HasValue && bitis.HasValue)
        {
            query = @"
                SELECT k.KategoriAdi, 
                       ISNULL(SUM(h.Tutar), 0) as ToplamTutar, 
                       COUNT(h.HarcamaID) as HarcamaSayisi
                FROM Kategoriler k
                LEFT JOIN Harcamalar h ON k.KategoriID = h.KategoriID 
                    AND h.Tarih BETWEEN @Baslangic AND @Bitis
                GROUP BY k.KategoriAdi
                ORDER BY ToplamTutar DESC";
            return conn.Query<HarcamaRaporu>(query, new { Baslangic = baslangic, Bitis = bitis }).ToList();
        }
        else
        {
            query = @"
                SELECT k.KategoriAdi, 
                       ISNULL(SUM(h.Tutar), 0) as ToplamTutar, 
                       COUNT(h.HarcamaID) as HarcamaSayisi
                FROM Kategoriler k
                LEFT JOIN Harcamalar h ON k.KategoriID = h.KategoriID
                GROUP BY k.KategoriAdi
                ORDER BY ToplamTutar DESC";
            return conn.Query<HarcamaRaporu>(query).ToList();
        }
    }
}

public class KategoriRepository
{
    public List<Kategori> GetAll()
    {
        using var conn = DatabaseConnection.GetConnection();
        string query = "SELECT * FROM Kategoriler ORDER BY KategoriAdi";
        return conn.Query<Kategori>(query).ToList();
    }

    public Kategori? GetById(int id)
    {
        using var conn = DatabaseConnection.GetConnection();
        string query = "SELECT * FROM Kategoriler WHERE KategoriID = @Id";
        return conn.QueryFirstOrDefault<Kategori>(query, new { Id = id });
    }
}

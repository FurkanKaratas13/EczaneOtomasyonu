# Eczane Otomasyon Sistemi

Windows Forms ve Entity Framework kullanılarak geliştirilmiş masaüstü eczane yönetim uygulaması.

---

## Özellikler

- **Dashboard** — Günlük satış, ciro, kritik stok ve SKT uyarıları
- **İlaç Yönetimi** — İlaç ekleme, düzenleme, silme, barkod ile arama
- **Kategori Yönetimi** — İlaç kategorilerini yönetme
- **Satış Ekranı** — Sepet sistemi ile satış yapma, stok otomatik düşme
- **Satış Geçmişi** — Geçmiş satışları görüntüleme ve iptal etme
- **Satış Raporu** — Tarih aralığına göre ciro ve kategori bazlı analiz
- **Stok Raporu** — Kritik stok ve stok yok uyarıları
- **SKT Raporu** — Son kullanma tarihi geçmiş veya yaklaşan ilaçlar

---
## Veritabanı Yapısı

Uygulama SQL Server LocalDB üzerinde çalışır. 4 tablodan oluşur:

```
Kategoriler          Ilaclar
──────────────       ──────────────────────
KategoriId (PK)  ◄── KategoriId (FK)
KategoriAdi          IlacId (PK)
Aciklama             IlacAdi
                     Barkod
                     Fiyat
                     StokAdedi
                     SonKullanmaTarihi

Satislar             SatisDetaylar
──────────────       ──────────────────────
SatisId (PK)     ◄── SatisId (FK)
SatisTarihi          IlacId (FK) ──► Ilaclar
ToplamTutar          DetayId (PK)
Notlar               Adet
                     BirimFiyat
```

- Bir kategorinin birden fazla ilacı olabilir
- Bir satışın birden fazla satış detayı (kalemi) olabilir
- Satış silindiğinde ilgili detaylar ve ilaç stokları otomatik geri yüklenir

---

## Kullanım

| Ekran | Ne Yapar |
|-------|----------|
| İlaç Yönetimi | İlaç ekle, düzenle, sil |
| Satış | Sepete ilaç ekle → Satışı Tamamla |
| Satış Geçmişi | Satış sil → stok otomatik geri yüklenir |
| Stok Raporu | Kritik / stok yok filtrele |
| SKT Raporu | Tarihi geçmiş veya yaklaşan ilaçları gör |

---

## Ekran Görüntüleri

### 1
![1](Proje_Screen_Shots/1.png)

### 2
![2](Proje_Screen_Shots/2.png)

### 3
![3](Proje_Screen_Shots/3.png)

### 4
![4](Proje_Screen_Shots/4.png)

### 5
![5](Proje_Screen_Shots/5.png)

### 6
![6](Proje_Screen_Shots/6.png)

### 7
![7](Proje_Screen_Shots/7.png)

### 8
![8](Proje_Screen_Shots/8.png)

### 9
![9](Proje_Screen_Shots/9.png)

### 10
![10](Proje_Screen_Shots/10.png)

---

**[Furkan Karatas] — [2023212007] **

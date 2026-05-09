using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EczaneOtomasyon
{
    [Table("Ilac")]
    public class Ilac
    {
        [Key]
        public int IlacId { get; set; }
        public string IlacAdi { get; set; }
        public string Barkod { get; set; }
        public decimal Fiyat { get; set; }
        public int StokAdedi { get; set; }
        public DateTime? SonKullanmaTarihi { get; set; }
        public int? KategoriId { get; set; }

        [ForeignKey("KategoriId")]
        public virtual Kategori Kategori { get; set; }

        public override string ToString()
        {
            return IlacAdi;
        }
    }
}
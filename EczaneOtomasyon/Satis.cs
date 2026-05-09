using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EczaneOtomasyon
{
    [Table("Satis")]
    public class Satis
    {
        [Key]
        public int SatisId { get; set; }
        public DateTime SatisTarihi { get; set; }
        public decimal ToplamTutar { get; set; }
        public string Notlar { get; set; }

        public virtual ICollection<SatisDetay> SatisDetaylar { get; set; }

        public Satis()
        {
            SatisTarihi = DateTime.Now;
            SatisDetaylar = new HashSet<SatisDetay>();
        }
    }
}
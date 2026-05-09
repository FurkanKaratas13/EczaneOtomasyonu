using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EczaneOtomasyon
{
    [Table("Kategori")]
    public class Kategori
    {
        [Key]
        public int KategoriId { get; set; }
        public string KategoriAdi { get; set; }
        public string Aciklama { get; set; }

        public virtual ICollection<Ilac> Ilaclar { get; set; }

        public Kategori()
        {
            Ilaclar = new HashSet<Ilac>();
        }

        public override string ToString()
        {
            return KategoriAdi;
        }
    }
}
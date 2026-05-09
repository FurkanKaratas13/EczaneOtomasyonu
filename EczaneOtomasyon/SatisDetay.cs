using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EczaneOtomasyon
{
    [Table("SatisDetay")]
    public class SatisDetay
    {
        [Key]
        public int DetayId { get; set; }
        public int SatisId { get; set; }
        public int IlacId { get; set; }
        public int Adet { get; set; }
        public decimal BirimFiyat { get; set; }

        [ForeignKey("SatisId")]
        public virtual Satis Satis { get; set; }

        [ForeignKey("IlacId")]
        public virtual Ilac Ilac { get; set; }
    }
}
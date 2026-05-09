using System.Data.Entity;

namespace EczaneOtomasyon
{
    public class EczaneContext : DbContext
    {
        public EczaneContext() : base("name=EczaneEntities")
        {
        }

        public DbSet<Kategori> Kategoriler { get; set; }
        public DbSet<Ilac> Ilaclar { get; set; }
        public DbSet<Satis> Satislar { get; set; }
        public DbSet<SatisDetay> SatisDetaylar { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Ilac>()
                .Property(x => x.Fiyat)
                .HasPrecision(10, 2);

            modelBuilder.Entity<SatisDetay>()
                .Property(x => x.BirimFiyat)
                .HasPrecision(10, 2);

            modelBuilder.Entity<Satis>()
                .Property(x => x.ToplamTutar)
                .HasPrecision(10, 2);
        }
    }
}
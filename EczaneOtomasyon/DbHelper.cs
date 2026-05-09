using System;
using System.Windows.Forms;

namespace EczaneOtomasyon
{
    /// <summary>
    /// Tüm DB işlemleri için merkezi yardımcı sınıf.
    /// - Her işlem kendi using bloğunda çalışır → connection sızıntısı olmaz.
    /// - Hata mesajları tek yerden yönetilir → boş catch{} bloğu kalmaz.
    /// </summary>
    public static class DbHelper
    {
        /// <summary>
        /// Yeni bir EczaneContext oluşturur.
        /// Kullanım: using (var db = DbHelper.Yeni()) { ... }
        /// </summary>
        public static EczaneContext Yeni() => new EczaneContext();

        /// <summary>
        /// Hata mesajını kullanıcıya gösterir ve isteğe bağlı olarak konsola yazar.
        /// </summary>
        public static void HataGoster(Exception ex, string baslik = "Hata")
        {
            // Gerçek uygulamada buraya dosya/log kaydı eklenebilir
            System.Diagnostics.Debug.WriteLine($"[{baslik}] {ex}");

            MessageBox.Show(
                $"{ex.Message}",
                baslik,
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            );
        }

        /// <summary>
        /// Sessiz hata — kullanıcıya mesaj göstermeden debug'a yazar.
        /// Dashboard gibi arka plan güncellemelerinde kullanılır.
        /// </summary>
        public static void HataSessiz(Exception ex, string yer = "")
        {
            System.Diagnostics.Debug.WriteLine($"[Sessiz Hata - {yer}] {ex.Message}");
        }
    }
}

using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace GlowStore
{
    /// <summary>
    /// Stored Procedure tabanlı veritabanı işlemleri için merkezi yardımcı sınıf.
    /// </summary>
    public static class DbHelper
    {
        public static string BaglantiCumlesi =>
            ConfigurationManager.ConnectionStrings["GlowStoreBaglanti"].ConnectionString;

        public static bool BaglantiTestEt(out string hataMesaji)
        {
            try
            {
                using (SqlConnection baglanti = new SqlConnection(BaglantiCumlesi))
                {
                    baglanti.Open();
                }

                hataMesaji = string.Empty;
                return true;
            }
            catch (Exception ex)
            {
                hataMesaji = ex.Message;
                return false;
            }
        }

        public static DataTable ExecuteDataTable(string spAdi, params SqlParameter[] parametreler)
        {
            DataTable dt = new DataTable();

            using (SqlConnection baglanti = new SqlConnection(BaglantiCumlesi))
            using (SqlCommand komut = new SqlCommand(spAdi, baglanti))
            {
                komut.CommandType = CommandType.StoredProcedure;
                if (parametreler != null && parametreler.Length > 0)
                {
                    komut.Parameters.AddRange(parametreler);
                }

                using (SqlDataAdapter da = new SqlDataAdapter(komut))
                {
                    da.Fill(dt);
                }
            }

            return dt;
        }

        public static int ExecuteNonQuery(string spAdi, params SqlParameter[] parametreler)
        {
            using (SqlConnection baglanti = new SqlConnection(BaglantiCumlesi))
            using (SqlCommand komut = new SqlCommand(spAdi, baglanti))
            {
                komut.CommandType = CommandType.StoredProcedure;
                if (parametreler != null && parametreler.Length > 0)
                {
                    komut.Parameters.AddRange(parametreler);
                }

                baglanti.Open();
                return komut.ExecuteNonQuery();
            }
        }

        public static object ExecuteScalar(string spAdi, params SqlParameter[] parametreler)
        {
            using (SqlConnection baglanti = new SqlConnection(BaglantiCumlesi))
            using (SqlCommand komut = new SqlCommand(spAdi, baglanti))
            {
                komut.CommandType = CommandType.StoredProcedure;
                if (parametreler != null && parametreler.Length > 0)
                {
                    komut.Parameters.AddRange(parametreler);
                }

                baglanti.Open();
                return komut.ExecuteScalar();
            }
        }

        public static string HataMesajiniFormatla(SqlException ex)
        {
            if (ex == null)
                return "Bilinmeyen bir veritabanı hatası oluştu.";

            if (ex.Number == 547)
            {
                if (!string.IsNullOrWhiteSpace(ex.Message) && ex.Message.Contains("DELETE"))
                {
                    return "Bu kayıt başka tablolarla ilişkili olduğu için silinemez.";
                }

                return "İlişkili kayıt hatası: Lütfen geçerli bir kategori, tedarikçi, müşteri veya ürün seçin.";
            }

            if (ex.Number == 2627 || ex.Number == 2601)
            {
                return "Bu benzersiz bilgi (örneğin barkod veya kategori adı) zaten kayıtlı. Lütfen farklı bir değer girin.";
            }

            return ex.Message;
        }

        public static object DbNullVeyaMetin(string deger)
        {
            return string.IsNullOrWhiteSpace(deger) ? (object)DBNull.Value : deger.Trim();
        }
    }
}

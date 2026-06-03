using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace KutuphaneOtomasyonu
{
    public partial class UyeIslemForm : Form
    {
        DatabaseHelper dbHelper = new DatabaseHelper();
        private int _gelenUyeID;

        // 1. Constructor'ı "cezaPuani" parametresini alacak şekilde güncelledik
        public UyeIslemForm(int id, string ad, string tel, int cezaPuani)
        {
            InitializeComponent();

            _gelenUyeID = id;
            txtAdSoyad.Text = ad;
            txtTelefon.Text = tel;

            // Gelen ceza puanını ekrandaki NumericUpDown aracına yazdırıyoruz
            nudCezaPuani.Value = cezaPuani;
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            using (MySqlConnection conn = dbHelper.GetConnection())
            {
                // 2. SQL UPDATE sorgusuna cezaPuani'ni da ekledik
                string query = "UPDATE Uyeler SET adSoyad = @ad, telefon = @tel, cezaPuani = @ceza WHERE uyeID = @id";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@ad", txtAdSoyad.Text);
                cmd.Parameters.AddWithValue("@tel", txtTelefon.Text);

                // NumericUpDown'daki değeri SQL'e yolluyoruz
                cmd.Parameters.AddWithValue("@ceza", (int)nudCezaPuani.Value);
                cmd.Parameters.AddWithValue("@id", _gelenUyeID);

                conn.Open();
                cmd.ExecuteNonQuery();

                MessageBox.Show("Üye bilgileri ve ceza puanı başarıyla güncellendi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            DialogResult onay = MessageBox.Show("Bu üyeyi sistemden gizlemek (arşive kaldırmak) istediğinize emin misiniz?", "Üye Gizle", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (onay == DialogResult.Yes)
            {
                using (MySqlConnection conn = dbHelper.GetConnection())
                {
                    try
                    {
                        // DELETE yerine UPDATE kullanıyoruz. Üyenin şalterini 0'a (Pasif) indiriyoruz.
                        string query = "UPDATE Uyeler SET isAktif = 0 WHERE uyeID = @id";
                        MySqlCommand cmd = new MySqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@id", _gelenUyeID);

                        conn.Open();
                        cmd.ExecuteNonQuery();

                        MessageBox.Show("Üye başarıyla arşive kaldırıldı ve listelerden gizlendi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        this.DialogResult = DialogResult.OK;
                        this.Close();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Hata: " + ex.Message, "Sistem Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
    }
}
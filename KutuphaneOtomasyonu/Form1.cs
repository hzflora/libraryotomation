using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KutuphaneOtomasyonu
{
    public partial class Form1 : Form
    {
        // Veritabanı yardımcımızı tanımlıyoruz
        DatabaseHelper dbHelper = new DatabaseHelper();

        public Form1()
        {
            InitializeComponent();
        }
        private int _secilenUyeID = 0;
        private void Form1_Load(object sender, EventArgs e)
        {
            this.MaximizeBox = true; 
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.Size = new Size(931, 276);
            UyeleriListele();
            KitaplariListele();
            AktifIslemleriListele();
            cmbRaporFiltre.SelectedIndex = 0; // Açılışta "Tüm İşlem Geçmişi" seçili gelsin
            RaporlariListele(0);
        }
        private void RaporlariListele(int filtreTipi = 0)
        {
            using (MySqlConnection conn = dbHelper.GetConnection())
            {
                // Temel SQL Sorgumuz (Tüm tabloları birleştiriyoruz)
                string query = @"
            SELECT 
                o.islemID, 
                u.adSoyad AS 'Üye Adı', 
                k.kitapAdi AS 'Kitap Adı', 
                o.verilisTarihi AS 'Veriliş', 
                o.beklenenTeslimTarihi AS 'Son Teslim', 
                o.gercekTeslimTarihi AS 'İade Edildiği Tarih',
                o.cezaTutari AS 'Ceza (TL)',
                CASE WHEN o.durum = 0 THEN '🔴 Hala Üyede' ELSE '🟢 İade Edildi' END AS 'Durum'
            FROM OduncIslemleri o
            JOIN Uyeler u ON o.uyeID = u.uyeID
            JOIN Kitaplar k ON o.kitapID = k.kitapID
            WHERE 1=1 "; // WHERE 1=1 taktiği, aşağıda dinamik filtre eklemek içindir

                // Filtreleme Şartları
                if (filtreTipi == 1) // Sadece üyede olanlar (durum = 0)
                {
                    query += " AND o.durum = 0 ";
                }
                else if (filtreTipi == 2) // Sadece cezalı olanlar (cezaTutari > 0)
                {
                    query += " AND o.cezaTutari > 0 ";
                }

                // Tarihe göre en yeniler en üstte gelsin
                query += " ORDER BY o.verilisTarihi DESC";

                try
                {
                    MySqlDataAdapter da = new MySqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvRaporlar.DataSource = dt;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Raporlar çekilirken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        private void KitaplariListele()
        {
            using (MySqlConnection conn = dbHelper.GetConnection())
            {
                // Sadece stoğu 0'dan büyük olan kitapları ComboBox'a getir
                string query = "SELECT kitapID, kitapAdi FROM Kitaplar WHERE stokAdedi > 0";
                MySqlDataAdapter da = new MySqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                cmbKitaplar.DataSource = dt;
                cmbKitaplar.DisplayMember = "kitapAdi";
                cmbKitaplar.ValueMember = "kitapID";
            }
        }

        private void AktifIslemleriListele()
        {
            using (MySqlConnection conn = dbHelper.GetConnection())
            {
                // SQL JOIN ile işlem tablosunu, üyeleri ve kitapları birleştirip sadece iade edilmemişleri (durum=0) çekiyoruz
                string query = @"
            SELECT o.islemID, u.adSoyad, k.kitapAdi, o.verilisTarihi, o.beklenenTeslimTarihi
            FROM OduncIslemleri o
            JOIN Uyeler u ON o.uyeID = u.uyeID
            JOIN Kitaplar k ON o.kitapID = k.kitapID
            WHERE o.durum = 0";

                MySqlDataAdapter da = new MySqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvIslemler.DataSource = dt;

                // Tablo başlıklarını güzelleştirelim
                if (dgvIslemler.Columns.Count > 0)
                {
                    dgvIslemler.Columns["islemID"].HeaderText = "İşlem No";
                    dgvIslemler.Columns["adSoyad"].HeaderText = "Üye Adı";
                    dgvIslemler.Columns["kitapAdi"].HeaderText = "Kitap";
                    dgvIslemler.Columns["verilisTarihi"].HeaderText = "Veriliş";
                    dgvIslemler.Columns["beklenenTeslimTarihi"].HeaderText = "Son Teslim";
                }
            }
        }
        private void UyeleriListele()
        {
            using (MySqlConnection conn = dbHelper.GetConnection())
            {
                // SQL Sorgusuna "cezaPuani" eklendi
                string query = "SELECT uyeID, adSoyad, telefon, kayitTarihi, cezaPuani FROM Uyeler WHERE isAktif = 1";
                MySqlDataAdapter da = new MySqlDataAdapter(query, conn);
                DataTable dt = new DataTable();

                try
                {
                    da.Fill(dt);
                    dgvUyeler.DataSource = dt;

                    // Başlıkları düzenle (Yeni sütunu da ekledik)
                    dgvUyeler.Columns["uyeID"].HeaderText = "No";
                    dgvUyeler.Columns["adSoyad"].HeaderText = "Ad Soyad";
                    dgvUyeler.Columns["telefon"].HeaderText = "Telefon";
                    dgvUyeler.Columns["kayitTarihi"].HeaderText = "Kayıt Tarihi";
                    dgvUyeler.Columns["cezaPuani"].HeaderText = "Ceza Puanı"; // EKLENEN SATIR

                    cmbUyeler.DataSource = dt;
                    cmbUyeler.DisplayMember = "adSoyad";
                    cmbUyeler.ValueMember = "uyeID";
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Veriler çekilirken hata oluştu: " + ex.Message);
                }
            }
        }

        private void btnUyeEkle_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtAdSoyad.Text) || string.IsNullOrWhiteSpace(txtTelefon.Text))
            {
                MessageBox.Show("Lütfen ad soyad ve telefon alanlarını doldurun!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // OOP: Yeni bir Uye nesnesi oluşturuyoruz
            Uye yeniUye = new Uye();
            yeniUye.AdSoyad = txtAdSoyad.Text;
            yeniUye.Telefon = txtTelefon.Text;

            using (MySqlConnection conn = dbHelper.GetConnection())
            {
                string query = "INSERT INTO Uyeler (adSoyad, telefon) VALUES (@ad, @tel)";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@ad", yeniUye.AdSoyad);
                cmd.Parameters.AddWithValue("@tel", yeniUye.Telefon);

                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Yeni üye başarıyla kaydedildi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Ekranı temizle ve listeyi güncelle
                    txtAdSoyad.Clear();
                    txtTelefon.Clear();
                    UyeleriListele();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Kayıt sırasında hata oluştu: " + ex.Message);
                }
            }
        }

        private void btnOduncVer_Click(object sender, EventArgs e)
        {
            if (cmbUyeler.SelectedValue == null || cmbKitaplar.SelectedValue == null)
            {
                MessageBox.Show("Lütfen bir üye ve kitap seçin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int uyeID = Convert.ToInt32(cmbUyeler.SelectedValue);
            int kitapID = Convert.ToInt32(cmbKitaplar.SelectedValue);
            int teslimGunu = (int)nudTeslimGunu.Value;

            using (MySqlConnection conn = dbHelper.GetConnection())
            {
                try
                {
                    conn.Open();

                    // -------------------------------------------------------------------------
                    // 1. GÜVENLİK DUVARI: Aynı kitap şu an bu üyede (durum=0) zaten var mı?
                    // -------------------------------------------------------------------------
                    string checkQuery = "SELECT COUNT(*) FROM OduncIslemleri WHERE uyeID = @uID AND kitapID = @kID AND durum = 0";
                    MySqlCommand cmdCheck = new MySqlCommand(checkQuery, conn);
                    cmdCheck.Parameters.AddWithValue("@uID", uyeID);
                    cmdCheck.Parameters.AddWithValue("@kID", kitapID);

                    int aktifKayitSayisi = Convert.ToInt32(cmdCheck.ExecuteScalar());

                    if (aktifKayitSayisi > 0)
                    {
                        MessageBox.Show("DİKKAT: Bu üye zaten bu kitabı almış ve henüz iade etmemiş!", "Mükerrer İşlem", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return; // İşlemi burada durdur
                    }

                    // -------------------------------------------------------------------------
                    // 2. GÜVENLİK DUVARI: Üyenin ceza puanı sınırını (Örn: 15 Puan) aşmış mı?
                    // -------------------------------------------------------------------------
                    string cezaQuery = "SELECT cezaPuani FROM Uyeler WHERE uyeID = @uID";
                    MySqlCommand cmdCeza = new MySqlCommand(cezaQuery, conn);
                    cmdCeza.Parameters.AddWithValue("@uID", uyeID);

                    int mevcutCezaPuani = Convert.ToInt32(cmdCeza.ExecuteScalar());

                    if (mevcutCezaPuani >= 15)
                    {
                        MessageBox.Show($"KARA LİSTE ENGELİ!\n\nBu üyenin {mevcutCezaPuani} ceza puanı bulunuyor (Sınır: 15 Puan). Üye kütüphane kurallarını defalarca ihlal ettiği için yeni kitap ödünç alamaz!", "Güvenlik İhlali", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                        return; // Puanı yüksekse işlemi durdur
                    }

                    // -------------------------------------------------------------------------
                    // 3. İŞLEM ONAYI: Tüm kontroller geçildi, kitabı Stored Procedure ile ver
                    // -------------------------------------------------------------------------
                    MySqlCommand cmd = new MySqlCommand("sp_KitapOduncVer", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("p_uyeID", uyeID);
                    cmd.Parameters.AddWithValue("p_kitapID", kitapID);
                    cmd.Parameters.AddWithValue("p_teslimGunu", teslimGunu);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Kitap başarıyla ödünç verildi!", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Stok düştüğü ve yeni işlem eklendiği için ekranı yenile
                    KitaplariListele();
                    AktifIslemleriListele();
                    RaporlariListele(cmbRaporFiltre.SelectedIndex);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Hata: " + ex.Message, "İşlem Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void dgvUyeler_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvUyeler.Rows[e.RowIndex];

                int id = Convert.ToInt32(row.Cells["uyeID"].Value);
                string ad = row.Cells["adSoyad"].Value.ToString();
                string tel = row.Cells["telefon"].Value.ToString();

                // YENİ EKLENEN: Tıklanan satırdaki ceza puanını çekiyoruz
                int ceza = Convert.ToInt32(row.Cells["cezaPuani"].Value);

                // Yeni forma artık 4 bilgi (id, ad, tel, ceza) gönderiyoruz
                UyeIslemForm islemEkrani = new UyeIslemForm(id, ad, tel, ceza);

                if (islemEkrani.ShowDialog() == DialogResult.OK)
                {
                    UyeleriListele();
                }
            }
        }

        private void dgvIslemler_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            var senderGrid = (DataGridView)sender;

            // Eğer başlık satırına tıklanmadıysa ve tıklanan hücre bizim "İade Al" butonumuzsa
            if (e.RowIndex >= 0 && senderGrid.Columns[e.ColumnIndex] is DataGridViewButtonColumn)
            {
                // Tıklanan satırdaki işlem ID'sini alıyoruz
                int secilenIslemID = Convert.ToInt32(dgvIslemler.Rows[e.RowIndex].Cells["islemID"].Value);
                string kitapAdi = dgvIslemler.Rows[e.RowIndex].Cells["kitapAdi"].Value.ToString();

                // Interface ile ceza tutarını çekiyoruz
                Uye uyeSistemi = new Uye();
                decimal gunlukCezaTutari = uyeSistemi.CezaHesapla(1);

                DialogResult onay = MessageBox.Show($"'{kitapAdi}' adlı kitabı iade almak istiyor musunuz?", "İade Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (onay == DialogResult.Yes)
                {
                    using (MySqlConnection conn = dbHelper.GetConnection())
                    {
                        MySqlCommand cmd = new MySqlCommand("sp_KitapIadeAl", conn);
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("p_islemID", secilenIslemID);
                        cmd.Parameters.AddWithValue("p_gunlukCeza", gunlukCezaTutari);

                        try
                        {
                            conn.Open();
                            cmd.ExecuteNonQuery();
                            MessageBox.Show("İade başarıyla alındı.", "İşlem Tamam", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            KitaplariListele();
                            AktifIslemleriListele();
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("İade sırasında hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
        }

        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tabControl1.SelectedIndex == 0)
            {
                this.MaximizeBox = false;
                this.FormBorderStyle = FormBorderStyle.FixedSingle;
                // Önce minimum boyutu küçült (Forma izin ver)
                this.MinimumSize = new Size(931, 276);
                // Sonra gerçek boyutu ata
                this.Size = new Size(931, 276);
            }
            else if (tabControl1.SelectedIndex == 1)
            {
                this.MaximizeBox = false;
                this.FormBorderStyle = FormBorderStyle.FixedSingle;
                // Önce minimum boyutu küçült (Forma izin ver)
                this.MinimumSize = new Size(1027, 276);
                // Sonra gerçek boyutu ata
                this.Size = new Size(1027, 276);
            }
            else if (tabControl1.SelectedIndex == 2)
            {
                this.MaximizeBox = true;
                this.FormBorderStyle = FormBorderStyle.Sizable;
                // Burada büyütme olduğu için sıranın çok önemi yok ama standart olsun
                this.MinimumSize = new Size(1027, 589);
                this.Size = new Size(1027, 589);
            }
        }

        private void cmbRaporFiltre_SelectedIndexChanged(object sender, EventArgs e)
        {
            RaporlariListele(cmbRaporFiltre.SelectedIndex);
        }
    }
}
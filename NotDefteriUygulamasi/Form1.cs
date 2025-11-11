using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO; // Dosya işlemleri için bu gereklidir!

namespace NotDefteriUygulamasi
{
    public partial class Form1 : Form
    {
        // Form başlatıldığında çalışan standart metot. Bu kısım değişmemeli.
        public Form1()
        {
            InitializeComponent();
        }

        // --- 1. Yeni Not İşlevi ---
        private void yeniToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // richTextBox1, tasarım ekranındaki metin kutunuzun varsayılan adıdır.
            richTextBox1.Clear();
        }

        // --- 2. Açma İşlevi ---
        private void açToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Metin Dosyası (*.txt)|*.txt|Tüm Dosyalar (*.*)|*.*";
            openFileDialog.Title = "Notu Aç";

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    richTextBox1.Text = System.IO.File.ReadAllText(openFileDialog.FileName);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Dosya açılırken bir hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // --- 3. Kaydetme İşlevi ---
        private void kaydetToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "Metin Dosyası (*.txt)|*.txt|Tüm Dosyalar (*.*)|*.*";
            saveFileDialog.Title = "Notu Kaydet";

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    System.IO.File.WriteAllText(saveFileDialog.FileName, richTextBox1.Text);
                    MessageBox.Show("Not başarıyla kaydedildi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Kaydetme sırasında bir hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // --- 4. Farklı Kaydet İşlevi ---
        // Kaydet ile aynıdır, ancak bu işlev her zaman yeni bir dosya adı seçmeyi zorlar.
        private void farklıKaydetToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Farklı kaydet de temelde kaydet kodunun aynısını çalıştırır.
            kaydetToolStripMenuItem_Click(sender, e);
        }


        // --- 5. Çıkış İşlevi ---
        private void çıkışToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit(); // Uygulamayı kapat
        }
    }
}
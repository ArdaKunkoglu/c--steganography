using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Steganografi_2
{
    public partial class Form1 : Form
    {
        private Bitmap _orijinalResim = null;
        public Form1()
        {
            InitializeComponent();
        }

        private void btnResimSecGizle_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog open = new OpenFileDialog())
            {
                open.Filter = "Resim Dosyaları (*.png; *.bmp)|*.png;*.bmp";
                if (open.ShowDialog() == DialogResult.OK)
                {
                    _orijinalResim = new Bitmap(open.FileName);
                    pictureBox1.Image = _orijinalResim;
                    pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
                }
            }
        }
        private void btnGizleVeKaydet_Click(object sender, EventArgs e)
        {
            if (_orijinalResim == null || string.IsNullOrEmpty(txtGizlenecekMesaj.Text))
            {
                MessageBox.Show("Lütfen önce bir resim seçin ve mesaj yazın.");
                return;
            }

            string mesaj = txtGizlenecekMesaj.Text + "\0"; 

            
            if (mesaj.Length * 8 > _orijinalResim.Width * _orijinalResim.Height)
            {
                MessageBox.Show("Mesaj çok uzun, bu resme sığmaz!");
                return;
            }

            Bitmap islenecek = new Bitmap(_orijinalResim);
            Bitmap sonuc = EmbedTextLSB(mesaj, islenecek);

            using (SaveFileDialog save = new SaveFileDialog())
            {
                save.Filter = "PNG Resmi|*.png";
                if (save.ShowDialog() == DialogResult.OK)
                {
                    sonuc.Save(save.FileName, ImageFormat.Png);
                    MessageBox.Show("Mesaj gizlendi ve kaydedildi!");
                }
            }
        }

        private void btnResimSecOku_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog open = new OpenFileDialog())
            {
                open.Filter = "Resim Dosyaları (*.png; *.bmp)|*.png;*.bmp";
                if (open.ShowDialog() == DialogResult.OK)
                {
                    Bitmap gizliResim = new Bitmap(open.FileName);
                    pictureBox2.Image = gizliResim;
                    pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;

                    
                    txtOkunanMesaj.Text = ExtractTextLSB(gizliResim);
                }
            }
        }
        private void btnMesajiCoz_Click(object sender, EventArgs e)
        {
            if (pictureBox2.Image == null)
            {
                MessageBox.Show("Lütfen önce bir resim seçin!");
                return;
            }

            // PictureBox'taki resmi Bitmap'e çevir ve oku
            Bitmap resim = new Bitmap(pictureBox2.Image);
            string sonuc = ExtractTextLSB(resim);

            txtOkunanMesaj.Text = sonuc;
        }



        private Bitmap EmbedTextLSB(string text, Bitmap bitmap)
        {
            int charIndex = 0;
            int bitIndex = 0;

            for (int i = 0; i < bitmap.Height; i++)
            {
                for (int j = 0; j < bitmap.Width; j++)
                {
                    if (charIndex < text.Length)
                    {
                        Color pixel = bitmap.GetPixel(j, i);
                        int charValue = text[charIndex];
                        int bit = (charValue >> bitIndex) & 1;

                        int newR = (pixel.R & 0xFE) | bit;
                        bitmap.SetPixel(j, i, Color.FromArgb(newR, pixel.G, pixel.B));

                        bitIndex++;
                        if (bitIndex > 7) { bitIndex = 0; charIndex++; }
                    }
                }
            }
            return bitmap;
        }

        private string ExtractTextLSB(Bitmap bitmap)
        {
            StringBuilder sb = new StringBuilder();
            int charValue = 0;
            int bitIndex = 0;

            for (int i = 0; i < bitmap.Height; i++)
            {
                for (int j = 0; j < bitmap.Width; j++)
                {
                    Color pixel = bitmap.GetPixel(j, i);
                    int bit = pixel.R & 1;

                    charValue |= (bit << bitIndex);
                    bitIndex++;

                    if (bitIndex == 8)
                    {
                        if (charValue == 0) return sb.ToString();
                        sb.Append((char)charValue);
                        charValue = 0;
                        bitIndex = 0;
                    }
                }
            }
            return sb.ToString();
        }
    }
}
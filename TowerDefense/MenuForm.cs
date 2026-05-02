using System;
using System.Drawing;
using System.Windows.Forms;

namespace TowerDefense
{
    public partial class MenuForm : Form
    {
        PictureBox hoveredMenuButton = null;
        public MenuForm()
        {
            InitializeComponent();
            this.Size = new Size(1172, 677);
            // Form ekranın ortasında açılsın
            this.StartPosition = FormStartPosition.CenterScreen;

            // Pencere kenarlarını sabitle (Büyütülmesin)
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            pbPlay.MouseEnter += MenuPB_MouseEnter;
            pbPlay.MouseLeave += MenuPB_MouseLeave;
            pbPlay.Paint += MenuPB_Paint;
        }

        // --- PICTUREBOX HOVER GİRİŞ ---
        private void MenuPB_MouseEnter(object sender, EventArgs e)
        {
            hoveredMenuButton = sender as PictureBox; // Hangi PB üzerinde olduğumuzu kaydet
            hoveredMenuButton.Cursor = Cursors.Hand;  // İmleci el yap
            hoveredMenuButton.Invalidate();           // Boyama (Paint) olayını tetikle
        }

        // --- PICTUREBOX HOVER ÇIKIŞ ---
        private void MenuPB_MouseLeave(object sender, EventArgs e)
        {
            PictureBox pb = sender as PictureBox;
            pb.Cursor = Cursors.Default; // İmleci normal yap
            hoveredMenuButton = null;    // Artık hiçbirinin üzerinde değiliz
            pb.Invalidate();             // Boyama olayını tetikle (Efekti silmek için)
        }
        // --- BOYAMA (EFEKT) OLAYI ---
        private void MenuPB_Paint(object sender, PaintEventArgs e)
        {
            PictureBox pb = sender as PictureBox;
            Graphics g = e.Graphics;

            // Eğer şu an boyanan kutu, farenin üzerinde olduğu kutuysa:
            if (pb == hoveredMenuButton)
            {
                // 1. Yarı saydam beyaz bir katman çiz (Parlatma efekti)
                // (50 = Şeffaflık derecesi. 0 ile 255 arası. Arttıkça daha beyaz olur)
                using (SolidBrush lightBrush = new SolidBrush(Color.FromArgb(50, 255, 255, 255)))
                {
                    g.FillRectangle(lightBrush, 0, 0, pb.Width, pb.Height);
                }

                // 2. (İsteğe bağlı) Etrafına ince beyaz bir çerçeve çiz
                using (Pen borderPen = new Pen(Color.White, 2))
                {
                    // Çerçevenin taşmaması için 1 piksel içeriden çiziyoruz
                    g.DrawRectangle(borderPen, 1, 1, pb.Width - 2, pb.Height - 2);
                }
            }
        }

        private void pbPlay_Click(object sender, EventArgs e)
        {
            // 1. Menüyü gizle
            this.Hide();

            // 2. Ana oyunu oluştur ve aç
            MainGame game = new MainGame();

            // ShowDialog: Oyun kapanana kadar kod burada bekler
            game.ShowDialog();

            // 3. Oyun kapandıktan sonra uygulamayı tamamen kapat
            this.Close();
        }

    }
}
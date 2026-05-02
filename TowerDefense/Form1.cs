using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using TowerDefense.Library.Concrete;
using TowerDefense.Library.Abstract;

namespace TowerDefense
{
    public partial class MainGame : Form
    {
        PictureBox hoveredButton = null;
        // Oyun Değişkenleri
        Timer gameTimer = new Timer();   // Oyun Döngüsü (Hareket)
        Timer spawnTimer = new Timer();  // Düşman Yaratma Sayacı

        List<Enemy> enemies = new List<Enemy>(); // Sahnedeki düşmanların Listesi
        List<Tower> towers = new List<Tower>();  // Sahnedeki kulelerin listesi

        TowerDefense.Library.Path gamePath; // Düşmanların izleyeceği yol

        // Oyuncu İstatistikleri
        int playerGold = 500;
        int playerHealth = 20;

        // Dalga ve Skor Sistemi
        int waveCount = 0;          
        int score = 0;             
        int enemiesToSpawn = 0;     
        bool isWaveActive = false; 

        // Kule Seçimi
        string selectedTowerType = "None";

        public MainGame()
        {
            InitializeComponent();
            this.FormBorderStyle = FormBorderStyle.FixedSingle;

            this.MaximizeBox = false;

            this.StartPosition = FormStartPosition.CenterScreen;

            this.Size = new Size(1798, 975);

            // Titreme (Flickering) Çözümü
            typeof(Panel).InvokeMember("DoubleBuffered",
                System.Reflection.BindingFlags.SetProperty |
                System.Reflection.BindingFlags.Instance |
                System.Reflection.BindingFlags.NonPublic,
                null, pnlGame, new object[] { true });

            // Kule Buton Efektleri
            pbArcher.MouseEnter += TowerButton_MouseEnter;
            pbArcher.MouseLeave += TowerButton_MouseLeave;

            pbCannon.MouseEnter += TowerButton_MouseEnter;
            pbCannon.MouseLeave += TowerButton_MouseLeave;

            pbMage.MouseEnter += TowerButton_MouseEnter;
            pbMage.MouseLeave += TowerButton_MouseLeave;

            pbArcher.Paint += TowerButton_Paint;
            pbCannon.Paint += TowerButton_Paint;
            pbMage.Paint += TowerButton_Paint;

            // Yol oluşturma
            gamePath = new TowerDefense.Library.Path();
            gamePath.AddPoint(0, 100);
            gamePath.AddPoint(1340, 100);
            gamePath.AddPoint(1340, 300);
            gamePath.AddPoint(450, 300);
            gamePath.AddPoint(450, 500);
            gamePath.AddPoint(1750, 500);

            // Oyun Döngüsü Ayarları
            gameTimer.Interval = 16; // 60 FPS
            gameTimer.Tick += GameTimer_Tick;

            // Düşman Yaratma Ayarları
            spawnTimer.Interval = 1500; // 1.5 saniyede bir düşman gelsin
            spawnTimer.Tick += SpawnTimer_Tick;

            // Ekranı Güncelle ve İlk Dalgayı Başlat
            UpdateUI();
            StartNextWave();

            // Sayacı başlat
            gameTimer.Start();
        }

        // Dalga Sistemi
        private void StartNextWave()
        {
            waveCount++;

            // Her dalgada artan düşman sayısı
            enemiesToSpawn = 5 + (waveCount * 2);

            isWaveActive = true;
            spawnTimer.Start(); 

            UpdateUI();
        }

        // Düşman Çizme
        private void SpawnTimer_Tick(object sender, EventArgs e)
        {
            if (enemiesToSpawn <= 0)
            {
                spawnTimer.Stop();
                return;
            }

            Enemy newEnemy;
            
            int baseGoblinHP = 50 + (waveCount * 15);
            int baseTankHP = 200 + (waveCount * 40);

            // 5. Dalga ve sonrasında BOSS gelme ihtimali (Her 10 düşmanda 1)
            if (waveCount >= 5 && enemiesToSpawn % 10 == 0)
            {
                float dynamicSpeed = Math.Min(50f, 25f + (waveCount * 2.5f)); //15f
                newEnemy = new Enemy(gamePath, speed: dynamicSpeed, health: baseTankHP * 2, reward: 100, Color.DarkViolet, size: 45f);
            }
            // 3. Dalga ve sonrasında TANK
            else if (waveCount >= 3 && enemiesToSpawn % 4 == 0)
            {
                float dynamicSpeed = Math.Min(70f, 40f + (waveCount * 3)); //30f
                newEnemy = new Enemy(gamePath, speed: dynamicSpeed, health: baseTankHP, reward: 30, Color.Blue, size: 35f);
            }
            else
            {
                float dynamicSpeed = Math.Min(100f, 70f + (waveCount * 3));

                newEnemy = new Enemy(gamePath, speed: dynamicSpeed, health: baseGoblinHP, reward: 12, Color.Red, size: 22f);
            }

            enemies.Add(newEnemy);
            enemiesToSpawn--;
        }

        //  Oyun Döngüsü (Her Karede)
        private void GameTimer_Tick(object sender, EventArgs e)
        {
            // Listeyi tersten dönerek düşmanları siliyorum
            for (int i = enemies.Count - 1; i >= 0; i--)
            {
                Enemy enemy = enemies[i];

                // Düşmanı Yürütme
                enemy.Update(0.016f); // 16ms geçti

                // Durum Kontrolleri
                if (enemy.IsDead)
                {
                    playerGold += enemy.GoldReward;
                    score += enemy.GoldReward * 5; // Altının 5 katı puan kazan
                    enemies.RemoveAt(i);
                }
                else if (enemy.ReachedEnd)
                {
                    playerHealth -= 1;
                    enemies.RemoveAt(i);

                    if (playerHealth <= 0) GameOver();
                }
            }

            if (enemies.Count == 0 && enemiesToSpawn <= 0 && isWaveActive)
            {
                isWaveActive = false;
                if (waveCount >= 10)
                {
                    gameTimer.Stop();
                    spawnTimer.Stop();
                    MessageBox.Show($"TEBRİKLER! Krallığı Savundun!\nToplam Skor: {score}", "ZAFER!");
                    this.Close();
                    return;
                }
                StartNextWave();
            }
            foreach (Tower tower in towers)
            {
                tower.Update(enemies);
            }

            UpdateUI();          
            pnlGame.Invalidate();
        }

        // Çizim İşlemleri
        private void pnlGame_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias; // Yumuşak çizim modu

            // 1. Kuleleri Çiz
            foreach (Tower tower in towers)
            {
                tower.Draw(g);
            }

            // Düşmanları Çiz (Şekil olarak)
            foreach (Enemy enemy in enemies)
            {
                enemy.Draw(g);
            }
        }

        // Kule İnşa Etme ve Yükseltme
        private void pnlGame_MouseClick(object sender, MouseEventArgs e)
        {
            foreach (Tower t in towers)
            {
                if (e.X >= t.Location.X - 25 && e.X <= t.Location.X + 25 &&
                    e.Y >= t.Location.Y - 25 && e.Y <= t.Location.Y + 25)
                {
                    if (t.Level >= 3)
                    {
                        MessageBox.Show("Bu kule zaten maksimum seviyede! (Max: 3)", "Maksimum Seviye");
                        return; 
                    }

                    // Yükseltme Onay Kutusu
                    DialogResult result = MessageBox.Show(
                        $"Kuleyi Seviye {t.Level + 1} yapmak ister misin?\n" +
                        $"Maliyet: {t.UpgradeCost} Altın\n" +
                        $"Şu anki Hasar: {t.Damage} -> Yeni: {t.Damage + 5}\n" +
                        $"Menzil Artacak, Hızlanacak.",
                        "Kule Yükseltme",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (result == DialogResult.Yes)
                    {
                        if (playerGold >= t.UpgradeCost)
                        {
                            playerGold -= t.UpgradeCost;      
                            t.Upgrade();               

                            if (t is ArcherTower)
                            {
                                if (t.Level == 2) t.Texture = Properties.Resources.ArcherTower2;
                                 else if (t.Level == 3) t.Texture = Properties.Resources.ArcherTower3;
                            }
                            else if (t is CannonTower)
                            {
                                if (t.Level == 2) t.Texture = Properties.Resources.CannonTower2;
                                else if (t.Level == 3) t.Texture = Properties.Resources.CannonTower3;
                            }
                            else if (t is MageTower)
                            {
                                if (t.Level == 2) t.Texture = Properties.Resources.MageTower2;
                                else if (t.Level == 3) t.Texture = Properties.Resources.MageTower3;
                            }

                            UpdateUI();                
                            this.Invalidate();      
                            MessageBox.Show("Kule başarıyla yükseltildi!", "Başarılı");
                        }
                        else
                        {
                            MessageBox.Show($"Yeterli altının yok! Gereken: {t.UpgradeCost}", "Yetersiz Bakiye");
                        }
                    }

                    return;
                }
            }
            if (selectedTowerType == "None") return;

            if (IsOnPath(e.X, e.Y))
            {
                MessageBox.Show("Yolun ortasına bina yapamazsın!");
                return;
            }

            int cost = 0;
            switch (selectedTowerType)
            {
                case "Archer": cost = 100; break;
                case "Cannon": cost = 250; break;
                case "Mage": cost = 200; break;
            }

            if (playerGold < cost)
            {
                MessageBox.Show("Yetersiz Altın!");
                selectedTowerType = "None";
                this.Cursor = Cursors.Default;
                return;
            }
            foreach (Tower t in towers)
            {
                // Pisagor bağıntısı: İki nokta arası mesafe < 40 ise izin verme
                if (Math.Abs(t.Location.X - e.X) < 40 && Math.Abs(t.Location.Y - e.Y) < 40)
                {
                    MessageBox.Show("Buraya inşa edemezsin, çok sıkışık!");
                    return;
                }
            }
            Tower newTower = null;

            switch (selectedTowerType)
            {
                case "Archer":
                    newTower = new ArcherTower(e.Location, Properties.Resources.ArcherTower);
                    break;
                case "Cannon":
                    newTower = new CannonTower(e.Location, Properties.Resources.CannonTower);
                    break;
                case "Mage":
                    newTower = new MageTower(e.Location, Properties.Resources.MageTower);
                    break;
            }

            if (newTower != null)
            {
                towers.Add(newTower);
                playerGold -= cost;
                selectedTowerType = "None";
                this.Cursor = Cursors.Default;
                pbArcher.Invalidate();
                pbCannon.Invalidate();
                pbMage.Invalidate();
                UpdateUI();
                pnlGame.Invalidate();
            }
        }

        // Kule Buton Seçimleri
        private void pbArcher_Click(object sender, EventArgs e) { selectedTowerType = "Archer"; this.Cursor = Cursors.Hand; pbArcher.Invalidate(); pbCannon.Invalidate(); pbMage.Invalidate(); }
        private void pbCannon_Click(object sender, EventArgs e) { selectedTowerType = "Cannon"; this.Cursor = Cursors.Hand; pbArcher.Invalidate(); pbCannon.Invalidate(); pbMage.Invalidate(); ; }
        private void pbMage_Click(object sender, EventArgs e) { selectedTowerType = "Mage"; this.Cursor = Cursors.Hand; pbArcher.Invalidate(); pbCannon.Invalidate(); pbMage.Invalidate(); }

        // Arayüz Güncelleme
        private void UpdateUI()
        {
            if (lblGold != null) lblGold.Text = playerGold.ToString();
            if (lblHealth != null) lblHealth.Text = playerHealth.ToString();
            if (lblWave != null) lblWave.Text = waveCount.ToString();
            if (lblScore != null) lblScore.Text = score.ToString();
        }

        private void GameOver()
        {
            gameTimer.Stop();
            spawnTimer.Stop();
            MessageBox.Show("OYUN BİTTİ! Toplam Skorun: " + score);
            this.Close();
        }
        // Yool Kontrol
        private bool IsOnPath(int x, int y)
        {
            float pathWidth = 60f;
            float radius = pathWidth / 2;

            for (int i = 0; i < gamePath.Waypoints.Count - 1; i++)
            {
                PointF p1 = gamePath.Waypoints[i];    
                PointF p2 = gamePath.Waypoints[i + 1]; 

                // Tıklanan noktanın bu çizgiye olan en yakın uzaklığını hesapla
                float distance = GetDistanceToLineSegment(new PointF(x, y), p1, p2);

                // Eğer uzaklık yarıçaptan küçükse, demek ki yolun üstündeyiz
                if (distance < radius)
                {
                    return true;
                }
            }
            return false;
        }

        // Matematiksel Uzaklık Hesabı (Nokta ile Çizgi Arası)
        private float GetDistanceToLineSegment(PointF p, PointF p1, PointF p2)
        {
            float l2 = (p2.X - p1.X) * (p2.X - p1.X) + (p2.Y - p1.Y) * (p2.Y - p1.Y);

            if (l2 == 0) return Dist(p, p1);

            float t = ((p.X - p1.X) * (p2.X - p1.X) + (p.Y - p1.Y) * (p2.Y - p1.Y)) / l2;

            t = Math.Max(0, Math.Min(1, t));

            PointF projection = new PointF(p1.X + t * (p2.X - p1.X), p1.Y + t * (p2.Y - p1.Y));

            return Dist(p, projection);
        }

        private float Dist(PointF p1, PointF p2)
        {
            return (float)Math.Sqrt(Math.Pow(p1.X - p2.X, 2) + Math.Pow(p1.Y - p2.Y, 2));
        }
        private void ResetButtonColors()
        {
            pbArcher.BackColor = Color.Transparent;
            pbCannon.BackColor = Color.Transparent;
            pbMage.BackColor = Color.Transparent;
        }

        private void SelectButton(PictureBox pb)
        {
            ResetButtonColors();
            pb.BackColor = Color.Gold;
        }
        // Ortak Hover Efekti
        private void TowerButton_MouseEnter(object sender, EventArgs e)
        {
            hoveredButton = sender as PictureBox;
            (sender as PictureBox).Invalidate();
        }

        // Ortak Leave Efekti
        private void TowerButton_MouseLeave(object sender, EventArgs e)
        {
            hoveredButton = null;
            (sender as PictureBox).Invalidate(); 
        }
        private void TowerButton_Paint(object sender, PaintEventArgs e)
        {
            PictureBox pb = sender as PictureBox;
            Graphics g = e.Graphics;

            // Kule Türünü Belirleme
            string myType = "";
            if (pb == pbArcher) myType = "Archer";
            else if (pb == pbCannon) myType = "Cannon";
            else if (pb == pbMage) myType = "Mage";

            // Kule Seçiliyse (Altın Efekti)
            if (selectedTowerType == myType)
            {
                using (Brush highlight = new SolidBrush(Color.FromArgb(100, 255, 215, 0))) 
                {
                    g.FillRectangle(highlight, 0, 0, pb.Width, pb.Height);
                }

                using (Pen borderPen = new Pen(Color.Gold, 5))
                {
                    g.DrawRectangle(borderPen, 2, 2, pb.Width - 4, pb.Height - 4);
                }
            }
            // İmleç Üzerindeyse (Aydınlanma Efekti)
            else if (pb == hoveredButton)
            {
                using (Brush light = new SolidBrush(Color.FromArgb(50, 255, 255, 255)))
                {
                    g.FillRectangle(light, 0, 0, pb.Width, pb.Height);
                }

                using (Pen borderPen = new Pen(Color.LightGray, 3))
                {
                    g.DrawRectangle(borderPen, 1, 1, pb.Width - 2, pb.Height - 2);
                }
            }
        }
    }
}
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq; // Sıralama için gerekli kütüphane
using TowerDefense.Library.Abstract;
using TowerDefense.Library.Concrete;

namespace TowerDefense.Library.Concrete
{
    public class MageTower : Tower
    {
        // Büyücü Özellikleri:
        // Hasar: 25 (5 Kişiye Vuruyor) 
        // Menzil: 130 
        // Fiyat: 200
        // Hız: 1.5 saniye
        public MageTower(Point location, Image texture)
            : base(location, damage: 25, range: 130, cost: 200, attackSpeed: 1.5f, texture)
        {
        }

        // Özel Hedefleme Mantığı
        // Tower.cs'deki FindTargets metodunu eziyoruz
        protected override List<Enemy> FindTargets(List<Enemy> enemies)
        {
            List<Enemy> inRangeEnemies = new List<Enemy>();

            foreach (Enemy e in enemies)
            {
                if (!e.IsAlive) continue;

                float dist = (float)Math.Sqrt(Math.Pow(e.Position.X - Location.X, 2) + Math.Pow(e.Position.Y - Location.Y, 2));

                if (dist <= Range)
                {
                    inRangeEnemies.Add(e);
                }
            }

            return inRangeEnemies
                .OrderBy(e => Math.Sqrt(Math.Pow(e.Position.X - Location.X, 2) + Math.Pow(e.Position.Y - Location.Y, 2)))
                .Take(5)
                .ToList();
        }

        protected override void Shoot(Enemy target)
        {
            Bullet b = new Bullet(Location, target, _damage, 15f, BulletType.MagicOrb);
            Bullets.Add(b);
        }

        public override void Draw(Graphics g)
        {
            if (Texture != null)
            {
                int width = 70;
                int height = 110;
                g.DrawImage(Texture, Location.X - width / 2, Location.Y - height / 2, width, height);
            }

            using (Pen p = new Pen(Color.Blue, 2) { DashStyle = System.Drawing.Drawing2D.DashStyle.Dash })
            {
                g.DrawEllipse(p, Location.X - Range, Location.Y - Range, Range * 2, Range * 2);
            }

            DrawBullets(g);
        }
        public override void Upgrade()
        {
            base.Upgrade();
            _damage += 15;
            _range += 15;
        }
    }
}
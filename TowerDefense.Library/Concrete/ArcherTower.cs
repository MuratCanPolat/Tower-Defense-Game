using System;
using System.Drawing;
using TowerDefense.Library.Abstract;

namespace TowerDefense.Library.Concrete
{
    public class ArcherTower : Tower
    {
        // Okçu: 15 Hasar, 150 Menzil, 100 Fiyat, 1.0 Hız
        public ArcherTower(Point location, Image texture)
            : base(location, 15, 150, 100, 1.0f, texture)
        {
        }

        public override void Draw(Graphics g)
        {
            if (Texture != null)
            {
                int width = 70;
                int height = 110;
                g.DrawImage(Texture,
                    Location.X - width / 2,
                    Location.Y - height / 2,
                    width,
                    height);
            }

             Pen p = new Pen(Color.White, 2) { DashStyle = System.Drawing.Drawing2D.DashStyle.Dash };
             g.DrawEllipse(p, Location.X - Range, Location.Y - Range, Range*2, Range*2);

            DrawBullets(g);
        }
        protected override void Shoot(Enemy target)
        {
            Bullet b = new Bullet(Location, target, _damage, 20f, BulletType.Arrow);
            Bullets.Add(b);
        }
        public override void Upgrade()
        {
            base.Upgrade();
            _damage += 10;
            _attackCooldown -= 0.1f;
            _range += 20;
        }
    }
}
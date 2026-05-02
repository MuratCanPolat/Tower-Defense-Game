using System;
using System.Drawing;
using TowerDefense.Library.Abstract;

namespace TowerDefense.Library.Concrete
{
    public class CannonTower : Tower
    {
        // Topçu: Yüksek Hasar (60), Kısa Menzil (110), Pahalı (250)
        public CannonTower(Point location, Image texture)
            : base(location, 60, 110, 250, 3f, texture)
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
                    width, height);
            }
            using (Pen p = new Pen(Color.Red, 2) { DashStyle = System.Drawing.Drawing2D.DashStyle.Dash })
            {
                g.DrawEllipse(p, Location.X - Range, Location.Y - Range, Range*2, Range*2);
            }
            DrawBullets(g);
        }
        public override void Upgrade()
        {
            base.Upgrade();
            _damage += 25;
            _range += 15;
        }
    }
}
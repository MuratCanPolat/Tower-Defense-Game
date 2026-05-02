using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using TowerDefense.Library.Abstract;

namespace TowerDefense.Library.Concrete
{
    public enum BulletType
    {
        Arrow,
        CannonBall,
        MagicOrb
    }

    public class Bullet
    {
        public PointF Position { get; set; }
        public Enemy Target { get; set; }
        public int Damage { get; set; }
        public float Speed { get; set; }
        public BulletType Type { get; set; }

        public bool HasHit { get; private set; } = false;

        public Bullet(PointF startPos, Enemy target, int damage, float speed, BulletType type)
        {
            Position = startPos;
            Target = target;
            Damage = damage;
            Speed = speed;
            Type = type;
        }

        // Güncelleme Metodu
        public void Update(List<Enemy> allEnemies)
        {
            if (Target == null || !Target.IsAlive)
            {
                HasHit = true;
                return;
            }

            // Mesafeyi ölçme
            float dx = Target.Position.X - Position.X;
            float dy = Target.Position.Y - Position.Y;
            float distance = (float)Math.Sqrt(dx * dx + dy * dy);

            // Vurma kontrolü
            if (distance <= Speed)
            {
                // Atılan Mermi Gülle İse Alan Hasarı
                if (Type == BulletType.CannonBall)
                {
                    int explosionRadius = 100; // Patlama Alanı (Arttırılabilir)
                    foreach (Enemy enemy in allEnemies)
                    {
                        if (!enemy.IsAlive) continue;

                        float distToExplosion = (float)Math.Sqrt(
                            Math.Pow(enemy.Position.X - Position.X, 2) +
                            Math.Pow(enemy.Position.Y - Position.Y, 2));

                        if (distToExplosion <= explosionRadius)
                        {
                            enemy.TakeDamage(Damage);
                        }
                    }
                }
                else
                {
                    // Diğer mermiler tek hedefe
                    Target.TakeDamage(Damage);
                }

                HasHit = true;
                return;
            }

            // Mermiyi ilerlet
            float nx = dx / distance;
            float ny = dy / distance;
            Position = new PointF(Position.X + nx * Speed, Position.Y + ny * Speed);
        }

        public void Draw(Graphics g)
        {
            switch (Type)
            {
                case BulletType.CannonBall:
                    g.FillEllipse(Brushes.Black, Position.X - 4, Position.Y - 4, 8, 8);
                    break;
                case BulletType.MagicOrb:
                    g.FillEllipse(Brushes.Cyan, Position.X - 3, Position.Y - 3, 6, 6);
                    using (Pen p = new Pen(Color.Blue, 1)) g.DrawEllipse(p, Position.X - 5, Position.Y - 5, 10, 10);
                    break;
                case BulletType.Arrow:
                    DrawRotatedArrow(g);
                    break;
            }
        }

        private void DrawRotatedArrow(Graphics g)
        {
            if (Target == null) return;
            float dx = Target.Position.X - Position.X;
            float dy = Target.Position.Y - Position.Y;
            float angle = (float)(Math.Atan2(dy, dx) * 180 / Math.PI);

            GraphicsState state = g.Save();
            g.TranslateTransform(Position.X, Position.Y);
            g.RotateTransform(angle);
            using (Pen p = new Pen(Color.SaddleBrown, 2)) g.DrawLine(p, -10, 0, 5, 0);
            using (Pen pHead = new Pen(Color.Gray, 2)) { g.DrawLine(pHead, 5, 0, 0, -3); g.DrawLine(pHead, 5, 0, 0, 3); }
            g.Restore(state);
        }
    }
}
using System;
using System.Drawing;
using TowerDefense.Library;

namespace TowerDefense.Library.Concrete
{
    public class Enemy
    {
        // Bir sonraki waypoint'e kalan mesafe
        public float DistanceToTarget { get; private set; } = float.MaxValue;
        public float DistanceTraveled { get; private set; } = 0;
        public float Speed { get; }
        public PointF Position { get; private set; }
        public int CurrentWaypointIndex { get; private set; } = 0;

        // Oyun Mekanikleri
        public int Health { get; private set; }
        public int MaxHealth { get; private set; }
        public int GoldReward { get; private set; }

        public Color BodyColor { get; private set; } 
        public float Size { get; private set; }

        // Durumlar
        public bool ReachedEnd { get; private set; } = false;
        public bool IsDead => Health <= 0;
        public bool IsAlive => !ReachedEnd && !IsDead;

        private readonly TowerDefense.Library.Path _path;
        private const float ArriveThreshold = 2f;

        // --- KURUCU METOT ---
        public Enemy(TowerDefense.Library.Path path, float speed, int health, int reward, Color color, float size = 20f)
        {
            if (path == null) throw new ArgumentNullException(nameof(path));
            if (path.Waypoints == null || path.Waypoints.Count == 0)
                throw new ArgumentException("Yol bulunamadı.", nameof(path));

            _path = path;
            Speed = speed;
            Health = health;
            MaxHealth = health;
            GoldReward = reward;

            BodyColor = color;
            Size = size;

            CurrentWaypointIndex = 0;
            Position = _path.Waypoints[0];

            if (_path.Waypoints.Count == 1) ReachedEnd = true;
        }

        public void TakeDamage(int damage)
        {
            if (IsDead) return;
            Health -= damage;
            if (Health < 0) Health = 0;
        }

        public void Update(float deltaSeconds)
        {
            if (!IsAlive) return;

            int targetIndex = Math.Min(CurrentWaypointIndex + 1, _path.Waypoints.Count - 1);
            PointF target = _path.Waypoints[targetIndex];

            float dx = target.X - Position.X;
            float dy = target.Y - Position.Y;
            float dist = (float)Math.Sqrt(dx * dx + dy * dy);

            DistanceToTarget = dist;

            if (dist <= ArriveThreshold)
            {
                CurrentWaypointIndex = targetIndex;
                if (CurrentWaypointIndex == _path.Waypoints.Count - 1) ReachedEnd = true;
                return;
            }

            float moveDist = Speed * deltaSeconds;


            if (moveDist >= dist)
            {
                Position = target;
                CurrentWaypointIndex = targetIndex;
                if (CurrentWaypointIndex == _path.Waypoints.Count - 1) ReachedEnd = true;
            }
            else
            {
                float nx = dx / dist;
                float ny = dy / dist;
                Position = new PointF(Position.X + nx * moveDist, Position.Y + ny * moveDist);
            }
        }

        public void Draw(Graphics g)
        {
            if (g == null || !IsAlive) return;

            // Düşmanın Gövdesini Çiz (Daire)
            using (Brush brush = new SolidBrush(BodyColor))
            {
                g.FillEllipse(brush, Position.X - Size / 2, Position.Y - Size / 2, Size, Size);
            }

            using (Pen pen = new Pen(Color.Black, 2))
            {
                g.DrawEllipse(pen, Position.X - Size / 2, Position.Y - Size / 2, Size, Size);
            }

            // Basit Can Barı
            // Eğer canı azaldıysa göster
            if (Health < MaxHealth)
            {
                float barWidth = Size + 10;
                float barHeight = 4;
                float healthPercent = (float)Health / MaxHealth;

                // Arka plan (Kırmızı/Gri)
                using (Brush bgBrush = new SolidBrush(Color.Red))
                {
                    g.FillRectangle(bgBrush, Position.X - barWidth / 2, Position.Y - Size, barWidth, barHeight);
                }

                // Kalan Can (Yeşil)
                using (Brush hpBrush = new SolidBrush(Color.LimeGreen))
                {
                    g.FillRectangle(hpBrush, Position.X - barWidth / 2, Position.Y - Size, barWidth * healthPercent, barHeight);
                }
            }
        }
    }
}
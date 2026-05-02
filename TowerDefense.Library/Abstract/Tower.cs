using System;
using System.Collections.Generic;
using System.Drawing;
using TowerDefense.Library.Concrete;
using TowerDefense.Library.Interfaces;
namespace TowerDefense.Library.Abstract
{
    public abstract class Tower : IAttackable, IUpgradable
    {
        public Point Location { get; set; }
        public Image Texture { get; set; }

        protected int _damage;
        protected int _range;
        protected float _attackCooldown;
        protected DateTime _lastAttackTime;

        public int Level { get; protected set; } = 1;
        public int UpgradeCost { get; protected set; } = 50;

        // Mermi Listesi
        public List<Bullet> Bullets { get; set; } = new List<Bullet>();
        public int Damage { get { return _damage; } }
        public int Range { get { return _range; } }



        public Tower(Point location, int damage, int range, int cost, float attackSpeed, Image texture)
        {
            Location = location;
            _damage = damage;
            _range = range;
            _attackCooldown = attackSpeed;
            Texture = texture;
            _lastAttackTime = DateTime.Now;

            UpgradeCost = cost + 20;
        }

        public virtual void Upgrade()
        {
            Level++;                 // Seviyeyi artır
            _damage += 5;            // Hasarı artır
            _range += 10;            // Menzili genişlet
            _attackCooldown *= 0.9f; // %10 hızlandır (Süreyi kısalt)

            UpgradeCost += 50;       // Sonraki seviye daha pahalı olsun
        }
        public void AttackTarget(Enemy target)
        {
            Shoot(target);
        }

        public void Update(List<Enemy> enemies)
        {
            // Mermileri Güncelle
            for (int i = Bullets.Count - 1; i >= 0; i--)
            {
                Bullets[i].Update(enemies);

                if (Bullets[i].HasHit)
                {
                    Bullets.RemoveAt(i);
                }
            }

            // Saldırı Zamanlaması
            TimeSpan timeSinceLastAttack = DateTime.Now - _lastAttackTime;
            if (timeSinceLastAttack.TotalSeconds < _attackCooldown) return;

            // Hedefleri Bulmak İçin Liste Döndürme
            // Okçu ve Topçu İçin 1 Elemanlı Liste, Büyücü İçin 5 Elemanlı Liste Gelecek.
            List<Enemy> targets = FindTargets(enemies);

            // Bulunan Her Hedefe Ateş Et
            if (targets.Count > 0)
            {
                foreach (Enemy target in targets)
                {
                    Shoot(target);
                }
                _lastAttackTime = DateTime.Now; // Bekleme süresini başlat
            }
        }

        // Varsayılan olarak (Okçu ve Topçu için) en yakın 1 düşmanı bulur ve listeye koyar.
        protected virtual List<Enemy> FindTargets(List<Enemy> enemies)
        {
            List<Enemy> result = new List<Enemy>();
            Enemy bestTarget = null;

            int bestWaypointIndex = -1;
            float minDistanceToNextPoint = float.MaxValue;

            foreach (Enemy e in enemies)
            {
                if (!e.IsAlive) continue;

                // Menzilde mi?
                float distToTower = (float)Math.Sqrt(Math.Pow(e.Position.X - Location.X, 2) + Math.Pow(e.Position.Y - Location.Y, 2));

                if (distToTower <= _range)
                {
                    // Kim Daha Önde Mantığı

                    // Kural A: Kim daha ileri bir "Waypoint"te ise o öndedir.
                    if (e.CurrentWaypointIndex > bestWaypointIndex)
                    {
                        bestTarget = e;
                        bestWaypointIndex = e.CurrentWaypointIndex;
                        minDistanceToNextPoint = e.DistanceToTarget;
                    }
                    // Kural B: Aynı virajdalarsa, kim sonraki noktaya daha yakınsa o öndedir.
                    else if (e.CurrentWaypointIndex == bestWaypointIndex)
                    {
                        if (e.DistanceToTarget < minDistanceToNextPoint)
                        {
                            bestTarget = e;
                            bestWaypointIndex = e.CurrentWaypointIndex;
                            minDistanceToNextPoint = e.DistanceToTarget;
                        }
                    }
                }
            }

            if (bestTarget != null)
            {
                result.Add(bestTarget);
            }

            return result;
        }

        protected virtual void Shoot(Enemy target)
        {
            Bullet b = new Bullet(Location, target, _damage, 15f, BulletType.CannonBall);
            Bullets.Add(b);
        }

        public abstract void Draw(Graphics g);

        protected void DrawBullets(Graphics g)
        {
            foreach (Bullet b in Bullets)
            {
                b.Draw(g);
            }
        }

    }

}
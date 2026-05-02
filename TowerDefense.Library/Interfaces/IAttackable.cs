using TowerDefense.Library.Concrete;

namespace TowerDefense.Library.Interfaces
{
    public interface IAttackable
    {
        int Damage { get; }
        int Range { get; }
        void AttackTarget(Enemy target);
    }
}
namespace TowerDefense.Library.Interfaces
{
    public interface IUpgradable
    {
        int Level { get; }
        int UpgradeCost { get; }
        void Upgrade();
    }
}
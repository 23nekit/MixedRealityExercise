using DroneFigures.EnemyLogic;

namespace DroneFigures.PlayerLogic.Components
{
    public interface IPlayerBodyListener
    {
        void OnEnemyEnter(IEnemy enemy);
    }
}
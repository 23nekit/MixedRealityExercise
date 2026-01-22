using UnityEngine;

namespace DroneFigures.EnemyLogic
{
    public class EnemyController : MonoBehaviour
    {
		[SerializeField] private float _timeToActivateEnemy;

		private float _enemyTimer;

		private void Update()
		{
			if (_enemyTimer < 0)
			{
				IEnemy enemy = EnemyPool.GetEnemyFromPool();

				if (enemy != null)
				{
					(Vector3, Quaternion) randomSpawnPoint = EnemySpawnWallManager.GetRandomSpawnPoint();

					Debug.Log("[EnemyController]: Enemy " + enemy.CurrentBodyType.ToString() + " spawned. Position: " + randomSpawnPoint.Item1 + ", rotation: " + randomSpawnPoint.Item2);

					enemy.Activate(randomSpawnPoint.Item1, randomSpawnPoint.Item2);
					_enemyTimer = _timeToActivateEnemy;
				}
			}
			else
				_enemyTimer -= Time.deltaTime;
		}
	}
}
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace DroneFigures.EnemyLogic
{
	public class EnemyPool : MonoBehaviour
	{
		private static EnemyPool _instance;

		private List<IEnemy> _allEnemiesInPool;

		private void Awake()
		{
			if (_instance == null)
				_instance = this;
			else
				Destroy(_instance);

			_allEnemiesInPool = GetComponentsInChildren<IEnemy>(true).ToList();
		}

		public static IEnemy GetEnemyFromPool()
		{
			if (_instance == null)
				return null;

			return _instance.GetObjectFromPool();
		}

		public IEnemy GetObjectFromPool()
		{
			if (_allEnemiesInPool != null)
				Debug.Log("[Enemy]: enemies in pool: " + _allEnemiesInPool.Count);

			if (_allEnemiesInPool == null || _allEnemiesInPool.Count == 0)
				return null;

			List<IEnemy> disabledEnemies = _allEnemiesInPool.Where(x => !x.IsEnabled).ToList();
			if (disabledEnemies.Count == 0)
				return null;

			return disabledEnemies[Random.Range(0, disabledEnemies.Count - 1)];
		}
	}
}
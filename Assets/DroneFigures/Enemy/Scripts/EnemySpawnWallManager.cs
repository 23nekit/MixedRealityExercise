using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace DroneFigures.EnemyLogic
{
    public class EnemySpawnWallManager : MonoBehaviour
    {
        private static EnemySpawnWallManager _instance;

		private List<IEnemySpawnWall> _enemySpawnWalls = new List<IEnemySpawnWall>();

		private void Awake()
		{
			if (_instance == null)
				_instance = this;
			else
				Destroy(this);
		}

		public static void AddNewEnemyWall(IEnemySpawnWall newWall)
		{
			if (_instance == null)
				return;

			_instance.AddEnemyWallToList(newWall);
		}

		public void AddEnemyWallToList(IEnemySpawnWall newWall)
		{
			if (newWall == null)
				return;

			if (_enemySpawnWalls == null || _enemySpawnWalls.Contains(newWall))
				return;

			_enemySpawnWalls.Add(newWall);
		}

		public static (Vector3, Quaternion) GetRandomSpawnPoint()
		{
			if (_instance == null)
				return (Vector3.zero, Quaternion.identity);

			return _instance.GetRandomSpawnPointFromWalls();
		}

		public (Vector3, Quaternion) GetRandomSpawnPointFromWalls()
		{
			if (_enemySpawnWalls != null)
				Debug.Log("[Enemy]: Count of walls: " + _enemySpawnWalls.Count);

			if (_enemySpawnWalls == null || _enemySpawnWalls.Count == 0)
				return (Vector3.zero, Quaternion.identity);

			return _enemySpawnWalls[Random.Range(0, _enemySpawnWalls.Count - 1)].GetRandomSpawnPoint();
		}
	}
}
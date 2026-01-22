using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace DroneFigures.EnemyLogic
{
	public interface IEnemySpawnWall
	{
		(Vector3, Quaternion) GetRandomSpawnPoint();
	}
}
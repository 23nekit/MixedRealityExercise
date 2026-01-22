using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;

namespace DroneFigures.EnemyLogic
{
    public class EnemySpawnWall : MonoBehaviour, IEnemySpawnWall
    {
        [SerializeField] private ARPlane _planeRef;

		[SerializeField] private float _generalOffset;

		private void Start()
		{
			EnemySpawnWallManager.AddNewEnemyWall(this);
		}

		public (Vector3, Quaternion) GetRandomSpawnPoint()
		{
			Vector2 planeSize = _planeRef.size;
			if (planeSize.x < _generalOffset * 2 || planeSize.y < _generalOffset * 2)
				return (Vector3.zero, Quaternion.identity);

			Vector3 randomSpawnVector = new Vector3(Random.Range(-planeSize.x / 2 + _generalOffset, planeSize.x / 2 - _generalOffset), _generalOffset, Random.Range(-planeSize.y / 2 + _generalOffset, planeSize.y / 2 - _generalOffset));
			randomSpawnVector = transform.position + transform.rotation * randomSpawnVector;
			return (randomSpawnVector, transform.rotation);
		}
	}
}
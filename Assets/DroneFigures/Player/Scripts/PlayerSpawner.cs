using UnityEngine;

namespace DroneFigures.PlayerLogic
{
    public class PlayerSpawner : MonoBehaviour
	{
		[SerializeField] private Player _playerPref;
		[SerializeField] private Transform _spawnPoint;

		private void Awake()
		{
			if (_playerPref == null || _spawnPoint == null)
				return;

			Instantiate(_playerPref, _spawnPoint.position, _spawnPoint.rotation, transform);
		}
	}
}
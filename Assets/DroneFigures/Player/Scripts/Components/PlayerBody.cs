using DroneFigures.EnemyLogic;
using System;
using UnityEngine;

namespace DroneFigures.PlayerLogic.Components
{
	public class PlayerBody : MonoBehaviour, IPlayerBody
	{
		[SerializeField] private Rigidbody _rigidbodyRef;
		[SerializeField] private MeshFilter _meshFilterRef;
		[SerializeField] private MeshCollider _meshColliderRef;

		private Action<IEnemy> _onEnemyEnterBody;

		public Transform BodyRef => transform;

		public Rigidbody RigidbodyRef => _rigidbodyRef;

		public MeshFilter MeshFilterRef => _meshFilterRef;

		public MeshCollider MeshColliderRef => _meshColliderRef;


		public void AddBodyListener(IPlayerBodyListener listener)
		{
			if (listener == null)
				return;

			_onEnemyEnterBody += listener.OnEnemyEnter;
		}

		public void RemoveBodyListener(IPlayerBodyListener listener)
		{
			if (listener == null)
				return;

			_onEnemyEnterBody -= listener.OnEnemyEnter;
		}

		private void OnCollisionEnter(Collision collision)
		{
			if (collision == null || collision.rigidbody == null)
				return;

			if (collision.rigidbody.TryGetComponent(out IEnemy enemy))
				_onEnemyEnterBody?.Invoke(enemy);
		}
	}
}
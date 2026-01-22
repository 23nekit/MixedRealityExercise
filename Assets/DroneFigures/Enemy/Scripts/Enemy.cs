using DroneFigures.Parts;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace DroneFigures.EnemyLogic
{
	public class Enemy : MonoBehaviour, IEnemy
	{
		[SerializeField] private BodyType _currentBodyType;

		public bool IsEnabled { get; private set; }

		public BodyType CurrentBodyType => _currentBodyType;

		public void Activate(Vector3 pos, Quaternion rot)
		{
			if (pos == Vector3.zero || rot == Quaternion.identity)
				return;

			IsEnabled = true;
			gameObject.SetActive(true);
			transform.position = pos;
			transform.rotation = rot;
		}

		public void Deactivate()
		{
			IsEnabled = false;
			gameObject.SetActive(false);
			transform.position = Vector3.zero;
			transform.rotation = Quaternion.identity;
		}
	}
}
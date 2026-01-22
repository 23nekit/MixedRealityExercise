using DroneFigures.Parts;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace DroneFigures.EnemyLogic
{
	public interface IEnemy
	{
		bool IsEnabled { get; }

		BodyType CurrentBodyType { get; }

		void Activate(Vector3 pos, Quaternion rot);

		void Deactivate();
	}
}
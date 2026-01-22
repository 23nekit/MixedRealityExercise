using DroneFigures.Parts.MovableEngine;
using UnityEngine;

namespace DroneFigures.EnemyLogic
{
    public class EnemyEngine : RigidbodyEngine
    {
		protected override void Update()
		{
			Move(transform.up);

			base.Update();
		}

		private void OnCollisionEnter(Collision collision)
		{
			if (collision == null)
				return;

			transform.rotation *= Quaternion.AngleAxis(180, transform.up);
		}
	}
}
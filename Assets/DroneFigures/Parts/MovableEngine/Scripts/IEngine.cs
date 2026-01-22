using DroneFigures.Parts.ComponentsContainer;
using UnityEngine;

namespace DroneFigures.Parts.MovableEngine
{
    public interface IEngine
    {
		void Move(Vector3 movingTrajectory);

		void Rotate(float rotationValue);
	}
}
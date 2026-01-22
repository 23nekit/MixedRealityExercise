using DroneFigures.Parts.ComponentsContainer;
using UnityEngine;

namespace DroneFigures.PlayerLogic.Components
{
	public interface IPlayerBody : IGettableComponent
	{
		Transform BodyRef { get; }

		Rigidbody RigidbodyRef { get; }

		MeshFilter MeshFilterRef { get; }

		MeshCollider MeshColliderRef { get; }

		void AddBodyListener(IPlayerBodyListener listener);

		void RemoveBodyListener(IPlayerBodyListener listener);
	}
}
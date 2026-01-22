using DroneFigures.Parts.ComponentsContainer;
using DroneFigures.Parts.MovableEngine;

namespace DroneFigures.PlayerLogic.Components
{
	public class PlayerEngine : RigidbodyEngine, IPlayerEngine, IInitable
	{
		public void InitReferences(IComponentsContainer components)
		{
			_rigidbodyRef = components?.GetGettableComponent<IPlayerBody>().RigidbodyRef;
		}
	}
}
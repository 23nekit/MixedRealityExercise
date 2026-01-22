using DroneFigures.Parts.ComponentsContainer;
using DroneFigures.Parts.MovableEngine;
using DroneFigures.PlayerLogic.Components;
using UnityEngine;
using UnityEngine.InputSystem;

namespace DroneFigures.PlayerLogic.Input
{
	public class MovementInputHandler : MonoBehaviour, IInitable
	{
		[SerializeField] private InputActionReference _moveAndStrafeRef;
		[SerializeField] private InputActionReference _rotateAndFlyRef;

		private IPlayerEngine _engineRef;

		public void InitReferences(IComponentsContainer components)
		{
			_engineRef = components?.GetGettableComponent<IPlayerEngine>();
		}

		private void Update()
		{
			ReadAndSetInput();
		}

		private void ReadAndSetInput()
		{
			if (_moveAndStrafeRef == null || _rotateAndFlyRef == null)
				return;

			Vector2 moveAndStrafeValue = _moveAndStrafeRef.action.ReadValue<Vector2>();
			Vector2 rotateAndFlyValue = _rotateAndFlyRef.action.ReadValue<Vector2>();

			Vector3 movementValue = new Vector3(moveAndStrafeValue.x, rotateAndFlyValue.y, moveAndStrafeValue.y);

			Debug.Log("[Player]: movement input: movement: " + movementValue + ", rotation" + rotateAndFlyValue.x);
			_engineRef?.Move(movementValue);
			_engineRef?.Rotate(rotateAndFlyValue.x);
		}
	}
}
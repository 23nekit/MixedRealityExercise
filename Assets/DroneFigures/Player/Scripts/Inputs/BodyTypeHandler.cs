using DroneFigures.Parts;
using DroneFigures.Parts.ComponentsContainer;
using DroneFigures.PlayerLogic.Components;
using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace DroneFigures.PlayerLogic.Input 
{
	public class BodyTypeHandler : MonoBehaviour, IInitable
	{
		[Serializable]
		public struct InputToBodyType
		{
			public InputActionReference InputRef;
			public BodyType BodyType;
		}

		[SerializeField] private InputToBodyType[] _allInputsWithBodyType;

		private IPlayerBodyTypeController _bodyTypeController;

		public void InitReferences(IComponentsContainer components)
		{
			_bodyTypeController = components?.GetGettableComponent<IPlayerBodyTypeController>();
		}

		private void Update()
		{
			ReadAndSetInput();
		}

		private void ReadAndSetInput()
		{
			foreach (var inputToType in _allInputsWithBodyType)
			{
				if (inputToType.InputRef == null)
					continue;

				if (inputToType.InputRef.action.IsPressed())
					_bodyTypeController?.SetActiveBodyType(inputToType.BodyType);
			}
		}
	}
}
using DroneFigures.EnemyLogic;
using DroneFigures.Parts.ComponentsContainer;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace DroneFigures.PlayerLogic
{
	public class Player : MonoBehaviour, IPlayer, IComponentsContainer
    {
        private IGettableComponent[] _allComponents;

		public IComponentsContainer Components => this;

		private void Awake()
		{
			_allComponents = GetComponentsInChildren<IGettableComponent>();
			var allInitables = GetComponentsInChildren<IInitable>();

			foreach (var initable in allInitables)
			{
				initable?.InitReferences(this);
			}
		}

		public T GetGettableComponent<T>() where T : IGettableComponent
        {
            return (T)_allComponents.First(x => x is T);
        }
	}
}
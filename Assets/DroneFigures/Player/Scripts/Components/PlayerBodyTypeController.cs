using DroneFigures.EnemyLogic;
using DroneFigures.Parts;
using DroneFigures.Parts.ComponentsContainer;
using System;
using System.Linq;
using UnityEngine;

namespace DroneFigures.PlayerLogic.Components
{
    [Serializable]
    public struct BodyMeshView
    {
        public Mesh BodyMesh;
        public BodyType Type;
    }

	public class PlayerBodyTypeController : MonoBehaviour, IPlayerBodyTypeController, IInitable, IPlayerBodyListener
	{
        [Space(10), SerializeField] 
        private BodyMeshView[] _allBodyMeshViews;

        private IPlayerBody _bodyRef;
        private MeshFilter _meshFilterRef => _bodyRef?.MeshFilterRef;
        private MeshCollider _meshColliderRef => _bodyRef?.MeshColliderRef;
        private Transform _bodyTRef => _bodyRef?.BodyRef;
        private Rigidbody _rigidbodyRef => _bodyRef.RigidbodyRef;

        private BodyType _currentBodyType;

        private Vector3 _startPos;
        private Quaternion _startRot;

		public void InitReferences(IComponentsContainer components)
		{
			_bodyRef = components?.GetGettableComponent<IPlayerBody>();
			_bodyRef?.AddBodyListener(this);

            SetActiveBodyType(BodyType.CUBE);

            if (_bodyTRef == null)
                return;

            _startPos = _bodyTRef.transform.position;
            _startRot = _bodyTRef.transform.rotation;
		}

		public void SetActiveBodyType(BodyType type)
		{
            if (_meshFilterRef == null || _meshColliderRef == null)
                return;

            Mesh settedMesh = GetMeshByBodyType(type);
            _meshFilterRef.mesh = settedMesh;
            _meshColliderRef.sharedMesh = settedMesh;
			_currentBodyType = type;
		}

        private Mesh GetMeshByBodyType(BodyType type)
        {
            if (_allBodyMeshViews == null)
                return null;

            return _allBodyMeshViews.FirstOrDefault(x => x.Type == type).BodyMesh;
		}

		public void OnEnemyEnter(IEnemy enemy)
		{
            if (_rigidbodyRef == null || _bodyTRef == null)
                return;

            if (enemy.CurrentBodyType == _currentBodyType)
                enemy.Deactivate();
            else
            {
                _rigidbodyRef.velocity = Vector3.zero;
                _rigidbodyRef.angularVelocity = Vector3.zero;
                _bodyTRef.position = _startPos;
                _bodyTRef.rotation = _startRot;
            }
		}

		private void OnDestroy()
		{
			_bodyRef?.RemoveBodyListener(this);
		}
	}
}
using UnityEngine;

namespace DroneFigures.Parts.MovableEngine
{
    public class RigidbodyEngine : MonoBehaviour, IEngine
    {
        [SerializeField] protected Rigidbody _rigidbodyRef;

        [Header("Settings")]
        [SerializeField] private float _movingSpeed;
        [SerializeField] private float _rotationSpeed;
        [SerializeField] private float _dragingSpeed;

        public void Move(Vector3 movingTrajectory)
        {
            if(_rigidbodyRef == null) 
                return;

            _rigidbodyRef.AddRelativeForce(movingTrajectory * _movingSpeed * Time.deltaTime, ForceMode.Force);
		}

		public void Rotate(float rotationValue)
		{
            if(_rigidbodyRef == null) 
                return;

            _rigidbodyRef.AddTorque(Vector3.up * rotationValue * _rotationSpeed * Time.deltaTime, ForceMode.Force);
		}

		protected virtual void Update()
		{
			DragRigidbody();
		}

		private void DragRigidbody()
		{
			if (_rigidbodyRef == null)
				return;

			_rigidbodyRef.velocity = Vector3.Lerp(_rigidbodyRef.velocity, Vector3.zero, _dragingSpeed * Time.deltaTime);
			_rigidbodyRef.angularVelocity = Vector3.Lerp(_rigidbodyRef.angularVelocity, Vector3.zero, _dragingSpeed * Time.deltaTime);
		}
	}
}
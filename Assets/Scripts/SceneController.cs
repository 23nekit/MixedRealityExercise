using System;
using System.Collections;
using System.Collections.Generic;
using Unity.XR.CoreUtils;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.ARFoundation;

public class SceneController : MonoBehaviour
{
	[SerializeField] private InputActionReference _togglePlanesAction;

	private ARPlaneManager _planeManager;
	private bool _isVisible;
	private int _numPlanesAddedOccurred = 0;

	private void Start()
	{
		_planeManager = GetComponent<ARPlaneManager>();

		_togglePlanesAction.action.performed += OnTogglePlanesAction;
		_planeManager.planesChanged += OnPlanesChanged;
	}

	private void OnTogglePlanesAction(InputAction.CallbackContext context)
	{
		_isVisible = !_isVisible;
		float fillAlpha = _isVisible ? 0.3f : 0.0f;
		float lineAlpha = _isVisible ? 1.0f : 0.0f;

		Debug.Log("-> OnTogglePlanesAction() - trackables.count: " + _planeManager.trackables.count);

		foreach (var plane in _planeManager.trackables)
		{
			SetPlaneAlpha(plane, fillAlpha, lineAlpha);
		}
	}

	private void SetPlaneAlpha(ARPlane plane, float fillAlpha, float lineAlpha)
	{
		var renderer = plane.GetComponentInChildren<Renderer>();
		var line = plane.GetComponentInChildren<LineRenderer>();

		if(renderer != null)
		{
			Color color = renderer.material.color;
			color.a = fillAlpha;
			renderer.material.color = color;
		}

		if (line != null)
		{
			Color startColor = line.startColor;
			Color endColor = line.endColor;

			startColor.a = lineAlpha;
			endColor.a = lineAlpha;

			line.startColor = startColor;
			line.endColor = endColor;
		}
	}

	private void OnPlanesChanged(ARPlanesChangedEventArgs args)
	{
		if (args.added.Count > 0)
		{
			_numPlanesAddedOccurred += args.added.Count;

			foreach (var plane in _planeManager.trackables)
			{
				PrintPlaneLabel(plane);
			}

			Debug.Log("-> Number of planes: " + _planeManager.trackables.count);
			Debug.Log("-> Num Planes Added Occurred:" + _numPlanesAddedOccurred);
		}
	}

	private void PrintPlaneLabel(ARPlane plane)
	{
		string label = plane.classification.ToString();
		Debug.Log($"Plane ID: {plane.trackableId}, label: {label}");
	}

	private void OnDestroy()
	{
		_togglePlanesAction.action.performed -= OnTogglePlanesAction;
		_planeManager.planesChanged -= OnPlanesChanged;
	}
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

[RequireComponent(typeof(ARPlane))]
[RequireComponent(typeof(MeshRenderer))]
public class ARPlaneColorizer : MonoBehaviour
{
	private ARPlane _plane;
	private MeshRenderer _renderer;

	private void Awake()
	{
		_plane = GetComponent<ARPlane>();
		_renderer = GetComponent<MeshRenderer>();
	}

	private void Start()
	{
		UpdatePlaneColor();
	}

	private void UpdatePlaneColor()
	{
		Color planeMatColor = Color.gray;

		switch (_plane.classification)
		{
			case PlaneClassification.Floor:
				planeMatColor = Color.green;
				break;
			case PlaneClassification.Wall:
				planeMatColor = Color.white;
				break;
			case PlaneClassification.Ceiling:
				planeMatColor = Color.red;
				break;
			case PlaneClassification.Table:
				planeMatColor = Color.yellow;
				break;
			case PlaneClassification.Seat:
				planeMatColor = Color.blue;
				break;
			case PlaneClassification.Door:
				planeMatColor = Color.magenta;
				break;
			case PlaneClassification.Window:
				planeMatColor = Color.cyan;
				break;
		}

		planeMatColor.a = 0.33f;
		_renderer.material.color = planeMatColor;
	}
}

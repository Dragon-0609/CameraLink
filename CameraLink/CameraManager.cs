using System;
using UnityEngine;

namespace CameraLink;

public class CameraManager : MonoBehaviour
{
	public static CameraManager Instance;

	private void Awake()
	{
		Instance = this;
	}

	public void Link(int cameraIndex, string selectedObjectName, Transform selectedObjectTransform)
	{
		
	}
}
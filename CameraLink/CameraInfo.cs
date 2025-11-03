using Studio;
using UnityEngine;

namespace CameraLink;

public struct CameraInfo
{
	public Transform LinkHelper;
	public Transform Transform;
	public GuideObject TransformInfo;
	public int CameraIndex;

	public CameraInfo(Transform transform, GuideObject selectedGuide, int cameraIndex)
	{
		Transform = transform;
		TransformInfo = selectedGuide;
		CameraIndex = cameraIndex;
		LinkHelper = new GameObject($"LinkHelper_{cameraIndex}").transform;
	}
}
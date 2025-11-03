using System.Collections.Generic;
using CameraLink.Sandbox;
using CameraLink.Utils;
using CameraLink.Utils.Data;
using HarmonyLib;
using MoarCamz;
using Studio;
using UnityEngine;

namespace CameraLink;

public class CameraManager : MonoBehaviour
{
	public static CameraManager Instance;

	private Studio.CameraControl Camera => Studio.Studio.Instance.cameraCtrl;

	private List<CameraInfo> _links = new();

	private static Studio.CameraControl.CameraData[] _emptyCameraData = [];

	private static Studio.CameraControl.CameraData[] SceneCameraData
	{
		get
		{
			if (Singleton<Studio.Studio>.Instance.sceneInfo == null)
				return _emptyCameraData;
			return Singleton<Studio.Studio>.Instance.sceneInfo.cameraData;
		}
	}

	private void Awake()
	{
		Instance = this;
	}

	private void Start()
	{
		Debug.Log($"Trying to Patch camera");
		Patch();
	}

	public void Patch()
	{
		Debug.Log($"Patching CameraManager");
		Harmony harmony = new Harmony(PluginInfo.PACKAGE_NAME);

		// harmony.Patch(typeof(Studio.CameraControl).GetMethod(nameof(Studio.CameraControl.Import), AccessTools.all),
			// postfix: this.GetHarmonyMethod(nameof(ImportPostfix)));
		
		// harmony.Patch(typeof(Studio.CameraControl).GetMethod("CameraUpdate", AccessTools.all),
			// postfix: this.GetHarmonyMethod(nameof(CameraUpdatePostfix)),
			// prefix: this.GetHarmonyMethod(nameof(CameraUpdatePrefix)));

		Debug.Log($"Patched CameraControl");

		
		// harmony.Patch(typeof(Studio.CameraControl).GetMethod("SetCamera", AccessTools.all),
			// this.GetHarmonyMethod(nameof(SetCameraPrefix)), this.GetHarmonyMethod(nameof(SetCameraPostfix)));
		
		/*

		harmony.Patch(typeof(Studio.CameraControl).GetMethod("TargetSet", AccessTools.all),
			this.GetHarmonyMethod(nameof(TargetSetPrefix)), this.GetHarmonyMethod(nameof(TargetSetPostfix)));

		harmony.Patch(typeof(Studio.CameraControl).GetMethod("FrontTarget", AccessTools.all),
			this.GetHarmonyMethod(nameof(FrontTargetPrefix)), this.GetHarmonyMethod(nameof(FrontTargetPostfix)));

		Debug.Log($"Patched Methods. Patching Transpiler");
		*/
		Debug.Log($"CameraManager patched");

		harmony.PatchAll();
	}

	public void Init()
	{
		// _inited = false;
		_links.Clear();

	}
	

	public void Link(int cameraIndex, string selectedObjectName, Transform selectedObjectTransform, GuideObject selectedGuide)
	{
		CameraInfo info = new CameraInfo(selectedObjectTransform, selectedGuide, cameraIndex);

		Studio.CameraControl.CameraData data = SceneCameraData[info.CameraIndex];

		SandboxCenter.Execute(new CameraUpdateSandboxData(info.LinkHelper, data), () =>
		{
			Camera.CallPrivate("CameraUpdate");
		});
		
		info.Transform.position = info.LinkHelper.position;
		info.Transform.rotation = info.LinkHelper.rotation;
		info.TransformInfo.changeAmount.pos = info.Transform.position;
		info.TransformInfo.changeAmount.rot = info.Transform.eulerAngles;

		_links.Add(info);
	}
	
	
	private void LateUpdate()
	{

		if (_links.Count == 0) return;

		Studio.CameraControl.CameraData cameraData = GetCameraData();

		foreach (CameraInfo link in _links)
		{
			Studio.CameraControl.CameraData data = SceneCameraData[link.CameraIndex];

			bool isCurrentCameraData = CompareCamData(cameraData, data);

			ReverseCameraUpdate(link.Transform, data);
			
			// data.pos = link.Transform.position;
			// data.rotate = link.Transform.rotation.eulerAngles;
			SceneCameraData[link.CameraIndex] = data;

			if (isCurrentCameraData)
			{
				cameraData.pos = data.pos;
				cameraData.rotate = data.rotate;
				cameraData.distance = data.distance;
			}
		}
	}
	
	private void ReverseCameraUpdate(Transform target, Studio.CameraControl.CameraData data)
	{
		if (Camera.transBase != null)
		{
			Quaternion localRot = Quaternion.Inverse(Camera.transBase.rotation) * target.rotation;
			data.rotate = localRot.eulerAngles;
		}
		else
		{
			data.rotate = target.rotation.eulerAngles;
		}

		data.distance.z = ((CapsuleCollider)Camera.GetPrivate("viewCollider")).height;

		if (Camera.transBase != null)
		{
			data.pos = Camera.transBase.InverseTransformPoint(
				target.position - target.rotation * data.distance
			);
		}
		else
		{
			data.pos = target.position - target.rotation * data.distance;
		}

		if (Camera.isLimitDir)
			data.distance.z = Mathf.Clamp(data.distance.z, 0.0f - Camera.limitDir, 0.0f);
		if (Camera.isLimitPos)
			data.pos = Vector3.ClampMagnitude(data.pos, Camera.limitPos);
	}
	
	private bool CompareCamData(Studio.CameraControl.CameraData first, Studio.CameraControl.CameraData second)
	{
		return (first != null || second != null) && (first == null || second != null) && (first != null || second == null) && first.pos.Equals((object) second.pos) && first.rotate.Equals((object) second.rotate) && first.distance.Equals((object) second.distance) && first.parse.Equals(second.parse);
	}
	
	private static void CameraUpdatePrefix()
	{
		if (Instance.Camera == null) return;
		Studio.CameraControl.CameraData data = GetCameraData();
		LogData(data, "new");
		Debug.Log($"vs");
		if (Singleton<Studio.Studio>.Instance.sceneInfo == null)
		{
			Debug.LogError($"Scene info was null. Skipping");
			return;
		}
		
		Studio.CameraControl.CameraData[] datas = SceneCameraData;

		for (var i = 0; i < datas.Length; i++)
		{

			LogData(datas[i], $"old [{i}]");
		}
	}

	private static void CameraUpdatePostfix()
	{
		Debug.Log($"Updated Camera: {Instance.Camera.transform.position}");
	}

	private static Studio.CameraControl.CameraData GetCameraData()
	{
		Studio.CameraControl.CameraData data =
			(Studio.CameraControl.CameraData)Instance.Camera.GetPrivate("cameraData");
		return data;
	}

	private static void LogData(Studio.CameraControl.CameraData data, string message = "Camera data")
	{
		Debug.Log($"{message}: pos: {data.pos}, rotation: {data.rotate}, distance: {data.distance}");
	}
}
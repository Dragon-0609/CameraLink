using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;
using CameraLink.Utils;
using HarmonyLib;
using UnityEngine;

namespace CameraLink.Sandbox;

[HarmonyPatch(typeof(Studio.CameraControl), "CameraUpdate")]
public class CameraUpdateTranspiler
{
	static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
	{
		var list = new List<CodeInstruction>(instructions);
		var getTransform = AccessTools.PropertyGetter(typeof(Component), "transform");
		var getCameraData = AccessTools.Field(typeof(Studio.CameraControl), "cameraData");

		for (int i = 0; i < list.Count; i++)
		{
			var inst = list[i];

			// Replace 'this.transform' getter
			if (inst.Calls(getTransform))
			{
				list[i] = new CodeInstruction(OpCodes.Call, GetMethod(nameof(GetTransform)));
			}

			// Replace 'this.cameraData' field get
			if (inst.opcode == OpCodes.Ldfld && Equals(inst.operand, getCameraData))
			{
				list[i] = new CodeInstruction(OpCodes.Call, GetMethod(nameof(GetCameraData)));
			}
		}

		return list;
	}

	public static Transform GetTransform(Component self) {
		if (SandboxCenter.IsEnabled)
		{
			CameraUpdateSandboxData data = SandboxCenter.Data<CameraUpdateSandboxData>();

			if (!data.IsEmpty)
			{
				return data.Transform;
			}
		}
		
		return self.transform;
	}

	public static object GetCameraData(Studio.CameraControl self)
	{
		if (SandboxCenter.IsEnabled)
		{
			CameraUpdateSandboxData data = SandboxCenter.Data<CameraUpdateSandboxData>();

			if (!data.IsEmpty)
			{
				return data.CameraData;
			}
		}
		
		return self.GetPrivate("cameraData");
	}
	
	static MethodInfo GetMethod(string name) => AccessTools.Method(typeof(CameraUpdateTranspiler), name);

}

public class CameraUpdateSandboxData : SandboxData
{
	public Transform Transform;
	public Studio.CameraControl.CameraData CameraData;

	public CameraUpdateSandboxData()
	{
		
	}
	
	public CameraUpdateSandboxData(Transform transform, Studio.CameraControl.CameraData cameraData)
	{
		Transform = transform;
		CameraData = cameraData;
	}
}
using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;

namespace CameraLink;

// [HarmonyPatch(typeof(Studio.CameraControl))]
public static class CameraControlTranspiler
{
	// [HarmonyTranspiler]
	// [HarmonyPatch(MethodType.Normal)]
	public static IEnumerable<CodeInstruction> TrackDataChanges(
		MethodBase __originalMethod, IEnumerable<CodeInstruction> instructions)
	{
		// yield break;
		
		var codes = new List<CodeInstruction>(instructions);
		var fieldToWatch = AccessTools.Field(typeof(Studio.CameraControl.CameraData), "cameraData");

		for (int i = 0; i < codes.Count; i++)
		{
			var instr = codes[i];
			if (instr.opcode == OpCodes.Stfld && instr.operand == fieldToWatch)
			{
				// Inject call before field write
				yield return new CodeInstruction(OpCodes.Dup); // duplicate the instance of Data
				yield return new CodeInstruction(OpCodes.Call,
					AccessTools.Method(typeof(FieldChangeLogger), nameof(FieldChangeLogger.LogChange)));
			}

			yield return instr;
		}
	}
}
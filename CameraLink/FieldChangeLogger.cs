using System.Diagnostics;

namespace CameraLink;

public class FieldChangeLogger
{
	public static void LogChange(object instance)
	{
		var trace = new StackTrace(2, true); // skip a few Harmony frames
		UnityEngine.Debug.Log($"[Harmony] Data.Pos modified!\nStack:\n{trace}");
	}
}
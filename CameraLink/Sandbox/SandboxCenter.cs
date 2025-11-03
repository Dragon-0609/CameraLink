using System;
using System.Collections.Generic;
using CameraLink.Utils;
using UnityEngine;
using static CameraLink.Utils.Data.PluginInfo;

namespace CameraLink.Sandbox;

public static class SandboxCenter
{
	private static SandboxData _empty = new();
	private static SandboxData _data;

	private static Dictionary<Type, SandboxData> _emptyDatas = new();

	private static bool _isEnabled = false;

	public static bool IsEnabled => _isEnabled;

	public static T Data<T>() where T : SandboxData
	{
		if (_isEnabled && _data is T sandData)
		{
			return sandData;
		}

		if (_emptyDatas.TryGetValue(typeof(T), out SandboxData emptyData))
		{
			return emptyData as T;
		}

		T newEmpty = Activator.CreateInstance<T>();
		newEmpty.CallPrivate("SetEmpty");
		_emptyDatas.Add(typeof(T), newEmpty);
		return newEmpty;
	}

	public static void Enable<T>(T data) where T : SandboxData
	{
		_data = data;
		_isEnabled = true;
		Debug.Log($"{PLUGIN_NAME} Sandbox enabled");
	}

	public static void Disable()
	{
		_isEnabled = false;
		Debug.Log($"{PLUGIN_NAME} Sandbox disabled");
	}

	public static void Execute<T>(T data, Action action) where T : SandboxData
	{
		Enable(data);
		try
		{
			action();
		}
		catch (Exception e)
		{
			Debug.LogError(
				$"Something went wrong inside of sandbox. Disabling sandbox. Error: {e.Message}\n{e.StackTrace}");
		}
		Disable();
	}
}
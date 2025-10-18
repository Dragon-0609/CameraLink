using BepInEx.Configuration;
using CameraLink.Utils.Data;
using KKAPI;
using UnityEngine;
using static CameraLink.Utils.Data.ConfigDescriptions;

namespace CameraLink;

public class UIManager : MonoBehaviour
{

	private bool _uiActive = false;
	private Rect _windowPosition = new(500f, 240f, 300f, 240f);
	private int _selected;


	private void Awake()
	{
		useGUILayout = true;
		DataSaver.ValidateConfig("HotKey", new KeyboardShortcut(KeyCode.C, KeyCode.LeftAlt),
			description: HotkeyDescription);
	}

	private void Update()
	{
		if (KoikatuAPI.GetCurrentGameMode() != GameMode.Studio) return;

		if (DataSaver.LoadShortcut("HotKey").IsDown())
			_uiActive = !_uiActive;
	}

	private void OnGUI()
	{
		if (!_uiActive) return;
		if (KoikatuAPI.GetCurrentGameMode() != GameMode.Studio) return;

		GUI.Window(69, _windowPosition, DrawWindow, "Camera Link");
	}

	private void DrawWindow(int id)
	{
		GUILayout.BeginVertical();
		GUILayout.BeginHorizontal();
		int num = 10;
		bool closed = GUI.Button(new Rect((float)(_windowPosition.width - (double)num - 2.0), 2f, num, num), "X");
		GUILayout.EndHorizontal();

		if (closed)
		{
			_uiActive = false;
		}
		else
		{
			string selectedName = Plugin.Instance.Selection.GetSelectedName();

			GUILayout.Label($"Current selected: {selectedName}");

			GUILayout.Space(10);

			_selected = GUILayout.SelectionGrid(_selected, ["1", "2", "3", "4", "5", "6", "7", "8", "9", "10"], 5);

			GUILayout.Label($"Selected: {_selected}");

			GUILayout.Space(15);

			if (GUILayout.Button("Link"))
			{
				LinkSelected();
			}
			
			GUI.DragWindow();
		}

		GUILayout.EndVertical();
	}

	private void LinkSelected()
	{
		Plugin.Instance.LinkSelectedObjectToCamera(_selected);
	}
}
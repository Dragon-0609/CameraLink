using BepInEx.Configuration;
using CameraLink.Utils.Data;
using KKAPI;
using KKAPI.Utilities;
using UnityEngine;
using static CameraLink.Utils.Data.ConfigDescriptions;

namespace CameraLink;

public class UIManager : MonoBehaviour
{
	public static UIManager Instance;
	
	private const int WindowID = 2025069; 
	
	private bool _uiActive = false;
	private Rect _windowPosition = new(500f, 240f, 300f, 240f);
	private int _selected;

	public int SelectedCameraIndex => _selected;


	private void Awake()
	{
		Instance = this;
		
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

		_windowPosition = GUI.Window(WindowID, _windowPosition, DrawWindow, "Camera Link");
		IMGUIUtils.EatInputInRect(_windowPosition);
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

			GUILayout.Label($"Selected: {_selected + 1}");

			GUILayout.Space(15);

			if (GUILayout.Button("Link"))
			{
				LinkSelected();
			}

		}

		GUILayout.EndVertical();
		GUI.DragWindow();
	}

	private void LinkSelected()
	{
		Plugin.Instance.LinkSelectedObjectToCamera(_selected);
	}
}
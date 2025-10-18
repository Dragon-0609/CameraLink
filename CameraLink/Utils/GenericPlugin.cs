using BepInEx;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

namespace CameraLink.Utils;

public abstract class GenericPlugin : BaseUnityPlugin
{
	public Binary Binary { get; private set; }

	public int Level { get; private set; } = -1;

	protected virtual void Awake()
	{
		SceneManager.sceneLoaded += LevelLoaded;
		switch (Application.productName)
		{
			case "Koikatsu Party":
			case "Koikatu":
			case "KoikatuVR":
				Binary = Binary.Game;
				break;
			case "CharaStudio":
				Binary = Binary.Studio;
				break;
		}
	}

	protected virtual void OnDestroy()
	{
	}

	protected virtual void LevelLoaded(int i)
	{
	}

	protected virtual void LevelLoaded(Scene scene, LoadSceneMode mode)
	{
		if (mode != LoadSceneMode.Single)
			return;
		Level = scene.buildIndex;
		LevelLoaded(scene.buildIndex);
	}

	protected virtual void Update()
	{
	}

	protected virtual void LateUpdate()
	{
	}

	protected virtual void FixedUpdate()
	{
	}

	protected virtual void OnGUI()
	{
	}
}
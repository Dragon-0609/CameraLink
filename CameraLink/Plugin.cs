using BepInEx;
using BepInEx.Logging;
using CameraLink.Utils;
using UnityEngine;
using UnityEngine.SceneManagement;
using static CameraLink.Utils.Data.PluginInfo;

namespace CameraLink;

[BepInPlugin(PACKAGE_NAME, PLUGIN_NAME, PLUGIN_VERSION)]
[BepInDependency("orange.spork.moarcamzplugin")]
public class Plugin : GenericPlugin
{
    public static Plugin Instance;
    
    internal static new ManualLogSource Logger;

    private ObjectSelection _selection;
    
    private Studio.CameraControl.CameraData[] SceneData => Singleton<Studio.Studio>.Instance.sceneInfo.cameraData;

    public ObjectSelection Selection => _selection;

    protected override void Awake()
    {
        Instance = this;
        base.Awake();
        
        Logger = base.Logger;
        Logger.LogInfo($"Plugin {PACKAGE_NAME} is loaded");

        _selection = new ObjectSelection();
        
        GameObject cameraLinkManager = new GameObject("CameraLinkManager");
        DontDestroyOnLoad(cameraLinkManager);
        cameraLinkManager.AddComponent<UIManager>();
        cameraLinkManager.AddComponent<CameraManager>();
    }

    protected override void Update()
    {
        _selection.Update();
    }

    protected override void LevelLoaded(Scene scene, LoadSceneMode mode)
    {
        Init();
        base.LevelLoaded(scene, mode);
    }

    private void Init()
    {
        _selection.Init();
        CameraManager.Instance.Init();
    }

    public void LinkSelectedObjectToCamera(int cameraIndex)
    {
        Debug.Log($"Linking camera {cameraIndex} to {Selection.GetSelectedName()}");

        CameraManager.Instance.Link(cameraIndex, Selection.GetSelectedName(), Selection.SelectedTransform,
            Selection.SelectedObject);
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();
        _selection.OnDestroy();
    }
}
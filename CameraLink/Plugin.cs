using System.Collections.Generic;
using BepInEx;
using BepInEx.Logging;
using CameraLink.Utils;
using MoarCamz;
using UnityEngine;
using static CameraLink.Utils.Data.PluginInfo;

namespace CameraLink;

[BepInPlugin(PACKAGE_NAME, PLUGIN_NAME, PLUGIN_VERSION)]
[BepInDependency("orange.spork.moarcamzplugin")]
public class Plugin : GenericPlugin
{
    public static Plugin Instance;
    
    internal static new ManualLogSource Logger;

    private ObjectSelection _selection;
    
    private MoarCamzPlugin Camz => MoarCamzPlugin.Instance;
    private List<MoarCamzData> Data => Camz.MoarCamz;
    private Studio.CameraControl.CameraData[] SceneData => Singleton<Studio.Studio>.Instance.sceneInfo.cameraData;

    public ObjectSelection Selection => _selection;

    protected override void Awake()
    {
        Instance = this;
        base.Awake();
        
        Logger = base.Logger;
        Logger.LogInfo($"Plugin {MyPluginInfo.PLUGIN_GUID} is loaded");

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

    protected override void LevelLoaded(int i)
    {
        base.LevelLoaded(i);
        
        if (i != 1)
            return;
        Init();
    }

    private void Init()
    {
        _selection.Start();
    }

    public void LinkSelectedObjectToCamera(int cameraIndex)
    {
        Debug.Log($"Linking camera {cameraIndex} to {Selection.GetSelectedName()}");

        CameraManager.Instance.Link(cameraIndex, Selection.GetSelectedName(), Selection.SelectedTransform);
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();
        _selection.OnDestroy();
    }
}
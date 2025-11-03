using System.Collections.Generic;
using System.Linq;
using CameraLink.Utils;
using CameraLink.Utils.Data;
using Studio;
using UnityEngine;
using static CameraLink.Utils.Data.ConfigDescriptions;

namespace CameraLink;

public class ObjectSelection
{
	private HashSet<TreeNodeObject> _selectedWorkspaceObjects;
	private HashSet<GuideObject> _selectedGuideObjects;
	private GuideObject _selectedWorkspaceObject;
	private GuideObject _lastSelectedWorkspaceObject;
	private Transform _selectedBone;
	private GuideObject _selectedGuideObject;

	public Transform SelectedTransform => _selectedBone;
	public GuideObject SelectedObject => _selectedGuideObject;

	private bool _inited = false;

	private List<TreeNodeObject> _treeNodes; 
	
	public void Init()
	{
		if (!_inited)
		{
			DataSaver.ValidateConfig("ShowIndex", true, DataSaver.MiscSection, ShowIndexDescription);
		}
		
		_inited = true;
		_treeNodes = (List<TreeNodeObject>) Singleton<Studio.Studio>.Instance.treeNodeCtrl.GetPrivate("m_TreeNodeObject");
		_selectedWorkspaceObjects = (HashSet<TreeNodeObject>) Singleton<Studio.Studio>.Instance.treeNodeCtrl.GetPrivate("hashSelectNode");
		_selectedGuideObjects = (HashSet<GuideObject>)Singleton<GuideObjectManager>.Instance.GetPrivate("hashSelectObject");
		Debug.Log($"Has workspace objects: {_selectedWorkspaceObjects.Count}");
	}

	public void OnDestroy()
	{
		_inited = false;
	}

	public void Update()
	{
		if (!_inited) return;
		
		TreeNodeObject key = _selectedWorkspaceObjects?.FirstOrDefault();
		if (key != null && Singleton<Studio.Studio>.Instance.dicInfo.TryGetValue(key, out ObjectCtrlInfo objectCtrlInfo))
			_selectedWorkspaceObject = objectCtrlInfo.guideObject;
		if (_selectedWorkspaceObject != _lastSelectedWorkspaceObject && _selectedWorkspaceObject != null)
		{
			_selectedBone = _selectedWorkspaceObject.transformTarget;
			_selectedGuideObject = _selectedWorkspaceObject;
		}
		_lastSelectedWorkspaceObject = _selectedWorkspaceObject;
		
	}

	public string GetSelectedName()
	{
		TreeNodeObject node = _selectedWorkspaceObjects?.FirstOrDefault();
		if (node == null) return "None";
		string hierarchy = GetParentHierarchy(node);

		string index;
		if (_inited && DataSaver.Load("ShowIndex", false))
		{
			if (node.parent == null)
				index = $" [{_treeNodes.IndexOf(node)}]";
			else
				index = $" [{node.parent.child.IndexOf(node)}]";
		}
		else
			index = "";
		return hierarchy + node.textName.Replace("¦", "").Replace("|", "") + index;
	}

	private static string GetParentHierarchy(TreeNodeObject node)
	{
		string hierarchy = "";
		
		TreeNodeObject parent = node.parent;
		while (parent != null)
		{
			hierarchy = parent.textName + "\\" + hierarchy;
			parent = parent.parent;
		}

		return hierarchy;
	}
}
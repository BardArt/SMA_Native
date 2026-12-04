using System;
using System.Collections.Generic;
using NodeEditorFramework;
using NodeEditorFramework.Utilities;
using UnityEngine;

public class RuntimeNodeEditor : MonoBehaviour
{
	public string canvasPath;

	public NodeCanvas canvas;

	private NodeEditorState state;

	public bool screenSize;

	private Rect canvasRect;

	public Rect specifiedRootRect;

	public Rect specifiedCanvasRect;

	public void Start()
	{
		if (!string.IsNullOrEmpty(canvasPath))
		{
			LoadNodeCanvas(canvasPath);
		}
		else
		{
			NewNodeCanvas();
		}
		NodeEditor.initiated = false;
		FPSCounter.Create();
	}

	public void Update()
	{
		NodeEditor.Update();
		FPSCounter.Update();
	}

	public void OnGUI()
	{
		if (!(canvas != null) || !(state != null))
		{
			return;
		}
		NodeEditor.checkInit();
		if (NodeEditor.InitiationError)
		{
			GUILayout.Label("Initiation failed! Check console for more information!");
			return;
		}
		try
		{
			if (!screenSize && specifiedRootRect.max != specifiedRootRect.min)
			{
				GUI.BeginGroup(specifiedRootRect, NodeEditorGUI.nodeSkin.box);
			}
			canvasRect = (screenSize ? new Rect(0f, 0f, Screen.width, Screen.height) : specifiedCanvasRect);
			canvasRect.width -= 200f;
			state.canvasRect = canvasRect;
			NodeEditor.DrawCanvas(canvas, state);
			SideGUI();
			if (!screenSize && specifiedRootRect.max != specifiedRootRect.min)
			{
				GUI.EndGroup();
			}
		}
		catch (Exception exception)
		{
			NewNodeCanvas();
			NodeEditor.ReInit(GUIFunction: true);
			Debug.LogError("Unloaded Canvas due to exception in Draw!");
			Debug.LogException(exception);
		}
	}

	public void SideGUI()
	{
		GUILayout.BeginArea(new Rect(canvasRect.x + state.canvasRect.width, state.canvasRect.y, 200f, state.canvasRect.height), NodeEditorGUI.nodeSkin.box);
		GUILayout.Label(new GUIContent("Node Editor (" + canvas.name + ")", "The currently opened canvas in the Node Editor"));
		screenSize = GUILayout.Toggle(screenSize, "Adapt to Screen");
		GUILayout.Label("FPS: " + FPSCounter.currentFPS);
		GUILayout.Label(new GUIContent("Node Editor (" + canvas.name + ")"), NodeEditorGUI.nodeLabelBold);
		if (GUILayout.Button(new GUIContent("New Canvas", "Loads an empty Canvas")))
		{
			NewNodeCanvas();
		}
		if (GUILayout.Button(new GUIContent("Recalculate All", "Initiates complete recalculate. Usually does not need to be triggered manually.")))
		{
			NodeEditor.RecalculateAll(canvas);
		}
		if (GUILayout.Button("Force Re-Init"))
		{
			NodeEditor.ReInit(GUIFunction: true);
		}
		NodeEditorGUI.knobSize = RTEditorGUI.IntSlider(new GUIContent("Handle Size", "The size of the Node Input/Output handles"), NodeEditorGUI.knobSize, 12, 20);
		state.zoom = RTEditorGUI.Slider(new GUIContent("Zoom", "Use the Mousewheel. Seriously."), state.zoom, 0.6f, 2f);
		GUILayout.EndArea();
	}

	public void LoadNodeCanvas(string path)
	{
		canvas = NodeEditorSaveManager.LoadNodeCanvas(path);
		if (canvas == null)
		{
			NewNodeCanvas();
			return;
		}
		List<NodeEditorState> list = NodeEditorSaveManager.LoadEditorStates(path);
		if (list.Count == 0)
		{
			state = ScriptableObject.CreateInstance<NodeEditorState>();
		}
		else
		{
			state = list.Find((NodeEditorState x) => x.name == "MainEditorState");
			if (state == null)
			{
				state = list[0];
			}
		}
		state.canvas = canvas;
		NodeEditor.RecalculateAll(canvas);
	}

	public void NewNodeCanvas()
	{
		canvas = ScriptableObject.CreateInstance<NodeCanvas>();
		state = ScriptableObject.CreateInstance<NodeEditorState>();
		state.canvas = canvas;
		state.name = "MainEditorState";
	}
}

using System;
using System.Collections.Generic;
using UnityEngine;

namespace NodeEditorFramework
{
	public class NodeEditorState : ScriptableObject
	{
		public NodeCanvas canvas;

		public NodeEditorState parentEditor;

		public bool drawing = true;

		public Node selectedNode;

		[NonSerialized]
		public Node focusedNode;

		[NonSerialized]
		public bool dragNode;

		[NonSerialized]
		public Node makeTransition;

		[NonSerialized]
		public NodeOutput connectOutput;

		public Vector2 panOffset;

		public float zoom = 1f;

		[NonSerialized]
		public bool navigate;

		[NonSerialized]
		public bool panWindow;

		[NonSerialized]
		public Rect canvasRect;

		[NonSerialized]
		public Vector2 zoomPanAdjust;

		[NonSerialized]
		public List<Rect> ignoreInput = new List<Rect>();

		public Vector2 zoomPos => canvasRect.size / 2f;
	}
}

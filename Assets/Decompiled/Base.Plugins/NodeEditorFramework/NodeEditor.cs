using System;
using System.Collections.Generic;
using NodeEditorFramework.Utilities;
using UnityEngine;

namespace NodeEditorFramework
{
	public static class NodeEditor
	{
		public class NodeEditorMenuCallback
		{
			public string message;

			public NodeCanvas canvas;

			public NodeEditorState editor;

			public Vector2 contextClickPos;

			public NodeEditorMenuCallback(string Message, NodeCanvas nodecanvas, NodeEditorState editorState)
			{
				message = Message;
				canvas = nodecanvas;
				editor = editorState;
				contextClickPos = Event.current.mousePosition;
			}
		}

		public static string editorPath = "Assets/Plugins/Node_Editor/";

		public static NodeCanvas curNodeCanvas;

		public static NodeEditorState curEditorState;

		private static bool unfocusControls;

		private static Vector2 mousePos;

		internal static Action NEUpdate = null;

		public static Action ClientRepaints;

		public static bool initiated;

		public static bool InitiationError;

		public static List<Node> workList;

		private static int calculationCount;

		public static void Update()
		{
			NEUpdate?.Invoke();
		}

		public static void RepaintClients()
		{
			if (ClientRepaints != null)
			{
				ClientRepaints();
			}
		}

		public static void checkInit()
		{
			if (!initiated && !InitiationError)
			{
				ReInit(GUIFunction: true);
			}
		}

		public static void ReInit(bool GUIFunction)
		{
			CheckEditorPath();
			ResourceManager.SetDefaultResourcePath(editorPath + "Resources/");
			if (!NodeEditorGUI.Init(GUIFunction))
			{
				InitiationError = true;
				return;
			}
			ConnectionTypes.FetchTypes();
			NodeTypes.FetchNodes();
			NodeEditorCallbacks.SetupReceivers();
			NodeEditorCallbacks.IssueOnEditorStartUp();
			GUIScaleUtility.CheckInit();
			initiated = true;
		}

		public static void CheckEditorPath()
		{
		}

		public static void DrawCanvas(NodeCanvas nodeCanvas, NodeEditorState editorState)
		{
			if (editorState.drawing)
			{
				checkInit();
				NodeEditorGUI.StartNodeGUI();
				OverlayGUI.StartOverlayGUI();
				DrawSubCanvas(nodeCanvas, editorState);
				OverlayGUI.EndOverlayGUI();
				NodeEditorGUI.EndNodeGUI();
			}
		}

		public static void DrawSubCanvas(NodeCanvas nodeCanvas, NodeEditorState editorState)
		{
			if (!editorState.drawing)
			{
				return;
			}
			NodeCanvas nodeCanvas2 = curNodeCanvas;
			NodeEditorState nodeEditorState = curEditorState;
			curNodeCanvas = nodeCanvas;
			curEditorState = editorState;
			if (Event.current.type == EventType.Repaint)
			{
				GUI.BeginClip(curEditorState.canvasRect);
				float num = (float)NodeEditorGUI.Background.width / curEditorState.zoom;
				float num2 = (float)NodeEditorGUI.Background.height / curEditorState.zoom;
				Vector2 vector = curEditorState.zoomPos + curEditorState.panOffset / curEditorState.zoom;
				vector = new Vector2(vector.x % num - num, vector.y % num2 - num2);
				int num3 = Mathf.CeilToInt((curEditorState.canvasRect.width + (num - vector.x)) / num);
				int num4 = Mathf.CeilToInt((curEditorState.canvasRect.height + (num2 - vector.y)) / num2);
				for (int i = 0; i < num3; i++)
				{
					for (int j = 0; j < num4; j++)
					{
						GUI.DrawTexture(new Rect(vector.x + (float)i * num, vector.y + (float)j * num2, num, num2), NodeEditorGUI.Background);
					}
				}
				GUI.EndClip();
			}
			InputEvents();
			if (Event.current.type != EventType.Layout)
			{
				curEditorState.ignoreInput = new List<Rect>();
			}
			Rect rect = curEditorState.canvasRect;
			curEditorState.zoomPanAdjust = GUIScaleUtility.BeginScale(ref rect, curEditorState.zoomPos, curEditorState.zoom, adjustGUILayout: false);
			if (curEditorState.navigate)
			{
				RTEditorGUI.DrawLine(((curEditorState.selectedNode != null) ? curEditorState.selectedNode.rect.center : curEditorState.panOffset) + curEditorState.zoomPanAdjust, ScreenToGUIPos(mousePos) + curEditorState.zoomPos * curEditorState.zoom, Color.black, null, 3f);
				RepaintClients();
			}
			if (curEditorState.connectOutput != null)
			{
				NodeOutput connectOutput = curEditorState.connectOutput;
				Vector2 center = connectOutput.GetGUIKnob().center;
				Vector2 endPos = ScreenToGUIPos(mousePos) + curEditorState.zoomPos * curEditorState.zoom;
				Vector2 direction = connectOutput.GetDirection();
				NodeEditorGUI.DrawConnection(center, direction, endPos, NodeEditorGUI.GetSecondConnectionVector(center, endPos, direction), ConnectionTypes.GetTypeData(connectOutput.type, createIfNotDeclared: true).Color);
				RepaintClients();
			}
			if (curEditorState.makeTransition != null)
			{
				RTEditorGUI.DrawLine(curEditorState.makeTransition.rect.center + curEditorState.zoomPanAdjust, ScreenToGUIPos(mousePos) + curEditorState.zoomPos * curEditorState.zoom, Color.grey, null, 3f);
				RepaintClients();
			}
			if (Event.current.type == EventType.Layout && curEditorState.selectedNode != null)
			{
				curNodeCanvas.nodes.Remove(curEditorState.selectedNode);
				curNodeCanvas.nodes.Add(curEditorState.selectedNode);
			}
			foreach (Node node in curNodeCanvas.nodes)
			{
				if (node != null)
				{
					node.DrawConnections();
				}
			}
			foreach (Node node2 in curNodeCanvas.nodes)
			{
				if (node2 != null)
				{
					node2.DrawNode();
					if (Event.current.type == EventType.Repaint)
					{
						node2.DrawKnobs();
					}
				}
			}
			GUIScaleUtility.EndScale();
			LateEvents();
			curNodeCanvas = nodeCanvas2;
			curEditorState = nodeEditorState;
		}

		public static Node NodeAtPosition(Vector2 pos)
		{
			return NodeAtPosition(curEditorState, curNodeCanvas, pos);
		}

		public static Node NodeAtPosition(NodeEditorState editorState, NodeCanvas nodeCanvas, Vector2 pos)
		{
			if (!editorState.canvasRect.Contains(pos))
			{
				return null;
			}
			for (int num = nodeCanvas.nodes.Count - 1; num >= 0; num--)
			{
				Node node = nodeCanvas.nodes[num];
				if (CanvasGUIToScreenRect(node.rect).Contains(pos))
				{
					return node;
				}
				foreach (NodeKnob nodeKnob in node.nodeKnobs)
				{
					if (nodeKnob.GetScreenKnob().Contains(pos))
					{
						return node;
					}
				}
			}
			return null;
		}

		public static Rect CanvasGUIToScreenRect(Rect rect)
		{
			return CanvasGUIToScreenRect(curEditorState, rect);
		}

		public static Rect CanvasGUIToScreenRect(NodeEditorState editorState, Rect rect)
		{
			rect.position += editorState.zoomPos;
			rect = GUIScaleUtility.ScaleRect(rect, editorState.zoomPos, (editorState.parentEditor != null) ? new Vector2(1f / (editorState.parentEditor.zoom * editorState.zoom), 1f / (editorState.parentEditor.zoom * editorState.zoom)) : new Vector2(1f / editorState.zoom, 1f / editorState.zoom));
			rect.position += editorState.canvasRect.position;
			return rect;
		}

		public static Vector2 ScreenToGUIPos(Vector2 pos)
		{
			return ScreenToGUIPos(curEditorState, pos);
		}

		public static Vector2 ScreenToGUIPos(NodeEditorState editorState, Vector2 pos)
		{
			return Vector2.Scale(pos - editorState.zoomPos - editorState.canvasRect.position, new Vector2(editorState.zoom, editorState.zoom));
		}

		private static bool ignoreInput(Vector2 mousePos)
		{
			if (OverlayGUI.HasPopupControl())
			{
				return true;
			}
			if (!curEditorState.canvasRect.Contains(mousePos))
			{
				return true;
			}
			foreach (Rect item in curEditorState.ignoreInput)
			{
				if (item.Contains(mousePos))
				{
					return true;
				}
			}
			return false;
		}

		public static void InputEvents()
		{
			Event current = Event.current;
			mousePos = current.mousePosition;
			bool flag = current.button == 0;
			bool flag2 = current.button == 1;
			bool flag3 = current.type == EventType.MouseDown;
			bool flag4 = current.type == EventType.MouseUp;
			if (ignoreInput(mousePos))
			{
				return;
			}
			curEditorState.focusedNode = null;
			if (flag3 || flag4)
			{
				curEditorState.focusedNode = NodeAtPosition(mousePos);
				if (curEditorState.focusedNode != curEditorState.selectedNode)
				{
					unfocusControls = true;
				}
				if (flag3 && flag)
				{
					curEditorState.selectedNode = curEditorState.focusedNode;
					RepaintClients();
				}
			}
			if (unfocusControls && Event.current.type == EventType.Repaint)
			{
				GUIUtility.hotControl = 0;
				GUIUtility.keyboardControl = 0;
				unfocusControls = false;
			}
			switch (current.type)
			{
			case EventType.MouseDown:
				curEditorState.dragNode = false;
				curEditorState.panWindow = false;
				if (curEditorState.focusedNode != null)
				{
					if (flag2)
					{
						GenericMenu genericMenu = new GenericMenu();
						genericMenu.AddItem(new GUIContent("Delete Node"), on: false, ContextCallback, new NodeEditorMenuCallback("deleteNode", curNodeCanvas, curEditorState));
						genericMenu.AddItem(new GUIContent("Duplicate Node"), on: false, ContextCallback, new NodeEditorMenuCallback("duplicateNode", curNodeCanvas, curEditorState));
						if (curEditorState.focusedNode.AcceptsTranstitions)
						{
							genericMenu.AddSeparator("Seperator");
							genericMenu.AddItem(new GUIContent("Make Transition"), on: false, ContextCallback, new NodeEditorMenuCallback("startTransition", curNodeCanvas, curEditorState));
						}
						genericMenu.ShowAsContext();
						current.Use();
					}
					else
					{
						if (!flag || CanvasGUIToScreenRect(curEditorState.focusedNode.rect).Contains(mousePos))
						{
							break;
						}
						NodeOutput outputAtPos = curEditorState.focusedNode.GetOutputAtPos(current.mousePosition);
						if (outputAtPos != null)
						{
							curEditorState.connectOutput = outputAtPos;
							current.Use();
							break;
						}
						NodeInput inputAtPos2 = curEditorState.focusedNode.GetInputAtPos(current.mousePosition);
						if (inputAtPos2 != null && inputAtPos2.connection != null)
						{
							curEditorState.connectOutput = inputAtPos2.connection;
							inputAtPos2.RemoveConnection();
							current.Use();
						}
					}
				}
				else
				{
					if (!flag2)
					{
						break;
					}
					GenericMenu genericMenu2 = new GenericMenu();
					if (curEditorState.connectOutput != null)
					{
						foreach (Node key in NodeTypes.nodes.Keys)
						{
							foreach (NodeInput input in key.Inputs)
							{
								if (input.type == curEditorState.connectOutput.type)
								{
									genericMenu2.AddItem(new GUIContent("Add " + NodeTypes.nodes[key].adress), on: false, ContextCallback, new NodeEditorMenuCallback(key.GetID, curNodeCanvas, curEditorState));
									break;
								}
							}
						}
					}
					else if (curEditorState.makeTransition != null && curEditorState.makeTransition.AcceptsTranstitions)
					{
						foreach (Node key2 in NodeTypes.nodes.Keys)
						{
							if (key2.AcceptsTranstitions)
							{
								genericMenu2.AddItem(new GUIContent("Add " + NodeTypes.nodes[key2].adress), on: false, ContextCallback, new NodeEditorMenuCallback(key2.GetID, curNodeCanvas, curEditorState));
							}
						}
					}
					else
					{
						foreach (Node key3 in NodeTypes.nodes.Keys)
						{
							genericMenu2.AddItem(new GUIContent("Add " + NodeTypes.nodes[key3].adress), on: false, ContextCallback, new NodeEditorMenuCallback(key3.GetID, curNodeCanvas, curEditorState));
						}
					}
					genericMenu2.ShowAsContext();
					current.Use();
				}
				break;
			case EventType.MouseUp:
				if (curEditorState.focusedNode != null && curEditorState.connectOutput != null)
				{
					if (!curEditorState.focusedNode.Outputs.Contains(curEditorState.connectOutput))
					{
						NodeInput inputAtPos = curEditorState.focusedNode.GetInputAtPos(current.mousePosition);
						if ((bool)inputAtPos && inputAtPos.CanApplyConnection(curEditorState.connectOutput))
						{
							inputAtPos.ApplyConnection(curEditorState.connectOutput);
						}
					}
					current.Use();
				}
				curEditorState.makeTransition = null;
				curEditorState.connectOutput = null;
				curEditorState.dragNode = false;
				curEditorState.panWindow = false;
				break;
			case EventType.ScrollWheel:
				curEditorState.zoom = (float)Math.Round(Math.Min(2f, Math.Max(0.6f, curEditorState.zoom + current.delta.y / 15f)), 2);
				RepaintClients();
				break;
			case EventType.KeyDown:
				if (current.keyCode == KeyCode.N)
				{
					curEditorState.navigate = true;
				}
				if (current.keyCode == KeyCode.LeftControl && curEditorState.selectedNode != null)
				{
					Vector2 position = curEditorState.selectedNode.rect.position;
					position = (position - curEditorState.panOffset) / 10f;
					position = new Vector2(Mathf.RoundToInt(position.x), Mathf.RoundToInt(position.y));
					curEditorState.selectedNode.rect.position = position * 10f + curEditorState.panOffset;
				}
				RepaintClients();
				break;
			case EventType.KeyUp:
				if (current.keyCode == KeyCode.N)
				{
					curEditorState.navigate = false;
				}
				RepaintClients();
				break;
			case EventType.MouseDrag:
				if (curEditorState.panWindow)
				{
					curEditorState.panOffset += current.delta * curEditorState.zoom;
					foreach (Node node in curNodeCanvas.nodes)
					{
						node.rect.position += current.delta * curEditorState.zoom;
					}
					current.delta = Vector2.zero;
					RepaintClients();
				}
				if (curEditorState.dragNode && curEditorState.selectedNode != null && GUIUtility.hotControl == 0)
				{
					curEditorState.selectedNode.rect.position += current.delta * curEditorState.zoom;
					NodeEditorCallbacks.IssueOnMoveNode(curEditorState.selectedNode);
					current.delta = Vector2.zero;
					RepaintClients();
				}
				else
				{
					curEditorState.dragNode = false;
				}
				break;
			case EventType.MouseMove:
				break;
			}
		}

		public static void LateEvents()
		{
			Event current = Event.current;
			if (!ignoreInput(mousePos) && current.type == EventType.MouseDown && current.button == 0 && GUIUtility.hotControl <= 0)
			{
				if (curEditorState.selectedNode != null && CanvasGUIToScreenRect(curEditorState.selectedNode.rect).Contains(current.mousePosition))
				{
					curEditorState.dragNode = true;
					current.delta = Vector2.zero;
					RepaintClients();
				}
				else if (curEditorState.focusedNode == null && (current.button == 0 || current.button == 2))
				{
					curEditorState.panWindow = true;
					current.delta = Vector2.zero;
				}
			}
		}

		public static void ContextCallback(object obj)
		{
			if (!(obj is NodeEditorMenuCallback nodeEditorMenuCallback))
			{
				throw new UnityException("Callback Object passed by context is not of type NodeEditorMenuCallback!");
			}
			curNodeCanvas = nodeEditorMenuCallback.canvas;
			curEditorState = nodeEditorMenuCallback.editor;
			switch (nodeEditorMenuCallback.message)
			{
			case "deleteNode":
				if (curEditorState.focusedNode != null)
				{
					curEditorState.focusedNode.Delete();
				}
				break;
			case "duplicateNode":
				if (curEditorState.focusedNode != null)
				{
					ContextCallback(new NodeEditorMenuCallback(curEditorState.focusedNode.GetID, curNodeCanvas, curEditorState));
					Node focusedNode = curNodeCanvas.nodes[curNodeCanvas.nodes.Count - 1];
					curEditorState.focusedNode = focusedNode;
					curEditorState.dragNode = true;
					curEditorState.makeTransition = null;
					curEditorState.connectOutput = null;
					curEditorState.panWindow = false;
				}
				break;
			case "startTransition":
				if (curEditorState.focusedNode != null)
				{
					curEditorState.makeTransition = curEditorState.focusedNode;
					curEditorState.connectOutput = null;
				}
				curEditorState.dragNode = false;
				curEditorState.panWindow = false;
				break;
			default:
			{
				Node node = Node.Create(nodeEditorMenuCallback.message, ScreenToGUIPos(nodeEditorMenuCallback.contextClickPos));
				if (curEditorState.connectOutput != null)
				{
					foreach (NodeInput input in node.Inputs)
					{
						if (input.CanApplyConnection(curEditorState.connectOutput))
						{
							input.ApplyConnection(curEditorState.connectOutput);
							break;
						}
					}
				}
				curEditorState.makeTransition = null;
				curEditorState.connectOutput = null;
				curEditorState.dragNode = false;
				curEditorState.panWindow = false;
				break;
			}
			}
			RepaintClients();
		}

		public static void RecalculateAll(NodeCanvas nodeCanvas)
		{
			workList = new List<Node>();
			foreach (Node node in nodeCanvas.nodes)
			{
				if (node.isInput())
				{
					node.ClearCalculation();
					workList.Add(node);
				}
			}
			StartCalculation();
		}

		public static void RecalculateFrom(Node node)
		{
			node.ClearCalculation();
			workList = new List<Node> { node };
			StartCalculation();
		}

		public static void StartCalculation()
		{
			if (workList == null || workList.Count == 0)
			{
				return;
			}
			calculationCount = 0;
			bool flag = false;
			int num = 0;
			while (!flag)
			{
				flag = true;
				for (int i = 0; i < workList.Count; i++)
				{
					if (ContinueCalculation(workList[i]))
					{
						flag = false;
					}
				}
				if (num > 1000)
				{
					flag = true;
				}
				num++;
			}
		}

		public static bool ContinueCalculation(Node node)
		{
			if (node.calculated)
			{
				return false;
			}
			if ((node.descendantsCalculated() || node.isInLoop()) && node.Calculate())
			{
				node.calculated = true;
				calculationCount++;
				workList.Remove(node);
				if (node.ContinueCalculation && calculationCount < 1000)
				{
					foreach (NodeOutput output in node.Outputs)
					{
						foreach (NodeInput connection in output.connections)
						{
							ContinueCalculation(connection.body);
						}
					}
				}
				else if (calculationCount >= 1000)
				{
					Debug.LogError("Stopped calculation because of suspected Recursion. Maximum calculation iteration is currently at 1000!");
				}
				return true;
			}
			if (!workList.Contains(node))
			{
				workList.Add(node);
			}
			return false;
		}
	}
}

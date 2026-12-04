using System.Collections.Generic;
using System.Linq;
using NodeEditorFramework.Utilities;
using UnityEngine;

namespace NodeEditorFramework
{
	public static class NodeEditorSaveManager
	{
		private static void UpdateNodeCanvasAsset(NodeCanvas asset, NodeCanvas instance, string path, NodeEditorState[] editorStates)
		{
		}

		private static void CreateNodeCanvasAsset(string path, NodeCanvas nodeCanvas, NodeEditorState[] editorStates)
		{
		}

		public static void SaveNodeCanvasModded(string path, bool createWorkingCopy, NodeCanvas nodeCanvas, params NodeEditorState[] editorStates)
		{
			if (string.IsNullOrEmpty(path))
			{
				throw new UnityException("Cannot save NodeCanvas: No spath specified to save the NodeCanvas " + ((nodeCanvas != null) ? nodeCanvas.name : "") + " to!");
			}
			if (nodeCanvas == null)
			{
				throw new UnityException("Cannot save NodeCanvas: The specified NodeCanvas that should be saved to path " + path + " is null!");
			}
			for (int i = 0; i < editorStates.Length; i++)
			{
				if (editorStates[i] == null)
				{
					Debug.LogError("A NodeEditorState that should be saved to path " + path + " is null!");
				}
			}
			path = path.Replace(Application.dataPath, "Assets");
			NodeEditorCallbacks.IssueOnSaveCanvas(nodeCanvas);
		}

		public static void SaveNodeCanvas(string path, NodeCanvas nodeCanvas, params NodeEditorState[] editorStates)
		{
			SaveNodeCanvas(path, createWorkingCopy: true, nodeCanvas, editorStates);
		}

		public static void SaveNodeCanvas(string path, bool createWorkingCopy, NodeCanvas nodeCanvas, params NodeEditorState[] editorStates)
		{
			SaveNodeCanvasModded(path, createWorkingCopy, nodeCanvas, editorStates);
		}

		public static NodeCanvas LoadNodeCanvas(string path)
		{
			return LoadNodeCanvas(path, createWorkingCopy: true);
		}

		public static NodeCanvas LoadNodeCanvas(string path, bool createWorkingCopy)
		{
			if (string.IsNullOrEmpty(path))
			{
				throw new UnityException("Cannot Load NodeCanvas: No path specified to load the NodeCanvas from!");
			}
			ScriptableObject[] array = ResourceManager.LoadResources<ScriptableObject>(path);
			if (array == null || array.Length == 0)
			{
				throw new UnityException("Cannot Load NodeCanvas: The specified path '" + path + "' does not point to a save file!");
			}
			NodeCanvas obj = array.Single((ScriptableObject scriptableObject) => scriptableObject as NodeCanvas != null) as NodeCanvas;
			if (obj == null)
			{
				throw new UnityException("Cannot Load NodeCanvas: The file at the specified path '" + path + "' is no valid save file as it does not contain a NodeCanvas!");
			}
			NodeEditorCallbacks.IssueOnLoadCanvas(obj);
			return obj;
		}

		public static List<NodeEditorState> LoadEditorStates(string path)
		{
			return LoadEditorStates(path, createWorkingCopy: true);
		}

		public static List<NodeEditorState> LoadEditorStates(string path, bool createWorkingCopy)
		{
			if (string.IsNullOrEmpty(path))
			{
				throw new UnityException("Cannot load NodeEditorStates: No path specified to load the EditorStates from!");
			}
			ScriptableObject[] array = ResourceManager.LoadResources<ScriptableObject>(path);
			if (array == null || array.Length == 0)
			{
				throw new UnityException("Cannot load NodeEditorStates: The specified path '" + path + "' does not point to a save file!");
			}
			List<NodeEditorState> list = array.OfType<NodeEditorState>().ToList();
			foreach (NodeEditorState item in list)
			{
				NodeEditorCallbacks.IssueOnLoadEditorState(item);
			}
			return list;
		}

		public static void CreateWorkingCopy(ref NodeEditorState editorState)
		{
			if (!(editorState == null))
			{
				editorState = Clone(editorState);
				editorState.focusedNode = null;
				editorState.selectedNode = null;
				editorState.makeTransition = null;
				editorState.connectOutput = null;
			}
		}

		public static void CreateWorkingCopy(ref NodeCanvas nodeCanvas, bool compressed)
		{
			CreateWorkingCopy(ref nodeCanvas, null, compressed);
		}

		public static void CreateWorkingCopy(ref NodeCanvas nodeCanvas, NodeEditorState[] editorStates, bool compressed)
		{
			nodeCanvas = Clone(nodeCanvas);
			List<ScriptableObject> allSOs = new List<ScriptableObject>();
			List<ScriptableObject> clonedSOs = new List<ScriptableObject>();
			foreach (Node node5 in nodeCanvas.nodes)
			{
				node5.CheckNodeKnobMigration();
				Node node = AddClonedSO(allSOs, clonedSOs, node5);
				ScriptableObject[] scriptableObjects;
				foreach (NodeKnob nodeKnob4 in node.nodeKnobs)
				{
					scriptableObjects = AddClonedSO(allSOs, clonedSOs, nodeKnob4).GetScriptableObjects();
					foreach (ScriptableObject initialSO in scriptableObjects)
					{
						AddClonedSO(allSOs, clonedSOs, initialSO);
					}
				}
				scriptableObjects = node.GetScriptableObjects();
				foreach (ScriptableObject initialSO2 in scriptableObjects)
				{
					AddClonedSO(allSOs, clonedSOs, initialSO2);
				}
			}
			for (int j = 0; j < nodeCanvas.nodes.Count; j++)
			{
				Node node2 = (nodeCanvas.nodes[j] = ReplaceSO(allSOs, clonedSOs, nodeCanvas.nodes[j]));
				Node node4 = node2;
				node4.Inputs = new List<NodeInput>();
				node4.Outputs = new List<NodeOutput>();
				for (int k = 0; k < node4.nodeKnobs.Count; k++)
				{
					NodeKnob nodeKnob = (node4.nodeKnobs[k] = ReplaceSO(allSOs, clonedSOs, node4.nodeKnobs[k]));
					NodeKnob nodeKnob3 = nodeKnob;
					nodeKnob3.body = node4;
					if (!compressed)
					{
						if (nodeKnob3 is NodeInput)
						{
							node4.Inputs.Add(nodeKnob3 as NodeInput);
						}
						else if (nodeKnob3 is NodeOutput)
						{
							node4.Outputs.Add(nodeKnob3 as NodeOutput);
						}
					}
					nodeKnob3.CopyScriptableObjects((ScriptableObject so) => ReplaceSO(allSOs, clonedSOs, so));
				}
				node4.CopyScriptableObjects((ScriptableObject so) => ReplaceSO(allSOs, clonedSOs, so));
			}
			if (editorStates == null)
			{
				return;
			}
			for (int num = 0; num < editorStates.Length; num++)
			{
				if (!(editorStates[num] == null))
				{
					NodeEditorState nodeEditorState = (editorStates[num] = Clone(editorStates[num]));
					nodeEditorState.canvas = nodeCanvas;
					nodeEditorState.focusedNode = null;
					nodeEditorState.selectedNode = ((nodeEditorState.selectedNode != null) ? ReplaceSO(allSOs, clonedSOs, nodeEditorState.selectedNode) : null);
					nodeEditorState.makeTransition = null;
					nodeEditorState.connectOutput = null;
				}
			}
		}

		private static T Clone<T>(T SO) where T : ScriptableObject
		{
			string name = SO.name;
			SO = Object.Instantiate(SO);
			SO.name = name;
			return SO;
		}

		private static T AddClonedSO<T>(List<ScriptableObject> scriptableObjects, List<ScriptableObject> clonedScriptableObjects, T initialSO) where T : ScriptableObject
		{
			if (initialSO == null)
			{
				return null;
			}
			scriptableObjects.Add(initialSO);
			T val = Clone(initialSO);
			clonedScriptableObjects.Add(val);
			return val;
		}

		private static T ReplaceSO<T>(List<ScriptableObject> scriptableObjects, List<ScriptableObject> clonedScriptableObjects, T initialSO) where T : ScriptableObject
		{
			if (initialSO == null)
			{
				return null;
			}
			int num = scriptableObjects.IndexOf(initialSO);
			if (num == -1)
			{
				Debug.LogError("GetWorkingCopy: ScriptableObject " + initialSO.name + " was not copied before! It will be null!");
			}
			if (num != -1)
			{
				return (T)clonedScriptableObjects[num];
			}
			return null;
		}
	}
}

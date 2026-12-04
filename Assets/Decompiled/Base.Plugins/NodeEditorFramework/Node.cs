using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace NodeEditorFramework
{
	public abstract class Node : ScriptableObject
	{
		[HideInInspector]
		[SerializeField]
		private NodeCanvas m_owner;

		public const string version = "SaveLoadModded";

		[NonSerialized]
		public Color currentColor = Color.white;

		public Rect rect;

		internal Vector2 contentOffset = Vector2.zero;

		[SerializeField]
		public List<NodeKnob> nodeKnobs = new List<NodeKnob>();

		[SerializeField]
		[HideInInspector]
		public List<NodeInput> Inputs = new List<NodeInput>();

		[SerializeField]
		[HideInInspector]
		public List<NodeOutput> Outputs = new List<NodeOutput>();

		[NonSerialized]
		[HideInInspector]
		internal bool calculated = true;

		private List<Node> recursiveSearchSurpassed;

		private Node startRecursiveSearchNode;

		public NodeCanvas owner => m_owner;

		public bool defaultColor
		{
			set
			{
				if (value)
				{
					currentColor = Color.white;
				}
			}
		}

		protected virtual Color nodeColor => Color.white;

		public abstract string GetID { get; }

		public virtual bool AllowRecursion => false;

		public virtual bool ContinueCalculation => true;

		public virtual bool AcceptsTranstitions => false;

		public void SetOwner(NodeCanvas canvas)
		{
			m_owner = canvas;
		}

		protected internal void InitBase()
		{
			Calculate();
			if (!NodeEditor.curNodeCanvas.nodes.Contains(this))
			{
				NodeEditor.curNodeCanvas.nodes.Add(this);
			}
		}

		public void Delete()
		{
			if (!NodeEditor.curNodeCanvas.nodes.Contains(this))
			{
				throw new UnityException("The Node " + base.name + " does not exist on the Canvas " + NodeEditor.curNodeCanvas.name + "!");
			}
			NodeEditorCallbacks.IssueOnDeleteNode(this);
			NodeEditor.curNodeCanvas.nodes.Remove(this);
			for (int i = 0; i < Outputs.Count; i++)
			{
				NodeOutput nodeOutput = Outputs[i];
				while (nodeOutput.connections.Count != 0)
				{
					nodeOutput.connections[0].RemoveConnection();
				}
				UnityEngine.Object.DestroyImmediate(nodeOutput, allowDestroyingAssets: true);
			}
			for (int j = 0; j < Inputs.Count; j++)
			{
				NodeInput nodeInput = Inputs[j];
				if (nodeInput.connection != null)
				{
					nodeInput.connection.connections.Remove(nodeInput);
				}
				UnityEngine.Object.DestroyImmediate(nodeInput, allowDestroyingAssets: true);
			}
			for (int k = 0; k < nodeKnobs.Count; k++)
			{
				if (nodeKnobs[k] != null)
				{
					UnityEngine.Object.DestroyImmediate(nodeKnobs[k], allowDestroyingAssets: true);
				}
			}
			UnityEngine.Object.DestroyImmediate(this, allowDestroyingAssets: true);
		}

		public static Node Create(string nodeID, Vector2 position)
		{
			Node defaultNode = NodeTypes.getDefaultNode(nodeID);
			if (defaultNode == null)
			{
				throw new UnityException("Cannot create Node with id " + nodeID + " as no such Node type is registered!");
			}
			Node node = defaultNode.Create(position);
			node.InitBase();
			NodeEditorCallbacks.IssueOnAddNode(node);
			return node;
		}

		public void CheckNodeKnobMigration()
		{
			if (nodeKnobs.Count == 0 && (Inputs.Count != 0 || Outputs.Count != 0))
			{
				nodeKnobs.AddRange(Inputs.Cast<NodeKnob>());
				nodeKnobs.AddRange(Outputs.Cast<NodeKnob>());
			}
		}

		public abstract Node Create(Vector2 pos);

		protected internal abstract void NodeGUI();

		public virtual void DrawNodePropertyEditor()
		{
		}

		public abstract bool Calculate();

		protected internal virtual void OnDelete()
		{
		}

		protected internal virtual void OnAddInputConnection(NodeInput input)
		{
		}

		protected internal virtual void OnAddOutputConnection(NodeOutput output)
		{
		}

		protected internal virtual ScriptableObject[] GetScriptableObjects()
		{
			return new ScriptableObject[0];
		}

		protected internal virtual void CopyScriptableObjects(Func<ScriptableObject, ScriptableObject> replaceSerializableObject)
		{
		}

		protected internal virtual void DrawNode()
		{
			Rect rect = this.rect;
			rect.position += NodeEditor.curEditorState.zoomPanAdjust;
			contentOffset = new Vector2(0f, 20f);
			GUI.Label(new Rect(rect.x, rect.y, rect.width, contentOffset.y), base.name, (NodeEditor.curEditorState.selectedNode == this) ? NodeEditorGUI.nodeBoxBold : NodeEditorGUI.nodeBox);
			Rect rect2 = new Rect(rect.x, rect.y + contentOffset.y, rect.width, rect.height - contentOffset.y);
			GUI.BeginGroup(rect2, GUI.skin.box);
			rect2.position = Vector2.zero;
			GUI.color = (currentColor + nodeColor) / 2f;
			GUILayout.BeginArea(rect2, GUI.skin.box);
			GUI.color = Color.white;
			GUI.changed = false;
			NodeGUI();
			GUILayout.EndArea();
			GUI.EndGroup();
		}

		protected internal virtual void DrawKnobs()
		{
			CheckNodeKnobMigration();
			foreach (NodeKnob nodeKnob in nodeKnobs)
			{
				nodeKnob.DrawKnob();
			}
		}

		protected internal virtual void DrawConnections()
		{
			CheckNodeKnobMigration();
			if (Event.current.type != EventType.Repaint)
			{
				return;
			}
			foreach (NodeOutput output in Outputs)
			{
				Vector2 center = output.GetGUIKnob().center;
				Vector2 direction = output.GetDirection();
				foreach (NodeInput connection in output.connections)
				{
					NodeEditorGUI.DrawConnection(center, direction, connection.GetGUIKnob().center, connection.GetDirection(), ConnectionTypes.GetTypeData(output.type, createIfNotDeclared: true).Color);
				}
			}
		}

		protected internal bool allInputsReady()
		{
			foreach (NodeInput input in Inputs)
			{
				if (input.connection == null || input.connection.IsValueNull)
				{
					return false;
				}
			}
			return true;
		}

		protected internal bool hasUnassignedInputs()
		{
			foreach (NodeInput input in Inputs)
			{
				if (input.connection == null)
				{
					return true;
				}
			}
			return false;
		}

		protected internal bool descendantsCalculated()
		{
			foreach (NodeInput input in Inputs)
			{
				if (input.connection != null && !input.connection.body.calculated)
				{
					return false;
				}
			}
			return true;
		}

		protected internal bool isInput()
		{
			foreach (NodeInput input in Inputs)
			{
				if (input.connection != null)
				{
					return false;
				}
			}
			return true;
		}

		public void CreateOutput(string outputName, string outputType)
		{
			NodeOutput.Create(this, outputName, outputType);
		}

		public void CreateOutput(string outputName, string outputType, NodeSide nodeSide)
		{
			NodeOutput.Create(this, outputName, outputType, nodeSide);
		}

		public void CreateOutput(string outputName, string outputType, NodeSide nodeSide, float sidePosition)
		{
			NodeOutput.Create(this, outputName, outputType, nodeSide, sidePosition);
		}

		protected void OutputKnob(int outputIdx)
		{
			if (Event.current.type == EventType.Repaint)
			{
				Outputs[outputIdx].SetPosition();
			}
		}

		public NodeOutput GetOutputAtPos(Vector2 pos)
		{
			foreach (NodeOutput output in Outputs)
			{
				if (output.GetScreenKnob().Contains(new Vector3(pos.x, pos.y)))
				{
					return output;
				}
			}
			return null;
		}

		public void CreateInput(string inputName, string inputType)
		{
			NodeInput.Create(this, inputName, inputType);
		}

		public void CreateInput(string inputName, string inputType, NodeSide nodeSide)
		{
			NodeInput.Create(this, inputName, inputType, nodeSide);
		}

		public void CreateInput(string inputName, string inputType, NodeSide nodeSide, float sidePosition)
		{
			NodeInput.Create(this, inputName, inputType, nodeSide, sidePosition);
		}

		protected void InputKnob(int inputIdx)
		{
			if (Event.current.type == EventType.Repaint)
			{
				Inputs[inputIdx].SetPosition();
			}
		}

		public NodeInput GetInputAtPos(Vector2 pos)
		{
			foreach (NodeInput input in Inputs)
			{
				if (input.GetScreenKnob().Contains(new Vector3(pos.x, pos.y)))
				{
					return input;
				}
			}
			return null;
		}

		public bool isChildOf(Node otherNode)
		{
			if (otherNode == null || otherNode == this)
			{
				return false;
			}
			if (BeginRecursiveSearchLoop())
			{
				return false;
			}
			foreach (NodeInput input in Inputs)
			{
				NodeOutput connection = input.connection;
				if (connection != null && connection.body != startRecursiveSearchNode && (connection.body == otherNode || connection.body.isChildOf(otherNode)))
				{
					StopRecursiveSearchLoop();
					return true;
				}
			}
			EndRecursiveSearchLoop();
			return false;
		}

		internal bool isInLoop()
		{
			if (BeginRecursiveSearchLoop())
			{
				return this == startRecursiveSearchNode;
			}
			foreach (NodeInput input in Inputs)
			{
				NodeOutput connection = input.connection;
				if (connection != null && connection.body.isInLoop())
				{
					StopRecursiveSearchLoop();
					return true;
				}
			}
			EndRecursiveSearchLoop();
			return false;
		}

		internal bool allowsLoopRecursion(Node otherNode)
		{
			if (AllowRecursion)
			{
				return true;
			}
			if (otherNode == null)
			{
				return false;
			}
			if (BeginRecursiveSearchLoop())
			{
				return false;
			}
			foreach (NodeInput input in Inputs)
			{
				NodeOutput connection = input.connection;
				if (connection != null && connection.body != startRecursiveSearchNode && connection.body.allowsLoopRecursion(otherNode))
				{
					StopRecursiveSearchLoop();
					return true;
				}
			}
			EndRecursiveSearchLoop();
			return false;
		}

		public void ClearCalculation()
		{
			if (BeginRecursiveSearchLoop())
			{
				return;
			}
			calculated = false;
			foreach (NodeOutput output in Outputs)
			{
				foreach (NodeInput connection in output.connections)
				{
					connection.body.ClearCalculation();
				}
			}
			EndRecursiveSearchLoop();
		}

		internal bool BeginRecursiveSearchLoop()
		{
			if (startRecursiveSearchNode == null || recursiveSearchSurpassed == null)
			{
				recursiveSearchSurpassed = new List<Node>();
				startRecursiveSearchNode = this;
			}
			if (recursiveSearchSurpassed.Contains(this))
			{
				return true;
			}
			recursiveSearchSurpassed.Add(this);
			return false;
		}

		internal void EndRecursiveSearchLoop()
		{
			if (startRecursiveSearchNode == this)
			{
				recursiveSearchSurpassed = null;
				startRecursiveSearchNode = null;
			}
		}

		internal void StopRecursiveSearchLoop()
		{
			recursiveSearchSurpassed = null;
			startRecursiveSearchNode = null;
		}
	}
}

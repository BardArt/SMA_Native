using System;
using UnityEngine;

namespace NodeEditorFramework
{
	public class NodeInput : NodeKnob
	{
		public NodeOutput connection;

		public string type;

		[NonSerialized]
		internal TypeData typeData;

		protected override NodeSide defaultSide => NodeSide.Left;

		public static NodeInput Create(Node nodeBody, string inputName, string inputType)
		{
			return Create(nodeBody, inputName, inputType, NodeSide.Left, 20f);
		}

		public static NodeInput Create(Node nodeBody, string inputName, string inputType, NodeSide nodeSide)
		{
			return Create(nodeBody, inputName, inputType, nodeSide, 20f);
		}

		public static NodeInput Create(Node nodeBody, string inputName, string inputType, NodeSide nodeSide, float sidePosition)
		{
			NodeInput nodeInput = ScriptableObject.CreateInstance<NodeInput>();
			nodeInput.type = inputType;
			nodeInput.InitBase(nodeBody, nodeSide, sidePosition, inputName);
			nodeBody.Inputs.Add(nodeInput);
			return nodeInput;
		}

		protected internal override void CopyScriptableObjects(Func<ScriptableObject, ScriptableObject> replaceSerializableObject)
		{
			connection = replaceSerializableObject(connection) as NodeOutput;
		}

		protected override void ReloadTexture()
		{
			CheckType();
			knobTexture = typeData.InKnobTex;
		}

		private void CheckType()
		{
			if (typeData == null || !typeData.isValid())
			{
				typeData = ConnectionTypes.GetTypeData(type, createIfNotDeclared: true);
			}
		}

		public T GetValue<T>()
		{
			if (!(connection != null))
			{
				return NodeOutput.GetDefault<T>();
			}
			return connection.GetValue<T>();
		}

		public void SetValue<T>(T value)
		{
			if (connection != null)
			{
				connection.SetValue(value);
			}
		}

		public bool CanApplyConnection(NodeOutput output)
		{
			if (output == null || body == output.body || connection == output || typeData.Type != output.typeData.Type)
			{
				return false;
			}
			if (output.body.isChildOf(body) && !output.body.allowsLoopRecursion(body))
			{
				Debug.LogWarning("Cannot apply connection: Recursion detected!");
				return false;
			}
			return true;
		}

		public void ApplyConnection(NodeOutput output)
		{
			if (!(output == null))
			{
				if (connection != null)
				{
					NodeEditorCallbacks.IssueOnRemoveConnection(this);
					connection.connections.Remove(this);
				}
				connection = output;
				output.connections.Add(this);
				NodeEditor.RecalculateFrom(body);
				output.body.OnAddOutputConnection(output);
				body.OnAddInputConnection(this);
				NodeEditorCallbacks.IssueOnAddConnection(this);
			}
		}

		public void RemoveConnection()
		{
			if (!(connection == null))
			{
				NodeEditorCallbacks.IssueOnRemoveConnection(this);
				connection.connections.Remove(this);
				connection = null;
				NodeEditor.RecalculateFrom(body);
			}
		}
	}
}

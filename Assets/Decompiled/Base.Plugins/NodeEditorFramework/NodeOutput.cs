using System;
using System.Collections.Generic;
using UnityEngine;

namespace NodeEditorFramework
{
	public class NodeOutput : NodeKnob
	{
		private static GUIStyle _defaultStyle;

		public List<NodeInput> connections = new List<NodeInput>();

		public string type;

		[NonSerialized]
		internal TypeData typeData;

		[NonSerialized]
		private object value;

		protected override NodeSide defaultSide => NodeSide.Right;

		protected override GUIStyle defaultLabelStyle
		{
			get
			{
				if (_defaultStyle == null)
				{
					_defaultStyle = new GUIStyle(GUI.skin.label);
					_defaultStyle.alignment = TextAnchor.MiddleRight;
				}
				return _defaultStyle;
			}
		}

		public bool IsValueNull => value == null;

		public static NodeOutput Create(Node nodeBody, string outputName, string outputType)
		{
			return Create(nodeBody, outputName, outputType, NodeSide.Right, 20f);
		}

		public static NodeOutput Create(Node nodeBody, string outputName, string outputType, NodeSide nodeSide)
		{
			return Create(nodeBody, outputName, outputType, nodeSide, 20f);
		}

		public static NodeOutput Create(Node nodeBody, string outputName, string outputType, NodeSide nodeSide, float sidePosition)
		{
			NodeOutput nodeOutput = ScriptableObject.CreateInstance<NodeOutput>();
			nodeOutput.type = outputType;
			nodeOutput.InitBase(nodeBody, nodeSide, sidePosition, outputName);
			nodeBody.Outputs.Add(nodeOutput);
			return nodeOutput;
		}

		protected internal override void CopyScriptableObjects(Func<ScriptableObject, ScriptableObject> replaceSerializableObject)
		{
			for (int i = 0; i < connections.Count; i++)
			{
				connections[i] = replaceSerializableObject(connections[i]) as NodeInput;
			}
		}

		protected override void ReloadTexture()
		{
			CheckType();
			knobTexture = typeData.OutKnobTex;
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
			CheckType();
			if (typeData.Type == typeof(T))
			{
				return (T)(value ?? (value = GetDefault<T>()));
			}
			Debug.LogError("Trying to GetValue<" + typeof(T).FullName + "> for Output Type: " + typeData.Type.FullName);
			return GetDefault<T>();
		}

		public void SetValue<T>(T Value)
		{
			CheckType();
			if (typeData.Type == typeof(T))
			{
				value = Value;
			}
			else
			{
				Debug.LogError("Trying to SetValue<" + typeof(T).FullName + "> for Output Type: " + typeData.Type.FullName);
			}
		}

		public void ResetValue()
		{
			value = null;
		}

		public static T GetDefault<T>()
		{
			if (typeof(T).GetConstructor(Type.EmptyTypes) != null)
			{
				return Activator.CreateInstance<T>();
			}
			return default(T);
		}
	}
}

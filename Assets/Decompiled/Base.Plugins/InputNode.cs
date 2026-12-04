using System;
using NodeEditorFramework;
using NodeEditorFramework.Utilities;
using UnityEngine;

[Serializable]
[Node(false, "Standard/Float/Input")]
public class InputNode : Node
{
	public const string ID = "inputNode";

	public float value = 1f;

	public override string GetID => "inputNode";

	public override Node Create(Vector2 pos)
	{
		InputNode inputNode = ScriptableObject.CreateInstance<InputNode>();
		inputNode.name = "Input Node";
		inputNode.rect = new Rect(pos.x, pos.y, 200f, 50f);
		NodeOutput.Create(inputNode, "Value", "Float");
		return inputNode;
	}

	protected internal override void NodeGUI()
	{
		value = RTEditorGUI.FloatField(new GUIContent("Value", "The input value of type float"), value);
		OutputKnob(0);
		if (GUI.changed)
		{
			NodeEditor.RecalculateFrom(this);
		}
	}

	public override bool Calculate()
	{
		Outputs[0].SetValue(value);
		return true;
	}
}

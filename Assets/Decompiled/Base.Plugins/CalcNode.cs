using System;
using NodeEditorFramework;
using NodeEditorFramework.Utilities;
using UnityEngine;

[Serializable]
[Node(false, "Standard/Float/Calculation")]
public class CalcNode : Node
{
	public enum CalcType
	{
		Add,
		Substract,
		Multiply,
		Divide
	}

	public CalcType type;

	public const string ID = "calcNode";

	public float Input1Val = 1f;

	public float Input2Val = 1f;

	public override string GetID => "calcNode";

	public override Node Create(Vector2 pos)
	{
		CalcNode calcNode = ScriptableObject.CreateInstance<CalcNode>();
		calcNode.name = "Calc Node";
		calcNode.rect = new Rect(pos.x, pos.y, 200f, 100f);
		calcNode.CreateInput("Input 1", "Float");
		calcNode.CreateInput("Input 2", "Float");
		calcNode.CreateOutput("Output 1", "Float");
		return calcNode;
	}

	protected internal override void NodeGUI()
	{
		GUILayout.BeginHorizontal();
		GUILayout.BeginVertical();
		if (Inputs[0].connection != null)
		{
			GUILayout.Label(Inputs[0].name);
		}
		else
		{
			Input1Val = RTEditorGUI.FloatField(GUIContent.none, Input1Val);
		}
		InputKnob(0);
		if (Inputs[1].connection != null)
		{
			GUILayout.Label(Inputs[1].name);
		}
		else
		{
			Input2Val = RTEditorGUI.FloatField(GUIContent.none, Input2Val);
		}
		InputKnob(1);
		GUILayout.EndVertical();
		GUILayout.BeginVertical();
		Outputs[0].DisplayLayout();
		GUILayout.EndVertical();
		GUILayout.EndHorizontal();
		GUILayout.Label(new GUIContent("Calculation Type: " + type, "The type of calculation performed on Input 1 and Input 2"));
		if (GUI.changed)
		{
			NodeEditor.RecalculateFrom(this);
		}
	}

	public override bool Calculate()
	{
		if (Inputs[0].connection != null)
		{
			Input1Val = Inputs[0].connection.GetValue<float>();
		}
		if (Inputs[1].connection != null)
		{
			Input2Val = Inputs[1].connection.GetValue<float>();
		}
		switch (type)
		{
		case CalcType.Add:
			Outputs[0].SetValue(Input1Val + Input2Val);
			break;
		case CalcType.Substract:
			Outputs[0].SetValue(Input1Val - Input2Val);
			break;
		case CalcType.Multiply:
			Outputs[0].SetValue(Input1Val * Input2Val);
			break;
		case CalcType.Divide:
			Outputs[0].SetValue(Input1Val / Input2Val);
			break;
		}
		return true;
	}
}

using System;
using NodeEditorFramework;
using UnityEngine;

[Serializable]
[Node(false, "Standard/Float/Display")]
public class DisplayNode : Node
{
	public const string ID = "displayNode";

	[HideInInspector]
	public bool assigned;

	public float value;

	public override string GetID => "displayNode";

	public override Node Create(Vector2 pos)
	{
		DisplayNode displayNode = ScriptableObject.CreateInstance<DisplayNode>();
		displayNode.name = "Display Node";
		displayNode.rect = new Rect(pos.x, pos.y, 150f, 50f);
		NodeInput.Create(displayNode, "Value", "Float");
		return displayNode;
	}

	protected internal override void NodeGUI()
	{
		Inputs[0].DisplayLayout(new GUIContent("Value : " + (assigned ? value.ToString() : ""), "The input value to display"));
	}

	public override bool Calculate()
	{
		if (!allInputsReady())
		{
			value = 0f;
			assigned = false;
			return false;
		}
		value = Inputs[0].connection.GetValue<float>();
		assigned = true;
		return true;
	}
}

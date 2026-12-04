using NodeEditorFramework;
using UnityEngine;

[Node(false, "Standard/Example/Basic Node")]
public class ExampleNode : Node
{
	public const string ID = "exampleNode";

	public override string GetID => "exampleNode";

	public override Node Create(Vector2 pos)
	{
		ExampleNode exampleNode = ScriptableObject.CreateInstance<ExampleNode>();
		exampleNode.rect = new Rect(pos.x, pos.y, 150f, 60f);
		exampleNode.name = "Example Node";
		exampleNode.CreateInput("Value", "Float");
		exampleNode.CreateOutput("Output val", "Float");
		return exampleNode;
	}

	protected internal override void NodeGUI()
	{
		GUILayout.Label("This is a custom Node!");
		GUILayout.BeginHorizontal();
		GUILayout.BeginVertical();
		Inputs[0].DisplayLayout();
		GUILayout.EndVertical();
		GUILayout.BeginVertical();
		Outputs[0].DisplayLayout();
		GUILayout.EndVertical();
		GUILayout.EndHorizontal();
	}

	public override bool Calculate()
	{
		if (!allInputsReady())
		{
			return false;
		}
		Outputs[0].SetValue(Inputs[0].GetValue<float>() * 5f);
		return true;
	}
}

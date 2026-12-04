using NodeEditorFramework;
using UnityEngine;

[Node(false, "Standard/Example/AllAround Node")]
public class AllAroundNode : Node
{
	public const string ID = "allaroundNode";

	public override string GetID => "allaroundNode";

	public override bool AllowRecursion => true;

	public override bool ContinueCalculation => true;

	public override Node Create(Vector2 pos)
	{
		AllAroundNode allAroundNode = ScriptableObject.CreateInstance<AllAroundNode>();
		allAroundNode.rect = new Rect(pos.x, pos.y, 60f, 60f);
		allAroundNode.name = "AllAround Node";
		allAroundNode.CreateInput("Input Top", "Float", NodeSide.Top, 20f);
		allAroundNode.CreateInput("Input Bottom", "Float", NodeSide.Bottom, 20f);
		allAroundNode.CreateInput("Input Right", "Float", NodeSide.Right, 20f);
		allAroundNode.CreateInput("Input Left", "Float", NodeSide.Left, 20f);
		allAroundNode.CreateOutput("Output Top", "Float", NodeSide.Top, 40f);
		allAroundNode.CreateOutput("Output Bottom", "Float", NodeSide.Bottom, 40f);
		allAroundNode.CreateOutput("Output Right", "Float", NodeSide.Right, 40f);
		allAroundNode.CreateOutput("Output Left", "Float", NodeSide.Left, 40f);
		return allAroundNode;
	}

	protected internal override void DrawNode()
	{
		Rect rect = base.rect;
		rect.position += NodeEditor.curEditorState.zoomPanAdjust;
		Rect screenRect = new Rect(rect.x, rect.y, rect.width, rect.height);
		GUI.changed = false;
		GUILayout.BeginArea(screenRect, GUI.skin.box);
		NodeGUI();
		GUILayout.EndArea();
	}

	protected internal override void NodeGUI()
	{
	}

	public override bool Calculate()
	{
		Outputs[0].SetValue(Inputs[0].GetValue<float>());
		Outputs[1].SetValue(Inputs[1].GetValue<float>());
		Outputs[2].SetValue(Inputs[2].GetValue<float>());
		Outputs[3].SetValue(Inputs[3].GetValue<float>());
		return true;
	}
}

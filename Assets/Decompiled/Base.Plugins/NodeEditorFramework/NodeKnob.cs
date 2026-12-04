using System;
using System.Linq;
using NodeEditorFramework.Utilities;
using UnityEngine;

namespace NodeEditorFramework
{
	[Serializable]
	public class NodeKnob : ScriptableObject
	{
		public Node body;

		[NonSerialized]
		protected internal Texture2D knobTexture;

		public NodeSide side;

		public float sidePosition;

		public float sideOffset;

		protected virtual GUIStyle defaultLabelStyle => GUI.skin.label;

		protected virtual NodeSide defaultSide => NodeSide.Right;

		protected void InitBase(Node nodeBody, NodeSide nodeSide, float nodeSidePosition, string knobName)
		{
			body = nodeBody;
			side = nodeSide;
			sidePosition = nodeSidePosition;
			base.name = knobName;
			nodeBody.nodeKnobs.Add(this);
			ReloadKnobTexture();
		}

		internal void Check()
		{
			if (side == (NodeSide)0)
			{
				side = defaultSide;
			}
			if (knobTexture == null)
			{
				ReloadKnobTexture();
			}
		}

		protected void ReloadKnobTexture()
		{
			ReloadTexture();
			if (knobTexture == null)
			{
				throw new UnityException("Knob texture could not be loaded!");
			}
			if (side == defaultSide)
			{
				return;
			}
			ResourceManager.SetDefaultResourcePath(NodeEditor.editorPath + "Resources/");
			int rotationStepsAntiCW = getRotationStepsAntiCW(defaultSide, side);
			ResourceManager.MemoryTexture memoryTexture = ResourceManager.FindInMemory(knobTexture);
			if (memoryTexture != null)
			{
				string[] array = new string[memoryTexture.modifications.Length + 1];
				memoryTexture.modifications.CopyTo(array, 0);
				array[^1] = "Rotation:" + rotationStepsAntiCW;
				Texture2D texture = ResourceManager.GetTexture(memoryTexture.path, array);
				if (texture != null)
				{
					knobTexture = texture;
					return;
				}
				knobTexture = RTEditorGUI.RotateTextureCCW(knobTexture, rotationStepsAntiCW);
				ResourceManager.AddTextureToMemory(memoryTexture.path, knobTexture, array.ToArray());
			}
			else
			{
				knobTexture = RTEditorGUI.RotateTextureCCW(knobTexture, rotationStepsAntiCW);
			}
		}

		protected virtual void ReloadTexture()
		{
			knobTexture = RTEditorGUI.ColorToTex(1, Color.red);
		}

		protected internal virtual ScriptableObject[] GetScriptableObjects()
		{
			return new ScriptableObject[0];
		}

		protected internal virtual void CopyScriptableObjects(Func<ScriptableObject, ScriptableObject> replaceSerializableObject)
		{
		}

		public virtual void DrawKnob()
		{
			GUI.DrawTexture(GetGUIKnob(), knobTexture);
		}

		public void DisplayLayout()
		{
			DisplayLayout(new GUIContent(base.name), defaultLabelStyle);
		}

		public void DisplayLayout(GUIStyle style)
		{
			DisplayLayout(new GUIContent(base.name), style);
		}

		public void DisplayLayout(GUIContent content)
		{
			DisplayLayout(content, defaultLabelStyle);
		}

		public void DisplayLayout(GUIContent content, GUIStyle style)
		{
			GUILayout.Label(content, style);
			if (Event.current.type == EventType.Repaint)
			{
				SetPosition();
			}
		}

		public void SetPosition(float position, NodeSide nodeSide)
		{
			if (side != nodeSide)
			{
				side = nodeSide;
				ReloadKnobTexture();
			}
			SetPosition(position);
		}

		public void SetPosition(float position)
		{
			sidePosition = position;
		}

		public void SetPosition()
		{
			Vector2 vector = GUILayoutUtility.GetLastRect().center + body.contentOffset;
			sidePosition = ((side == NodeSide.Bottom || side == NodeSide.Top) ? vector.x : vector.y);
		}

		public Rect GetGUIKnob()
		{
			Check();
			Vector2 vector = new Vector2(knobTexture.width / knobTexture.height * NodeEditorGUI.knobSize, knobTexture.height / knobTexture.width * NodeEditorGUI.knobSize);
			Vector2 vector2 = new Vector2(body.rect.x + ((side == NodeSide.Bottom || side == NodeSide.Top) ? sidePosition : ((side == NodeSide.Left) ? (0f - sideOffset - vector.x / 2f) : (body.rect.width + sideOffset + vector.x / 2f))), body.rect.y + ((side == NodeSide.Left || side == NodeSide.Right) ? sidePosition : ((side == NodeSide.Top) ? (0f - sideOffset - vector.y / 2f) : (body.rect.height + sideOffset + vector.y / 2f))));
			return new Rect(vector2.x - vector.x / 2f + NodeEditor.curEditorState.zoomPanAdjust.x, vector2.y - vector.y / 2f + NodeEditor.curEditorState.zoomPanAdjust.y, vector.x, vector.y);
		}

		internal Rect GetScreenKnob()
		{
			Rect gUIKnob = GetGUIKnob();
			gUIKnob.position -= NodeEditor.curEditorState.zoomPanAdjust;
			return NodeEditor.CanvasGUIToScreenRect(gUIKnob);
		}

		public Vector2 GetDirection()
		{
			if (side != NodeSide.Right)
			{
				if (side != NodeSide.Bottom)
				{
					if (side != NodeSide.Top)
					{
						return Vector2.left;
					}
					return Vector2.down;
				}
				return Vector2.up;
			}
			return Vector2.right;
		}

		private static int getRotationStepsAntiCW(NodeSide sideA, NodeSide sideB)
		{
			return sideB - sideA + ((sideA > sideB) ? 4 : 0);
		}
	}
}

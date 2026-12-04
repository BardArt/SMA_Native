using System.Collections.Generic;
using UnityEngine;

namespace InputIcons
{
	[CreateAssetMenu(fileName = "IconSet", menuName = "Input Icons/Input Icon Set/Gamepad Icon Set", order = 502)]
	public class InputIconSetGamepadSO : InputIconSetBasicSO
	{
		[Header("Left Stick")]
		public InputSpriteData lStick;

		public InputSpriteData lStick_Up;

		public InputSpriteData lStick_Down;

		public InputSpriteData lStick_Left;

		public InputSpriteData lStick_Right;

		public InputSpriteData lStick_Click;

		[Header("Right Stick")]
		public InputSpriteData rStick;

		public InputSpriteData rStick_Up;

		public InputSpriteData rStick_Down;

		public InputSpriteData rStick_Left;

		public InputSpriteData rStick_Right;

		public InputSpriteData rStick_Click;

		[Header("D-Pad Buttons")]
		public InputSpriteData dPad;

		public InputSpriteData dPad_Up;

		public InputSpriteData dPad_Down;

		public InputSpriteData dPad_Left;

		public InputSpriteData dPad_Right;

		[Header("Action Buttons")]
		public InputSpriteData north;

		public InputSpriteData south;

		public InputSpriteData west;

		public InputSpriteData east;

		[Header("Triggers")]
		public InputSpriteData l1;

		public InputSpriteData l2;

		public InputSpriteData r1;

		public InputSpriteData r2;

		public void InitializeButtons()
		{
			lStick = new InputSpriteData("Left Stick", null, "Left Stick");
			lStick_Up = new InputSpriteData("Left Stick Up", null, "Left Stick/Up");
			lStick_Down = new InputSpriteData("Left Stick Down", null, "Left Stick/Down");
			lStick_Left = new InputSpriteData("Left Stick Left", null, "Left Stick/Left");
			lStick_Right = new InputSpriteData("Left Stick Right", null, "Left Stick/Right");
			lStick_Click = new InputSpriteData("Left Stick Click", null, "Left Stick Press");
			rStick = new InputSpriteData("Right Stick", null, "Right Stick");
			rStick_Up = new InputSpriteData("Right Stick Up", null, "Right Stick/Up");
			rStick_Down = new InputSpriteData("Right Stick Down", null, "Right Stick/Down");
			rStick_Left = new InputSpriteData("Right Stick Left", null, "Right Stick/Left");
			rStick_Right = new InputSpriteData("Right Stick Right", null, "Right Stick/Right");
			rStick_Click = new InputSpriteData("Right Stick Press", null, "Right Stick Press");
			dPad = new InputSpriteData("D-pad", null, "D-Pad");
			dPad_Up = new InputSpriteData("D-pad up", null, "D-Pad/Up");
			dPad_Down = new InputSpriteData("D-pad down", null, "D-Pad/Down");
			dPad_Left = new InputSpriteData("D-pad left", null, "D-Pad/Left");
			dPad_Right = new InputSpriteData("D-pad right", null, "D-Pad/Right");
			north = new InputSpriteData("North", null, "Button North");
			south = new InputSpriteData("South", null, "Button South");
			west = new InputSpriteData("West", null, "Button West");
			east = new InputSpriteData("East", null, "Button East");
			l1 = new InputSpriteData("L1", null, "Left Shoulder");
			l2 = new InputSpriteData("L2", null, "Left Trigger");
			r1 = new InputSpriteData("R1", null, "Right Shoulder");
			r2 = new InputSpriteData("R2", null, "Right Trigger");
		}

		public override List<InputSpriteData> GetAllInputSpriteData()
		{
			List<InputSpriteData> list = new List<InputSpriteData>();
			list.Add(unboundData);
			list.Add(fallbackData);
			list.Add(lStick);
			list.Add(lStick_Up);
			list.Add(lStick_Down);
			list.Add(lStick_Left);
			list.Add(lStick_Right);
			list.Add(lStick_Click);
			list.Add(rStick);
			list.Add(rStick_Up);
			list.Add(rStick_Down);
			list.Add(rStick_Left);
			list.Add(rStick_Right);
			list.Add(rStick_Click);
			list.Add(dPad);
			list.Add(dPad_Up);
			list.Add(dPad_Down);
			list.Add(dPad_Left);
			list.Add(dPad_Right);
			list.Add(north);
			list.Add(south);
			list.Add(west);
			list.Add(east);
			list.Add(l1);
			list.Add(l2);
			list.Add(r1);
			list.Add(r2);
			for (int i = 0; i < customContextIcons.Count; i++)
			{
				list.Add(new InputSpriteData(customContextIcons[i].textMeshStyleTag, customContextIcons[i].customInputContextSprite, customContextIcons[i].textMeshStyleTag, customContextIcons[i].fontCode));
			}
			return list;
		}

		public override void ApplyFontCodes(List<KeyValuePair<string, string>> fontCodes)
		{
			List<InputSpriteData> allInputSpriteData = GetAllInputSpriteData();
			for (int i = 0; i < fontCodes.Count; i++)
			{
				for (int j = 0; j < allInputSpriteData.Count; j++)
				{
					if (fontCodes[i].Key == allInputSpriteData[j].textMeshStyleTag)
					{
						allInputSpriteData[j].SetFontCode(fontCodes[i].Value);
					}
				}
				for (int k = 0; k < customContextIcons.Count; k++)
				{
					if (fontCodes[i].Key == customContextIcons[k].textMeshStyleTag)
					{
						customContextIcons[k].fontCode = fontCodes[i].Value;
					}
				}
			}
		}

		public override void TryGrabSprites()
		{
		}
	}
}

using System;

namespace PixelCrushers.DialogueSystem.UnityGUI
{
	[Serializable]
	public class UnityQTEControls : AbstractUIQTEControls
	{
		public GUIControl[] qteIndicators;

		private int numVisibleQTEIndicators;

		public override bool AreVisible => numVisibleQTEIndicators > 0;

		public UnityQTEControls(GUIControl[] qteIndicators)
		{
			this.qteIndicators = qteIndicators;
		}

		public override void SetActive(bool value)
		{
			if (!value)
			{
				numVisibleQTEIndicators = 0;
				GUIControl[] array = qteIndicators;
				foreach (GUIControl gUIControl in array)
				{
					gUIControl.gameObject.SetActive(value: false);
				}
			}
		}

		public override void ShowIndicator(int index)
		{
			if (IsValidQTEIndex(index) && !IsQTEIndicatorVisible(index))
			{
				qteIndicators[index].gameObject.SetActive(value: true);
				numVisibleQTEIndicators++;
			}
		}

		public override void HideIndicator(int index)
		{
			if (IsValidQTEIndex(index) && IsQTEIndicatorVisible(index))
			{
				qteIndicators[index].gameObject.SetActive(value: false);
				numVisibleQTEIndicators--;
			}
		}

		private bool IsQTEIndicatorVisible(int index)
		{
			return IsValidQTEIndex(index) && qteIndicators[index].gameObject.activeSelf;
		}

		private bool IsValidQTEIndex(int index)
		{
			return 0 <= index && index < qteIndicators.Length;
		}
	}
}

using System;

namespace PixelCrushers.DialogueSystem
{
	[Serializable]
	public abstract class AbstractDialogueUIControls : AbstractUIControls
	{
		public abstract AbstractUISubtitleControls NPCSubtitle { get; }

		public abstract AbstractUISubtitleControls PCSubtitle { get; }

		public abstract AbstractUIResponseMenuControls ResponseMenu { get; }

		public abstract void ShowPanel();

		public override void SetActive(bool value)
		{
			NPCSubtitle.SetActive(value);
			PCSubtitle.SetActive(value);
			ResponseMenu.SetActive(value);
		}
	}
}

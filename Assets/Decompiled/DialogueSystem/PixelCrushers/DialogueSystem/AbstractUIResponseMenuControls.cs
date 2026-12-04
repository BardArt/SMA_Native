using System;
using UnityEngine;

namespace PixelCrushers.DialogueSystem
{
	[Serializable]
	public abstract class AbstractUIResponseMenuControls : AbstractUIControls
	{
		public ResponseButtonAlignment buttonAlignment;

		public bool showUnusedButtons;

		public abstract AbstractUISubtitleControls SubtitleReminder { get; }

		protected abstract void ClearResponseButtons();

		protected abstract void SetResponseButtons(Response[] responses, Transform target);

		public abstract void StartTimer(float timeout);

		public virtual void ShowResponses(Subtitle subtitle, Response[] responses, Transform target)
		{
			if (responses != null && responses.Length > 0)
			{
				SubtitleReminder.ShowSubtitle(subtitle);
				ClearResponseButtons();
				SetResponseButtons(responses, target);
				Show();
			}
			else
			{
				Hide();
			}
		}

		public virtual void SetPCPortrait(Texture2D portraitTexture, string portraitName)
		{
		}

		public virtual void SetActorPortraitTexture(string actorName, Texture2D portraitTexture)
		{
		}
	}
}

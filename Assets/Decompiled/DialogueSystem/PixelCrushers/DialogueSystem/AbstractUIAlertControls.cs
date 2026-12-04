using System;

namespace PixelCrushers.DialogueSystem
{
	[Serializable]
	public abstract class AbstractUIAlertControls : AbstractUIControls
	{
		protected float alertDoneTime;

		public abstract bool IsVisible { get; }

		public virtual bool IsDone => DialogueTime.time > alertDoneTime;

		public abstract void SetMessage(string message, float duration);

		public virtual void ShowMessage(string message, float duration)
		{
			if (!string.IsNullOrEmpty(message))
			{
				alertDoneTime = DialogueTime.time + duration;
				SetMessage(message, duration);
				Show();
			}
			else
			{
				Hide();
			}
		}
	}
}

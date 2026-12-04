using UnityEngine;

namespace PixelCrushers.DialogueSystem.UnityGUI
{
	[AddComponentMenu("Dialogue System/UI/Unity GUI/Controls/GUI Image")]
	public class GUIImage : GUIVisibleControl
	{
		public GUIImageParams image = new GUIImageParams();

		public ImageAnimation imageAnimation = new ImageAnimation();

		public override void DrawSelf(Vector2 relativeMousePosition)
		{
			if (image != null)
			{
				if (imageAnimation.animate)
				{
					imageAnimation.DrawAnimation(base.rect, image.texture);
				}
				else
				{
					image.Draw(base.rect, base.HasAlpha, base.Alpha);
				}
			}
		}

		public override void Refresh()
		{
			base.Refresh();
			if (imageAnimation.animate)
			{
				imageAnimation.RefreshAnimation(image.texture);
			}
		}
	}
}

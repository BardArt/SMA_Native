using UnityEngine;

namespace PixelCrushers.DialogueSystem
{
	[AddComponentMenu("Dialogue System/UI/Unity UI/Dialogue/Animated Portrait")]
	public class AnimatedPortrait : MonoBehaviour
	{
		[Tooltip("Animator controller that runs this actor's animated portrait. It should animate an Image component, not a SpriteRenderer.")]
		public RuntimeAnimatorController animatorController;
	}
}

using UnityEngine;
using UnityEngine.UI;

namespace PixelCrushers.DialogueSystem
{
	[HelpURL("http://pixelcrushers.com/dialogue_system/manual/html/unity_u_i_selector_display.html")]
	[AddComponentMenu("Dialogue System/UI/Unity UI/Selection/Unity UI Selector Elements")]
	public class UnityUISelectorElements : MonoBehaviour
	{
		public Graphic mainGraphic;

		public Text nameText;

		public Text useMessageText;

		public Color inRangeColor = Color.yellow;

		public Color outOfRangeColor = Color.gray;

		public Graphic reticleInRange;

		public Graphic reticleOutOfRange;

		public UnityUISelectorDisplay.AnimationTransitions animationTransitions = new UnityUISelectorDisplay.AnimationTransitions();

		public static UnityUISelectorElements instance;

		private void Awake()
		{
			instance = this;
		}
	}
}

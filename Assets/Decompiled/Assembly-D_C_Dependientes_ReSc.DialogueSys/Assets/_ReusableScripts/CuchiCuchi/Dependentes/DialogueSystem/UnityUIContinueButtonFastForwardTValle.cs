using PixelCrushers.DialogueSystem;
using UnityEngine;
using UnityEngine.UI;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem
{
	[HelpURL("http://pixelcrushers.com/dialogue_system/manual/html/unity_u_i_dialogue_u_i.html#unityUIDialogueUIContinueButtonFastForward")]
	[AddComponentMenu("Dialogue System/UI/Unity UI/Effects/Unity UI Continue Button Fast Forward TValle")]
	public class UnityUIContinueButtonFastForwardTValle : MonoBehaviour
	{
		[Tooltip("Dialogue UI that the continue button affects.")]
		public UnityUIDialogueUI dialogueUI;

		[Tooltip("Typewriter effect to fast forward if it's not done playing.")]
		public UnityUITypewriterEffect typewriterEffect;

		[Tooltip("Hide the continue button when continuing.")]
		public bool hideContinueButtonOnContinue;

		private Button continueButton;

		public float continueDelay = 0.125f;

		private float m_LastPressTime;

		public virtual void Awake()
		{
			if (dialogueUI == null)
			{
				dialogueUI = Tools.GetComponentAnywhere<UnityUIDialogueUI>(base.gameObject);
			}
			if (typewriterEffect == null)
			{
				typewriterEffect = GetComponentInChildren<UnityUITypewriterEffect>();
			}
			continueButton = GetComponent<Button>();
		}

		public virtual void OnFastForward()
		{
			if (m_LastPressTime + continueDelay > Time.unscaledTime)
			{
				return;
			}
			m_LastPressTime = Time.unscaledTime;
			if (typewriterEffect != null && typewriterEffect.IsPlaying)
			{
				typewriterEffect.Stop();
				return;
			}
			if (hideContinueButtonOnContinue && continueButton != null)
			{
				continueButton.gameObject.SetActive(value: false);
			}
			if (dialogueUI != null)
			{
				dialogueUI.OnContinue();
			}
		}
	}
}

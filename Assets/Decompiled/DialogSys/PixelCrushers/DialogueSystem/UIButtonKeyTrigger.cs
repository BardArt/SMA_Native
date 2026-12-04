using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace PixelCrushers.DialogueSystem
{
	[HelpURL("http://pixelcrushers.com/dialogue_system/manual/html/unity_u_i_dialogue_u_i.html#unityUIDialogueUINavigation")]
	[AddComponentMenu("Dialogue System/UI/Unity UI/Effects/UI Button Key Trigger")]
	public class UIButtonKeyTrigger : MonoBehaviour
	{
		public KeyCode key;

		public string buttonName = string.Empty;

		private Button button;

		private void Awake()
		{
			button = GetComponent<Button>();
			if (button == null)
			{
				base.enabled = false;
			}
		}

		private void Update()
		{
			if (!DialogueManager.IsDialogueSystemInputDisabled() && !(EventSystem.current == null) && (Input.GetKeyDown(key) || (!string.IsNullOrEmpty(buttonName) && DialogueManager.GetInputButtonDown(buttonName))))
			{
				PointerEventData eventData = new PointerEventData(EventSystem.current);
				ExecuteEvents.Execute(button.gameObject, eventData, ExecuteEvents.submitHandler);
			}
		}
	}
}

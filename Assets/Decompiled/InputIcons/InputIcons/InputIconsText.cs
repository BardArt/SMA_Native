using TMPro;
using UnityEngine;

namespace InputIcons
{
	public class InputIconsText : MonoBehaviour
	{
		[SerializeField]
		private TextMeshProUGUI textMeshProUGUI;

		[SerializeField]
		private TextMeshPro textMeshPro;

		public void SetDirty()
		{
			if ((bool)textMeshProUGUI)
			{
				textMeshProUGUI.SetAllDirty();
			}
			if ((bool)textMeshPro)
			{
				textMeshPro.SetAllDirty();
			}
		}

		private void Reset()
		{
			textMeshProUGUI = GetComponent<TextMeshProUGUI>();
			textMeshPro = GetComponent<TextMeshPro>();
		}

		private void OnEnable()
		{
			InputIconsManagerSO.RegisterInputIconsText(this);
		}

		private void OnDisable()
		{
			InputIconsManagerSO.UnregisterInputIconsText(this);
		}
	}
}

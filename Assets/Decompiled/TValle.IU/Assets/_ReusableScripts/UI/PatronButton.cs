using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Assets._ReusableScripts.UI
{
	[RequireComponent(typeof(Button))]
	public class PatronButton : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
	{
		public Texture2D patronCursor;

		public string link;

		private void Start()
		{
			GetComponent<Button>().onClick.AddListener(PatronClick);
		}

		private void OnDisable()
		{
			Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);
		}

		public void PatronClick()
		{
			Application.OpenURL(link);
		}

		public void OnPointerEnter(PointerEventData eventData)
		{
			if (patronCursor != null)
			{
				Cursor.SetCursor(patronCursor, Vector2.zero, CursorMode.Auto);
			}
		}

		public void OnPointerExit(PointerEventData eventData)
		{
			Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);
		}
	}
}

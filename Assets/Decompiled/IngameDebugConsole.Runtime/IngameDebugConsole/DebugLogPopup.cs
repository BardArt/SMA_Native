using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace IngameDebugConsole
{
	public class DebugLogPopup : MonoBehaviour, IPointerClickHandler, IEventSystemHandler, IBeginDragHandler, IDragHandler, IEndDragHandler
	{
		private RectTransform popupTransform;

		private Vector2 halfSize;

		private Image backgroundImage;

		private CanvasGroup canvasGroup;

		[SerializeField]
		private DebugLogManager debugManager;

		[SerializeField]
		private TextMeshProUGUI newInfoCountText;

		[SerializeField]
		private TextMeshProUGUI newWarningCountText;

		[SerializeField]
		private TextMeshProUGUI newErrorCountText;

		[SerializeField]
		private Color alertColorInfo;

		[SerializeField]
		private Color alertColorWarning;

		[SerializeField]
		private Color alertColorError;

		private int newInfoCount;

		private int newWarningCount;

		private int newErrorCount;

		private Color normalColor;

		private bool isPopupBeingDragged;

		private Vector2 normalizedPosition;

		private IEnumerator moveToPosCoroutine;

		public bool IsVisible { get; private set; }

		private void Awake()
		{
			popupTransform = (RectTransform)base.transform;
			backgroundImage = GetComponent<Image>();
			canvasGroup = GetComponent<CanvasGroup>();
			normalColor = backgroundImage.color;
			halfSize = popupTransform.sizeDelta * 0.5f;
			Vector2 anchoredPosition = popupTransform.anchoredPosition;
			if (anchoredPosition.x != 0f || anchoredPosition.y != 0f)
			{
				normalizedPosition = anchoredPosition.normalized;
			}
			else
			{
				normalizedPosition = new Vector2(0.5f, 0f);
			}
		}

		public void NewLogsArrived(int newInfo, int newWarning, int newError)
		{
			if (newInfo > 0)
			{
				newInfoCount += newInfo;
				newInfoCountText.text = newInfoCount.ToString();
			}
			if (newWarning > 0)
			{
				newWarningCount += newWarning;
				newWarningCountText.text = newWarningCount.ToString();
			}
			if (newError > 0)
			{
				newErrorCount += newError;
				newErrorCountText.text = newErrorCount.ToString();
			}
			if (newErrorCount > 0)
			{
				backgroundImage.color = alertColorError;
			}
			else if (newWarningCount > 0)
			{
				backgroundImage.color = alertColorWarning;
			}
			else
			{
				backgroundImage.color = alertColorInfo;
			}
		}

		private void ResetValues()
		{
			newInfoCount = 0;
			newWarningCount = 0;
			newErrorCount = 0;
			newInfoCountText.text = "0";
			newWarningCountText.text = "0";
			newErrorCountText.text = "0";
			backgroundImage.color = normalColor;
		}

		private IEnumerator MoveToPosAnimation(Vector2 targetPos)
		{
			float modifier = 0f;
			Vector2 initialPos = popupTransform.anchoredPosition;
			while (modifier < 1f)
			{
				modifier += 4f * Time.unscaledDeltaTime;
				popupTransform.anchoredPosition = Vector2.Lerp(initialPos, targetPos, modifier);
				yield return null;
			}
		}

		public void OnPointerClick(PointerEventData data)
		{
			if (!isPopupBeingDragged)
			{
				debugManager.ShowLogWindow();
			}
		}

		public void Show()
		{
			canvasGroup.blocksRaycasts = true;
			canvasGroup.alpha = debugManager.popupOpacity;
			IsVisible = true;
			ResetValues();
			UpdatePosition(immediately: true);
		}

		public void Hide()
		{
			canvasGroup.blocksRaycasts = false;
			canvasGroup.alpha = 0f;
			IsVisible = false;
			isPopupBeingDragged = false;
		}

		public void OnBeginDrag(PointerEventData data)
		{
			isPopupBeingDragged = true;
			if (moveToPosCoroutine != null)
			{
				StopCoroutine(moveToPosCoroutine);
				moveToPosCoroutine = null;
			}
		}

		public void OnDrag(PointerEventData data)
		{
			if (RectTransformUtility.ScreenPointToLocalPointInRectangle(debugManager.canvasTR, data.position, data.pressEventCamera, out var localPoint))
			{
				popupTransform.anchoredPosition = localPoint;
			}
		}

		public void OnEndDrag(PointerEventData data)
		{
			isPopupBeingDragged = false;
			UpdatePosition(immediately: false);
		}

		public void UpdatePosition(bool immediately)
		{
			Vector2 size = debugManager.canvasTR.rect.size;
			float x = size.x;
			float y = size.y;
			float x2 = 0f;
			float y2 = 0f;
			_ = debugManager.popupAvoidsScreenCutout;
			Vector2 vector = size * 0.5f + (immediately ? new Vector2(normalizedPosition.x * x, normalizedPosition.y * y) : (popupTransform.anchoredPosition - new Vector2(x2, y2)));
			float x3 = vector.x;
			float num = x - x3;
			float y3 = vector.y;
			float num2 = y - y3;
			float num3 = Mathf.Min(x3, num);
			float num4 = Mathf.Min(y3, num2);
			if (num3 < num4)
			{
				vector = ((!(x3 < num)) ? new Vector2(x - halfSize.x, vector.y) : new Vector2(halfSize.x, vector.y));
				vector.y = Mathf.Clamp(vector.y, halfSize.y, y - halfSize.y);
			}
			else
			{
				vector = ((!(y3 < num2)) ? new Vector2(vector.x, y - halfSize.y) : new Vector2(vector.x, halfSize.y));
				vector.x = Mathf.Clamp(vector.x, halfSize.x, x - halfSize.x);
			}
			vector -= size * 0.5f;
			normalizedPosition.Set(vector.x / x, vector.y / y);
			vector += new Vector2(x2, y2);
			if (moveToPosCoroutine != null)
			{
				StopCoroutine(moveToPosCoroutine);
				moveToPosCoroutine = null;
			}
			if (immediately)
			{
				popupTransform.anchoredPosition = vector;
				return;
			}
			moveToPosCoroutine = MoveToPosAnimation(vector);
			StartCoroutine(moveToPosCoroutine);
		}
	}
}

using System;
using System.Collections;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts;
using PixelCrushers.DialogueSystem;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Assets.TValle.IU.Runtime
{
	public class MsgFlotanteTemporal : AplicableCustomMonobehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler, IPointerClickHandler
	{
		private static int m_count;

		[SerializeField]
		private TextMeshProUGUI m_title;

		[SerializeField]
		private TextMeshProUGUI m_text;

		[SerializeField]
		private float m_velocidad = 1f;

		[NonSerialized]
		private bool m_ocultando;

		private RectTransform m_transform;

		private CanvasScaler m_CanvasScaler;

		[SerializeReference]
		private ModificadorDeBool m_canHideCursor;

		private Action<object> m_textClickedCallBack;

		private Coroutine m_moveInRutine;

		public static int count => m_count;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_transform = GetComponent<RectTransform>();
			if (m_transform == null)
			{
				throw new ArgumentNullException("m_transform", "m_transform null reference.");
			}
			m_CanvasScaler = GetComponentInParent<CanvasScaler>();
			if (m_CanvasScaler == null)
			{
				throw new ArgumentNullException("m_CanvasScaler", "m_CanvasScaler null reference.");
			}
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			m_canHideCursor = Singleton<ConfiguracionGeneralDeMouse>.instance.canHideCursorModificableAnd.ObtenerModificadorNotNull(this);
			m_count++;
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			m_canHideCursor?.TryRemoverDeOwner();
			m_count--;
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
		}

		public void Mostrar(string title, string msg, float duracion, bool waitInFront, float? titleFontSize = null, float? msgFontSize = null, Action<object> OnTextClicked = null)
		{
			m_title.text = title;
			m_text.text = msg;
			m_textClickedCallBack = OnTextClicked;
			if (titleFontSize.HasValue)
			{
				m_title.enableAutoSizing = false;
				m_title.fontSize = titleFontSize.Value;
			}
			if (msgFontSize.HasValue)
			{
				m_text.enableAutoSizing = false;
				m_text.fontSize = msgFontSize.Value;
			}
			m_moveInRutine = StartCoroutine(MoveIn(duracion, waitInFront));
		}

		public void Ocultar()
		{
			StopAllCoroutines();
			StartCoroutine(MoveOut());
		}

		private IEnumerator MoveIn(float duracion, bool waitInFront)
		{
			Vector2 target = m_transform.anchoredPosition;
			Vector2 targetConver = m_transform.anchoredPosition + new Vector2(0f, 100f);
			m_transform.anchoredPosition = new Vector2(0f, 0f - m_transform.sizeDelta.y + 20f);
			Vector2 vector;
			do
			{
				yield return null;
				vector = (DialogueManager.IsConversationActive ? targetConver : target);
				m_transform.anchoredPosition = Vector2.MoveTowards(m_transform.anchoredPosition, vector, m_CanvasScaler.referenceResolution.y * m_velocidad * Time.deltaTime);
			}
			while (!MathfExtension.AlmostEqual(m_transform.anchoredPosition, vector, 0.1f));
			Coroutine waitMoving = StartCoroutine(WaitInMoving());
			m_moveInRutine = StartCoroutine(WaitInFront(duracion, waitInFront, waitMoving));
		}

		private IEnumerator WaitInMoving()
		{
			Vector2 target = m_transform.anchoredPosition;
			Vector2 targetConver = m_transform.anchoredPosition + new Vector2(0f, 100f);
			while (true)
			{
				yield return null;
				m_transform.anchoredPosition = Vector2.MoveTowards(m_transform.anchoredPosition, DialogueManager.IsConversationActive ? targetConver : target, m_CanvasScaler.referenceResolution.y * m_velocidad * Time.deltaTime);
			}
		}

		private IEnumerator WaitInFront(float duracion, bool waitInFront, Coroutine waitMoving)
		{
			if (waitInFront)
			{
				while (base.transform.parent != null && base.transform.GetSiblingIndex() != base.transform.parent.childCount - 1)
				{
					yield return null;
				}
			}
			yield return new WaitForSeconds(duracion);
			StopCoroutine(waitMoving);
			StartCoroutine(MoveOut());
		}

		private IEnumerator MoveOut()
		{
			Vector2 vector;
			do
			{
				yield return null;
				vector = new Vector2(0f, m_CanvasScaler.referenceResolution.y);
				m_transform.anchoredPosition = Vector2.MoveTowards(m_transform.anchoredPosition, vector, m_CanvasScaler.referenceResolution.y * m_velocidad * Time.deltaTime);
			}
			while (!MathfExtension.AlmostEqual(m_transform.anchoredPosition, vector, 0.1f));
			UnityEngine.Object.Destroy(base.gameObject);
		}

		void IPointerEnterHandler.OnPointerEnter(PointerEventData eventData)
		{
			if (m_canHideCursor != null)
			{
				m_canHideCursor.valor.valor = false;
			}
		}

		void IPointerExitHandler.OnPointerExit(PointerEventData eventData)
		{
			if (m_canHideCursor != null)
			{
				m_canHideCursor.valor.valor = true;
			}
		}

		void IPointerClickHandler.OnPointerClick(PointerEventData eventData)
		{
			if (eventData.pointerCurrentRaycast.gameObject == m_text.gameObject)
			{
				m_textClickedCallBack?.Invoke(this);
			}
		}
	}
}

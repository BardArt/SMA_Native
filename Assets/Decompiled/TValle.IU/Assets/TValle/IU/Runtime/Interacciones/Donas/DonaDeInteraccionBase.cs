using System;
using System.Collections.Generic;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.IU.Runtime.Globales;
using Assets._ReusableScripts;
using Assets._ReusableScripts.UI.Drawing.Elementos.Abstracts;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Assets.TValle.IU.Runtime.Interacciones.Donas
{
	public abstract class DonaDeInteraccionBase<T_DonaDeInteraccion, T_Button> : DonaDeInteraccionBase where T_DonaDeInteraccion : DonaDeInteraccionBase<T_DonaDeInteraccion, T_Button> where T_Button : UIElemento, IUIElementoConValor
	{
		[ReadOnlyUI]
		[SerializeField]
		protected List<T_Button> m_drawing = new List<T_Button>();

		public override bool isDrawing => m_drawing.Count > 0;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			if (centroDePuntos == null)
			{
				throw new ArgumentNullException("centroDePuntos", "centroDePuntos null reference.");
			}
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			m_canShowConfigGeneralMod = Singleton<ConfiguracionGeneralDeVentanasPrincipales>.instance.canShowConfigPanel.ObtenerModificadorNotNull(this);
			m_canHideCursor = Singleton<ConfiguracionGeneralDeMouse>.instance?.canHideCursorModificableAnd.ObtenerModificadorNotNull(this);
			UpdatePanelAndCursor();
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			StopDrawing();
			m_canShowConfigGeneralMod?.TryRemoverDeOwner();
			m_canHideCursor?.TryRemoverDeOwner();
			m_canShowConfigGeneralMod = null;
			m_canHideCursor = null;
		}

		public override void StopDrawing()
		{
			m_currentUser = null;
			if (m_drawing.Count > 0)
			{
				OnStateChanging(drawing: false);
			}
			foreach (T_Button item in m_drawing)
			{
				UnityEngine.Object.Destroy(item.gameObject);
			}
			m_drawing.Clear();
			m_callBacksDeItemsDeDona.Clear();
			UpdatePanelAndCursor();
		}

		public void Draw(Component user, T_Button template, IReadOnlyList<Item> items)
		{
			if (template == null)
			{
				throw new ArgumentNullException("template", "template null reference.");
			}
			template.gameObject.SetActive(value: false);
			StopDrawing();
			if (items.Count == 0)
			{
				return;
			}
			if (items.Count > 0)
			{
				OnStateChanging(drawing: true);
			}
			float value = distanceFromCenter + (float)items.Count * distancePerItem;
			value = Mathf.Clamp(value, distanceFromCenter, distanceFromCenter * 2.5f);
			for (int i = 0; i < items.Count; i++)
			{
				Item item = items[i];
				Vector3 localPosition = Quaternion.AngleAxis(angleOfIndex(items.Count, i), forward) * up * value;
				T_Button val = UnityEngine.Object.Instantiate(template, centroDePuntos, worldPositionStays: false);
				val.transform.localPosition = localPosition;
				ApplyInitialStateToButtonInstance(val, item);
				if (item.grayOut)
				{
					Image[] components = val.GetComponents<Image>();
					for (int j = 0; j < components.Length; j++)
					{
						Color gray = Color.gray;
						gray.a = 0.333f;
						components[j].color = gray;
					}
				}
				val.gameObject.SetActive(value: true);
				if (val is IUIElementoConLabel iUIElementoConLabel)
				{
					if (item.grayOut)
					{
						Color color = iUIElementoConLabel.label.color;
						color.a = 0.444f;
						iUIElementoConLabel.label.color = color;
					}
					iUIElementoConLabel.SetLocalizedText(item.text);
				}
				if (!string.IsNullOrEmpty(item.modelo) && item.modeloInstanceType != null)
				{
					val.Bind(item.modelo, item.modeloInstanceType, isListItem: false);
				}
				AddListenersToButtonInstance(val, item);
				if (item.clickedCallbackCompleto != null)
				{
					m_callBacksDeItemsDeDona.Add(val, item.clickedCallbackCompleto);
				}
				m_drawing.Add(val);
			}
			m_currentUser = user;
			UpdatePanelAndCursor();
		}

		protected abstract void ApplyInitialStateToButtonInstance(T_Button instance, Item config);

		protected abstract void AddListenersToButtonInstance(T_Button instance, Item config);

		protected void UpdatePanelAndCursor()
		{
			if (isDrawing)
			{
				if (m_canShowConfigGeneralMod != null)
				{
					m_canShowConfigGeneralMod.valor.valor = false;
				}
				if (m_canHideCursor != null)
				{
					m_canHideCursor.valor.valor = false;
				}
			}
			else
			{
				if (m_canShowConfigGeneralMod != null)
				{
					m_canShowConfigGeneralMod.valor.valor = true;
				}
				if (m_canHideCursor != null)
				{
					m_canHideCursor.valor.valor = true;
				}
			}
		}
	}
	public abstract class DonaDeInteraccionBase : CustomMonobehaviour
	{
		public delegate void ChangingEventHandler(bool drawing, DonaDeInteraccionBase sender);

		[Serializable]
		public class Item
		{
			public string text;

			public bool grayOut;

			public bool hidden;

			public UnityAction clickedCallback;

			public UnityAction<IUIElementoConValor, DonaDeInteraccionBase> clickedCallbackCompleto;

			public string modelo;

			public Type modeloInstanceType;
		}

		protected Dictionary<IUIElementoConValor, UnityAction<IUIElementoConValor, DonaDeInteraccionBase>> m_callBacksDeItemsDeDona = new Dictionary<IUIElementoConValor, UnityAction<IUIElementoConValor, DonaDeInteraccionBase>>();

		public RectTransform centroDePuntos;

		public Vector3 up = Vector3.up;

		public Vector3 forward = Vector3.forward;

		[Range(0f, 1f)]
		public float fixDeAngulosAmount = 0.333f;

		public float fixDeAngulosPower = 2f;

		public float distanceFromCenter = 100f;

		public float distancePerItem = 8f;

		[SerializeField]
		protected Component m_currentUser;

		[SerializeField]
		protected ModificadorDeBool m_canShowConfigGeneralMod;

		[SerializeField]
		protected ModificadorDeBool m_canHideCursor;

		public abstract bool isDrawing { get; }

		public Component currentUser => m_currentUser;

		public event ChangingEventHandler changingState;

		public abstract void StopDrawing();

		protected void OnStateChanging(bool drawing)
		{
			this.changingState?.Invoke(drawing, this);
		}

		protected float angleOfIndex(int cantidadDeOpciones, int index)
		{
			float num = 360f / (float)cantidadDeOpciones;
			float num2 = num * (float)index;
			float angle = num2 - 45f;
			angle = angle.ToAngle();
			float num3 = 1f;
			float num4 = Mathf.Lerp(t: (!(angle <= 180f)) ? MathfExtension.InverseLerpAlMedio(180f, 270f, 360f, angle) : MathfExtension.InverseLerpAlMedio(0f, 90f, 180f, angle), a: fixDeAngulosAmount, b: 0f - fixDeAngulosAmount);
			float num5 = ((num4 < 0f) ? (-1f) : 1f);
			num4 = Mathf.Abs(num4).OutPow(fixDeAngulosPower) * num5;
			return num2 + num * num4;
		}
	}
}

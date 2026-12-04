using System;
using System.Collections.Generic;
using Assets.TValle.IU.Runtime.Drawing.Elementos.Paneles.Abstracts;
using Assets._ReusableScripts.UI.Drawing.Elementos.Abstracts;
using UnityEngine;
using UnityEngine.UI;

namespace Assets._ReusableScripts.UI.Drawing.Elementos
{
	[RequireComponent(typeof(Image))]
	public class ScrollablePanel : UIElemento, IUIPanel, IUIElemento, IUIPanelConControles, IUIPanelConBotones, IUIPanelConTitulo
	{
		private Dictionary<string, IUIElemento> m_elementos = new Dictionary<string, IUIElemento>();

		public Transform panelForItems;

		public Transform panelParaBotones;

		public Transform panelParaControles;

		public ScrollRect scrollRect;

		public Scrollbar scrollbar;

		[Tooltip("puede ser null")]
		[SerializeField]
		private Image m_panel;

		public Image panel => m_panel;

		public Transform padreParaItemsPrimario => panelForItems;

		public Transform padreParaControles => panelParaControles;

		public Transform padreParaBotones => panelParaBotones;

		public virtual Transform padreParaTitulos => padreParaItemsPrimario;

		Scrollbar IUIPanel.scrollbar => scrollbar;

		public override ScrollRect scrollRectUI => scrollRect;

		public override bool requiereFixDeScrollRect => true;

		public IReadOnlyDictionary<string, IUIElemento> elementoPorModelo => m_elementos;

		public int getParentCount => 1;

		public virtual void AddElementos(IEnumerable<KeyValuePair<string, IUIElemento>> pares)
		{
			if (base.isBinded)
			{
				throw new NotSupportedException();
			}
			foreach (KeyValuePair<string, IUIElemento> pare in pares)
			{
				if (elementoPorModelo.ContainsKey(pare.Key))
				{
					Debug.LogError("Panel: " + base.name + ", ya contiene elemento: " + pare.Key, this);
				}
				else
				{
					m_elementos.Add(pare.Key, pare.Value);
				}
			}
		}

		public virtual void AddElementOnAsyncMode(string model, IUIElemento element)
		{
			if (elementoPorModelo.ContainsKey(model))
			{
				Debug.LogError("Panel: " + base.name + ", ya contiene elemento: " + model, this);
			}
			else
			{
				m_elementos.Add(model, element);
			}
		}

		public void ReplaceElemento(IUIElemento elemento)
		{
			if (!m_elementos.ContainsKey(elemento.modelName))
			{
				Debug.LogError("Panel: " + base.name + ", no contiene elemento: " + elemento.modelName, this);
			}
			else
			{
				m_elementos[elemento.modelName] = elemento;
			}
		}

		public void AddBotones(IEnumerable<KeyValuePair<string, IUIElemento>> pares)
		{
			foreach (KeyValuePair<string, IUIElemento> pare in pares)
			{
				if (elementoPorModelo.ContainsKey(pare.Key))
				{
					Debug.LogError("Panel: " + base.name + ", ya contiene elemento: " + pare.Key, this);
				}
				else
				{
					m_elementos.Add(pare.Key, pare.Value);
				}
			}
		}

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			if (m_panel == null)
			{
				m_panel = GetComponent<Image>();
			}
			if (panelForItems == null)
			{
				throw new ArgumentNullException("panelForItems", "panelForItems null reference.");
			}
			if (panelParaBotones == null)
			{
				throw new ArgumentNullException("panelParaBotones", "panelParaBotones null reference.");
			}
			if (panelParaControles == null)
			{
				throw new ArgumentNullException("panelParaControles", "panelParaControles null reference.");
			}
			if (scrollRect == null)
			{
				throw new ArgumentNullException("scrollRect", "scrollRect null reference.");
			}
			if (scrollbar == null)
			{
				throw new ArgumentNullException("scrollbar", "scrollbar null reference.");
			}
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			if (GetComponentInParent<ScrollRect>()?.isActiveAndEnabled == true)
			{
				scrollRect.enabled = false;
				scrollbar.transform.parent.gameObject.SetActive(value: false);
			}
		}

		public Transform GetParentPara(int index)
		{
			return padreParaItemsPrimario;
		}

		string IUIElemento.name => base.name;

		Transform IUIElemento.transform => base.transform;
	}
}

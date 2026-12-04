using System;
using System.Collections.Generic;
using Assets.TValle.IU.Runtime.Drawing.Elementos.Paneles.Abstracts;
using Assets._ReusableScripts.UI.Drawing.Elementos.Abstracts;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.TValle.IU.Runtime.Drawing.Elementos.Paneles
{
	[RequireComponent(typeof(Image))]
	public class NestedContainer : UIElemento, IUIPanel, IUIElemento, IUIPanelConBotones, IUIPanelConTitulo, IUIPanelConControles
	{
		private Dictionary<string, IUIElemento> m_elementos = new Dictionary<string, IUIElemento>();

		public Transform panelParaBotones;

		public Transform panelForItems;

		public Transform panelParaControles;

		public ScrollRect scrollRect;

		public Scrollbar scrollbar;

		private Image m_panel;

		public Image panel => m_panel;

		public Transform padreParaItemsPrimario => panelForItems;

		public Transform padreParaBotones => panelParaBotones;

		public Transform padreParaControles => panelParaControles;

		Scrollbar IUIPanel.scrollbar => scrollbar;

		public IReadOnlyDictionary<string, IUIElemento> elementoPorModelo => m_elementos;

		public virtual Transform padreParaTitulos => padreParaItemsPrimario;

		public int getParentCount => 1;

		public void AddElementos(IEnumerable<KeyValuePair<string, IUIElemento>> pares)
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
			m_panel = GetComponent<Image>();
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
		}

		public Transform GetParentPara(int index)
		{
			return padreParaItemsPrimario;
		}

		public void AddElementOnAsyncMode(string model, IUIElemento element)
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

		string IUIElemento.name => base.name;

		Transform IUIElemento.transform => base.transform;
	}
}

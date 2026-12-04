using System;
using System.Collections.Generic;
using Assets.TValle.IU.Runtime.Drawing.Elementos.Paneles.Abstracts;
using Assets._ReusableScripts.UI.Drawing.Elementos.Abstracts;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.TValle.IU.Runtime.Drawing.Elementos.Paneles
{
	public class Panel1by1 : UIElemento, IUIPanel, IUIElemento, IUIPanelConControles, IUIMultiPanel, IUIPanelConTitulo, IUIPanelConBotones, IUIPanelConSuperiorPanel
	{
		private Dictionary<string, IUIElemento> m_elementos = new Dictionary<string, IUIElemento>();

		public Transform panelParaTitulos;

		public Transform panelParaControles;

		public Transform panelForItemsPrimario;

		public Transform panelForItemsSegundario;

		public Transform panelParaBotones;

		public Transform panelSuperior;

		private Image m_panel;

		public Image panel => m_panel;

		public Transform padreParaTitulos => panelParaTitulos;

		public Transform padreParaItemsPrimario => panelForItemsPrimario;

		public Transform padreParaControles => panelParaControles;

		public Transform padreParaItemsSegundario => panelForItemsSegundario;

		public Transform padreParaBotones => panelParaBotones;

		public Scrollbar scrollbar => null;

		public IReadOnlyDictionary<string, IUIElemento> elementoPorModelo => m_elementos;

		public int getParentCount => 2;

		public void AddElementos(IEnumerable<KeyValuePair<string, IUIElemento>> pares)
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
			if (panelParaTitulos == null)
			{
				throw new ArgumentNullException("panelParaTitulos", "panelParaTitulos null reference.");
			}
			if (panelForItemsPrimario == null)
			{
				throw new ArgumentNullException("panelForItemsPrimario", "panelForItemsPrimario null reference.");
			}
			if (panelForItemsSegundario == null)
			{
				throw new ArgumentNullException("panelForItemsSegundario", "panelForItemsSegundario null reference.");
			}
			if (panelParaControles == null)
			{
				throw new ArgumentNullException("panelParaControles", "panelParaControles null reference.");
			}
			if (panelParaBotones == null)
			{
				throw new ArgumentNullException("panelParaBotones", "panelParaBotones null reference.");
			}
			if (panelSuperior == null)
			{
				throw new ArgumentNullException("panelSuperior", "panelSuperior null reference.");
			}
		}

		public Transform GetParentPara(int index)
		{
			return index switch
			{
				0 => panelForItemsPrimario, 
				1 => panelForItemsSegundario, 
				_ => throw new ArgumentOutOfRangeException(index.ToString()), 
			};
		}

		public void CheckIsVisible()
		{
			if (!padreParaTitulos.gameObject.activeSelf && !padreParaControles.gameObject.activeSelf)
			{
				panelSuperior.gameObject.SetActive(value: false);
			}
			else
			{
				panelSuperior.gameObject.SetActive(value: true);
			}
		}

		public void AddElementOnAsyncMode(string model, IUIElemento element)
		{
			throw new NotSupportedException();
		}

		string IUIElemento.name => base.name;

		Transform IUIElemento.transform => base.transform;
	}
}

using System;
using System.Collections.Generic;
using System.Linq;
using Assets.TValle.IU.Runtime.Drawing;
using Assets.TValle.IU.Runtime.Drawing.Elementos.Paneles.Abstracts;
using Assets.TValle.IU.Runtime.Drawing.Paneles;
using Assets.TValle.IU.Runtime.Drawing.Paneles.Modelos;
using Assets._ReusableScripts.UI.Drawing.Elementos.Abstracts;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.TValle.IU.Runtime.Modales
{
	public class MakeoverPortraitsDialog : UIElemento, IUIPanel, IUIElemento
	{
		[SerializeField]
		private Transform m_itemsTransform;

		[SerializeField]
		private Image m_panel;

		[SerializeField]
		private GenericUserPanel m_genericUserPanel;

		[SerializeField]
		private MakeoverPanelDePortraits m_PanelDePortraits;

		private Dictionary<string, IUIElemento> m_elementos = new Dictionary<string, IUIElemento>();

		public Transform padreParaItemsPrimario => m_itemsTransform;

		public GenericUserPanel genericUserPanel => m_genericUserPanel;

		public MakeoverPanelDePortraits panelDePortraits => m_PanelDePortraits;

		public IReadOnlyDictionary<string, IUIElemento> elementoPorModelo
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		public Scrollbar scrollbar => null;

		public Image panel => m_panel;

		public int getParentCount => 1;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			if (m_panel == null)
			{
				throw new ArgumentNullException("m_panel", "m_panel null reference.");
			}
			if (m_itemsTransform == null)
			{
				throw new ArgumentNullException("m_itemsTransform", "m_itemsTransform null reference.");
			}
			if (m_genericUserPanel == null)
			{
				throw new ArgumentNullException("m_genericUserPanel", "m_genericUserPanel null reference.");
			}
			if (m_PanelDePortraits == null)
			{
				throw new ArgumentNullException("m_PanelDePortraits", "m_PanelDePortraits null reference.");
			}
			m_PanelDePortraits.portraitsModel.onBindig += PortraitsModel_onBindig;
		}

		private void PortraitsModel_onBindig(MakeoverPortraitsModel obj)
		{
			ICustomDePortraitsDisponibles<MultipleValorElemento<string, bool>> component = GetComponent<ICustomDePortraitsDisponibles<MultipleValorElemento<string, bool>>>();
			if (component != null)
			{
				obj.disponibles = component.ObtenerDisponibles();
				return;
			}
			obj.disponibles = (from e in ArchivosEnDisco.ExistentesPorFechaModificacion(".png", out var _, GameFolders.Tipo.makeover)
				select new MultipleValorElemento<string, bool>(e, Item2: false)).ToList();
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_PanelDePortraits.CrearYDibujar();
		}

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

		public Transform GetParentPara(int index)
		{
			return index switch
			{
				0 => m_itemsTransform, 
				_ => throw new ArgumentOutOfRangeException(index.ToString()), 
			};
		}

		public void AddElementOnAsyncMode(string model, IUIElemento element)
		{
			throw new NotSupportedException();
		}

		string IUIElemento.name => base.name;

		Transform IUIElemento.transform => base.transform;
	}
}

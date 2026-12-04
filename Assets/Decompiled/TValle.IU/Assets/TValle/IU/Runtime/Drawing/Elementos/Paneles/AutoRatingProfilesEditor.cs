using System;
using System.Collections.Generic;
using Assets.TValle.IU.Runtime.Drawing.Elementos.Paneles.Abstracts;
using Assets._ReusableScripts.UI.Drawing.Elementos.Abstracts;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.TValle.IU.Runtime.Drawing.Elementos.Paneles
{
	public class AutoRatingProfilesEditor : UIElemento, IUIPanel, IUIElemento, IUIPanelConControles, IUIPanelConTitulo
	{
		[SerializeField]
		private Transform m_panelParaTitulos;

		[SerializeField]
		private Transform m_panelParaControles;

		[SerializeField]
		private Transform m_panelParaFields;

		[SerializeField]
		private TMP_InputField m_fileName;

		[SerializeField]
		private Button m_save;

		[SerializeField]
		private Button m_load;

		[SerializeField]
		private Button m_reset;

		[SerializeField]
		private RawImage m_portrait;

		[SerializeField]
		private TMP_Dropdown m_modeSelector;

		private Dictionary<string, IUIElemento> m_elementos = new Dictionary<string, IUIElemento>();

		private Image m_panel;

		public Scrollbar scrollbar => null;

		public RawImage portrait => m_portrait;

		public int currentMode
		{
			get
			{
				return 0;
			}
			set
			{
				m_modeSelector.value = value;
			}
		}

		public IReadOnlyDictionary<string, IUIElemento> elementoPorModelo => m_elementos;

		public Image panel => m_panel;

		public Transform padreParaTitulos => m_panelParaTitulos;

		public Transform padreParaControles => m_panelParaControles;

		public int getParentCount => 1;

		public event Action<int, AutoRatingProfilesEditor> onModeChanged;

		public event Action<string, AutoRatingProfilesEditor> onReset;

		public event Action<string, AutoRatingProfilesEditor> onLoad;

		public event Action<string, AutoRatingProfilesEditor> onSave;

		public void SetFileName(string n)
		{
			m_fileName.text = n;
		}

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_panel = GetComponent<Image>();
			if (m_panelParaTitulos == null)
			{
				throw new ArgumentNullException("m_panelParaTitulos", "m_panelParaTitulos null reference.");
			}
			if (m_panelParaControles == null)
			{
				throw new ArgumentNullException("m_panelParaControles", "m_panelParaControles null reference.");
			}
			if (m_panelParaFields == null)
			{
				throw new ArgumentNullException("m_panelParaFields", "m_panelParaFields null reference.");
			}
			if (m_fileName == null)
			{
				throw new ArgumentNullException("m_fileName", "m_fileName null reference.");
			}
			if (m_save == null)
			{
				throw new ArgumentNullException("m_save", "m_save null reference.");
			}
			if (m_load == null)
			{
				throw new ArgumentNullException("m_load", "m_load null reference.");
			}
			if (m_reset == null)
			{
				throw new ArgumentNullException("m_reset", "m_reset null reference.");
			}
			if (m_portrait == null)
			{
				throw new ArgumentNullException("m_portrait", "m_portrait null reference.");
			}
			if (m_modeSelector == null)
			{
				throw new ArgumentNullException("m_modeSelector", "m_modeSelector null reference.");
			}
			m_modeSelector.onValueChanged.AddListener(OnModeChanged);
			m_save.onClick.AddListener(OnSave);
			m_load.onClick.AddListener(OnLoad);
			m_reset.onClick.AddListener(OnReset);
			m_modeSelector.interactable = false;
		}

		private void OnModeChanged(int valor)
		{
		}

		private void OnReset()
		{
			this.onReset?.Invoke(m_fileName.text, this);
		}

		private void OnLoad()
		{
			this.onLoad?.Invoke(m_fileName.text, this);
		}

		private void OnSave()
		{
			this.onSave?.Invoke(m_fileName.text, this);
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
			if (index == 0)
			{
				return m_panelParaFields;
			}
			throw new ArgumentOutOfRangeException(index.ToString());
		}

		public void AddElementOnAsyncMode(string model, IUIElemento element)
		{
			throw new NotSupportedException();
		}

		string IUIElemento.name => base.name;

		Transform IUIElemento.transform => base.transform;
	}
}

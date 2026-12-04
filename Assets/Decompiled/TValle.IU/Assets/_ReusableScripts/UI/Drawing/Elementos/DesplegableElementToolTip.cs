using System;
using System.Collections;
using System.Collections.Generic;
using Assets._ReusableScripts.UI.Drawing.Elementos.Abstracts;
using Assets._ReusableScripts.UI.Drawing.Reflecciones;
using TMPro;
using UnityEngine;

namespace Assets._ReusableScripts.UI.Drawing.Elementos
{
	public class DesplegableElementToolTip : UIElemento, IUIElementoActivable, IUIElemento, IUIElementoRefreshable, IUIElementoConDescripcionSimple, IUIElementoConValor, IUIElementoConValorMutable, IUIElementoConValorSoloEscritura, IUIElementoConValorSoloLectura, IUIElementoConLabel, IUIElementoConExtraData, IUIElementoConInvertLinkedElements
	{
		public TextMeshProUGUI label;

		public TMP_Dropdown dropdown;

		public SimpleTooltip tooltip;

		private List<IUIElemento> m_InvertLinked;

		private List<Func<object>> m_extradata;

		private IList m_Items;

		[SerializeField]
		private OnValueChanged m_onValueChanged = new OnValueChanged();

		public bool isActivated => dropdown?.interactable == true;

		public bool activatedInitialState
		{
			set
			{
				if (base.isBinded)
				{
					throw new NotSupportedException();
				}
				if (dropdown != null)
				{
					dropdown.interactable = value;
				}
			}
		}

		public IReadOnlyList<Func<bool>> canBeActivatedDelegates { get; set; }

		string IUIElementoConDescripcionSimple.descripcion
		{
			get
			{
				return tooltip.infoLeft;
			}
			set
			{
				tooltip.infoLeft = value;
			}
		}

		float IUIElementoConDescripcionSimple.widthMod
		{
			get
			{
				return tooltip.widthMod;
			}
			set
			{
				tooltip.widthMod = value;
			}
		}

		TextMeshProUGUI IUIElementoConLabel.label => label;

		public IReadOnlyList<Func<object>> extradata
		{
			get
			{
				return m_extradata;
			}
			set
			{
				m_extradata = (List<Func<object>>)value;
			}
		}

		public IReadOnlyList<IUIElemento> InvertLinked
		{
			get
			{
				return m_InvertLinked;
			}
			set
			{
				m_InvertLinked = (List<IUIElemento>)value;
			}
		}

		public OnValueChanged onValueChanged => m_onValueChanged;

		void IUIElementoRefreshable.Refresh()
		{
			if (canBeActivatedDelegates != null && canBeActivatedDelegates.Count > 0)
			{
				bool flag = true;
				for (int i = 0; i < canBeActivatedDelegates.Count; i++)
				{
					bool? flag2 = canBeActivatedDelegates[i]?.Invoke();
					if (flag2.HasValue)
					{
						flag = flag2.Value && flag;
					}
				}
				if (dropdown != null)
				{
					dropdown.interactable = flag;
				}
			}
			RefresItems();
		}

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			if (label == null)
			{
				throw new ArgumentNullException("label", "label null reference.");
			}
			if (dropdown == null)
			{
				throw new ArgumentNullException("dropdown", "dropdown null reference.");
			}
		}

		public override void Bind(string modeloName, Type modeloType, bool isListItem)
		{
			base.Bind(modeloName, modeloType, isListItem);
			RefresItems();
			if (base.isBinded)
			{
				dropdown.onValueChanged.AddListener(OnDropValueChanged);
			}
		}

		public void Bind(string modeloName, Type modeloType, object initialValue, bool isListItem)
		{
			base.Bind(modeloName, modeloType, isListItem);
			RefresItems();
			if (base.isBinded)
			{
				dropdown.onValueChanged.AddListener(OnDropValueChanged);
				SetValor(initialValue, silenced: true);
			}
		}

		public void RefresItems()
		{
			dropdown.onValueChanged.RemoveListener(OnDropValueChanged);
			int value = dropdown.value;
			dropdown.ClearOptions();
			if (base.modelType.IsEnum)
			{
				ICollection enumValoresObject = base.modelType.GetEnumValoresObject();
				List<string> list = new List<string>(enumValoresObject.Count);
				foreach (Enum item in enumValoresObject)
				{
					string enumName;
					TextoLocalizadoAttribute attributeOfEnumValue = DibujadorDynamico.GetAttributeOfEnumValue<TextoLocalizadoAttribute>(item, out enumName);
					if (attributeOfEnumValue != null)
					{
						list.Add(attributeOfEnumValue.text.FirstLetterToUpperCaseOthersToLower());
					}
					else
					{
						list.Add(enumName);
					}
				}
				dropdown.AddOptions(list);
			}
			else
			{
				if (m_extradata == null || m_extradata.Count <= 0)
				{
					Debug.LogError("No existe data para crear opciones en " + GetType().Name + " " + base.name, this);
					throw new NotSupportedException();
				}
				for (int i = 0; i < m_extradata.Count; i++)
				{
					m_Items = m_extradata[i]?.Invoke() as IList;
					if (m_Items != null)
					{
						break;
					}
				}
				if (m_Items == null)
				{
					throw new NotSupportedException();
				}
				List<string> list2 = new List<string>(m_Items.Count);
				foreach (object item2 in m_Items)
				{
					list2.Add(item2.ToString());
				}
				dropdown.AddOptions(list2);
			}
			if (!dropdown.options.ContieneIndex(value))
			{
				dropdown.value = 0;
			}
			else
			{
				dropdown.value = value;
			}
			dropdown.onValueChanged.AddListener(OnDropValueChanged);
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			if (dropdown != null)
			{
				dropdown.onValueChanged.RemoveListener(OnDropValueChanged);
			}
		}

		public object GetValor()
		{
			if (!base.isBinded)
			{
				throw new InvalidOperationException();
			}
			int value = dropdown.value;
			if (base.modelType == typeof(int))
			{
				return value;
			}
			if (base.modelType.IsEnum)
			{
				return base.modelType.GetEnumValoresInt()[value];
			}
			if (m_Items != null)
			{
				if (!m_Items.ContieneIndexBase(value))
				{
					Debug.LogError("Items no con tiene index: " + value, this);
					return null;
				}
				return m_Items[value];
			}
			Debug.LogError("No existe data obtener valor en opciones de " + GetType().Name + " " + base.name, this);
			throw new NotSupportedException();
		}

		public void SetValor(object valor, bool silenced)
		{
			if (!base.isBinded)
			{
				throw new InvalidOperationException();
			}
			if (silenced)
			{
				dropdown.onValueChanged.RemoveListener(OnDropValueChanged);
			}
			int value = 0;
			try
			{
				if (base.modelType.IsEnum)
				{
					ICollection enumValoresObject = base.modelType.GetEnumValoresObject();
					int num = -1;
					foreach (Enum item in enumValoresObject)
					{
						num++;
						if (item.Equals(valor))
						{
							value = num;
							break;
						}
					}
					dropdown.value = value;
				}
				else
				{
					if (m_Items == null)
					{
						Debug.LogError("No existe data definir valor en opciones de " + GetType().Name + " " + base.name, this);
						throw new NotSupportedException();
					}
					int num2 = ((!(base.modelType == typeof(int))) ? m_Items.IndexOf(valor) : Convert.ToInt32(valor));
					if (num2 < 0)
					{
						Debug.LogError("No se encontro index para valor " + valor.ToString() + " se usara el primer index ", this);
						dropdown.value = 0;
					}
					else
					{
						dropdown.value = num2;
					}
				}
			}
			finally
			{
				if (silenced)
				{
					dropdown.onValueChanged.AddListener(OnDropValueChanged);
				}
			}
		}

		private void OnDropValueChanged(int value)
		{
			m_onValueChanged?.Invoke(this);
		}

		string IUIElemento.name => base.name;

		Transform IUIElemento.transform => base.transform;
	}
}

using System;
using Assets._ReusableScripts.UI.Drawing.Elementos.Abstracts;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Assets.TValle.IU.Runtime.Drawing.Elementos
{
	public abstract class SelectablePortraitBase : UIElemento, IUIElementoConValor, IUIElementoConValorMutable, IUIElemento, IUIElementoConValorSoloEscritura, IUIElementoConValorSoloLectura, IPointerClickHandler, IEventSystemHandler, IUIElementoClickable, IUIElementoConDescripcionSimple
	{
		[SerializeField]
		private Toggle m_toggle;

		[SerializeField]
		private RawImage m_portrait;

		[SerializeField]
		private Image m_grayOut;

		[SerializeField]
		private RawImage m_loading;

		[SerializeField]
		private TextMeshProUGUI m_nombre;

		public SimpleTooltip tooltip;

		[SerializeField]
		private string m_IdDeProtrait;

		[SerializeField]
		private string m_nombreDeProtrait;

		private SelectablePortraitCargarThumbnailHandler m_customLoader;

		private Texture2D m_loadedTexture;

		[SerializeField]
		private OnValueChanged m_onValueChanged = new OnValueChanged();

		[SerializeField]
		private OnValueChanged m_onValueChangedPre = new OnValueChanged();

		[SerializeField]
		private OnElementoClicked m_onElementoClicked = new OnElementoClicked();

		public bool imageIsDiskAsset;

		public Texture2D loadedTexture => m_loadedTexture;

		public OnValueChanged onValueChangedPre => m_onValueChangedPre;

		public OnValueChanged onValueChanged => m_onValueChanged;

		public OnElementoClicked onElementoClicked => m_onElementoClicked;

		public Toggle toggle => m_toggle;

		public RawImage loading => m_loading;

		public Image grayOut => m_grayOut;

		public string idDeProtrait => m_IdDeProtrait;

		public string nombreDeProtrait => m_nombreDeProtrait;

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

		protected abstract bool linkToggleAndElementClick { get; }

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			if (m_toggle == null)
			{
				throw new ArgumentNullException("m_toggle", "m_toggle null reference.");
			}
			if (m_portrait == null)
			{
				throw new ArgumentNullException("m_portrait", "m_portrait null reference.");
			}
			if (m_grayOut == null)
			{
				throw new ArgumentNullException("m_grayOut", "m_grayOut null reference.");
			}
			if (m_loading == null)
			{
				throw new ArgumentNullException("m_loading", "m_loading null reference.");
			}
			if (m_nombre == null)
			{
				throw new ArgumentNullException("m_nombre", "m_nombre null reference.");
			}
			if (tooltip == null)
			{
				throw new ArgumentNullException("tooltip", "tooltip null reference.");
			}
			m_portrait.texture = null;
			m_nombre.text = string.Empty;
			m_portrait.enabled = false;
			m_grayOut.enabled = false;
			m_loading.enabled = true;
			m_toggle.isOn = false;
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			if (!imageIsDiskAsset && m_loadedTexture != null)
			{
				UnityEngine.Object.Destroy(m_loadedTexture);
			}
			m_loadedTexture = null;
		}

		public void Bind(string modeloName, Type modeloType, object initialValue, bool isListItem)
		{
			if (base.isBinded)
			{
				throw new NotSupportedException();
			}
			base.Bind(modeloName, modeloType, isListItem);
			m_toggle.isOn = false;
			if (base.isBinded)
			{
				m_toggle.onValueChanged.AddListener(onToggleValueChanged);
				SetValor(initialValue, silenced: true);
			}
		}

		public override void Bind(string modeloName, Type modeloType, bool isListItem)
		{
			throw new NotSupportedException("se neceita valor inicial para hacer carga de imagen");
		}

		public object GetValor()
		{
			if (!base.isBinded)
			{
				throw new InvalidOperationException();
			}
			return (m_nombreDeProtrait, m_toggle.isOn);
		}

		public virtual void SetValor(object valor, bool silenced)
		{
			if (!base.isBinded)
			{
				throw new InvalidOperationException();
			}
			if (valor is IMultipleValorElemento<string, bool>)
			{
				IMultipleValorElemento<string, bool> multipleValorElemento = (IMultipleValorElemento<string, bool>)valor;
				m_nombreDeProtrait = multipleValorElemento.item1;
				m_IdDeProtrait = multipleValorElemento.item1;
				SetValor(multipleValorElemento.item2, silenced);
				return;
			}
			if (valor is IMultipleValorElemento<string, string, bool>)
			{
				IMultipleValorElemento<string, string, bool> multipleValorElemento2 = (IMultipleValorElemento<string, string, bool>)valor;
				m_nombreDeProtrait = multipleValorElemento2.item2;
				m_IdDeProtrait = multipleValorElemento2.item1;
				SetValor(multipleValorElemento2.item3, silenced);
				return;
			}
			if (valor is IMultipleValorElemento<string, string, SelectablePortraitCargarThumbnailHandler, bool>)
			{
				IMultipleValorElemento<string, string, SelectablePortraitCargarThumbnailHandler, bool> multipleValorElemento3 = (IMultipleValorElemento<string, string, SelectablePortraitCargarThumbnailHandler, bool>)valor;
				m_nombreDeProtrait = multipleValorElemento3.item2;
				m_IdDeProtrait = multipleValorElemento3.item1;
				m_customLoader = multipleValorElemento3.item3;
				SetValor(multipleValorElemento3.item4, silenced);
				return;
			}
			if (valor is IMultipleValorElemento<string, string, string, SelectablePortraitCargarThumbnailHandler, bool>)
			{
				IMultipleValorElemento<string, string, string, SelectablePortraitCargarThumbnailHandler, bool> multipleValorElemento4 = (IMultipleValorElemento<string, string, string, SelectablePortraitCargarThumbnailHandler, bool>)valor;
				m_nombreDeProtrait = multipleValorElemento4.item2;
				m_IdDeProtrait = multipleValorElemento4.item1;
				m_customLoader = multipleValorElemento4.item4;
				SetValor(multipleValorElemento4.item5, silenced);
				return;
			}
			throw new ArgumentOutOfRangeException("valor de tipo no compatible");
		}

		public void SetValor(bool valor, bool silenced)
		{
			if (!base.isBinded)
			{
				throw new InvalidOperationException();
			}
			if (!m_toggle.isActiveAndEnabled || !m_toggle.interactable)
			{
				return;
			}
			if (silenced)
			{
				m_toggle.onValueChanged.RemoveListener(onToggleValueChanged);
			}
			try
			{
				m_toggle.isOn = valor;
			}
			finally
			{
				if (silenced)
				{
					m_toggle.onValueChanged.AddListener(onToggleValueChanged);
				}
			}
		}

		public void DoLoad()
		{
			if (m_loadedTexture != null)
			{
				UnityEngine.Object.Destroy(m_loadedTexture);
			}
			m_loadedTexture = null;
			if (m_customLoader == null)
			{
				CargarThumbnail(m_IdDeProtrait, m_nombreDeProtrait, ref m_loadedTexture);
			}
			else
			{
				m_customLoader(m_IdDeProtrait, m_nombreDeProtrait, ref m_loadedTexture);
			}
			if (m_loadedTexture != null)
			{
				m_portrait.texture = m_loadedTexture;
				m_portrait.enabled = true;
				m_nombre.text = m_nombreDeProtrait;
				m_loading.enabled = false;
			}
			else
			{
				m_portrait.enabled = false;
				m_nombre.text = string.Empty;
				m_portrait.texture = null;
				m_toggle.isOn = false;
				m_toggle.interactable = false;
			}
		}

		protected abstract void CargarThumbnail(string idDeProtrait, string nombreDeProtrait, ref Texture2D loadedTexture);

		public void OnPointerClick(PointerEventData eventData)
		{
			if (base.isActiveAndEnabled)
			{
				m_onElementoClicked?.Invoke(this);
			}
			if (linkToggleAndElementClick && m_toggle.isActiveAndEnabled && m_toggle.interactable)
			{
				m_toggle.isOn = !m_toggle.isOn;
			}
		}

		private void onToggleValueChanged(bool selected)
		{
			m_onValueChangedPre?.Invoke(this);
			m_onValueChanged?.Invoke(this);
		}

		string IUIElemento.name => base.name;

		Transform IUIElemento.transform => base.transform;
	}
}

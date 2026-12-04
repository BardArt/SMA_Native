using System;
using Assets._ReusableScripts.UI.Drawing.Elementos.Abstracts;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.TValle.IU.Runtime.Drawing.Elementos.AutoRatingProfilesDeGrupos
{
	public class GrupoProfile : UIElemento, IUIElementoConValor, IUIElementoConValorMutable, IUIElemento, IUIElementoConValorSoloEscritura, IUIElementoConValorSoloLectura
	{
		public enum LoadingMode
		{
			none,
			locked,
			displayOnly
		}

		public PortraitDeGrupo portraitDeGrupo;

		[ReadOnlyUI]
		[SerializeField]
		private int m_index = -1;

		[SerializeField]
		protected Button m_cambiar;

		[SerializeField]
		protected Button m_editar;

		[SerializeField]
		protected Button m_remover;

		[SerializeField]
		private SimpleTooltip m_SimpleTooltip;

		[SerializeField]
		private OnValueChanged m_onValueChanged = new OnValueChanged();

		public int index => m_index;

		public OnValueChanged onValueChanged => m_onValueChanged;

		public event Action<GrupoProfile> onCambiar;

		public event Action<GrupoProfile> onEditar;

		public event Action<GrupoProfile> onRemover;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			if (portraitDeGrupo == null)
			{
				throw new ArgumentNullException("portraitDeGrupo", "portraitDeGrupo null reference.");
			}
			if (m_cambiar == null)
			{
				throw new ArgumentNullException("m_cambiar", "m_cambiar null reference.");
			}
			if (m_editar == null)
			{
				throw new ArgumentNullException("m_editar", "m_editar null reference.");
			}
			if (m_remover == null)
			{
				throw new ArgumentNullException("m_remover", "m_remover null reference.");
			}
			if (m_SimpleTooltip == null)
			{
				throw new ArgumentNullException("m_SimpleTooltip", "m_SimpleTooltip null reference.");
			}
			m_cambiar.onClick.AddListener(OnCambiar);
			m_editar.onClick.AddListener(OnEditar);
			m_remover.onClick.AddListener(OnRemover);
			m_SimpleTooltip.enabled = false;
		}

		public void Init(int grupoIndex)
		{
			if (m_index != -1)
			{
				throw new NotSupportedException();
			}
			m_index = grupoIndex;
		}

		public virtual void DoLoad(string nombreDeProtrait, LoadingMode loadingMode, PortraitDeGrupo.CustomLoaderHandler customLoader = null)
		{
			switch (loadingMode)
			{
			case LoadingMode.none:
				m_SimpleTooltip.enabled = false;
				m_cambiar.interactable = true;
				m_editar.interactable = true;
				m_remover.interactable = true;
				portraitDeGrupo.nombreDeProtrait = nombreDeProtrait;
				portraitDeGrupo.DoLoad(customLoader);
				UpdateControls();
				break;
			case LoadingMode.locked:
				portraitDeGrupo.Lock();
				m_cambiar.gameObject.SetActive(value: true);
				m_editar.gameObject.SetActive(value: true);
				m_remover.gameObject.SetActive(value: true);
				m_cambiar.interactable = false;
				m_editar.interactable = false;
				m_remover.interactable = false;
				m_SimpleTooltip.enabled = true;
				break;
			case LoadingMode.displayOnly:
				m_SimpleTooltip.enabled = false;
				portraitDeGrupo.nombreDeProtrait = nombreDeProtrait;
				portraitDeGrupo.DoLoadAsDisplayOnly(customLoader);
				UpdateControls();
				break;
			default:
				throw new ArgumentOutOfRangeException(loadingMode.ToString());
			}
		}

		protected virtual void UpdateControls()
		{
			switch (portraitDeGrupo.modo)
			{
			case PortraitDeGrupo.Modo.applyed:
				m_cambiar.gameObject.SetActive(value: true);
				m_editar.gameObject.SetActive(value: true);
				m_remover.gameObject.SetActive(value: true);
				break;
			case PortraitDeGrupo.Modo.notFound:
				m_cambiar.gameObject.SetActive(value: true);
				m_editar.gameObject.SetActive(value: false);
				m_remover.gameObject.SetActive(value: true);
				break;
			case PortraitDeGrupo.Modo.manual:
				m_cambiar.gameObject.SetActive(value: true);
				m_editar.gameObject.SetActive(value: false);
				m_remover.gameObject.SetActive(value: false);
				break;
			case PortraitDeGrupo.Modo.displayOnly:
				m_cambiar.gameObject.SetActive(value: false);
				m_editar.gameObject.SetActive(value: false);
				m_remover.gameObject.SetActive(value: false);
				break;
			default:
				throw new ArgumentOutOfRangeException(portraitDeGrupo.modo.ToString());
			}
		}

		private void OnCambiar()
		{
			this.onCambiar?.Invoke(this);
		}

		private void OnEditar()
		{
			this.onEditar?.Invoke(this);
		}

		private void OnRemover()
		{
			this.onRemover?.Invoke(this);
		}

		public void Bind(string modeloName, Type modeloType, object initialValue, bool isListItem)
		{
			base.Bind(modeloName, modeloType, isListItem);
			SetValor(initialValue, silenced: true);
		}

		public void SetValor(object valor, bool silenced)
		{
			if (valor is string)
			{
				DoLoad(valor.ToString(), LoadingMode.none);
			}
			else
			{
				if (!(valor is IMultipleValorElemento<string, bool>))
				{
					throw new ArgumentOutOfRangeException();
				}
				IMultipleValorElemento<string, bool> multipleValorElemento = (IMultipleValorElemento<string, bool>)valor;
				DoLoad(multipleValorElemento.item1, multipleValorElemento.item2 ? LoadingMode.locked : LoadingMode.none);
			}
			if (!silenced)
			{
				m_onValueChanged.Invoke(this);
			}
		}

		public object GetValor()
		{
			return portraitDeGrupo.nombreDeProtrait;
		}

		string IUIElemento.name => base.name;

		Transform IUIElemento.transform => base.transform;
	}
}

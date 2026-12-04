using System;
using System.Collections.Generic;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.IU.Runtime.Globales;
using Assets._ReusableScripts;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.TValle.IU.Runtime.Interacciones.THS.Donas
{
	public sealed class THSDonaController : CustomUpdatedMonobehaviourBase
	{
		public delegate void OnEventoSimpleHandler(CurrentUserData currentUserData, THSDonaController sender);

		public delegate void OnEventoConKeyHandler(CurrentUserData currentUserData, string key, THSDonaController sender);

		public delegate void OnEventoConKeyAndSelectionHandler(CurrentUserData currentUserData, string key, bool selected, THSDonaController sender);

		public delegate void OnEventoDeBotonSimpleHandler(CurrentUserData currentUserData, THSDonaController dona, RadialItemData sender);

		public delegate void OnEventoDeBotonSelectionHandler(CurrentUserData currentUserData, bool isSelected, THSDonaController dona, RadialItemData sender);

		[Serializable]
		public class CurrentUserData
		{
			[Serializable]
			public class Config
			{
				public bool usaAceptarBoton;

				public bool usaGoBackBoton = true;
			}

			public Component user;

			public string aceptarText = string.Empty;

			public List<RadialItemData> radialItemsData = new List<RadialItemData>();

			public OnEventoSimpleHandler onShowed;

			public OnEventoSimpleHandler onClosed;

			public OnEventoSimpleHandler onAceptar;

			public OnEventoSimpleHandler onGoBack;

			public OnEventoConKeyHandler onRadialClicked;

			public OnEventoConKeyAndSelectionHandler onRadialSelectedStateChanged;

			public List<string> radialsSelected = new List<string>();

			public HashSet<string> radialsSelectedSet = new HashSet<string>();

			public Config config = new Config();
		}

		[Serializable]
		public class RadialItemData
		{
			public int id = -1;

			public string key;

			public string text;

			public bool grayOut;

			public bool hidden;

			public OnEventoDeBotonSimpleHandler onClicked;

			public OnEventoDeBotonSelectionHandler onSelectedStateChanged;
		}

		private static THSDonaController m_THSDonaController;

		[SerializeField]
		private CanvasGroup m_controlsGroup;

		[SerializeField]
		private Button m_aceptarButton;

		[SerializeField]
		private Button m_goBackButton;

		private UltimateRadialMenu m_THSDona;

		[SerializeField]
		private CurrentUserData m_CurrentUserData;

		[SerializeField]
		private ModificadorDeBool m_canShowConfigGeneralMod;

		[SerializeField]
		private ModificadorDeBool m_canHideCursor;

		private CanvasGroup m_THSDonaGroup;

		private int? m_radialEntered;

		public override GlobalUpdater.UpdateType? updateEvent1 => GlobalUpdater.UpdateType.update3;

		public static THSDonaController instance => m_THSDonaController;

		public bool enUso
		{
			get
			{
				if (base.isActiveAndEnabled)
				{
					return m_CurrentUserData?.user != null;
				}
				return false;
			}
		}

		public Component currentUser => m_CurrentUserData?.user;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_THSDonaController = this;
			m_THSDona = GetComponentInChildren<UltimateRadialMenu>(includeInactive: true);
			if (m_THSDona == null)
			{
				throw new ArgumentNullException("m_THSDona", "m_THSDona null reference.");
			}
			m_THSDonaGroup = m_THSDona.GetComponent<CanvasGroup>();
			if (m_THSDonaGroup == null)
			{
				throw new ArgumentNullException("m_THSDonaGroup", "m_THSDonaGroup null reference.");
			}
			if (m_controlsGroup == null)
			{
				throw new ArgumentNullException("m_controlsGroup", "m_controlsGroup null reference.");
			}
			if (m_aceptarButton == null)
			{
				throw new ArgumentNullException("m_aceptarButton", "m_aceptarButton null reference.");
			}
			if (m_goBackButton == null)
			{
				throw new ArgumentNullException("m_goBackButton", "m_goBackButton null reference.");
			}
			m_THSDonaGroup.blocksRaycasts = false;
			m_THSDonaGroup.interactable = false;
			m_controlsGroup.blocksRaycasts = false;
			m_controlsGroup.interactable = false;
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_THSDona.initialState = UltimateRadialMenu.InitialState.Disabled;
			m_THSDona.gameObject.SetActive(value: true);
			m_controlsGroup.gameObject.SetActive(value: true);
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			m_aceptarButton.onClick.AddListener(OnAceptarClicked);
			m_goBackButton.onClick.AddListener(OnGoBackClicked);
			m_canShowConfigGeneralMod = Singleton<ConfiguracionGeneralDeVentanasPrincipales>.instance.canShowConfigPanel.ObtenerModificadorNotNull(this);
			m_canHideCursor = Singleton<ConfiguracionGeneralDeMouse>.instance?.canHideCursorModificableAnd.ObtenerModificadorNotNull(this);
			UpdatePanelAndCursor();
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			m_aceptarButton?.onClick.AddListener(OnAceptarClicked);
			m_goBackButton?.onClick.AddListener(OnGoBackClicked);
			_ = (bool)m_THSDona;
			StopDrawing();
			m_canShowConfigGeneralMod?.TryRemoverDeOwner();
			m_canHideCursor?.TryRemoverDeOwner();
			m_canShowConfigGeneralMod = null;
			m_canHideCursor = null;
			UpdatePanelAndCursor();
		}

		public override void OnUpdateEvent1()
		{
			if (!enUso)
			{
				m_CurrentUserData = null;
				m_THSDonaGroup.blocksRaycasts = false;
				m_THSDonaGroup.interactable = false;
			}
			m_controlsGroup.enabled = m_THSDonaGroup.enabled;
			m_controlsGroup.alpha = m_THSDonaGroup.alpha;
			m_controlsGroup.blocksRaycasts = m_THSDonaGroup.blocksRaycasts;
			m_controlsGroup.ignoreParentGroups = m_THSDonaGroup.ignoreParentGroups;
			m_controlsGroup.interactable = m_THSDonaGroup.interactable;
			try
			{
				if (!enUso)
				{
					return;
				}
				for (int i = 0; i < m_THSDona.UltimateRadialButtonList.Count; i++)
				{
					UltimateRadialMenu.UltimateRadialButton ultimateRadialButton = m_THSDona.UltimateRadialButtonList[i];
					if (m_CurrentUserData.radialsSelectedSet.Contains(ultimateRadialButton.key))
					{
						if (m_THSDona.spriteSwap && m_THSDona.selectedSprite != null)
						{
							ultimateRadialButton.radialImage.sprite = m_THSDona.selectedSprite;
						}
						if (m_THSDona.colorChange && ultimateRadialButton.radialImage.sprite != null)
						{
							ultimateRadialButton.radialImage.color = m_THSDona.selectedColor;
						}
					}
				}
			}
			finally
			{
				m_radialEntered = null;
			}
		}

		public void Draw(CurrentUserData userData)
		{
			if (userData?.user == null)
			{
				throw new ArgumentNullException("userData?.user", "userData?.user null reference.");
			}
			if (userData == m_CurrentUserData)
			{
				Debug.LogError("TRatando de dinujar dos veces el mismo usuario", this);
				return;
			}
			StopDrawing();
			m_CurrentUserData = userData;
			m_THSDonaGroup.blocksRaycasts = true;
			m_THSDonaGroup.interactable = true;
			m_aceptarButton.gameObject.SetActive(userData.config.usaAceptarBoton);
			m_goBackButton.gameObject.SetActive(userData.config.usaGoBackBoton);
			m_aceptarButton.GetComponentInChildren<Text>().text = userData.aceptarText;
			for (int i = 0; i < userData.radialItemsData.Count; i++)
			{
				RadialItemData radialItemData = userData.radialItemsData[i];
				if (!radialItemData.hidden)
				{
					UltimateRadialButtonInfo ultimateRadialButtonInfo = new UltimateRadialButtonInfo();
					if (radialItemData.id < 0)
					{
						ultimateRadialButtonInfo.id = radialItemData.key.GetHashCode();
					}
					else
					{
						ultimateRadialButtonInfo.id = radialItemData.id;
					}
					ultimateRadialButtonInfo.key = radialItemData.key;
					ultimateRadialButtonInfo.name = radialItemData.text;
					m_THSDona.RegisterToRadialMenu(OnRadialButtonClicked, ultimateRadialButtonInfo);
					if (radialItemData.grayOut)
					{
						ultimateRadialButtonInfo.DisableButton();
					}
				}
			}
			for (int j = 0; j < m_THSDona.UltimateRadialButtonList.Count; j++)
			{
				m_THSDona.UltimateRadialButtonList[j].text.GetComponent<Outline>().effectDistance = new Vector2(0.25f, -0.25f);
			}
			m_THSDona.EnableRadialMenu();
			UpdatePanelAndCursor();
			m_CurrentUserData?.onShowed?.Invoke(m_CurrentUserData, this);
		}

		public void StopDrawing()
		{
			m_CurrentUserData?.onClosed?.Invoke(m_CurrentUserData, this);
			m_CurrentUserData = null;
			m_THSDona?.RemoveAllRadialButtons();
			m_THSDona?.DisableRadialMenuImmediate();
			if (m_THSDonaGroup != null)
			{
				m_THSDonaGroup.blocksRaycasts = false;
				m_THSDonaGroup.interactable = false;
			}
			UpdatePanelAndCursor();
		}

		private void UpdatePanelAndCursor()
		{
			if (enUso)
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

		public void EmulateAccept()
		{
			OnAceptarClicked();
		}

		public void EmulateGoBack()
		{
			OnGoBackClicked();
		}

		private void OnAceptarClicked()
		{
			if (enUso)
			{
				m_CurrentUserData.onAceptar?.Invoke(m_CurrentUserData, this);
			}
		}

		private void OnGoBackClicked()
		{
			if (enUso)
			{
				m_CurrentUserData.onGoBack?.Invoke(m_CurrentUserData, this);
			}
		}

		private void OnRadialButtonClicked(string obj)
		{
			if (!enUso)
			{
				return;
			}
			CurrentUserData currentUserData = m_CurrentUserData;
			bool flag = currentUserData.radialsSelectedSet.Contains(obj);
			currentUserData.radialsSelectedSet.Remove(obj);
			for (int num = currentUserData.radialsSelected.Count - 1; num >= 0; num--)
			{
				if (currentUserData.radialsSelected[num] == obj)
				{
					currentUserData.radialsSelected.RemoveAt(num);
				}
			}
			if (!flag)
			{
				currentUserData.radialsSelected.Add(obj);
				currentUserData.radialsSelectedSet.Add(obj);
			}
			for (int i = 0; i < currentUserData.radialItemsData.Count; i++)
			{
				RadialItemData radialItemData = currentUserData.radialItemsData[i];
				if (radialItemData.key == obj)
				{
					radialItemData.onSelectedStateChanged?.Invoke(currentUserData, currentUserData.radialsSelectedSet.Contains(obj), this, radialItemData);
					radialItemData.onClicked?.Invoke(currentUserData, this, radialItemData);
				}
			}
			currentUserData.onRadialSelectedStateChanged?.Invoke(currentUserData, obj, currentUserData.radialsSelectedSet.Contains(obj), this);
			currentUserData.onRadialClicked?.Invoke(currentUserData, obj, this);
		}
	}
}

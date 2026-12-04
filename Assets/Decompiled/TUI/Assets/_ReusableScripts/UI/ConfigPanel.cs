using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using UnityEngine;
using UnityEngine.UI;

namespace Assets._ReusableScripts.UI
{
	[Obsolete]
	public class ConfigPanel : Singleton<ConfigPanel>, IInicializable
	{
		public Image panel;

		public Toggle vSync;

		public Slider sliderWheelSensi;

		public Text sliderWheelSensiLabel;

		public Slider sliderMouseSensi;

		public Text sliderMouseSensiLabel;

		public bool show;

		[Obsolete]
		[SerializeField]
		private ModificableDeBool m_canShowAnd = new ModificableDeBool(DefaultValueDeModificadorAlInstanciar: true);

		private ModificadorDeBool m_canHideCursorModificador;

		public bool isShowing
		{
			get
			{
				if (panel.enabled)
				{
					return panel.gameObject.activeInHierarchy;
				}
				return false;
			}
		}

		public new object gameObject { get; }

		[Obsolete]
		public ModificableDeBool canShowAnd => m_canShowAnd;

		public void Inicializar()
		{
			Singleton<ConfigPanel>.TryIniciar();
		}

		protected override void InitData(bool esEditorTime)
		{
			Singleton<ConfiguracionGeneralDeMouse>.TryIniciar();
			Singleton<ConfiguracionGeneralDeIdioma>.TryIniciar();
			Singleton<ConfiguracionGeneralDeGraficos>.TryIniciar();
			if (panel == null)
			{
				throw new ArgumentNullException("panel", "panel null reference.");
			}
			if (vSync == null)
			{
				throw new ArgumentNullException("vSync", "vSync null reference.");
			}
			if (sliderWheelSensi == null)
			{
				throw new ArgumentNullException("sliderWheelSensi", "sliderWheelSensi null reference.");
			}
			if (sliderMouseSensi == null)
			{
				throw new ArgumentNullException("sliderMouseSensi", "sliderMouseSensi null reference.");
			}
			m_canHideCursorModificador = Singleton<ConfiguracionGeneralDeMouse>.instance.canHideCursorModificableAnd.ObtenerModificadorNotNull(this);
		}

		protected override void OnDestroyed(bool wasInitiated)
		{
			base.OnDestroyed(wasInitiated);
			m_canHideCursorModificador?.TryRemoverDeOwner();
		}

		private void Update()
		{
			if (sliderWheelSensiLabel != null)
			{
				sliderWheelSensiLabel.text = sliderWheelSensi.value.ToString();
			}
			if (sliderMouseSensiLabel != null)
			{
				sliderMouseSensiLabel.text = sliderMouseSensi.value.ToString();
			}
			if (Singleton<GeneralInputProxy>.instance.virtualesUI.canceled)
			{
				show = !show;
			}
			if (show && !m_canShowAnd.And(show))
			{
				show = false;
			}
			if (isShowing != show)
			{
				OnConfigPanelStateChange(show);
			}
		}

		private void OnConfigPanelStateChange(bool visible)
		{
			ChangeState(visible);
			if (visible)
			{
				Time.timeScale = 0.01f;
				m_canHideCursorModificador.valor.valor = false;
			}
			else
			{
				Time.timeScale = 1f;
				m_canHideCursorModificador.valor.valor = true;
			}
		}

		public void ChangeState(bool showing)
		{
			panel.gameObject.SetActive(showing);
		}

		public void ChangeSensibilidadMouseState(float value)
		{
		}

		public void ChangeSensibilidadWheelState(float value)
		{
		}

		public void ChangeVSyncState(bool state)
		{
			throw new NotSupportedException();
		}

		public void ChangeHairQualityState(int value)
		{
			throw new NotSupportedException();
		}

		public void CloseConfigPanel()
		{
			show = false;
		}
	}
}

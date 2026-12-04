using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.BeachGirl.Characters.Male.AI.Runtime.Emociones;
using Assets._ReusableScripts.CuchiCuchi.AI;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Characters.Male.AI.Runtime.Erecciones
{
	public class PlacerParaMaxEreccionVsAsco : CustomMonobehaviour
	{
		private AscoMale m_AscoMale;

		private PeneEreccionPorPlacer m_PeneEreccionPorPlacer;

		[SerializeField]
		private ModificadorDeFloat m_modificador;

		[Header("Curva de rangos 1 vs mod, t = 1 es 100 de asco value. v = es mod de placer necesario")]
		[SerializeField]
		private AnimationCurve m_modCurve;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_PeneEreccionPorPlacer = GetComponent<PeneEreccionPorPlacer>();
			if (m_PeneEreccionPorPlacer == null)
			{
				throw new ArgumentNullException("m_PeneEreccionPorPlacer", "m_PeneEreccionPorPlacer null reference.");
			}
			m_AscoMale = this.GetComponentEnCharacter<AscoMale>();
			if (m_AscoMale == null)
			{
				throw new ArgumentNullException("m_AscoMale", "m_AscoMale null reference.");
			}
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			m_modificador = m_PeneEreccionPorPlacer.modificadorDePlacerNecesarioParaFullEreccion.ObtenerModificadorNotNull(this);
			m_AscoMale.valueChanged += M_AscoMale_valueChanged;
			if (Singleton<ConfiguracionGeneralDeCheats>.IsInScene)
			{
				Instance_changed(Singleton<ConfiguracionGeneralDeCheats>.instance);
				Singleton<ConfiguracionGeneralDeCheats>.instance.changed += Instance_changed;
			}
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			if (m_modCurve.length <= 1)
			{
				throw new InvalidOperationException();
			}
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			m_modificador?.TryRemoverDeOwner();
			if (m_AscoMale != null)
			{
				m_AscoMale.valueChanged -= M_AscoMale_valueChanged;
			}
			if (Singleton<ConfiguracionGeneralDeCheats>.IsInScene)
			{
				Singleton<ConfiguracionGeneralDeCheats>.instance.changed -= Instance_changed;
			}
		}

		private void Instance_changed(ConfiguracionGeneralDeCheats obj)
		{
			if (Singleton<ConfiguracionGeneralDeCheats>.instance.heroResisteEyaculaciones)
			{
				m_modificador.valor.valor = 1f;
			}
		}

		private void M_AscoMale_valueChanged(float last, float current, Emocion emo)
		{
			if (Singleton<ConfiguracionGeneralDeCheats>.instance.heroResisteEyaculaciones)
			{
				m_modificador.valor.valor = 1f;
			}
			else
			{
				m_modificador.valor.valor = m_modCurve.Evaluate(current / 100f);
			}
		}
	}
}

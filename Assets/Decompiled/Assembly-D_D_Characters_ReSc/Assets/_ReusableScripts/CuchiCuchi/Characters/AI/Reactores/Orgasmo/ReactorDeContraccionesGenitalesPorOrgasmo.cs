using System;
using Assets.TValle.BeachGirl;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.AI.ReactoresDeEstimulos;
using Assets._ReusableScripts.CuchiCuchi.Controllers;
using Assets._ReusableScripts.CuchiCuchi.Controllers.Desgastables.Handlers;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Characters.AI.Reactores.Orgasmo
{
	public class ReactorDeContraccionesGenitalesPorOrgasmo : ReactorACalculoDeEstimulo<ICalculoDeEstimulo>
	{
		[Serializable]
		public class ContraccionesConfig : DesgasteCiclicoTemporal.Config
		{
			public ContraccionesConfig Clone()
			{
				return (ContraccionesConfig)MemberwiseClone();
			}
		}

		public ContraccionesConfig contraccionesConfig = new ContraccionesConfig
		{
			duracion = 9f
		};

		private Personalidad m_Personalidad;

		private IHoleDesgastable m_ControllerAnal;

		private IHoleDesgastable m_ControllerVag;

		private IContraccionesDeOrgasmo m_ContraccionesDeOrgasmo;

		private IDuracionDeOrgasmo m_DuracionDeOrgasmo;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_DuracionDeOrgasmo = this.GetComponentEnRoot<IDuracionDeOrgasmo>();
			if (m_DuracionDeOrgasmo == null)
			{
				throw new ArgumentNullException("m_DuracionDeOrgasmo", "m_DuracionDeOrgasmo null reference.");
			}
			m_ContraccionesDeOrgasmo = this.GetComponentEnRoot<IContraccionesDeOrgasmo>();
			if (m_ContraccionesDeOrgasmo == null)
			{
				throw new ArgumentNullException("m_ContraccionesDeOrgasmo", "m_ContraccionesDeOrgasmo null reference.");
			}
			HolesControllersCollection componentEnRoot = this.GetComponentEnRoot<HolesControllersCollection>();
			if (!componentEnRoot.isAwaken)
			{
				componentEnRoot.ManualAwake();
			}
			m_ControllerAnal = componentEnRoot.anusController.GetComponent<IHoleDesgastable>();
			m_ControllerVag = componentEnRoot.vagController.GetComponent<IHoleDesgastable>();
			m_Personalidad = this.GetComponentEnCharacter<Personalidad>();
			if (m_ControllerAnal == null)
			{
				throw new ArgumentNullException("m_ControllerAnal", "m_ControllerAnal null reference.");
			}
			if (m_ControllerVag == null)
			{
				throw new ArgumentNullException("m_ControllerVag", "m_ControllerVag null reference.");
			}
			if (m_Personalidad == null)
			{
				throw new ArgumentNullException("m_Personalidad", "m_Personalidad null reference.");
			}
		}

		protected override bool CalculoEsValido(ICalculoDeEstimulo calculo)
		{
			return calculo.EsOrgasmo();
		}

		protected override bool ReaccionarCalculo(ICalculoDeEstimulo calculo)
		{
			OnOrgasmo();
			baseConfig.coolDownGeneral = m_DuracionDeOrgasmo.currentDuracionTotalDeOrgasmo * 0.9f;
			return true;
		}

		protected override float CoolDownModificadorParaCalculo(ICalculoDeEstimulo calculo)
		{
			return 1f;
		}

		protected override float ProbabilidadPorSegundoModificadorParaCalculo(ICalculoDeEstimulo calculo)
		{
			return 1f;
		}

		protected void OnOrgasmo()
		{
			float duracion = (contraccionesConfig.duracion = m_DuracionDeOrgasmo.currentDuracionTotalDeOrgasmo);
			int ciclos = (contraccionesConfig.cantidadDeCiclos = m_ContraccionesDeOrgasmo.currentContraccionesDeOrgasmo);
			OnOrgasmoHole(m_ControllerAnal, duracion, ciclos, TraitHumano.orgasmoReaccionDeAno, 0.666f);
			OnOrgasmoHole(m_ControllerVag, duracion, ciclos, TraitHumano.orgasmoReaccionDeVagina);
		}

		private void OnOrgasmoHole(IHoleDesgastable hole, float duracion, int ciclos, TraitHumano orgasmoReaccion, float amplitudExpancionMod = 1f)
		{
			ContraccionesConfig contraccionesConfig = this.contraccionesConfig.Clone();
			float maxAmplitudContrayendoWeight = ObtenerMaxW(this.contraccionesConfig.maxAmplitudContrayendoWeight, orgasmoReaccion);
			float maxAmplitudExpandiendoWeight = ObtenerMaxW(this.contraccionesConfig.maxAmplitudExpandiendoWeight, orgasmoReaccion, 0.75f) * amplitudExpancionMod;
			contraccionesConfig.maxAmplitudContrayendoWeight = maxAmplitudContrayendoWeight;
			contraccionesConfig.maxAmplitudExpandiendoWeight = maxAmplitudExpandiendoWeight;
			contraccionesConfig.duracion = duracion;
			contraccionesConfig.cantidadDeCiclos = ciclos;
			DesgasteCiclicoTemporal desgasteCiclicoTemporal = ((MonoBehaviour)hole).gameObject.AddComponent<DesgasteCiclicoTemporal>();
			desgasteCiclicoTemporal.config = contraccionesConfig;
			desgasteCiclicoTemporal.cicloDefault = m_ContraccionesDeOrgasmo.contraccionCurva;
		}

		private float ObtenerMaxW(float defaultMaxW, TraitHumano orgasmoReaccion, float distanceMod = 1f)
		{
			float num = Mathf.Clamp01(1f - defaultMaxW) * distanceMod;
			float num2 = 0f;
			switch (m_Personalidad.GetTraitScore(orgasmoReaccion))
			{
			case HumanTraitScore.alto:
				num2 = 0.5f;
				break;
			case HumanTraitScore.muyAlto:
				num2 = 1f;
				break;
			case HumanTraitScore.bajo:
				num2 = -0.5f;
				break;
			case HumanTraitScore.muyBajo:
				num2 = -1f;
				break;
			default:
				throw new ArgumentOutOfRangeException(m_Personalidad.GetTraitScore(orgasmoReaccion).ToString());
			case HumanTraitScore.normal:
				break;
			}
			return Mathf.Clamp(defaultMaxW + num * num2, 0.1f, 1f);
		}
	}
}

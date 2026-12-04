using System;
using Assets.Base.BeachGirl.Runtime;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.AI.ReactoresDeEstimulos;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers;
using TValleCustomClases;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Ai.Reactores.Effector
{
	public sealed class ReactorConHeadEffectorAEstimulos : ReactorACalculoDeEstimulo<ICalculoDeEstimuloConEstado>
	{
		public class CoolDownPorTipo : CoolDownPorID<TipoDeGestoDeCabeza>
		{
			public CoolDownPorTipo(Func<float> defaultCooldwonGetter)
				: base(defaultCooldwonGetter)
			{
			}

			protected override int ConvertirTipoAId(TipoDeGestoDeCabeza tipo)
			{
				return (int)tipo;
			}
		}

		private Personalidad m_Personalidad;

		private ControladorDeGestosConCabeza m_controllador;

		private CoolDownPorTipo m_CoolDownPorTipo = new CoolDownPorTipo(() => 15f);

		public float propUsoBodyPorMimicas
		{
			get
			{
				HumanTraitScore traitScore = m_Personalidad.GetTraitScore(TraitHumano.mimicas);
				return traitScore switch
				{
					HumanTraitScore.normal => 0.5f, 
					HumanTraitScore.alto => 0.725f, 
					HumanTraitScore.muyAlto => 0.95f, 
					HumanTraitScore.bajo => 0.275f, 
					HumanTraitScore.muyBajo => 0.05f, 
					_ => throw new ArgumentOutOfRangeException(traitScore.ToString()), 
				};
			}
		}

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_controllador = this.GetComponentEnRoot<ControladorDeGestosConCabeza>();
			if (m_controllador == null)
			{
				throw new ArgumentNullException("m_controllador", "m_controllador null reference.");
			}
			m_Personalidad = this.GetComponentEnRoot<Personalidad>();
			if (m_Personalidad == null)
			{
				throw new ArgumentNullException("m_Personalidad", "m_Personalidad null reference.");
			}
		}

		protected override float ProbabilidadPorSegundoModificadorParaCalculo(ICalculoDeEstimuloConEstado calculo)
		{
			return propUsoBodyPorMimicas;
		}

		protected override bool CalculoEsValido(ICalculoDeEstimuloConEstado calculo)
		{
			return calculo != null;
		}

		protected override float CoolDownModificadorParaCalculo(ICalculoDeEstimuloConEstado calculo)
		{
			return 1f;
		}

		protected override bool ReaccionarCalculo(ICalculoDeEstimuloConEstado calculo)
		{
			float num = 1f;
			float num2 = 1f;
			TipoDeGestoDeCabeza tipo;
			switch (calculo.emocion.reaccion)
			{
			case ReaccionHumana.None:
				return false;
			case ReaccionHumana.concentToHero:
				tipo = TipoDeGestoDeCabeza.acentuarLado;
				break;
			case ReaccionHumana.asombro:
				tipo = TipoDeGestoDeCabeza.sorpresa;
				break;
			case ReaccionHumana.dolor:
				tipo = TipoDeGestoDeCabeza.dolor;
				break;
			case ReaccionHumana.rabia:
				tipo = TipoDeGestoDeCabeza.dolor;
				num = 0.5f;
				num2 = 1.5f;
				break;
			case ReaccionHumana.asco:
				tipo = TipoDeGestoDeCabeza.repulsion;
				break;
			case ReaccionHumana.placer:
				tipo = TipoDeGestoDeCabeza.placer;
				break;
			case ReaccionHumana.arousal:
				tipo = TipoDeGestoDeCabeza.placer;
				break;
			case ReaccionHumana.tristeza:
				tipo = TipoDeGestoDeCabeza.verguenza;
				break;
			case ReaccionHumana.miedo:
			case ReaccionHumana.desHielo:
				tipo = TipoDeGestoDeCabeza.sorpresa;
				break;
			case ReaccionHumana.alegria:
				return false;
			case ReaccionHumana.felicidad:
				return false;
			case ReaccionHumana.decepcion:
				tipo = TipoDeGestoDeCabeza.no;
				break;
			case ReaccionHumana.alivio:
				tipo = TipoDeGestoDeCabeza.sisisi;
				break;
			case ReaccionHumana.aburrimiento:
				return false;
			default:
				throw new ArgumentOutOfRangeException(calculo.emocion.reaccion.ToString());
			}
			if (m_CoolDownPorTipo.IsOn(tipo))
			{
				return false;
			}
			ReactorSegundario.GetEstadoConMasEstimuloTotal(calculo, out var estado);
			float severidadConPost = estado.severidadConPost;
			float amplitudMod = severidadConPost * num;
			float duracionMod = Mathf.Lerp(1.15f, 0.95f, severidadConPost) * num2;
			bool num3 = m_controllador.Gestuar(tipo, amplitudMod, duracionMod, ControllerPrioridadConfig.baja, puedePonerEnCola: false);
			if (num3)
			{
				m_CoolDownPorTipo.ApplyNext(tipo, 15f.Random(0.25f));
			}
			return num3;
		}
	}
}

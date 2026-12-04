using System;
using Assets.Base.BeachGirl.Runtime;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.AI.ReactoresDeEstimulos;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers;
using TValleCustomClases;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Ai.Reactores.Effector
{
	public sealed class ReactorConHombrosEffectorAEstimulos : ReactorACalculoDeEstimulo<ICalculoDeEstimuloConEstado>
	{
		public class CoolDownPorTipo : CoolDownPorID<TipoDeGestoDeHombro>
		{
			public CoolDownPorTipo(Func<float> defaultCooldwonGetter)
				: base(defaultCooldwonGetter)
			{
			}

			protected override int ConvertirTipoAId(TipoDeGestoDeHombro tipo)
			{
				return (int)tipo;
			}
		}

		private Personalidad m_Personalidad;

		private ControladorDeGestosConHombros m_controllador;

		private CoolDownPorTipo m_CoolDownPorTipo = new CoolDownPorTipo(() => 20f);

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
			m_controllador = this.GetComponentEnRoot<ControladorDeGestosConHombros>();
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
			TipoDeGestoDeHombro tipo;
			switch (calculo.emocion.reaccion)
			{
			case ReaccionHumana.None:
				return false;
			case ReaccionHumana.concentToHero:
				return false;
			case ReaccionHumana.asombro:
				return false;
			case ReaccionHumana.dolor:
				tipo = TipoDeGestoDeHombro.achiquitar;
				num = 0.5f;
				num2 = 0.5f;
				break;
			case ReaccionHumana.rabia:
				tipo = TipoDeGestoDeHombro.achiquitar;
				num = 0.2f;
				num2 = 1.5f;
				break;
			case ReaccionHumana.asco:
				tipo = TipoDeGestoDeHombro.achiquitar;
				num = 0.33f;
				break;
			case ReaccionHumana.placer:
				tipo = TipoDeGestoDeHombro.sacarPecho;
				num = 0.33f;
				break;
			case ReaccionHumana.arousal:
				return false;
			case ReaccionHumana.tristeza:
				tipo = TipoDeGestoDeHombro.achiquitar;
				num = 0.5f;
				num2 = 1.5f;
				break;
			case ReaccionHumana.desHielo:
				tipo = TipoDeGestoDeHombro.achiquitar;
				num = 0.25f;
				num2 = 0.25f;
				break;
			case ReaccionHumana.miedo:
				tipo = TipoDeGestoDeHombro.sacarPecho;
				num = 0.5f;
				num2 = 0.5f;
				break;
			case ReaccionHumana.alegria:
				return false;
			case ReaccionHumana.felicidad:
				return false;
			case ReaccionHumana.decepcion:
				return false;
			case ReaccionHumana.alivio:
				return false;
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
				m_CoolDownPorTipo.ApplyNext(tipo, 20f.Random(0.25f));
			}
			return num3;
		}
	}
}

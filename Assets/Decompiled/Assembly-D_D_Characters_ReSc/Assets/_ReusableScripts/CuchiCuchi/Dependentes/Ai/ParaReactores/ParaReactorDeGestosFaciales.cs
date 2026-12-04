using System;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.AI.ReactoresDeEstimulos;
using Assets._ReusableScripts.CuchiCuchi.Controllers;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Ai.ParaReactores
{
	public sealed class ParaReactorDeGestosFaciales : ReactorPadre
	{
		[Serializable]
		public struct Weights
		{
			public float alegria;

			public float placer;

			public float dolor;

			public float rabia;

			public float sorpresa;

			public float aburrimiento;

			public float miedo;

			public float Max()
			{
				return Mathf.Max(alegria, Mathf.Max(placer, Mathf.Max(dolor, Mathf.Max(rabia, Mathf.Max(sorpresa, Mathf.Max(aburrimiento, miedo))))));
			}

			public void NormalizarPorEncimaA(float max)
			{
				float num = Max();
				if (!(max <= 0f) && !(num <= 0f) && !(num <= max))
				{
					float num2 = num / max;
					alegria /= num2;
					placer /= num2;
					dolor /= num2;
					rabia /= num2;
					sorpresa /= num2;
					aburrimiento /= num2;
					miedo /= num2;
				}
			}

			public void LerpClamp(float minValue, float maxValue)
			{
				alegria = Mathf.Lerp(minValue, maxValue, alegria);
				placer = Mathf.Lerp(minValue, maxValue, placer);
				dolor = Mathf.Lerp(minValue, maxValue, dolor);
				rabia = Mathf.Lerp(minValue, maxValue, rabia);
				sorpresa = Mathf.Lerp(minValue, maxValue, sorpresa);
				aburrimiento = Mathf.Lerp(minValue, maxValue, aburrimiento);
				miedo = Mathf.Lerp(minValue, maxValue, miedo);
			}
		}

		private ControlladorDeGestosFacialesEmocionales m_Controllador;

		private Personalidad m_Personalidad;

		private EmocionesFemeninas m_EmocionesHumanas;

		private ICharacterConversador m_conversador;

		[SerializeField]
		private Weights m_CurrentWeights;

		[SerializeField]
		private float m_duracion = 3f;

		protected override bool puedeReaccionarANullos => true;

		public float weightFacePorMuecas
		{
			get
			{
				HumanTraitScore traitScore = m_Personalidad.GetTraitScore(TraitHumano.muecas);
				return traitScore switch
				{
					HumanTraitScore.normal => 0.8f, 
					HumanTraitScore.alto => 0.85f, 
					HumanTraitScore.muyAlto => 0.9f, 
					HumanTraitScore.bajo => 0.75f, 
					HumanTraitScore.muyBajo => 0.7f, 
					_ => throw new ArgumentOutOfRangeException(traitScore.ToString()), 
				};
			}
		}

		public float weightFacePorMuecasConversando
		{
			get
			{
				HumanTraitScore traitScore = m_Personalidad.GetTraitScore(TraitHumano.muecas);
				return traitScore switch
				{
					HumanTraitScore.normal => 0.95f, 
					HumanTraitScore.alto => 0.975f, 
					HumanTraitScore.muyAlto => 1f, 
					HumanTraitScore.bajo => 0.9f, 
					HumanTraitScore.muyBajo => 0.8f, 
					_ => throw new ArgumentOutOfRangeException(traitScore.ToString()), 
				};
			}
		}

		public float usarBocaProcMod
		{
			get
			{
				HumanTraitScore traitScore = m_Personalidad.GetTraitScore(TraitHumano.muecas);
				return traitScore switch
				{
					HumanTraitScore.normal => 0.333f, 
					HumanTraitScore.alto => 0.4995f, 
					HumanTraitScore.muyAlto => 0.666f, 
					HumanTraitScore.bajo => 0.222f, 
					HumanTraitScore.muyBajo => 0.1665f, 
					_ => throw new ArgumentOutOfRangeException(traitScore.ToString()), 
				};
			}
		}

		protected override void ResetUnityEvent()
		{
			base.ResetUnityEvent();
			baseConfig.probabilidadPorSegundo = 100f;
		}

		protected sealed override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_EmocionesHumanas = this.GetComponentEnCharacter<EmocionesFemeninas>();
			m_Controllador = this.GetComponentEnCharacter<ControlladorDeGestosFacialesEmocionales>();
			m_Personalidad = this.GetComponentEnCharacter<Personalidad>();
			m_conversador = this.GetComponentEnCharacter<ICharacterConversador>();
			if (m_Personalidad == null)
			{
				throw new ArgumentNullException("m_Personalidad", "m_Personalidad null reference.");
			}
			if (m_Controllador == null)
			{
				throw new ArgumentNullException("m_Controllador", "m_Controllador null reference.");
			}
			if (m_EmocionesHumanas == null)
			{
				throw new ArgumentNullException("m_EmocionesHumanas", "m_EmocionesHumanas null reference.");
			}
			if (m_conversador == null)
			{
				throw new ArgumentNullException("m_conversador", "m_conversador null reference.");
			}
		}

		public override bool ReactorPadrePuedeReaccionar(ReactorPadre padre, object arg, out bool negarTodos)
		{
			negarTodos = false;
			return true;
		}

		protected sealed override bool ArgumentoEsValido(object arg)
		{
			return true;
		}

		protected sealed override float ModificadorDeCoolDown(object arg)
		{
			return 1f;
		}

		protected override float ModificadorDeProbabilidadPorSegundo(object arg)
		{
			return 1f;
		}

		protected sealed override bool ReaccionarArgumento(object arg)
		{
			m_CurrentWeights = default(Weights);
			for (int i = 0; i < m_EmocionesHumanas.emociones.Count; i++)
			{
				Emocion emocion = m_EmocionesHumanas.emociones[i];
				switch (emocion.reaccion)
				{
				case ReaccionHumana.concentToHero:
					AñadirA(ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.alegria, 0.2f, emocion, ref m_CurrentWeights);
					AñadirA(ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.placer, 0.1f, emocion, ref m_CurrentWeights);
					break;
				case ReaccionHumana.dolor:
					AñadirA(ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.dolor, 1f, emocion, ref m_CurrentWeights);
					break;
				case ReaccionHumana.rabia:
					AñadirA(ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.rabia, 1f, emocion, ref m_CurrentWeights);
					break;
				case ReaccionHumana.placer:
					AñadirA(ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.placer, 1f, emocion, ref m_CurrentWeights);
					break;
				case ReaccionHumana.arousal:
					AñadirA(ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.placer, 0.35f, emocion, ref m_CurrentWeights);
					AñadirA(ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.alegria, 0.15f, emocion, ref m_CurrentWeights);
					break;
				case ReaccionHumana.alegria:
					AñadirA(ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.alegria, 1f, emocion, ref m_CurrentWeights);
					break;
				case ReaccionHumana.felicidad:
					AñadirA(ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.alegria, 0.4f, emocion, ref m_CurrentWeights);
					AñadirA(ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.placer, 0.1f, emocion, ref m_CurrentWeights);
					break;
				case ReaccionHumana.decepcion:
					AñadirA(ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.rabia, 0.1f, emocion, ref m_CurrentWeights);
					AñadirA(ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.dolor, 0.1f, emocion, ref m_CurrentWeights);
					break;
				case ReaccionHumana.miedo:
					AñadirA(ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.miedo, 1f, emocion, ref m_CurrentWeights);
					break;
				case ReaccionHumana.desHielo:
					AñadirA(ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.miedo, 0.3333f, emocion, ref m_CurrentWeights);
					break;
				}
			}
			MathfExtension.ExagerarWeigths(ref m_CurrentWeights.alegria, ref m_CurrentWeights.placer, ref m_CurrentWeights.dolor, ref m_CurrentWeights.rabia, ref m_CurrentWeights.sorpresa, ref m_CurrentWeights.aburrimiento, ref m_CurrentWeights.miedo, 2f);
			m_CurrentWeights.LerpClamp(0f, m_conversador.estaConversando ? weightFacePorMuecasConversando : weightFacePorMuecas);
			bool flag = false;
			for (int j = 0; j < m_Controllador.CountDeTipos; j++)
			{
				switch (m_Controllador[j])
				{
				case ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.alegria:
					if (m_CurrentWeights.alegria > 0f)
					{
						flag = m_Controllador.Cambiar(ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.alegria, m_duracion, m_CurrentWeights.alegria, altaPrioridad: false) || flag;
					}
					break;
				case ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.placer:
					if (m_CurrentWeights.placer > 0f)
					{
						flag = m_Controllador.Cambiar(ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.placer, m_duracion, m_CurrentWeights.placer, altaPrioridad: false) || flag;
					}
					break;
				case ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.dolor:
					if (m_CurrentWeights.dolor > 0f)
					{
						flag = m_Controllador.Cambiar(ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.dolor, m_duracion, m_CurrentWeights.dolor, altaPrioridad: false) || flag;
					}
					break;
				case ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.rabia:
					if (m_CurrentWeights.rabia > 0f)
					{
						flag = m_Controllador.Cambiar(ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.rabia, m_duracion, m_CurrentWeights.rabia, altaPrioridad: false) || flag;
					}
					break;
				case ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.sorpresa:
					if (m_CurrentWeights.sorpresa > 0f)
					{
						flag = m_Controllador.Cambiar(ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.sorpresa, m_duracion, m_CurrentWeights.sorpresa, altaPrioridad: false) || flag;
					}
					break;
				case ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.aburrimiento:
					if (m_CurrentWeights.aburrimiento > 0f)
					{
						flag = m_Controllador.Cambiar(ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.aburrimiento, m_duracion, m_CurrentWeights.aburrimiento, altaPrioridad: false) || flag;
					}
					break;
				case ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.miedo:
					if (m_CurrentWeights.miedo > 0f)
					{
						flag = m_Controllador.Cambiar(ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.miedo, m_duracion, m_CurrentWeights.miedo, altaPrioridad: false) || flag;
					}
					break;
				default:
					throw new ArgumentOutOfRangeException(m_Controllador[j].ToString());
				}
			}
			if (flag)
			{
				baseConfig.coolDownGeneral = m_duracion * 0.333f;
			}
			return flag;
		}

		private void AñadirA(ControlladorDeGestosFacialesEmocionales.TipoDeExpresion tipo, float valor, Emocion emo, ref Weights weights)
		{
			switch (tipo)
			{
			case ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.alegria:
				weights.alegria += valor * emo.value.mod.OutPow(2f);
				break;
			case ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.placer:
				weights.placer += valor * emo.value.mod.OutPow(2f);
				break;
			case ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.dolor:
				weights.dolor += valor * emo.value.mod.OutPow(2f);
				break;
			case ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.rabia:
				weights.rabia += valor * emo.value.mod.OutPow(2f);
				break;
			case ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.sorpresa:
				weights.sorpresa += valor * emo.value.mod.OutPow(2f);
				break;
			case ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.aburrimiento:
				weights.aburrimiento += valor * emo.value.mod.OutPow(2f);
				break;
			case ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.miedo:
				weights.miedo += valor * emo.value.mod.OutPow(2f);
				break;
			default:
				throw new ArgumentOutOfRangeException(tipo.ToString());
			}
		}

		private void AñadirA(ControlladorDeGestosFacialesEmocionales.TipoDeExpresion tipo, float valor, ref Weights weights)
		{
			switch (tipo)
			{
			case ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.alegria:
				weights.alegria += valor;
				break;
			case ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.placer:
				weights.placer += valor;
				break;
			case ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.dolor:
				weights.dolor += valor;
				break;
			case ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.rabia:
				weights.rabia += valor;
				break;
			case ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.sorpresa:
				weights.sorpresa += valor;
				break;
			case ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.aburrimiento:
				weights.aburrimiento += valor;
				break;
			case ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.miedo:
				weights.miedo += valor;
				break;
			default:
				throw new ArgumentOutOfRangeException(tipo.ToString());
			}
		}
	}
}

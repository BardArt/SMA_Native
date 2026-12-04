using System;
using System.Linq;
using Assets.TValle.BeachGirl;
using Assets.TValle.BeachGirl.Runtime;
using Assets.TValle.BeachGirl.Sexual;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers;
using Assets._ReusableScripts.CuchiCuchi.AI.ReactoresDeEstimulos;
using Assets._ReusableScripts.CuchiCuchi.Characters.Controladores.ControlladoresDeColoDePrioridad;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Ai.Reactores.Orales
{
	public class ReactorDeseoOralBocaPosePorVer : ReactorACalculoDeEstimulo<ICalculoDeEstimuloVisual>, ICharacterPuedeHablar
	{
		private ControladorDeGestosDeBoca m_ControladorDeGestosDeBoca;

		private IBocaHole m_IBocaHole;

		public float minDistanceToReacc = 0.2f;

		public int prioridadParaController = 100;

		public float inVelocityMod = 0.33f;

		public float outVelocityMod = 0.5f;

		private ICharacter m_ICharacter;

		private OralPosibilidadScore m_paraPene;

		private OralPosibilidadScore m_paraDedo;

		private ICharacterHablador m_hablador;

		private Func<bool> NoEstaHalando;

		private ConsentCorrupted m_ConsentForzado;

		private ICharacterGestuable m_characterGestuable;

		[SerializeField]
		[ReadOnlyUI]
		private float m_endTimeDeseo;

		protected override void ResetUnityEvent()
		{
			base.ResetUnityEvent();
			baseConfig.unIntentoDeReaccionPorFrame = true;
		}

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_ConsentForzado = this.GetComponentEnRoot<ConsentCorrupted>();
			if (m_ConsentForzado == null)
			{
				throw new ArgumentNullException("m_ConsentForzado", "m_ConsentForzado null reference.");
			}
			m_ControladorDeGestosDeBoca = this.GetComponentEnRoot<ControladorDeGestosDeBoca>();
			if (m_ControladorDeGestosDeBoca == null)
			{
				throw new ArgumentNullException("m_ControladorDeGestosDeBoca", "m_ControladorDeGestosDeBoca null reference.");
			}
			m_IBocaHole = this.GetComponentEnRoot<IBocaHole>();
			if (m_IBocaHole == null)
			{
				throw new ArgumentNullException("m_IBocaHole", "m_IBocaHole null reference.");
			}
			m_ICharacter = this.GetComponentEnRoot<ICharacter>();
			if (m_ICharacter == null)
			{
				throw new ArgumentNullException("m_ICharacter", "m_ICharacter null reference.");
			}
			m_characterGestuable = this.GetComponentEnRoot<ICharacterGestuable>();
			if (m_characterGestuable == null)
			{
				throw new ArgumentNullException("m_characterGestuable", "m_characterGestuable null reference.");
			}
			m_hablador = this.GetComponentEnRoot<ICharacterHablador>();
			if (m_hablador == null)
			{
				throw new ArgumentNullException("m_hablador", "m_hablador null reference.");
			}
			NoEstaHalando = () => !m_hablador.estaHablando;
			OralPosibilidadScore[] componentsInParent = GetComponentsInParent<OralPosibilidadScore>();
			m_paraPene = componentsInParent.First((OralPosibilidadScore c) => c.paraParte == ParteQuePuedeEstimular.pene);
			m_paraDedo = componentsInParent.First((OralPosibilidadScore c) => c.paraParte == ParteQuePuedeEstimular.dedo);
		}

		protected override bool CalculoEsValido(ICalculoDeEstimuloVisual calculo)
		{
			if (calculo.estimuloBasico.tipo != DireccionDeEstimulo.dada)
			{
				return false;
			}
			if (m_IBocaHole.isPenetrated || m_characterGestuable.estadoDeBocaPorUser == CharacterEstadoDeBoca.sellada)
			{
				return false;
			}
			if (!calculo.estimulanteParte.PuedePenetrar())
			{
				return false;
			}
			if (!(calculo.estimuloBasico.estimulante is IPeneConPartes))
			{
				return false;
			}
			float num = minDistanceToReacc * m_ICharacter.escala;
			num *= num;
			if ((calculo.estimulo.transformEstimulante.position - m_IBocaHole.entrada.position).sqrMagnitude > num)
			{
				return false;
			}
			return true;
		}

		protected override float CoolDownModificadorParaCalculo(ICalculoDeEstimuloVisual calculo)
		{
			return 1f;
		}

		protected override float ProbabilidadPorSegundoModificadorParaCalculo(ICalculoDeEstimuloVisual calculo)
		{
			return 1f;
		}

		protected override bool ReaccionarCalculo(ICalculoDeEstimuloVisual calculo)
		{
			MaleChar maleChar = (MaleChar)MainChar.instance.character;
			Component estimulante = calculo.estimulo.estimulante;
			IPeneConPartes peneConPartes;
			int prioridadResult;
			AutoSexPosibilidadScore.Resultados resultados;
			if (maleChar.ObjetoEsMiPene(estimulante))
			{
				peneConPartes = (IPeneConPartes)estimulante;
				m_paraPene.DoUpdate(peneConPartes, calculo, prioridadParaController, out prioridadResult);
				resultados = m_paraPene.resultados;
			}
			else
			{
				if (!maleChar.ObjetoEsMiDedo(estimulante))
				{
					if (maleChar.ObjetoEsProp(estimulante.transform))
					{
						Debug.LogException(new NotImplementedException(), this);
						return false;
					}
					return false;
				}
				peneConPartes = (IPeneConPartes)estimulante;
				m_paraDedo.DoUpdate(peneConPartes, calculo, prioridadParaController, out prioridadResult);
				resultados = m_paraDedo.resultados;
			}
			bool flag = m_ConsentForzado.EsCorrupted(calculo);
			bool penetracionEsConsentida = resultados.penetracionEsConsentida;
			if (((flag && !penetracionEsConsentida) ? resultados.scoreByDesires : resultados.scoreV2) < 0f)
			{
				return false;
			}
			if (!penetracionEsConsentida && !flag)
			{
				return false;
			}
			float worldTipPartLength = peneConPartes.worldTipPartLength;
			float worldTipPartWidth = peneConPartes.worldTipPartWidth;
			float num = Mathf.Max(worldTipPartLength, worldTipPartWidth);
			if (resultados.distanceToTarget > num * 2f)
			{
				return false;
			}
			float weight = Mathf.Lerp(0.75f, 1f, resultados.scoreV2.OutPow(2f));
			float num2 = worldTipPartWidth / m_ICharacter.escala;
			TiposDeGestosDeBoca tipoDeGesto = ((num2 < 0.016f) ? TiposDeGestosDeBoca.deseoOralSmall : ((num2 < 0.034f) ? TiposDeGestosDeBoca.deseoOralNormal : ((!(num2 < 0.044f)) ? TiposDeGestosDeBoca.deseoOralMoster : TiposDeGestosDeBoca.deseoOralBig)));
			if (m_ControladorDeGestosDeBoca.Gestuar(tipoDeGesto, weight, prioridadResult, ControllerPrioridadConfig.prioridad, (baseConfig.coolDownGeneral * 3.5f).Random(0.15f), puedePonerEnCola: false, NoEstaHalando, inVelocityMod, outVelocityMod))
			{
				return true;
			}
			return false;
		}

		bool ICharacterPuedeHablar.PuedeIntentarHablar(out bool duracionEsIndefinida)
		{
			duracionEsIndefinida = false;
			return !((m_ControladorDeGestosDeBoca?.Gestuandose())?.EsDeseoOral() ?? false);
		}

		bool ICharacterPuedeHablar.PuedeHablarConClaridad(out bool duracionEsIndefinida)
		{
			duracionEsIndefinida = false;
			return !((m_ControladorDeGestosDeBoca?.Gestuandose())?.EsDeseoOral() ?? false);
		}
	}
}

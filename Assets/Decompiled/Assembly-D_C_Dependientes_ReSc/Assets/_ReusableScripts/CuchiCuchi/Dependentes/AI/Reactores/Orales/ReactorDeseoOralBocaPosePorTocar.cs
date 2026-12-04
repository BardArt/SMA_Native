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
	public class ReactorDeseoOralBocaPosePorTocar : ReactorACalculoDeEstimulo<ICalculoDeEstimuloTactil>, ICharacterPuedeHablar
	{
		private ControladorDeGestosDeBoca m_ControladorDeGestosDeBoca;

		private IBocaHole m_IBocaHole;

		public int prioridadParaController = 200;

		public float inVelocityMod = 0.33f;

		public float outVelocityMod = 0.5f;

		private ICharacter m_ICharacter;

		private OralPosibilidadScore m_paraPene;

		private OralPosibilidadScore m_paraDedo;

		private ICharacterHablador m_hablador;

		private Func<bool> NoEstaHalando;

		private ICharacterGestuable m_characterGestuable;

		private ConsentCorrupted m_ConsentForzado;

		protected override void ResetUnityEvent()
		{
			base.ResetUnityEvent();
			baseConfig.unIntentoDeReaccionPorFrame = true;
		}

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_ControladorDeGestosDeBoca = this.GetComponentEnRoot<ControladorDeGestosDeBoca>();
			if (m_ControladorDeGestosDeBoca == null)
			{
				throw new ArgumentNullException("m_ControladorDeGestosDeBoca", "m_ControladorDeGestosDeBoca null reference.");
			}
			m_ConsentForzado = this.GetComponentEnRoot<ConsentCorrupted>();
			if (m_ConsentForzado == null)
			{
				throw new ArgumentNullException("m_ConsentForzado", "m_ConsentForzado null reference.");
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

		protected override bool CalculoEsValido(ICalculoDeEstimuloTactil calculo)
		{
			if (calculo.estimuloBasico.tipo != DireccionDeEstimulo.recibida)
			{
				return false;
			}
			if (m_IBocaHole.isPenetrated || m_characterGestuable.estadoDeBocaPorUser == CharacterEstadoDeBoca.sellada)
			{
				return false;
			}
			if (!calculo.PartePrincipalEstimulada(usarInvertido: false).EsAproximadoOral())
			{
				return false;
			}
			if (!calculo.estimulanteParte.EsPenetrador())
			{
				return false;
			}
			if (!(calculo.estimuloBasico.estimulante is TocanteObjeto))
			{
				return false;
			}
			return true;
		}

		protected override float CoolDownModificadorParaCalculo(ICalculoDeEstimuloTactil calculo)
		{
			return 1f;
		}

		protected override float ProbabilidadPorSegundoModificadorParaCalculo(ICalculoDeEstimuloTactil calculo)
		{
			return 1f;
		}

		protected override bool ReaccionarCalculo(ICalculoDeEstimuloTactil calculo)
		{
			MaleChar maleChar = (MaleChar)MainChar.instance.character;
			calculo.estimulo.estimulante.TryGetComponent<PenisPart>(out var component);
			Penetrador penetrador = component?.penis;
			if (penetrador == null)
			{
				return false;
			}
			IPeneConPartes peneConPartes;
			int prioridadResult;
			AutoSexPosibilidadScore.Resultados resultados;
			if (maleChar.ObjetoEsMiPene(penetrador))
			{
				peneConPartes = penetrador;
				m_paraPene.DoUpdate(peneConPartes, calculo, prioridadParaController, out prioridadResult);
				resultados = m_paraPene.resultados;
			}
			else
			{
				if (!maleChar.ObjetoEsMiDedo(penetrador))
				{
					if (maleChar.ObjetoEsProp(penetrador.transform))
					{
						Debug.LogException(new NotImplementedException(), this);
						return false;
					}
					return false;
				}
				peneConPartes = penetrador;
				m_paraDedo.DoUpdate(peneConPartes, calculo, prioridadParaController, out prioridadResult);
				resultados = m_paraDedo.resultados;
			}
			bool flag = m_ConsentForzado.EsCorrupted(calculo);
			bool penetracionEsConsentida = resultados.penetracionEsConsentida;
			float num = ((flag && !penetracionEsConsentida) ? resultados.scoreByDesires : resultados.scoreV2);
			if (num < 0f)
			{
				return false;
			}
			if (!penetracionEsConsentida && !flag)
			{
				return false;
			}
			float worldTipPartWidth = peneConPartes.worldTipPartWidth;
			float weight = Mathf.Lerp(0.75f, 1f, num.OutPow(2f));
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

using System;
using System.Linq;
using Assets.Base.RootMotion.BeachGirl.Runtime.Controllers.SexoAt;
using Assets.TValle.BeachGirl;
using Assets.TValle.BeachGirl.Sexual;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers;
using Assets._ReusableScripts.CuchiCuchi.AI.ReactoresDeEstimulos;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.AI.Reactores.LookAt;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Ai.Reactores.Orales
{
	public class ReactorOralAtPorVerPene : ReactorACalculoDeEstimulo<ICalculoDeEstimuloVisual>
	{
		private OralAtController m_OralAtController;

		private IBocaHole m_IBocaHole;

		public int prioridadParaConstroller = 100;

		private ConsentCorrupted m_ConsentForzado;

		private ICharacter m_ICharacter;

		private OralPosibilidadScore m_paraPene;

		private OralPosibilidadScore m_paraDedo;

		private ICharacterGestuable m_characterGestuable;

		private ReactorGeneralLookAt m_reactorLookAt;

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
			m_reactorLookAt = this.GetComponentEnRoot<ReactorGeneralLookAt>();
			m_OralAtController = this.GetComponentEnRoot<OralAtController>();
			if (m_OralAtController == null)
			{
				throw new ArgumentNullException("m_OralAtController", "m_OralAtController null reference.");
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
			Component estimulante = calculo.estimulo.estimulante;
			if (!(estimulante is IPeneConPartes))
			{
				return false;
			}
			float worldLength = ((IPeneConPartes)estimulante).worldLength;
			worldLength *= worldLength;
			if ((calculo.estimulo.transformEstimulante.position - m_IBocaHole.entrada.position).sqrMagnitude > worldLength)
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
			IPeneConPartes pene;
			int prioridadResult;
			AutoSexPosibilidadScore.Resultados result;
			if (maleChar.ObjetoEsMiPene(estimulante))
			{
				pene = (IPeneConPartes)estimulante;
				m_paraPene.DoUpdate(pene, calculo, prioridadParaConstroller, out prioridadResult);
				result = m_paraPene.resultados;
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
				pene = (IPeneConPartes)estimulante;
				m_paraDedo.DoUpdate(pene, calculo, prioridadParaConstroller, out prioridadResult);
				result = m_paraDedo.resultados;
			}
			if (result.distanceToTarget > pene.worldLength)
			{
				return false;
			}
			if (result.scoreV2 == 0f)
			{
				return false;
			}
			LookAtControllerV2.LookAtType evade = ((result.anglesOffsets.y != 0f) ? ((result.anglesOffsets.y > 30f) ? ((!result.evadingEsPositivo) ? LookAtControllerV2.LookAtType.evadirL : LookAtControllerV2.LookAtType.evadirR) : ((!result.evadingEsPositivo) ? LookAtControllerV2.LookAtType.evadirCercaL : LookAtControllerV2.LookAtType.evadirCercaR)) : LookAtControllerV2.LookAtType.fijamente);
			float num = 1f;
			if (result.scoreV2 < 0f && m_ConsentForzado.EsCorrupted(calculo))
			{
				num = 0.1f;
			}
			if (m_OralAtController.BocaHacia(result.targetParte, result.targetLocalOffset, result.targetParte, result.targetLocalOffset, m_ICharacter.escala * 0.05f, result.weightV2 * num, result.proyection, Vector3.zero, evade, doSmoothTarget: true, 1f, 1f, prioridadResult, (baseConfig.coolDownGeneral * 5f).Random(0.15f), ControllerPrioridadConfig.prioridad, delegate(OralAtController.Orden o)
			{
				if (pene == null || !pene.isActiveAndEnabled)
				{
					return false;
				}
				float magnitude = (o.directionTarget.TransformPoint(result.targetLocalOffset) - m_IBocaHole.entrada.position).magnitude;
				float worldLength = pene.worldLength;
				return !(magnitude > worldLength * 4f);
			}))
			{
				if (m_reactorLookAt != null)
				{
					m_reactorLookAt.flagOnlyUseEyes = true;
				}
				return true;
			}
			return false;
		}
	}
}

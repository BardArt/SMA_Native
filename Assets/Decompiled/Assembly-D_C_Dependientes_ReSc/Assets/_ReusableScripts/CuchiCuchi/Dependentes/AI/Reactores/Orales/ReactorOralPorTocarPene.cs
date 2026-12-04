using System;
using System.Linq;
using Assets.Base.RootMotion.BeachGirl.Runtime.Controllers.SexoAt;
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
	public class ReactorOralPorTocarPene : ReactorACalculoDeEstimulo<ICalculoDeEstimuloTactil>
	{
		private OralAtController m_OralAtController;

		private IBocaHole m_IBocaHole;

		public int prioridadParaConstroller = 100;

		private ICharacter m_ICharacter;

		private OralPosibilidadScore m_paraPene;

		private OralPosibilidadScore m_paraDedo;

		private ConsentCorrupted m_ConsentForzado;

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
			m_OralAtController = this.GetComponentEnRoot<OralAtController>();
			m_ConsentForzado = this.GetComponentEnRoot<ConsentCorrupted>();
			if (m_ConsentForzado == null)
			{
				throw new ArgumentNullException("m_ConsentForzado", "m_ConsentForzado null reference.");
			}
			m_reactorLookAt = this.GetComponentEnRoot<ReactorGeneralLookAt>();
			if (m_OralAtController == null)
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
			if (!calculo.PartePrincipalEstimulada(usarInvertido: false).EsFacial())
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
			Penetrador estimulante = component?.penis;
			if (estimulante == null)
			{
				return false;
			}
			int prioridadResult;
			AutoSexPosibilidadScore.Resultados result;
			if (maleChar.ObjetoEsMiPene(estimulante))
			{
				m_paraPene.DoUpdate(estimulante, calculo, prioridadParaConstroller, out prioridadResult);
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
				m_paraDedo.DoUpdate(estimulante, calculo, prioridadParaConstroller, out prioridadResult);
				result = m_paraDedo.resultados;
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
			if (m_OralAtController.BocaHacia(result.targetParte, result.targetLocalOffset, result.targetParte, result.targetLocalOffset, m_ICharacter.escala * 0.05f, result.weightV2 * num, result.proyection, Vector3.zero, evade, doSmoothTarget: true, 1f, 1f, prioridadResult, (baseConfig.coolDownGeneral * 8f).Random(0.15f), ControllerPrioridadConfig.prioridad, delegate(OralAtController.Orden o)
			{
				if (estimulante == null || !estimulante.isActiveAndEnabled)
				{
					return false;
				}
				float magnitude = (o.directionTarget.TransformPoint(result.targetLocalOffset) - m_IBocaHole.entrada.position).magnitude;
				float worldLength = estimulante.worldLength;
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

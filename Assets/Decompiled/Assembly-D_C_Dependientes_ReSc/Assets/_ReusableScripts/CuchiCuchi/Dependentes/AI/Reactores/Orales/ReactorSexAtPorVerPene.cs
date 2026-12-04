using System;
using Assets.Base.RootMotion.BeachGirl.Runtime.Controllers.SexoAt;
using Assets.TValle.BeachGirl;
using Assets.TValle.BeachGirl.Sexual;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.AI.ReactoresDeEstimulos;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Ai.Reactores.Sexuales;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Ai.Reactores.Orales
{
	public sealed class ReactorSexAtPorVerPene : ReactorACalculoDeEstimulo<ICalculoDeEstimuloVisual>
	{
		private SexoAtController m_SexoAtController;

		private IVagHole m_IVagHole;

		private IAnusHole m_IAnusHole;

		public int prioridadParaConstroller = 10;

		private ICharacter m_ICharacter;

		private PeneVaginalPosibilidadScore m_paraPeneVag;

		private DedoVaginalPosibilidadScore m_paraDedoVag;

		private PeneAnalPosibilidadScore m_paraPeneAnal;

		private DedoAnalPosibilidadScore m_paraDedoAnal;

		protected override void ResetUnityEvent()
		{
			base.ResetUnityEvent();
			baseConfig.unIntentoDeReaccionPorFrame = true;
		}

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_SexoAtController = this.GetComponentEnRoot<SexoAtController>();
			if (m_SexoAtController == null)
			{
				throw new ArgumentNullException("m_SexoAtController", "m_SexoAtController null reference.");
			}
			m_IVagHole = this.GetComponentEnRoot<IVagHole>();
			if (m_IVagHole == null)
			{
				throw new ArgumentNullException("m_IVagHole", "m_IVagHole null reference.");
			}
			m_IAnusHole = this.GetComponentEnRoot<IAnusHole>();
			if (m_IAnusHole == null)
			{
				throw new ArgumentNullException("m_IAnusHole", "m_IAnusHole null reference.");
			}
			m_ICharacter = this.GetComponentEnRoot<ICharacter>();
			if (m_ICharacter == null)
			{
				throw new ArgumentNullException("m_ICharacter", "m_ICharacter null reference.");
			}
			m_paraPeneVag = GetComponentInParent<PeneVaginalPosibilidadScore>();
			m_paraDedoVag = GetComponentInParent<DedoVaginalPosibilidadScore>();
			m_paraPeneAnal = GetComponentInParent<PeneAnalPosibilidadScore>();
			m_paraDedoAnal = GetComponentInParent<DedoAnalPosibilidadScore>();
		}

		protected override bool CalculoEsValido(ICalculoDeEstimuloVisual calculo)
		{
			if (calculo.estimuloBasico.tipo != DireccionDeEstimulo.dada)
			{
				return false;
			}
			if (m_IVagHole.isPenetrated || m_IAnusHole.isPenetrated)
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
			if ((calculo.estimulo.transformEstimulante.position - m_IVagHole.entrada.position).sqrMagnitude > worldLength && (calculo.estimulo.transformEstimulante.position - m_IAnusHole.entrada.position).sqrMagnitude > worldLength)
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
			Vector3 vector = calculo.estimulo.transformEstimulante.position - m_IVagHole.entrada.position;
			Vector3 vector2 = calculo.estimulo.transformEstimulante.position - m_IAnusHole.entrada.position;
			bool flag = vector.sqrMagnitude <= vector2.sqrMagnitude;
			FemalePenetracionTipo tipoDeHole = (flag ? FemalePenetracionTipo.vag : FemalePenetracionTipo.anus);
			IPeneConPartes pene;
			int prioridadResult;
			AutoSexPosibilidadScore.Resultados result;
			if (maleChar.ObjetoEsMiPene(estimulante))
			{
				pene = (IPeneConPartes)estimulante;
				if (flag)
				{
					m_paraPeneVag.DoUpdate(pene, calculo, prioridadParaConstroller, out prioridadResult);
					result = m_paraPeneVag.resultados;
				}
				else
				{
					m_paraPeneAnal.DoUpdate(pene, calculo, prioridadParaConstroller, out prioridadResult);
					result = m_paraPeneAnal.resultados;
				}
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
				if (flag)
				{
					m_paraDedoVag.DoUpdate(pene, calculo, prioridadParaConstroller, out prioridadResult);
					result = m_paraDedoVag.resultados;
				}
				else
				{
					m_paraDedoAnal.DoUpdate(pene, calculo, prioridadParaConstroller, out prioridadResult);
					result = m_paraDedoAnal.resultados;
				}
			}
			if (result.distanceToTarget > pene.worldLength)
			{
				return false;
			}
			if (result.scoreV2 <= 0f)
			{
				return false;
			}
			if (m_SexoAtController.HoleHacia(result.targetParte, result.targetLocalOffset, result.targetParte, result.targetLocalOffset, tipoDeHole, result.weightV2, result.proyection, result.anglesOffsets, LookAtControllerV2.LookAtType.fijamente, doSmoothTarget: true, 1f, 1f, prioridadResult, (baseConfig.coolDownGeneral * 20f).Random(0.15f), ControllerPrioridadConfig.prioridad, delegate(SexoAtController.Orden o)
			{
				if (pene == null || !pene.isActiveAndEnabled)
				{
					return false;
				}
				Vector3 vector3 = o.directionTarget.TransformPoint(result.targetLocalOffset);
				float magnitude = (vector3 - m_IVagHole.entrada.position).magnitude;
				float magnitude2 = (vector3 - m_IAnusHole.entrada.position).magnitude;
				float worldLength = pene.worldLength;
				return (!(magnitude > worldLength * 2f) || !(magnitude2 > worldLength * 2f)) ? true : false;
			}))
			{
				return true;
			}
			return false;
		}
	}
}

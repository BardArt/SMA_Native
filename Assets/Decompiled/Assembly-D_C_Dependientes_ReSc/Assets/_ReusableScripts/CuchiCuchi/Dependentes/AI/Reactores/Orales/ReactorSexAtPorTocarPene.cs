using System;
using Assets.Base.RootMotion.BeachGirl.Runtime.Controllers.SexoAt;
using Assets.TValle.BeachGirl.Sexual;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers;
using Assets._ReusableScripts.CuchiCuchi.AI.ReactoresDeEstimulos;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Ai.Reactores.Sexuales;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Ai.Reactores.Orales
{
	public class ReactorSexAtPorTocarPene : ReactorACalculoDeEstimulo<ICalculoDeEstimuloTactil>
	{
		private SexoAtController m_SexoAtController;

		private IVagHole m_IVagHole;

		private IAnusHole m_IAnusHole;

		public int prioridadParaConstroller = 20;

		private ICharacter m_ICharacter;

		private PeneVaginalPosibilidadScore m_paraPeneVag;

		private DedoVaginalPosibilidadScore m_paraDedoVag;

		private PeneAnalPosibilidadScore m_paraPeneAnal;

		private DedoAnalPosibilidadScore m_paraDedoAnal;

		private FemalePenetracionTipo? m_LastFemalePenetracionTipo;

		private ConsentCorrupted m_ConsentForzado;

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

		protected override bool CalculoEsValido(ICalculoDeEstimuloTactil calculo)
		{
			if (calculo.estimuloBasico.tipo != DireccionDeEstimulo.recibida)
			{
				return false;
			}
			if (m_IVagHole.isPenetrated || m_IAnusHole.isPenetrated)
			{
				if (m_IVagHole.isPenetrated && m_IAnusHole.isPenetrated)
				{
					m_LastFemalePenetracionTipo = null;
				}
				else if (m_IVagHole.isPenetrated)
				{
					m_LastFemalePenetracionTipo = FemalePenetracionTipo.vag;
				}
				else if (m_IAnusHole.isPenetrated)
				{
					m_LastFemalePenetracionTipo = FemalePenetracionTipo.anus;
				}
				return false;
			}
			if (!calculo.estimulanteParte.EsPenetrador())
			{
				return false;
			}
			ParteDelCuerpoHumano parteDelCuerpoHumano = calculo.PartePrincipalEstimulada(usarInvertido: false);
			if (calculo.estimulanteParte.EsPenetradorConfiable())
			{
				if (parteDelCuerpoHumano != ParteDelCuerpoHumano.vag && parteDelCuerpoHumano != ParteDelCuerpoHumano.ano)
				{
					return false;
				}
			}
			else if (!parteDelCuerpoHumano.EsEntrepierna() && !parteDelCuerpoHumano.EsTrasero())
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
			ParteDelCuerpoHumano parte = calculo.PartePrincipalEstimulada(usarInvertido: false);
			if (!m_LastFemalePenetracionTipo.HasValue)
			{
				if (m_paraPeneVag.deseos.valores.traseroPercentage > m_paraPeneVag.deseos.valores.entrepiernaPercentage)
				{
					m_LastFemalePenetracionTipo = FemalePenetracionTipo.anus;
				}
				else
				{
					m_LastFemalePenetracionTipo = FemalePenetracionTipo.vag;
				}
			}
			if (parte.EsCoitoVaginal())
			{
				m_LastFemalePenetracionTipo = FemalePenetracionTipo.vag;
			}
			if (parte.EsCoitoAnal())
			{
				m_LastFemalePenetracionTipo = FemalePenetracionTipo.anus;
			}
			FemalePenetracionTipo value = m_LastFemalePenetracionTipo.Value;
			bool flag = value == FemalePenetracionTipo.vag;
			int prioridadResult;
			AutoSexPosibilidadScore.Resultados result;
			if (maleChar.ObjetoEsMiPene(estimulante))
			{
				if (flag)
				{
					m_paraPeneVag.DoUpdate(estimulante, calculo, prioridadParaConstroller, out prioridadResult);
					result = m_paraPeneVag.resultados;
				}
				else
				{
					m_paraPeneAnal.DoUpdate(estimulante, calculo, prioridadParaConstroller, out prioridadResult);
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
				if (flag)
				{
					m_paraDedoVag.DoUpdate(estimulante, calculo, prioridadParaConstroller, out prioridadResult);
					result = m_paraDedoVag.resultados;
				}
				else
				{
					m_paraDedoAnal.DoUpdate(estimulante, calculo, prioridadParaConstroller, out prioridadResult);
					result = m_paraDedoAnal.resultados;
				}
			}
			if (result.scoreV2 == 0f)
			{
				return false;
			}
			float num = 1f;
			if (m_ConsentForzado.EsCorrupted(calculo))
			{
				num = 0.2f;
			}
			if (m_SexoAtController.HoleHacia(result.targetParte, result.targetLocalOffset, result.targetParte, result.targetLocalOffset, value, result.weightV2 * num, result.proyection, result.anglesOffsets, LookAtControllerV2.LookAtType.fijamente, doSmoothTarget: true, 1f, 1f, prioridadResult, (baseConfig.coolDownGeneral * 60f).Random(0.15f), ControllerPrioridadConfig.prioridad, delegate(SexoAtController.Orden o)
			{
				if (estimulante == null || !estimulante.isActiveAndEnabled)
				{
					return false;
				}
				Vector3 vector = o.directionTarget.TransformPoint(result.targetLocalOffset);
				float magnitude = (vector - m_IVagHole.entrada.position).magnitude;
				float magnitude2 = (vector - m_IAnusHole.entrada.position).magnitude;
				float worldLength = estimulante.worldLength;
				return (!(magnitude > worldLength * 2f) || !(magnitude2 > worldLength * 2f)) ? true : false;
			}))
			{
				return true;
			}
			return false;
		}
	}
}

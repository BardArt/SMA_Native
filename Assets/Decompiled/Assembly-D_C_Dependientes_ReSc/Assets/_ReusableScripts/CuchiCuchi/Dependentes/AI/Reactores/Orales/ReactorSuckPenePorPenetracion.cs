using System;
using System.Linq;
using Assets.TValle.BeachGirl;
using Assets.TValle.BeachGirl.Runtime.PhysicsScripts.Chains.CharacterScripts.Boquita;
using Assets.TValle.BeachGirl.Sexual;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers;
using Assets._ReusableScripts.CuchiCuchi.AI.ReactoresDeEstimulos;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using Assets._ReusableScripts.Respiracion;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Ai.Reactores.Orales
{
	public class ReactorSuckPenePorPenetracion : ReactorACalculoDeEstimulo<ICalculoDeEstimuloCoitalHole>
	{
		private ControlladorDeSuccion m_ControlladorDeSuckPose;

		private IBocaHole m_IBocaHole;

		public int prioridadParaConstrollerV2 = 1000;

		public float inTimeV2 = 0.666f;

		public float outTimeV2 = 0.5f;

		private ICharacter m_ICharacter;

		private OralSexScore m_paraPene;

		private OralSexScore m_paraDedo;

		private Personalidad m_Personalidad;

		private RespiracionEngine m_RespiracionEngine;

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
			m_ControlladorDeSuckPose = this.GetComponentEnRoot<ControlladorDeSuccion>();
			if (m_ControlladorDeSuckPose == null)
			{
				throw new ArgumentNullException("m_ControlladorDeSuckPose", "m_ControlladorDeSuckPose null reference.");
			}
			m_RespiracionEngine = this.GetComponentEnRoot<RespiracionEngine>();
			if (m_RespiracionEngine == null)
			{
				throw new ArgumentNullException("m_RespiracionEngine", "m_RespiracionEngine null reference.");
			}
			m_Personalidad = this.GetComponentEnRoot<Personalidad>();
			if (m_Personalidad == null)
			{
				throw new ArgumentNullException("m_Personalidad", "m_Personalidad null reference.");
			}
			OralSexScore[] componentsInParent = GetComponentsInParent<OralSexScore>();
			m_paraPene = componentsInParent.First((OralSexScore c) => c.paraParte == ParteQuePuedeEstimular.pene);
			m_paraDedo = componentsInParent.First((OralSexScore c) => c.paraParte == ParteQuePuedeEstimular.dedo);
		}

		protected override bool CalculoEsValido(ICalculoDeEstimuloCoitalHole calculo)
		{
			if (calculo.estimuloBasico.tipo != DireccionDeEstimulo.recibida)
			{
				return false;
			}
			TipoDeOralSex currentOralSexTipo = m_IBocaHole.currentOralSexTipo;
			if (currentOralSexTipo == TipoDeOralSex.None || currentOralSexTipo == TipoDeOralSex.conGarganta)
			{
				return false;
			}
			if (calculo.PartePrincipalEstimulada(usarInvertido: false) != ParteDelCuerpoHumano.bocaInterno)
			{
				return false;
			}
			if (!(calculo.estimuloBasico.estimulante is IPeneConPartes))
			{
				return false;
			}
			if (!m_RespiracionEngine.descanzado)
			{
				return false;
			}
			return true;
		}

		protected override float CoolDownModificadorParaCalculo(ICalculoDeEstimuloCoitalHole calculo)
		{
			return 1f;
		}

		protected override float ProbabilidadPorSegundoModificadorParaCalculo(ICalculoDeEstimuloCoitalHole calculo)
		{
			return 1f;
		}

		protected override bool ReaccionarCalculo(ICalculoDeEstimuloCoitalHole calculo)
		{
			MaleChar maleChar = (MaleChar)MainChar.instance.character;
			Component estimulante = calculo.estimulo.estimulante;
			int prioridad = prioridadParaConstrollerV2;
			AutoSexScore.Resultados resultados;
			if (maleChar.ObjetoEsMiPene(estimulante))
			{
				IPeneConPartes pene = (IPeneConPartes)estimulante;
				m_paraPene.DoUpdate(pene, calculo);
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
				IPeneConPartes pene = (IPeneConPartes)estimulante;
				m_paraDedo.DoUpdate((IPeneConPartes)estimulante, calculo);
				resultados = m_paraDedo.resultados;
			}
			bool num = m_ConsentForzado.EsCorrupted(calculo);
			bool penetracionEsConsentida = resultados.penetracionEsConsentida;
			float value = ((num && !penetracionEsConsentida) ? resultados.scoreByDesires : resultados.scoreV2);
			float num2 = Mathf.InverseLerp(resultados.thresholds.scoreParaAsistencia, resultados.thresholds.scoreParaConstantAsistencia, value);
			if (num2 <= 0f)
			{
				return false;
			}
			float minSaturacion = Mathf.Lerp(94.5f, 90f, num2.InPow(2f));
			if (m_RespiracionEngine.saturacionDeOxigeno < minSaturacion)
			{
				return false;
			}
			if (m_ControlladorDeSuckPose.Chupar(num2, prioridad, ControllerPrioridadConfig.prioridad, 60f, inTimeV2, outTimeV2, () => !m_RespiracionEngine.canzado && m_RespiracionEngine.saturacionDeOxigeno >= minSaturacion && m_IBocaHole.isPenetrated && (m_IBocaHole.currentOralSexTipo == TipoDeOralSex.conBoca || m_IBocaHole.currentOralSexTipo == TipoDeOralSex.conEsofago)))
			{
				return true;
			}
			return false;
		}
	}
}

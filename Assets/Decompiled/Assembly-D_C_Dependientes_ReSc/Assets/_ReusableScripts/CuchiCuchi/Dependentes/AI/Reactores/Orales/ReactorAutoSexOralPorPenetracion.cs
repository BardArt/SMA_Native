using System;
using System.Linq;
using Assets.Base.RootMotion.BeachGirl.Runtime.Controllers.AutoSex;
using Assets.TValle.BeachGirl;
using Assets.TValle.BeachGirl.Sexual;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones;
using Assets._ReusableScripts.CuchiCuchi.AI.ReactoresDeEstimulos;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using Assets._ReusableScripts.Respiracion;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Ai.Reactores.Orales
{
	public class ReactorAutoSexOralPorPenetracion : ReactorACalculoDeEstimulo<ICalculoDeEstimuloCoitalHole>
	{
		public float duracion = 20f;

		[NonSerialized]
		public float minIdleToActivate = 1f;

		[NonSerialized]
		public float maxIdleToActivate = 20f;

		private ControlladorDeAutoSexV2 m_ControlladorDeAutoSexOral;

		private IPuppetManipulable m_IPuppetManipulable;

		private IBocaHole m_IBocaHole;

		private OralSexScore m_paraPene;

		private OralSexScore m_paraDedo;

		private Personalidad m_Personalidad;

		private RespiracionEngine m_RespiracionEngine;

		private Placer m_placer;

		protected override void ResetUnityEvent()
		{
			base.ResetUnityEvent();
			baseConfig.unIntentoDeReaccionPorFrame = true;
		}

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_IPuppetManipulable = this.GetComponentEnRoot<IPuppetManipulable>();
			if (m_IPuppetManipulable == null)
			{
				throw new ArgumentNullException("m_IPuppetManipulable", "m_IPuppetManipulable null reference.");
			}
			m_ControlladorDeAutoSexOral = this.GetComponentEnRoot<ControlladorDeAutoSexV2>();
			if (m_ControlladorDeAutoSexOral == null)
			{
				throw new ArgumentNullException("m_ControlladorDeAutoSexOral", "m_ControlladorDeAutoSexOral null reference.");
			}
			m_placer = this.GetComponentEnRoot<Placer>();
			if (m_placer == null)
			{
				throw new ArgumentNullException("m_placer", "m_placer null reference.");
			}
			m_RespiracionEngine = this.GetComponentEnRoot<RespiracionEngine>();
			if (m_RespiracionEngine == null)
			{
				throw new ArgumentNullException("m_RespiracionEngine", "m_RespiracionEngine null reference.");
			}
			m_IBocaHole = this.GetComponentEnRoot<IBocaHole>();
			if (m_IBocaHole == null)
			{
				throw new ArgumentNullException("m_IBocaHole", "m_IBocaHole null reference.");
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
			if (!m_IBocaHole.isPenetrated)
			{
				return false;
			}
			if (m_placer.valueAtMax)
			{
				return false;
			}
			if (calculo.PartePrincipalEstimulada(usarInvertido: false) != ParteDelCuerpoHumano.bocaInterno)
			{
				return false;
			}
			if (!(calculo.estimuloBasico.estimulante is IPeneConPartes obj))
			{
				return false;
			}
			if (obj.GetRootOwner() is ICharacterIdleable characterIdleable && characterIdleable.idlePor <= minIdleToActivate)
			{
				return false;
			}
			if (m_RespiracionEngine.ahogadoEstado == AhogadoEstado.ahogado || m_RespiracionEngine.ahogadoEstado == AhogadoEstado.estaDesahogandose)
			{
				return false;
			}
			if (m_IPuppetManipulable.siendoManipulado)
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
			int prioridad = 1;
			ParteQuePuedeEstimular estimulante2;
			IPeneConPartes peneConPartes;
			float num;
			if (maleChar.ObjetoEsMiPene(estimulante))
			{
				estimulante2 = ParteQuePuedeEstimular.pene;
				peneConPartes = (IPeneConPartes)estimulante;
				m_paraPene.DoUpdate(peneConPartes, calculo);
				AutoSexScore.Resultados resultados = m_paraPene.resultados;
				num = Mathf.InverseLerp(resultados.thresholds.scoreMinParaAutoSex, resultados.thresholds.scoreMaxParaAutoSex, resultados.scoreV2);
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
				estimulante2 = ParteQuePuedeEstimular.dedo;
				peneConPartes = (IPeneConPartes)estimulante;
				m_paraDedo.DoUpdate((IPeneConPartes)estimulante, calculo);
				AutoSexScore.Resultados resultados = m_paraDedo.resultados;
				num = Mathf.InverseLerp(resultados.thresholds.scoreMinParaAutoSex, resultados.thresholds.scoreMaxParaAutoSex, resultados.scoreV2);
			}
			if (num <= 0f)
			{
				return false;
			}
			float num2 = Mathf.Lerp(maxIdleToActivate, minIdleToActivate, num.OutPow(2f));
			if (peneConPartes.GetRootOwner() is ICharacterIdleable characterIdleable && characterIdleable.idlePor <= num2)
			{
				return false;
			}
			float num3 = duracion.Random(0.333f);
			if (m_ControlladorDeAutoSexOral.DoAutoSex((ControlladorDeAutoSexV2.Orden o) => !m_placer.valueAtMax, num, ParteDelCuerpoHumano.bocaInterno, estimulante2, prioridad, ControllerPrioridadConfig.prioridad, num3))
			{
				return true;
			}
			return false;
		}
	}
}

using System;
using Assets.Base.RootMotion.BeachGirl.Runtime.Controllers.AutoSex;
using Assets.TValle.BeachGirl;
using Assets.TValle.BeachGirl.Sexual;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones;
using Assets._ReusableScripts.CuchiCuchi.AI.ReactoresDeEstimulos;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Ai.Reactores.Sexuales;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using Assets._ReusableScripts.Respiracion;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Ai.Reactores.Orales
{
	public class ReactorAutoSexPorPenetracion : ReactorACalculoDeEstimulo<ICalculoDeEstimuloCoitalHole>
	{
		public int prioridadParaController = 100;

		public float duracion = 20f;

		[NonSerialized]
		public float minIdleToActivate = 0.5f;

		[NonSerialized]
		public float maxIdleToActivate = 10f;

		private ControlladorDeAutoSexV2 m_ControlladorDeAutoSexOral;

		private IPuppetManipulable m_IPuppetManipulable;

		private IVagHole m_IVagHole;

		private IAnusHole m_IAnusHole;

		private PeneVaginalSexScore m_paraPeneVag;

		private DedoVaginalSexScore m_paraDedoVag;

		private PeneAnalSexScore m_paraPeneAnal;

		private DedoAnalSexScore m_paraDedoAnal;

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
			m_Personalidad = this.GetComponentEnRoot<Personalidad>();
			if (m_Personalidad == null)
			{
				throw new ArgumentNullException("m_Personalidad", "m_Personalidad null reference.");
			}
			m_paraPeneVag = GetComponentInParent<PeneVaginalSexScore>();
			m_paraDedoVag = GetComponentInParent<DedoVaginalSexScore>();
			m_paraPeneAnal = GetComponentInParent<PeneAnalSexScore>();
			m_paraDedoAnal = GetComponentInParent<DedoAnalSexScore>();
		}

		protected override bool CalculoEsValido(ICalculoDeEstimuloCoitalHole calculo)
		{
			if (calculo.estimuloBasico.tipo != DireccionDeEstimulo.recibida)
			{
				return false;
			}
			if (!m_IVagHole.isPenetrated && !m_IAnusHole.isPenetrated)
			{
				return false;
			}
			if (m_placer.valueAtMax)
			{
				return false;
			}
			ParteDelCuerpoHumano parteDelCuerpoHumano = calculo.PartePrincipalEstimulada(usarInvertido: false);
			if (parteDelCuerpoHumano != ParteDelCuerpoHumano.vag && parteDelCuerpoHumano != ParteDelCuerpoHumano.ano)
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
			bool isPenetrated = m_IVagHole.isPenetrated;
			ParteDelCuerpoHumano estimulado = (isPenetrated ? ParteDelCuerpoHumano.vag : ParteDelCuerpoHumano.ano);
			ParteQuePuedeEstimular estimulante2;
			IPeneConPartes peneConPartes;
			AutoSexScore.Resultados resultados;
			if (maleChar.ObjetoEsMiPene(estimulante))
			{
				estimulante2 = ParteQuePuedeEstimular.pene;
				peneConPartes = (IPeneConPartes)estimulante;
				if (isPenetrated)
				{
					m_paraPeneVag.DoUpdate(peneConPartes, calculo);
					resultados = m_paraPeneVag.resultados;
				}
				else
				{
					m_paraPeneAnal.DoUpdate(peneConPartes, calculo);
					resultados = m_paraPeneAnal.resultados;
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
				estimulante2 = ParteQuePuedeEstimular.dedo;
				peneConPartes = (IPeneConPartes)estimulante;
				if (isPenetrated)
				{
					m_paraDedoVag.DoUpdate((IPeneConPartes)estimulante, calculo);
					resultados = m_paraDedoVag.resultados;
				}
				else
				{
					m_paraDedoAnal.DoUpdate((IPeneConPartes)estimulante, calculo);
					resultados = m_paraDedoAnal.resultados;
				}
			}
			float num = Mathf.InverseLerp(resultados.thresholds.scoreMinParaAutoSex, resultados.thresholds.scoreMaxParaAutoSex, resultados.scoreV2);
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
			if (m_ControlladorDeAutoSexOral.DoAutoSex((ControlladorDeAutoSexV2.Orden o) => !m_placer.valueAtMax, num, estimulado, estimulante2, prioridadParaController, ControllerPrioridadConfig.prioridad, num3))
			{
				return true;
			}
			return false;
		}
	}
}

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
	public class ReactorOralAtPorSerPenetrada : ReactorACalculoDeEstimulo<ICalculoDeEstimuloCoitalHole>
	{
		private OralAtController m_OralAtController;

		private IBocaHole m_IBocaHole;

		public int prioridadParaConstroller = 100;

		private ICharacter m_ICharacter;

		private OralSexScore m_paraPene;

		private OralSexScore m_paraDedo;

		[SerializeField]
		private float m_smoothTargetVelocityMod = 0.85f;

		private ConsentCorrupted m_ConsentForzado;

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
			if (calculo.PartePrincipalEstimulada(usarInvertido: false) != ParteDelCuerpoHumano.bocaInterno)
			{
				return false;
			}
			if (!(calculo.estimuloBasico.estimulante is IPeneConPartes))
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
			int prioridad = prioridadParaConstroller;
			IPeneConPartes pene;
			AutoSexScore.Resultados resultados;
			if (maleChar.ObjetoEsMiPene(estimulante))
			{
				pene = (IPeneConPartes)estimulante;
				m_paraPene.DoUpdate((IPeneConPartes)estimulante, calculo);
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
				pene = (IPeneConPartes)estimulante;
				m_paraDedo.DoUpdate((IPeneConPartes)estimulante, calculo);
				resultados = m_paraDedo.resultados;
			}
			bool num = m_ConsentForzado.EsCorrupted(calculo);
			_ = resultados.penetracionEsConsentida;
			float num2 = (num ? 1f : resultados.scoreV2);
			if (num2 == 0f)
			{
				return false;
			}
			if (resultados.scoreV2 < 0f && resultados.penetracionEsConsentida)
			{
				return false;
			}
			float num3 = 1f;
			LookAtControllerV2.LookAtType evade;
			if (num2 > 0f)
			{
				evade = LookAtControllerV2.LookAtType.fijamente;
			}
			else
			{
				float value = UnityEngine.Random.value;
				evade = ((value < 0.16666f) ? LookAtControllerV2.LookAtType.evadirL : ((value < 0.3333f) ? LookAtControllerV2.LookAtType.evadirR : ((value < 0.5f) ? LookAtControllerV2.LookAtType.evadirRDown : ((value < 0.6666f) ? LookAtControllerV2.LookAtType.evadirLDown : ((!(value < 0.83326f)) ? LookAtControllerV2.LookAtType.evadirRUp : LookAtControllerV2.LookAtType.evadirLUp)))));
			}
			if (m_OralAtController.BocaHacia(resultados.targetTransform, Vector3.zero, null, Vector3.zero, 0f, resultados.weightTeasing * num3, resultados.proyection, Vector3.zero, evade, doSmoothTarget: true, m_smoothTargetVelocityMod, 0.1f, prioridad, (baseConfig.coolDownGeneral * 4f).Random(0.15f), ControllerPrioridadConfig.prioridad, (OralAtController.Orden o) => (pene != null && pene.isActiveAndEnabled && m_IBocaHole != null) ? true : false))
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

using System;
using Assets.Base.RootMotion.BeachGirl.Runtime.Controllers.SexoAt;
using Assets.TValle.BeachGirl;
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
	public class ReactorSexAtPorSerPenetrada : ReactorACalculoDeEstimulo<ICalculoDeEstimuloCoitalHole>
	{
		private SexoAtController m_SexoAtController;

		private IVagHole m_IVagHole;

		private IAnusHole m_IAnusHole;

		public int prioridadParaConstroller = 200;

		private ICharacter m_ICharacter;

		private PeneVaginalSexScore m_paraPeneVag;

		private DedoVaginalSexScore m_paraDedoVag;

		private PeneAnalSexScore m_paraPeneAnal;

		private DedoAnalSexScore m_paraDedoAnal;

		[SerializeField]
		private float m_smoothTargetVelocityMod = 0.85f;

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
			ParteDelCuerpoHumano parteDelCuerpoHumano = calculo.PartePrincipalEstimulada(usarInvertido: false);
			if (parteDelCuerpoHumano != ParteDelCuerpoHumano.vag && parteDelCuerpoHumano != ParteDelCuerpoHumano.ano)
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
			bool isPenetrated = m_IVagHole.isPenetrated;
			FemalePenetracionTipo femalePenetracionTipo = (isPenetrated ? FemalePenetracionTipo.vag : FemalePenetracionTipo.anus);
			IPeneConPartes pene;
			AutoSexScore.Resultados resultados;
			if (maleChar.ObjetoEsMiPene(estimulante))
			{
				pene = (IPeneConPartes)estimulante;
				if (isPenetrated)
				{
					m_paraPeneVag.DoUpdate((IPeneConPartes)estimulante, calculo);
					resultados = m_paraPeneVag.resultados;
				}
				else
				{
					m_paraPeneAnal.DoUpdate((IPeneConPartes)estimulante, calculo);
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
				pene = (IPeneConPartes)estimulante;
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
			if (resultados.scoreV2 == 0f)
			{
				return false;
			}
			if (resultados.scoreV2 < 0f && resultados.penetracionEsConsentida)
			{
				return false;
			}
			float num = 1f;
			LookAtControllerV2.LookAtType evade;
			if (resultados.scoreV2 > 0f)
			{
				evade = LookAtControllerV2.LookAtType.fijamente;
			}
			else
			{
				if (m_ConsentForzado.EsCorrupted(calculo))
				{
					num = 0.1f;
				}
				float value = UnityEngine.Random.value;
				evade = ((value < 0.16666f) ? LookAtControllerV2.LookAtType.evadirL : ((value < 0.3333f) ? LookAtControllerV2.LookAtType.evadirR : ((value < 0.5f) ? LookAtControllerV2.LookAtType.evadirRDown : ((value < 0.6666f) ? LookAtControllerV2.LookAtType.evadirLDown : ((!(value < 0.83326f)) ? LookAtControllerV2.LookAtType.evadirRUp : LookAtControllerV2.LookAtType.evadirLUp)))));
			}
			if (m_SexoAtController.HoleHacia(pene.parteBase, Vector3.zero, null, Vector3.zero, femalePenetracionTipo, resultados.weightTeasing * num, resultados.proyection, Vector3.zero, evade, doSmoothTarget: true, m_smoothTargetVelocityMod, 0.1f, prioridad, (baseConfig.coolDownGeneral * 4f).Random(0.15f), ControllerPrioridadConfig.prioridad, delegate
			{
				if (pene == null || !pene.isActiveAndEnabled)
				{
					return false;
				}
				IHole hole = pene.TryGetPenetratingHole();
				return femalePenetracionTipo switch
				{
					FemalePenetracionTipo.anus => hole == m_IAnusHole, 
					FemalePenetracionTipo.vag => hole == m_IVagHole, 
					_ => throw new ArgumentOutOfRangeException(femalePenetracionTipo.ToString()), 
				};
			}))
			{
				return true;
			}
			return false;
		}
	}
}

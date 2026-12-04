using System;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.AI.Controladores;
using Assets._ReusableScripts.CuchiCuchi.AI.ReactoresDeEstimulos;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Ai.Reactores.ParaReactores.OjosExpresion
{
	public sealed class ParaReactorAumentarBrilloHumedadDeHole : ParaReactor
	{
		private int m_minParticulasEnAno;

		private int m_minParticulasEnVag;

		private FemaleSimpleAi m_FemaleSimpleAi;

		private ControlladorBrilloPorPlacer m_ControlladorBrilloPorPlacer;

		[SerializeReference]
		private ModificadorDeFloat m_minValorVag;

		[SerializeReference]
		private ModificadorDeFloat m_minValorAnus;

		protected override void ResetUnityEvent()
		{
			base.ResetUnityEvent();
		}

		protected sealed override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			this.GetComponentEnRoot(ref m_ControlladorBrilloPorPlacer);
			if (m_ControlladorBrilloPorPlacer == null)
			{
				throw new ArgumentNullException("m_ControlladorBrilloPorPlacer", "m_ControlladorBrilloPorPlacer null reference.");
			}
			m_FemaleSimpleAi = this.GetComponentEnCharacter<FemaleSimpleAi>();
			if (m_FemaleSimpleAi == null)
			{
				throw new ArgumentNullException("m_FemaleSimpleAi", "m_FemaleSimpleAi null reference.");
			}
			m_minValorVag = m_ControlladorBrilloPorPlacer.minVagWeight.ObtenerModificadorNotNull(this);
			m_minValorAnus = m_ControlladorBrilloPorPlacer.minAnusWeight.ObtenerModificadorNotNull(this);
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			m_minValorVag?.TryRemoverDeOwner();
			m_minValorAnus?.TryRemoverDeOwner();
		}

		protected sealed override float ModificadorDeCoolDown(object arg)
		{
			return 1f;
		}

		protected override float ModificadorDeProbabilidadPorSegundo(object arg)
		{
			return 1f;
		}

		protected sealed override bool ReaccionarArgumento(object arg)
		{
			int num = m_FemaleSimpleAi.SemenSobreCantidadAny(ParteDelCuerpoHumano.vag, Side.none);
			int num2 = m_FemaleSimpleAi.SemenSobreCantidadAny(ParteDelCuerpoHumano.ano, Side.none);
			num += m_FemaleSimpleAi.SemenSobreCantidad(ParteDelCuerpoHumano.vag, TipoDeSemen.lubricante, Side.none) * 10;
			num2 += m_FemaleSimpleAi.SemenSobreCantidad(ParteDelCuerpoHumano.ano, TipoDeSemen.lubricante, Side.none) * 10;
			num = Mathf.Max(num, m_minParticulasEnVag);
			num2 = Mathf.Max(num2, m_minParticulasEnAno);
			m_minValorVag.valor.valor = Mathf.InverseLerp(0f, 750f, num);
			m_minValorAnus.valor.valor = Mathf.InverseLerp(0f, 400f, num2);
			m_minParticulasEnVag = Mathf.Max(m_minParticulasEnVag, num / 3);
			m_minParticulasEnAno = Mathf.Max(m_minParticulasEnAno, num2 / 3);
			return true;
		}
	}
}

using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.AI.ReactoresDeEstimulos.ParaReactoresAEstimulos;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.AI.ReactoresDeEstimulos
{
	public abstract class ReactorACalculoDeEstimuloConParaReactor<TCalculo> : ReactorACalculoDeEstimulo<TCalculo> where TCalculo : class, ICalculoDeEstimulo
	{
		[Header("Para Reactor Blocker")]
		[SerializeField]
		[StringSelector(typeof(ParaReactoresTags), "valoresEditor")]
		private string[] m_paraReactoresTags;

		private MainParaReactor m_MainParaReactor;

		public IReadOnlyList<string> paraReactoresTags => m_paraReactoresTags;

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_MainParaReactor = GetComponentInParent<MainParaReactor>();
			if (m_MainParaReactor == null)
			{
				throw new ArgumentNullException("m_MainParaReactor", "m_MainParaReactor null reference.");
			}
		}

		protected sealed override bool ReaccionarCalculo(TCalculo calculo)
		{
			float blokearTiempo;
			bool num = ReaccionarCalculoBlokeandoParaReactor(calculo, out blokearTiempo);
			if (num)
			{
				m_MainParaReactor.FlagReaccionado(m_paraReactoresTags, blokearTiempo);
			}
			return num;
		}

		protected abstract bool ReaccionarCalculoBlokeandoParaReactor(TCalculo calculo, out float blokearTiempo);
	}
}

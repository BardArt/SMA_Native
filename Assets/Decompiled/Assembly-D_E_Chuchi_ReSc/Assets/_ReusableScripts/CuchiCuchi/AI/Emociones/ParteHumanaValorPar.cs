using System;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Emociones
{
	[Serializable]
	public abstract class ParteHumanaValorPar<T>
	{
		[ReadOnlyUI]
		[SerializeField]
		private ParteDelCuerpoHumano m_parte;

		[SerializeField]
		private T m_valor;

		public T valor => m_valor;

		public ParteDelCuerpoHumano parte => m_parte;

		public ParteHumanaValorPar(ParteDelCuerpoHumano p)
		{
			m_parte = p;
		}
	}
}

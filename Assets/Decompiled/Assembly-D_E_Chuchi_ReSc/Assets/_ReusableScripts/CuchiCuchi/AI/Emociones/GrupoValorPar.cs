using System;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Emociones
{
	[Serializable]
	public abstract class GrupoValorPar<T> : GrupoSetter, Setter<T>
	{
		[ReadOnlyUI]
		[SerializeField]
		private GrupoQueCompartenValores m_grupo;

		[SerializeField]
		private T m_valor;

		public T valor => m_valor;

		public GrupoQueCompartenValores grupo => m_grupo;

		public GrupoValorPar()
		{
		}

		public GrupoValorPar(GrupoQueCompartenValores p)
		{
			m_grupo = p;
		}

		void Setter<T>.Set(T v)
		{
			m_valor = v;
		}

		void GrupoSetter.Set(GrupoQueCompartenValores v)
		{
			m_grupo = v;
		}
	}
}

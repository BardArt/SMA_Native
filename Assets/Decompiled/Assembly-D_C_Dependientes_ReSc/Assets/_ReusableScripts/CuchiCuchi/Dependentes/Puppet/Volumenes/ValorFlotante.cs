using System;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Puppet.Volumenes
{
	[Serializable]
	public class ValorFlotante
	{
		[SerializeField]
		private float m_base;

		public ModificableDeFloat modificable = new ModificableDeFloat(1f);

		public float valorMidifcado => modificable.ModificarValor(@base);

		public float valorPromediado => modificable.PromediarConValor(@base);

		public float @base
		{
			get
			{
				return m_base;
			}
			set
			{
				m_base = value;
			}
		}

		public void LoadBase(float val)
		{
			@base = val;
		}
	}
}

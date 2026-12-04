using System;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi
{
	[Serializable]
	public class Modificable
	{
		public PersonalidadRasgoCompleto rasgo;

		[SerializeField]
		private ModificableDeFloat m_sumable = new ModificableDeFloat(0f);

		[SerializeField]
		private ModificableDeFloat m_modificable = new ModificableDeFloat(1f);

		public ModificableDeFloat sumable => m_sumable;

		public ModificableDeFloat modificable => m_modificable;

		public Modificable(PersonalidadRasgoCompleto Rasgo)
		{
			rasgo = Rasgo;
		}

		public float Sumar(float valor)
		{
			valor = m_sumable.AdicinarValorIncluyendo(valor);
			return valor;
		}

		public float Multiplicar(float valor)
		{
			valor = m_modificable.ModificarValor(valor);
			return valor;
		}
	}
}

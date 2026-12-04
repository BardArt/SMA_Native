using Assets._ReusableScripts.CuchiCuchi._CharactersBasics;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.AI
{
	public class CharacterKarma : CustomMonobehaviour, ICharacterKarma
	{
		[SerializeField]
		private ModificableDeFloat m_sumable = new ModificableDeFloat(0f);

		[SerializeField]
		private ModificableDeFloat m_modificable = new ModificableDeFloat(1f);

		[SerializeField]
		private float m_valor;

		public ModificableDeFloat sumable => m_sumable;

		public ModificableDeFloat modificable => m_modificable;

		public float valor => m_valor;

		public void UpdateValor()
		{
			m_valor = m_sumable.AdicinarValorIncluyendo(0f);
			m_valor = m_modificable.ModificarValor(m_valor);
		}
	}
}

using UnityEngine;

namespace Assets._ReusableScripts
{
	public sealed class MassModifier : MonoBehaviour, IMassModifier
	{
		public float defaultMod = 1f;

		[SerializeField]
		private ModificableDeFloat m_modificable = new ModificableDeFloat(1f);

		public float currentMassMod => m_modificable.ModificarValor(defaultMod);

		public ModificableDeFloat modificable => m_modificable;
	}
}

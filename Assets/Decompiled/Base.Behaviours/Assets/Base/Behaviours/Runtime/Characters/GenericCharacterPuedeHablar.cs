using UnityEngine;

namespace Assets.Base.Behaviours.Runtime.Characters
{
	public class GenericCharacterPuedeHablar : CustomMonobehaviour, ICharacterPuedeHablar
	{
		[SerializeField]
		private ModificableDeBool m_PuedeHablarConClaridad = new ModificableDeBool(DefaultValueDeModificadorAlInstanciar: true);

		[SerializeField]
		private ModificableDeBool m_PuedeIntentarHablar = new ModificableDeBool(DefaultValueDeModificadorAlInstanciar: true);

		public ModificableDeBool puedeHablarConClaridad => m_PuedeHablarConClaridad;

		public ModificableDeBool puedeIntentarHablar => m_PuedeIntentarHablar;

		public bool PuedeHablarConClaridad(out bool duracionEsIndefinida)
		{
			duracionEsIndefinida = false;
			return m_PuedeHablarConClaridad.And(valor: true);
		}

		public bool PuedeIntentarHablar(out bool duracionEsIndefinida)
		{
			duracionEsIndefinida = false;
			return m_PuedeIntentarHablar.And(valor: true);
		}
	}
}

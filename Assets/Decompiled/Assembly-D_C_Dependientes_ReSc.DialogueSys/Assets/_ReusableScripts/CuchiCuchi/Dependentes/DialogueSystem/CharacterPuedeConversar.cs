using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem
{
	public class CharacterPuedeConversar : CustomMonobehaviour, ICharacterPuedeConversar
	{
		[SerializeField]
		private ModificableDeBool m_puedeConversarModificable = new ModificableDeBool(DefaultValueDeModificadorAlInstanciar: true);

		public ModificableDeBool puedeConversarModificable => m_puedeConversarModificable;

		public bool puedeConversar => m_puedeConversarModificable.And(valor: true);
	}
}

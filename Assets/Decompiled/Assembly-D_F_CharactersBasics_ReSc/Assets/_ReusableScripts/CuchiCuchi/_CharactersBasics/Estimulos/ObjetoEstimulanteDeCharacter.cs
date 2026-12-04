using Assets._ReusableScripts.Estimulos;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi._CharactersBasics.Estimulos
{
	public abstract class ObjetoEstimulanteDeCharacter : ObjetoEstimulante, IPertenecibleDeCharacter
	{
		[ReadOnlyUI]
		[SerializeField]
		private Object m_CharacterDebug;

		private ICharacter m_Character;

		public ICharacter character => m_Character;

		public ICharacter inmediateOwner => m_Character;

		public override void Init()
		{
			base.Init();
			if (base.characterRoot is ICharacter)
			{
				m_Character = (ICharacter)base.characterRoot;
			}
			else
			{
				m_Character = GetComponentInParent<ICharacter>();
			}
			if (Application.isEditor)
			{
				m_CharacterDebug = m_Character as Object;
			}
		}
	}
}

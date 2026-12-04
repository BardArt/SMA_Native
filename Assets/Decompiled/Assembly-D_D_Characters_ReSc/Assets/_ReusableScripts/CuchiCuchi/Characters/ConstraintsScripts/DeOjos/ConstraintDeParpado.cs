using Assets._ReusableScripts.Bones.V2.Constraints.DeOjos.Abstracts;
using Assets._ReusableScripts.Globales.Mapas;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Characters.ConstraintsScripts.DeOjos
{
	public class ConstraintDeParpado : ConstraintDeParpadosBase
	{
		[SerializeField]
		[StringSelector(typeof(MapaSingletonDeFemaleBones), "fieldNamesEditor")]
		private string m_parpado;

		[SerializeField]
		[StringSelector(typeof(MapaSingletonDeFemaleBones), "fieldNamesEditor")]
		private string m_rotadorDeGloboOcular;

		[SerializeField]
		[StringSelector(typeof(MapaSingletonDeFemaleBones), "fieldNamesEditor")]
		private string m_mutualParent;

		private Character m_character;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_character = GetComponentInParent<Character>();
		}

		protected override Animator LoadAnimator()
		{
			return m_character.bodyAnimator;
		}

		protected override Transform LoadMutualParentBone()
		{
			return MapaSingleton<MapaSingletonDeFemaleBones>.instance.ObtenerHueso(m_mutualParent, m_character.bodyAnimator);
		}

		protected override Transform LoadParpadoBone()
		{
			return MapaSingleton<MapaSingletonDeFemaleBones>.instance.ObtenerHueso(m_parpado, m_character.bodyAnimator);
		}

		protected override Transform LoadRotadorDeOjoBone()
		{
			return MapaSingleton<MapaSingletonDeFemaleBones>.instance.ObtenerHueso(m_rotadorDeGloboOcular, m_character.bodyAnimator);
		}
	}
}

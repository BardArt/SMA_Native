using System.Collections.Generic;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk.Interacciones
{
	public abstract class InteraccionObjectReducirMappingDeMusculosDeAvatarBase : InteraccionObjectReducirMappingDeMusculos
	{
		[Header("Human Body Bones")]
		[SerializeField]
		private List<HumanBodyBones> m_avatarBones = new List<HumanBodyBones>();

		protected sealed override IReadOnlyList<Transform> ObtenerBonesToUnMap()
		{
			List<Transform> list = new List<Transform>();
			ICharacter componentInParent = GetComponentInParent<ICharacter>();
			if (componentInParent == null)
			{
				return list;
			}
			Animator bodyAnimator = componentInParent.bodyAnimator;
			if (bodyAnimator == null)
			{
				return list;
			}
			for (int i = 0; i < m_avatarBones.Count; i++)
			{
				Transform boneTransform = bodyAnimator.GetBoneTransform(m_avatarBones[i]);
				if (!(boneTransform == null))
				{
					list.Add(boneTransform);
				}
			}
			return list;
		}
	}
}

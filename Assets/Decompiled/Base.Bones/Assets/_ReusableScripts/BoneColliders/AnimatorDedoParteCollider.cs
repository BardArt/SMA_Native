using UnityEngine;

namespace Assets._ReusableScripts.BoneColliders
{
	public sealed class AnimatorDedoParteCollider : CapsuleParteCollider
	{
		private HumanBodyBones m_humanbone;

		public HumanBodyBones humanBone => m_humanbone;

		public static AnimatorDedoParteCollider Crear(HumanBodyBones humanbone, MonoBehaviour owner, Transform targetBone, float largo, float ancho, Transform parent, Vector3 localFordward)
		{
			AnimatorDedoParteCollider animatorDedoParteCollider = CapsuleParteCollider.Crear<AnimatorDedoParteCollider>(owner, targetBone, largo, ancho, parent, localFordward);
			animatorDedoParteCollider.m_humanbone = humanbone;
			return animatorDedoParteCollider;
		}

		public static AnimatorDedoParteCollider Crear(HumanBodyBones humanbone, MonoBehaviour owner, Transform targetBone, Transform endBone, float ancho, Transform parent, Vector3 localForward, bool isNub = false)
		{
			AnimatorDedoParteCollider animatorDedoParteCollider = CapsuleParteCollider.Crear<AnimatorDedoParteCollider>(owner, targetBone, endBone, ancho, parent, localForward, isNub);
			animatorDedoParteCollider.m_humanbone = humanbone;
			return animatorDedoParteCollider;
		}
	}
}

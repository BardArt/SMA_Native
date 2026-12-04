using System;
using UnityEngine;

namespace Assets._ReusableScripts.BoneColliders
{
	public sealed class BoxParteCollider : BoneColliderGeneric<BoxCollider>
	{
		[ReadOnlyUI]
		[SerializeField]
		private Vector3 m_defaultSize;

		public static BoxParteCollider Crear(MonoBehaviour owner, Transform targetBone, Transform endBone, float ancho, Transform parent, bool debugDraw = false)
		{
			if (endBone == null)
			{
				throw new ArgumentNullException("endBone", "endBone null reference.");
			}
			BoxParteCollider boxParteCollider = BoneColliderGeneric<BoxCollider>.Crear<BoxParteCollider>(owner, targetBone, parent, crearHijoParaElCollider: true);
			BoxCollider boxCollider = boxParteCollider.boneCollider;
			boxCollider.transform.LookAt(endBone);
			float largo = Vector3.Distance(targetBone.position, endBone.position);
			Vector3 forward = Vector3.forward;
			ExtendedMonoBehaviour.SetBoxColliderAtributos(boxCollider, largo, ancho, forward, debugDraw);
			boxParteCollider.m_defaultSize = boxParteCollider.boneCollider.size;
			return boxParteCollider;
		}

		public static BoxParteCollider Crear(MonoBehaviour owner, Transform targetBone, Transform endBone, float ancho, Transform parent, Vector3 localForward, bool isNub = false, bool debugDraw = false)
		{
			if (endBone == null)
			{
				throw new ArgumentNullException("endBone", "endBone null reference.");
			}
			float largo = ((!isNub) ? Vector3.Distance(targetBone.position, endBone.position) : (Vector3.Distance(targetBone.position, endBone.position) - ancho * 0.25f));
			return Crear(owner, targetBone, largo, ancho, parent, localForward, debugDraw);
		}

		public static BoxParteCollider Crear(MonoBehaviour owner, Transform targetBone, float largo, float ancho, Transform parent, Vector3 localForward, bool debugDraw = false)
		{
			BoxParteCollider boxParteCollider = BoneColliderGeneric<BoxCollider>.Crear<BoxParteCollider>(owner, targetBone, parent);
			ExtendedMonoBehaviour.SetBoxColliderAtributos(boxParteCollider.boneCollider, largo, ancho, localForward, debugDraw);
			boxParteCollider.m_defaultSize = boxParteCollider.boneCollider.size;
			return boxParteCollider;
		}

		protected override void SizeModChanged(Vector3 mod)
		{
			base.boneCollider.size = Vector3.Scale(m_defaultSize, mod);
		}
	}
}

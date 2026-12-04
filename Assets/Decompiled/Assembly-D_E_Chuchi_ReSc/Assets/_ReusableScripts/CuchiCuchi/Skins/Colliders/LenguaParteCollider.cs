using System;
using Assets._ReusableScripts.BoneColliders;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Skins.Colliders
{
	[Obsolete("Deben ser collider q sigan guias", true)]
	public class LenguaParteCollider : BoneColliderGeneric<BoxCollider>
	{
		[ReadOnlyUI]
		[SerializeField]
		private Vector3 m_defaultSize;

		public static T Crear<T>(HitSkin skin, Transform targetBone, Transform endBone, float ancho, float alto, Transform parent) where T : LenguaParteCollider
		{
			if (endBone == null)
			{
				throw new ArgumentNullException("endBone", "endBone null reference.");
			}
			T val = BoneColliderGeneric<BoxCollider>.Crear<T>(skin, targetBone, parent, crearHijoParaElCollider: true);
			BoxCollider boxCollider = val.boneCollider;
			Vector3 vector = val.transform.InverseTransformPoint(endBone.position);
			boxCollider.center = vector / 2f;
			Vector3 defaultSize = (boxCollider.size = new Vector3(ancho, alto, vector.magnitude));
			val.m_defaultSize = defaultSize;
			boxCollider.transform.rotation = Quaternion.LookRotation(targetBone.forward, Vector3.up);
			return val;
		}

		public static T Crear<T>(HitSkin skin, Transform targetBone, float largo, float ancho, float alto, Transform parent) where T : LenguaParteCollider
		{
			T val = BoneColliderGeneric<BoxCollider>.Crear<T>(skin, targetBone, parent, crearHijoParaElCollider: true);
			BoxCollider boxCollider = val.boneCollider;
			Vector3 vector = new Vector3(0f, 0f, largo);
			boxCollider.center = vector / 2f;
			Vector3 defaultSize = (boxCollider.size = new Vector3(ancho, alto, vector.magnitude));
			val.m_defaultSize = defaultSize;
			boxCollider.transform.rotation = Quaternion.LookRotation(targetBone.forward, Vector3.up);
			return val;
		}

		protected override void SizeModChanged(Vector3 mod)
		{
			base.boneCollider.size = Vector3.Scale(m_defaultSize, mod);
		}
	}
}

using System;
using Assets._ReusableScripts.BoneColliders;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Skins.Colliders
{
	public class PlantaPieDedoGordoToDedoPequeno : BoneColliderGeneric<CapsuleCollider>
	{
		[ReadOnlyUI]
		[SerializeField]
		private float m_defaultRadius;

		[ReadOnlyUI]
		[SerializeField]
		private float m_defaultHeigth;

		public static T Crear<T>(Skin skin, Transform rootFiengers, Transform dedoGordo, Transform dedoPequeño, float ancho, Transform parent) where T : PlantaPieDedoGordoToDedoPequeno
		{
			if (dedoGordo == null)
			{
				throw new ArgumentNullException("dedoGordo", "dedoGordo null reference.");
			}
			if (dedoPequeño == null)
			{
				throw new ArgumentNullException("dedoPequeño", "dedoPequeño null reference.");
			}
			T val = BoneColliderGeneric<CapsuleCollider>.Crear<T>(skin, rootFiengers, parent, crearHijoParaElCollider: true);
			CapsuleCollider capsuleCollider = val.boneCollider;
			capsuleCollider.direction = 2;
			Vector3 vector = rootFiengers.InverseTransformPoint(dedoGordo.position);
			Vector3 vector2 = rootFiengers.InverseTransformPoint(dedoPequeño.position);
			Vector3 forward = vector2 - vector;
			Vector3 localPosition = (vector2 + vector) / 2f;
			float defaultRadius = (capsuleCollider.radius = ancho / 2f);
			val.m_defaultRadius = defaultRadius;
			defaultRadius = (capsuleCollider.height = forward.magnitude + capsuleCollider.radius);
			val.m_defaultHeigth = defaultRadius;
			capsuleCollider.transform.localPosition = localPosition;
			capsuleCollider.transform.localRotation = Quaternion.LookRotation(forward);
			return val;
		}

		protected override void SizeModChanged(Vector3 mod)
		{
			base.boneCollider.radius = m_defaultRadius * mod.x;
			base.boneCollider.height = m_defaultHeigth * mod.y;
		}
	}
}

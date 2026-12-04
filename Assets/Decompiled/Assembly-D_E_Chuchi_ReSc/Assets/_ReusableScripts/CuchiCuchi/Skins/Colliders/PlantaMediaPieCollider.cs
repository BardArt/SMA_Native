using System;
using Assets._ReusableScripts.BoneColliders;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Skins.Colliders
{
	public class PlantaMediaPieCollider : BoneColliderGeneric<BoxCollider>
	{
		[ReadOnlyUI]
		[SerializeField]
		private Vector3 m_defaultSize;

		public static T Crear<T>(Skin skin, Transform pieBase, TalonPieCollider talon, Transform dedoGordo, Transform dedoPequeño, float alto, float ancho, Transform parent, Mode mode = Mode.zAxis) where T : PlantaMediaPieCollider
		{
			if (talon == null)
			{
				throw new ArgumentNullException("talon", "talon null reference.");
			}
			if (dedoGordo == null)
			{
				throw new ArgumentNullException("dedoGordo", "dedoGordo null reference.");
			}
			if (dedoPequeño == null)
			{
				throw new ArgumentNullException("dedoPequeño", "dedoPequeño null reference.");
			}
			T val = BoneColliderGeneric<BoxCollider>.Crear<T>(skin, pieBase, parent, crearHijoParaElCollider: true);
			BoxCollider boxCollider = val.boneCollider;
			Vector3 vector = talon.boneCollider.transform.TransformPoint(talon.boneCollider.center) - pieBase.position;
			Vector3 vector2 = val.transform.InverseTransformPoint(pieBase.position + vector / 2f);
			Vector3 vector3 = val.transform.InverseTransformPoint((dedoPequeño.position + dedoGordo.position) / 2f) - vector2;
			Vector3 defaultSize = (boxCollider.size = new Vector3(ancho, alto, vector3.magnitude));
			val.m_defaultSize = defaultSize;
			switch (mode)
			{
			case Mode.zAxis:
				boxCollider.transform.localRotation = Quaternion.LookRotation(vector3, -Vector3.forward);
				break;
			case Mode.yAxis:
				boxCollider.transform.localRotation = Quaternion.LookRotation(vector3, -Vector3.up);
				break;
			default:
				throw new ArgumentOutOfRangeException(mode.ToString());
			}
			boxCollider.transform.localPosition = vector2 + vector3 / 2f;
			return val;
		}

		protected override void SizeModChanged(Vector3 mod)
		{
			base.boneCollider.size = Vector3.Scale(m_defaultSize, mod);
		}
	}
}

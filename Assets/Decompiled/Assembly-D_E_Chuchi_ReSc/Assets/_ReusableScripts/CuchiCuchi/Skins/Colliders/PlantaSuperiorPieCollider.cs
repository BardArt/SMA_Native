using System;
using Assets._ReusableScripts.BoneColliders;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Skins.Colliders
{
	public class PlantaSuperiorPieCollider : BoneColliderGeneric<BoxCollider>
	{
		[ReadOnlyUI]
		[SerializeField]
		private Vector3 m_defaultSize;

		public static T Crear<T>(Skin skin, Transform pieBase, Transform dedoGordo, Transform dedoPequeño, float alto, float ancho, Transform parent, Mode mode = Mode.zAxis) where T : PlantaSuperiorPieCollider
		{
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
			Vector3 vector = pieBase.InverseTransformPoint((dedoPequeño.position + dedoGordo.position) / 2f);
			Vector3 defaultSize = (boxCollider.size = new Vector3(ancho, alto, vector.magnitude));
			val.m_defaultSize = defaultSize;
			switch (mode)
			{
			case Mode.zAxis:
				boxCollider.transform.localRotation = Quaternion.LookRotation(vector, -Vector3.forward);
				break;
			case Mode.yAxis:
				boxCollider.transform.localRotation = Quaternion.LookRotation(vector, -Vector3.up);
				break;
			default:
				throw new ArgumentOutOfRangeException(mode.ToString());
			}
			boxCollider.transform.localPosition = vector / 2f;
			return val;
		}

		protected override void SizeModChanged(Vector3 mod)
		{
			base.boneCollider.size = Vector3.Scale(m_defaultSize, mod);
		}
	}
}

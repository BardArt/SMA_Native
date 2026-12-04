using System;
using UnityEngine;

namespace Assets._ReusableScripts.Miscellaneous.TransformsEstados
{
	[Serializable]
	public struct TransformEstado
	{
		public Vector3 localPosition;

		public Quaternion localRotation;

		public Vector3 localScale;

		public void Save(Transform trans)
		{
			localPosition = trans.localPosition;
			localRotation = trans.localRotation;
			localScale = trans.localScale;
		}

		public void Load(Transform trans)
		{
			trans.localPosition = localPosition;
			trans.localRotation = localRotation;
			trans.localScale = localScale;
		}
	}
}

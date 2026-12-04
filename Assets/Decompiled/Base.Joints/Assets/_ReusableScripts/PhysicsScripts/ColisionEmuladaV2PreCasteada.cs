using System;
using UnityEngine;

namespace Assets._ReusableScripts.PhysicsScripts
{
	[Obsolete("nunca la use, pero funciona bien")]
	public abstract class ColisionEmuladaV2PreCasteada : ColisionEmuladaV2, IClearable, IColisionEmuladaPreCasteada
	{
		protected class OwnColisionEmuladaPreCasteadaData : IColisionEmuladaPreCasteadaData, IColisionEmuladaPreQueryData, IColisionEmuladaData, IClearable
		{
			internal ColisionEmuladaV2PreCasteada owner { get; set; }

			public Vector3 barycentricCoordinate { get; set; }

			public int triangleIndex { get; set; }

			public Vector3 point { get; set; }

			public Vector3 normal { get; set; }

			public IStepVelocitySaverEmulated ownSaver => ((IColisionEmuladaData)owner.m_data).ownSaver;

			public Collider ownCollider => ((IColisionEmuladaData)owner.m_data).ownCollider;

			public Collider otherCollider => ((IColisionEmuladaData)owner.m_data).otherCollider;

			public void Clear()
			{
				point = Vector3.zero;
				normal = Vector3.zero;
				barycentricCoordinate = Vector3.zero;
				triangleIndex = -1;
			}

			public void Poblar(RaycastHit preCasteo)
			{
				point = preCasteo.point;
				normal = preCasteo.normal;
				barycentricCoordinate = preCasteo.barycentricCoordinate;
				triangleIndex = preCasteo.triangleIndex;
			}
		}

		private OwnColisionEmuladaPreCasteadaData m_PreCasteadaData = new OwnColisionEmuladaPreCasteadaData();

		public IColisionEmuladaPreCasteadaData precasteadaData => m_PreCasteadaData;

		public void PoblarDesdeData(IColisionEmuladaData data, RaycastHit preCasteo, IStepVelocitySaverEmulated nosotrosSaver, Transform reference)
		{
			if (data == null)
			{
				throw new ArgumentNullException("data", "data null reference.");
			}
			if (data.ownCollider == null)
			{
				throw new ArgumentNullException("ownCollider", "ownCollider null reference.");
			}
			if (data.otherCollider == null)
			{
				throw new ArgumentNullException("otherCollider", "otherCollider null reference.");
			}
			m_PreCasteadaData.owner = this;
			m_PreCasteadaData.Poblar(preCasteo);
			PoblarDesdeData(data, preCasteo.normal, preCasteo.point, nosotrosSaver, reference);
		}

		protected override void OnClear()
		{
			m_PreCasteadaData.Clear();
			base.OnClear();
		}
	}
}

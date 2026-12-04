using System;
using GPUTools.Hair.Scripts.Geometry.Abstract;
using GPUTools.Hair.Scripts.Settings.Abstract;
using UnityEngine;

namespace GPUTools.Hair.Scripts.Settings
{
	[Serializable]
	public class HairStandsSettings : HairSettingsBase
	{
		public GeometryProviderBase Provider;

		public HairHeadCenterType HeadCenterType;

		public Transform HeadCenterTransform;

		public Vector3 HeadCenter;

		public int Segments => Provider.GetSegmentsNum();

		public Vector3 HeadCenterWorld
		{
			get
			{
				if (HeadCenterType == HairHeadCenterType.LocalPoint)
				{
					if (!(Provider != null))
					{
						return Vector3.zero;
					}
					return Provider.transform.TransformPoint(HeadCenter);
				}
				if (!(HeadCenterTransform != null))
				{
					return Vector3.one;
				}
				return HeadCenterTransform.position;
			}
		}

		public override bool Validate()
		{
			if (Provider != null)
			{
				return Provider.Validate(log: true);
			}
			return false;
		}
	}
}

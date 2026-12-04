using System;
using Unity.Mathematics;
using UnityEngine;

namespace Assets.SystemasConstraints.StretchToConstraints.Abstracts
{
	[Serializable]
	public class StretchToConfig
	{
		[Header("el CROSS axis con le q se apuntara al target")]
		public float3 upwardAxis = new float3(0f, 1f, 0f);

		[Header("x on compressed (positive), y on Stretched (negative)")]
		public float2 volumenVariation = new float2(1f, 1f);

		[Header("x and y max scales")]
		public float2 maxScale = new float2(5f, 5f);

		public float minZScale;

		public float maxZScale = float.MaxValue;

		public float positiveVolumeVariation
		{
			get
			{
				return volumenVariation.x;
			}
			set
			{
				volumenVariation.x = value;
			}
		}

		public float negativeVolumeVariation
		{
			get
			{
				return volumenVariation.y;
			}
			set
			{
				volumenVariation.y = value;
			}
		}

		public float compressedVolumeVariation
		{
			get
			{
				return volumenVariation.x;
			}
			set
			{
				volumenVariation.x = value;
			}
		}

		public float stretchedVolumeVariation
		{
			get
			{
				return volumenVariation.y;
			}
			set
			{
				volumenVariation.y = value;
			}
		}

		public float volumeVariation
		{
			set
			{
				float num = (negativeVolumeVariation = value);
				positiveVolumeVariation = num;
			}
		}

		public float maxXLocalScale
		{
			get
			{
				return maxScale.x;
			}
			set
			{
				maxScale.x = value;
			}
		}

		public float maxYLocalScale
		{
			get
			{
				return maxScale.y;
			}
			set
			{
				maxScale.y = value;
			}
		}
	}
}

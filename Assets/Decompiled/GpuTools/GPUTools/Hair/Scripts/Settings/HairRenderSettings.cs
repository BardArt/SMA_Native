using System;
using GPUTools.Hair.Scripts.Settings.Abstract;
using GPUTools.Hair.Scripts.Settings.Colors;
using UnityEngine;

namespace GPUTools.Hair.Scripts.Settings
{
	[Serializable]
	public class HairRenderSettings : HairSettingsBase
	{
		public ColorProviderType ColorProviderType;

		public RootTipColorProvider RootTipColorProvider;

		public ListColorProvider ListColorProvider;

		public GeometryColorProvider GeometryColorProvider;

		public float PrimarySpecular = 50f;

		public float SecondarySpecular = 50f;

		public Color SpecularColor = new Color(0.15f, 0.15f, 0.15f);

		public float Diffuse = 0.75f;

		public float FresnelPower = 10f;

		public float FresnelAttenuation = 1f;

		public float Length1 = 1f;

		public float Length2 = 1f;

		public float Length3 = 1f;

		public float WavinessScale;

		public AnimationCurve WavinessScaleCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

		public float WavinessFrequency;

		public AnimationCurve WavinessFrequencyCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

		public Vector3 WavinessAxis = new Vector3(0f, 1f, 0f);

		public AnimationCurve InterpolationCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 0f);

		public AnimationCurve WidthCurve = AnimationCurve.Linear(0f, 1f, 1f, 1f);

		public float Volume;

		public float BarycentricVolume = 0.015f;

		public IColorProvider ColorProvider
		{
			get
			{
				if (ColorProviderType == ColorProviderType.RootTip)
				{
					return RootTipColorProvider;
				}
				if (ColorProviderType == ColorProviderType.List)
				{
					return ListColorProvider;
				}
				return GeometryColorProvider;
			}
		}
	}
}

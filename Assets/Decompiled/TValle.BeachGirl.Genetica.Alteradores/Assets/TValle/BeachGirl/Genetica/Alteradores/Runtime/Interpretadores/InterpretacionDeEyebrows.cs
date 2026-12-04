using System;
using Assets.TValle.BeachGirl.Genetica.Alteradores.Runtime.Conjuntos;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Genetica.Alteradores.Runtime.Interpretadores
{
	[Serializable]
	[AplicaAConjuntoDeFisico(para = "face")]
	public struct InterpretacionDeEyebrows
	{
		[SerializeField]
		private Interpretacion.Capacidad m_eyebrowsHeight;

		[SerializeField]
		private Interpretacion.Distance m_eyebrowsDistance;

		[SerializeField]
		private Interpretacion.Thickness m_eyebrowsThickness;

		[SerializeField]
		private Interpretacion.Length m_eyebrowsLength;

		[SerializeField]
		private Interpretacion.Size m_browRidgeSize;

		[SerializeField]
		private Interpretacion.AngleDirection m_angle;

		[AplicaAConjuntoDeFisico(para = "face", weigth = 3)]
		[DescripcionLocalizado("Ignored when the option to synchronize eyebrow color with hair color is activated.", "US")]
		[LabelLocalizado("Color", "US")]
		public FreeColorAlpha color;

		[LabelLocalizado("Height", "US")]
		public Interpretacion.Capacidad height
		{
			get
			{
				return m_eyebrowsHeight;
			}
			set
			{
				m_eyebrowsHeight = value;
			}
		}

		[LabelLocalizado("Distance", "US")]
		public Interpretacion.Distance distance
		{
			get
			{
				return m_eyebrowsDistance;
			}
			set
			{
				m_eyebrowsDistance = value;
			}
		}

		[LabelLocalizado("Thickness", "US")]
		public Interpretacion.Thickness thickness
		{
			get
			{
				return m_eyebrowsThickness;
			}
			set
			{
				m_eyebrowsThickness = value;
			}
		}

		[LabelLocalizado("Length", "US")]
		public Interpretacion.Length length
		{
			get
			{
				return m_eyebrowsLength;
			}
			set
			{
				m_eyebrowsLength = value;
			}
		}

		[LabelLocalizado("Ridge Size", "US")]
		public Interpretacion.Size ridgeSize
		{
			get
			{
				return m_browRidgeSize;
			}
			set
			{
				m_browRidgeSize = value;
			}
		}

		[LabelLocalizado("Angle", "US")]
		public Interpretacion.AngleDirection angle
		{
			get
			{
				return m_angle;
			}
			set
			{
				m_angle = value;
			}
		}
	}
}

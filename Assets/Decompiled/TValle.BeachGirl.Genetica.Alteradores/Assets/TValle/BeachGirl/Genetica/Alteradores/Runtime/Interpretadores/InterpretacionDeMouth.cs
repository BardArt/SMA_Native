using System;
using Assets.TValle.BeachGirl.Genetica.Alteradores.Runtime.Conjuntos;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Genetica.Alteradores.Runtime.Interpretadores
{
	[Serializable]
	[AplicaAConjuntoDeFisico(para = "mouth")]
	public struct InterpretacionDeMouth
	{
		[SerializeField]
		private Interpretacion.Amplitude m_mouthWidth;

		[SerializeField]
		private Interpretacion.AngleDirection m_angle;

		[SerializeField]
		private Interpretacion.AngleDirection m_cornerAngleAnchura;

		[SerializeField]
		private Interpretacion.Capacidad m_curves;

		[SerializeField]
		private Interpretacion.Capacidad m_heart;

		[SerializeField]
		private Interpretacion.Capacidad m_edgeDefine;

		[SerializeField]
		private Interpretacion.Capacidad m_topPeak;

		[SerializeField]
		private Interpretacion.Capacidad m_upperCurves;

		[SerializeField]
		private Interpretacion.Thickness m_upperLipMiddleThickness;

		[SerializeField]
		private Interpretacion.Thickness m_mouthUpperLipThickness;

		[SerializeField]
		private Interpretacion.Thickness m_mouthLowerLipThickness;

		[SerializeField]
		private Interpretacion.CantidadNoContable m_lowerLipWidth;

		[SerializeField]
		private Interpretacion.Depth m_lowerDepth;

		[SerializeField]
		private Interpretacion.Depth m_grooveDepth;

		[SerializeField]
		private Interpretacion.AngleDirection m_grooveAngle;

		[SerializeField]
		private Interpretacion.Capacidad m_grooveTone;

		[SerializeField]
		private Interpretacion.CantidadNoContable m_grooveWidth;

		[SerializeField]
		private Interpretacion.HoleDepth m_oralProfundidad;

		[SerializeField]
		private Interpretacion.Tightness m_oralAnchura;

		[AplicaAConjuntoDeFisico(para = "mouth", weigth = 5)]
		[LabelLocalizado("Lipstick", "US")]
		public FreeColorAlpha lipstick;

		[LabelLocalizado("Difficulty", "US")]
		public HoleDifficulty difficulty;

		[AplicaAConjuntoDeFisico(para = "mouth", weigth = 10)]
		[LabelLocalizado("Width", "US")]
		public Interpretacion.Amplitude width
		{
			get
			{
				return m_mouthWidth;
			}
			set
			{
				m_mouthWidth = value;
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

		[LabelLocalizado("Corner Angle", "US")]
		public Interpretacion.AngleDirection cornerAngle
		{
			get
			{
				return m_cornerAngleAnchura;
			}
			set
			{
				m_cornerAngleAnchura = value;
			}
		}

		[LabelLocalizado("Curves", "US")]
		public Interpretacion.Capacidad curves
		{
			get
			{
				return m_curves;
			}
			set
			{
				m_curves = value;
			}
		}

		[LabelLocalizado("Heart", "US")]
		public Interpretacion.Capacidad heart
		{
			get
			{
				return m_heart;
			}
			set
			{
				m_heart = value;
			}
		}

		[LabelLocalizado("Edge Define", "US")]
		public Interpretacion.Capacidad edgeDefine
		{
			get
			{
				return m_edgeDefine;
			}
			set
			{
				m_edgeDefine = value;
			}
		}

		[LabelLocalizado("Upper Top Peak", "US")]
		public Interpretacion.Capacidad topPeak
		{
			get
			{
				return m_topPeak;
			}
			set
			{
				m_topPeak = value;
			}
		}

		[LabelLocalizado("Upper Curves", "US")]
		public Interpretacion.Capacidad upperCurves
		{
			get
			{
				return m_upperCurves;
			}
			set
			{
				m_upperCurves = value;
			}
		}

		[LabelLocalizado("Upper Middle Thickness", "US")]
		public Interpretacion.Thickness upperLipMiddleThickness
		{
			get
			{
				return m_upperLipMiddleThickness;
			}
			set
			{
				m_upperLipMiddleThickness = value;
			}
		}

		[AplicaAConjuntoDeFisico(para = "mouth", weigth = 10)]
		[LabelLocalizado("Upper Thickness", "US")]
		public Interpretacion.Thickness upperLipThickness
		{
			get
			{
				return m_mouthUpperLipThickness;
			}
			set
			{
				m_mouthUpperLipThickness = value;
			}
		}

		[AplicaAConjuntoDeFisico(para = "mouth", weigth = 10)]
		[LabelLocalizado("Lower Thickness", "US")]
		public Interpretacion.Thickness lowerLipThickness
		{
			get
			{
				return m_mouthLowerLipThickness;
			}
			set
			{
				m_mouthLowerLipThickness = value;
			}
		}

		[LabelLocalizado("Lower Thickness", "US")]
		public Interpretacion.CantidadNoContable lowerLipWidth
		{
			get
			{
				return m_lowerLipWidth;
			}
			set
			{
				m_lowerLipWidth = value;
			}
		}

		[LabelLocalizado("Lower Depth", "US")]
		public Interpretacion.Depth lowerDepth
		{
			get
			{
				return m_lowerDepth;
			}
			set
			{
				m_lowerDepth = value;
			}
		}

		[LabelLocalizado("Groove Depth", "US")]
		public Interpretacion.Depth grooveDepth
		{
			get
			{
				return m_grooveDepth;
			}
			set
			{
				m_grooveDepth = value;
			}
		}

		[LabelLocalizado("Groove Angle", "US")]
		public Interpretacion.AngleDirection grooveAngle
		{
			get
			{
				return m_grooveAngle;
			}
			set
			{
				m_grooveAngle = value;
			}
		}

		[LabelLocalizado("Groove Tone", "US")]
		public Interpretacion.Capacidad grooveTone
		{
			get
			{
				return m_grooveTone;
			}
			set
			{
				m_grooveTone = value;
			}
		}

		[LabelLocalizado("Groove Width", "US")]
		public Interpretacion.CantidadNoContable grooveWidth
		{
			get
			{
				return m_grooveWidth;
			}
			set
			{
				m_grooveWidth = value;
			}
		}

		[LabelLocalizado("Depth (Sexual)", "US")]
		public Interpretacion.HoleDepth profundidad
		{
			get
			{
				return m_oralProfundidad;
			}
			set
			{
				m_oralProfundidad = value;
			}
		}

		[LabelLocalizado("Tightness (Sexual)", "US")]
		public Interpretacion.Tightness anchura
		{
			get
			{
				return m_oralAnchura;
			}
			set
			{
				m_oralAnchura = value;
			}
		}
	}
}

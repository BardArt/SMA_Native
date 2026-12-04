using System;
using Assets.TValle.BeachGirl.Genetica.Alteradores.Runtime.Conjuntos;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Genetica.Alteradores.Runtime.Interpretadores
{
	[Serializable]
	[AplicaAConjuntoDeFisico(para = "eyes")]
	public struct InterpretacionDeEyes
	{
		[SerializeField]
		private Interpretacion.Size m_eyeSize;

		[SerializeField]
		private Interpretacion.Capacidad m_eyeHeight;

		[SerializeField]
		private Interpretacion.Distance m_eyeDistance;

		[SerializeField]
		private Interpretacion.Depth m_eyeDepth;

		[SerializeField]
		private Interpretacion.Amplitude m_eyeAmplitude;

		[SerializeField]
		private Interpretacion.AngleDirection m_angle;

		[SerializeField]
		private Interpretacion.Size m_irisSize;

		[SerializeField]
		private Interpretacion.CantidadNoContable m_eyelidHeavy;

		[SerializeField]
		private Interpretacion.Distance m_eyelidDistance;

		[SerializeField]
		private Interpretacion.Depth m_eyelidDepth;

		[SerializeField]
		private Interpretacion.Capacidad m_upperEyelidSmooth;

		[SerializeField]
		private Interpretacion.Capacidad m_upperEyelidHeight;

		[SerializeField]
		private Interpretacion.Capacidad m_eyelidTopFlat;

		[SerializeField]
		private Interpretacion.Capacidad m_eyelidTopInHeight;

		[SerializeField]
		private Interpretacion.Capacidad m_lowerEyelidHeight;

		[SerializeField]
		private Interpretacion.Capacidad m_eyelidBottomDefine;

		[SerializeField]
		private Interpretacion.Capacidad m_eyelidBottomOutHeight;

		[SerializeField]
		private Interpretacion.Capacidad m_wrinkleInner;

		[SerializeField]
		private Interpretacion.Length m_eyelashesLength;

		[SerializeField]
		private Interpretacion.Distance m_lacrimalDistance;

		[SerializeField]
		private Interpretacion.Capacidad m_lacrimalExposure;

		[AplicaAConjuntoDeFisico(para = "eyes", weigth = 5)]
		[LabelLocalizado("Color", "US")]
		public FreeColor irisColor;

		[AplicaAConjuntoDeFisico(para = "eyes", weigth = 20)]
		[LabelLocalizado("Size", "US")]
		public Interpretacion.Size size
		{
			get
			{
				return m_eyeSize;
			}
			set
			{
				m_eyeSize = value;
			}
		}

		[LabelLocalizado("Height", "US")]
		public Interpretacion.Capacidad height
		{
			get
			{
				return m_eyeHeight;
			}
			set
			{
				m_eyeHeight = value;
			}
		}

		[AplicaAConjuntoDeFisico(para = "eyes", weigth = 20)]
		[LabelLocalizado("Distance", "US")]
		public Interpretacion.Distance distance
		{
			get
			{
				return m_eyeDistance;
			}
			set
			{
				m_eyeDistance = value;
			}
		}

		[LabelLocalizado("Depth", "US")]
		public Interpretacion.Depth depth
		{
			get
			{
				return m_eyeDepth;
			}
			set
			{
				m_eyeDepth = value;
			}
		}

		[LabelLocalizado("Amplitude", "US")]
		public Interpretacion.Amplitude amplitude
		{
			get
			{
				return m_eyeAmplitude;
			}
			set
			{
				m_eyeAmplitude = value;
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

		[LabelLocalizado("Iris Size", "US")]
		public Interpretacion.Size irisSize
		{
			get
			{
				return m_irisSize;
			}
			set
			{
				m_irisSize = value;
			}
		}

		[LabelLocalizado("EyelidHeavy", "US")]
		public Interpretacion.CantidadNoContable eyelidHeavy
		{
			get
			{
				return m_eyelidHeavy;
			}
			set
			{
				m_eyelidHeavy = value;
			}
		}

		[LabelLocalizado("Eyelid Distance", "US")]
		public Interpretacion.Distance eyelidDistance
		{
			get
			{
				return m_eyelidDistance;
			}
			set
			{
				m_eyelidDistance = value;
			}
		}

		[LabelLocalizado("Eyelid Depth", "US")]
		public Interpretacion.Depth eyelidDepth
		{
			get
			{
				return m_eyelidDepth;
			}
			set
			{
				m_eyelidDepth = value;
			}
		}

		[LabelLocalizado("Upper Eyelid Smooth", "US")]
		public Interpretacion.Capacidad upperEyelidSmooth
		{
			get
			{
				return m_upperEyelidSmooth;
			}
			set
			{
				m_upperEyelidSmooth = value;
			}
		}

		[LabelLocalizado("Upper Eyelid Height", "US")]
		public Interpretacion.Capacidad upperEyelidHeight
		{
			get
			{
				return m_upperEyelidHeight;
			}
			set
			{
				m_upperEyelidHeight = value;
			}
		}

		[LabelLocalizado("Eyelid Top Flat", "US")]
		public Interpretacion.Capacidad eyelidTopFlat
		{
			get
			{
				return m_eyelidTopFlat;
			}
			set
			{
				m_eyelidTopFlat = value;
			}
		}

		[LabelLocalizado(" Eyelid Top In Height", "US")]
		public Interpretacion.Capacidad eyelidTopInHeight
		{
			get
			{
				return m_eyelidTopInHeight;
			}
			set
			{
				m_eyelidTopInHeight = value;
			}
		}

		[LabelLocalizado("Lower Eyelid Height", "US")]
		public Interpretacion.Capacidad lowerEyelidHeight
		{
			get
			{
				return m_lowerEyelidHeight;
			}
			set
			{
				m_lowerEyelidHeight = value;
			}
		}

		[LabelLocalizado("Eyelid Bottom Define", "US")]
		public Interpretacion.Capacidad eyelidBottomDefine
		{
			get
			{
				return m_eyelidBottomDefine;
			}
			set
			{
				m_eyelidBottomDefine = value;
			}
		}

		[LabelLocalizado("Eyelid Bottom Out Height", "US")]
		public Interpretacion.Capacidad eyelidBottomOutHeight
		{
			get
			{
				return m_eyelidBottomOutHeight;
			}
			set
			{
				m_eyelidBottomOutHeight = value;
			}
		}

		[LabelLocalizado("Wrinkle Inner", "US")]
		public Interpretacion.Capacidad wrinkleInner
		{
			get
			{
				return m_wrinkleInner;
			}
			set
			{
				m_wrinkleInner = value;
			}
		}

		[LabelLocalizado("Eyelashes Length", "US")]
		public Interpretacion.Length eyelashesLength
		{
			get
			{
				return m_eyelashesLength;
			}
			set
			{
				m_eyelashesLength = value;
			}
		}

		[LabelLocalizado("lacrimal Distance", "US")]
		public Interpretacion.Distance lacrimalDistance
		{
			get
			{
				return m_lacrimalDistance;
			}
			set
			{
				m_lacrimalDistance = value;
			}
		}

		[LabelLocalizado("lacrimal Exposure", "US")]
		public Interpretacion.Capacidad lacrimalExposure
		{
			get
			{
				return m_lacrimalExposure;
			}
			set
			{
				m_lacrimalExposure = value;
			}
		}
	}
}

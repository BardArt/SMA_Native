using System;
using Assets.TValle.BeachGirl.Genetica.Alteradores.Runtime.Conjuntos;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Genetica.Alteradores.Runtime.Interpretadores
{
	[Serializable]
	[AplicaAConjuntoDeFisico(para = "face")]
	public struct InterpretacionDeJaw
	{
		[SerializeField]
		private Interpretacion.Size m_jawSize;

		[SerializeField]
		private Interpretacion.CantidadNoContable m_width;

		[SerializeField]
		private Interpretacion.AngleDirection m_angle;

		[SerializeField]
		private Interpretacion.CantidadNoContable m_curve;

		[SerializeField]
		private Interpretacion.CantidadNoContable m_define;

		[SerializeField]
		private Interpretacion.Capacidad m_lineDepth;

		[SerializeField]
		private Interpretacion.Depth m_chinCleft;

		[SerializeField]
		private Interpretacion.Length m_chinLength;

		[SerializeField]
		private Interpretacion.Depth m_chinDepth;

		[SerializeField]
		private Interpretacion.CantidadNoContable m_chinRecede;

		[SerializeField]
		private Interpretacion.CantidadNoContable m_chinSquare;

		[SerializeField]
		private Interpretacion.Amplitude m_chinWidth;

		[SerializeField]
		private Interpretacion.CantidadNoContable m_chinCrease;

		[AplicaAConjuntoDeFisico(para = "nose", weigth = 10)]
		[LabelLocalizado("Size", "US")]
		public Interpretacion.Size size
		{
			get
			{
				return m_jawSize;
			}
			set
			{
				m_jawSize = value;
			}
		}

		[AplicaAConjuntoDeFisico(para = "nose", weigth = 10)]
		[LabelLocalizado("Width", "US")]
		public Interpretacion.CantidadNoContable width
		{
			get
			{
				return m_width;
			}
			set
			{
				m_width = value;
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

		[LabelLocalizado("Curve", "US")]
		public Interpretacion.CantidadNoContable curve
		{
			get
			{
				return m_curve;
			}
			set
			{
				m_curve = value;
			}
		}

		[AplicaAConjuntoDeFisico(para = "nose", weigth = 10)]
		[LabelLocalizado("Define", "US")]
		public Interpretacion.CantidadNoContable define
		{
			get
			{
				return m_define;
			}
			set
			{
				m_define = value;
			}
		}

		[LabelLocalizado("Line Depth", "US")]
		public Interpretacion.Capacidad lineDepth
		{
			get
			{
				return m_lineDepth;
			}
			set
			{
				m_lineDepth = value;
			}
		}

		[LabelLocalizado("Chin Cleft", "US")]
		public Interpretacion.Depth chinCleft
		{
			get
			{
				return m_chinCleft;
			}
			set
			{
				m_chinCleft = value;
			}
		}

		[LabelLocalizado("Chin Length", "US")]
		public Interpretacion.Length chinLength
		{
			get
			{
				return m_chinLength;
			}
			set
			{
				m_chinLength = value;
			}
		}

		[LabelLocalizado("Chin Depth", "US")]
		public Interpretacion.Depth chinDepth
		{
			get
			{
				return m_chinDepth;
			}
			set
			{
				m_chinDepth = value;
			}
		}

		[LabelLocalizado("Chin Recede", "US")]
		public Interpretacion.CantidadNoContable chinRecede
		{
			get
			{
				return m_chinRecede;
			}
			set
			{
				m_chinRecede = value;
			}
		}

		[LabelLocalizado("Chin Square", "US")]
		public Interpretacion.CantidadNoContable chinSquare
		{
			get
			{
				return m_chinSquare;
			}
			set
			{
				m_chinSquare = value;
			}
		}

		[LabelLocalizado("Chin Width", "US")]
		public Interpretacion.Amplitude chinWidth
		{
			get
			{
				return m_chinWidth;
			}
			set
			{
				m_chinWidth = value;
			}
		}

		[LabelLocalizado("Chin Crease", "US")]
		public Interpretacion.CantidadNoContable chinCrease
		{
			get
			{
				return m_chinCrease;
			}
			set
			{
				m_chinCrease = value;
			}
		}

		public int sizeValor
		{
			get
			{
				return (int)m_jawSize;
			}
			set
			{
				m_jawSize = (Interpretacion.Size)value;
			}
		}

		public int chinCleftValor
		{
			get
			{
				return (int)m_chinCleft;
			}
			set
			{
				m_chinCleft = (Interpretacion.Depth)value;
			}
		}

		public int chinLengthValor
		{
			get
			{
				return (int)m_chinLength;
			}
			set
			{
				m_chinLength = (Interpretacion.Length)value;
			}
		}

		public int chinDepthValor
		{
			get
			{
				return (int)m_chinDepth;
			}
			set
			{
				m_chinDepth = (Interpretacion.Depth)value;
			}
		}

		public int chinWidthValor
		{
			get
			{
				return (int)m_chinWidth;
			}
			set
			{
				m_chinWidth = (Interpretacion.Amplitude)value;
			}
		}
	}
}

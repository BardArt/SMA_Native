using System;
using Assets.TValle.BeachGirl.Genetica.Alteradores.Runtime.Conjuntos;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Genetica.Alteradores.Runtime.Interpretadores
{
	[Serializable]
	[AplicaAConjuntoDeFisico(para = "nose")]
	public struct InterpretacionDeNose
	{
		[SerializeField]
		private Interpretacion.Size m_noseSize;

		[SerializeField]
		private Interpretacion.Capacidad m_noseHeight;

		[SerializeField]
		private Interpretacion.Capacidad m_noseProyection;

		[SerializeField]
		private Interpretacion.Capacidad m_nosePinch;

		[SerializeField]
		private Interpretacion.Capacidad m_chisel;

		[SerializeField]
		private Interpretacion.Thickness m_noseBridgeThickness;

		[SerializeField]
		private Interpretacion.Capacidad m_noseBridgeHeight;

		[SerializeField]
		private Interpretacion.Depth m_noseBridgeDepth;

		[SerializeField]
		private Interpretacion.Capacidad m_bridgeSmoothness;

		[SerializeField]
		private Interpretacion.Size m_noseRidgeBump;

		[SerializeField]
		private Interpretacion.CantidadNoContable m_noseRidgeSlope;

		[SerializeField]
		private Interpretacion.CantidadNoContable m_noseTipRoundness;

		[SerializeField]
		private Interpretacion.Thickness m_noseTipThickness;

		[SerializeField]
		private Interpretacion.Capacidad m_noseTipHeight;

		[SerializeField]
		private Interpretacion.Depth m_noseTipDepth;

		[SerializeField]
		private Interpretacion.Capacidad m_tipSlope;

		[SerializeField]
		private Interpretacion.Thickness m_noseNostrilThickness;

		[SerializeField]
		private Interpretacion.Depth m_nostrilDepth;

		[SerializeField]
		private Interpretacion.AngleDirection m_nostrilAngle;

		[SerializeField]
		private Interpretacion.Size m_nostrilSize;

		[SerializeField]
		private Interpretacion.Capacidad m_nostrilCollapse;

		[SerializeField]
		private Interpretacion.Height m_nostrilHeight;

		[SerializeField]
		private Interpretacion.CantidadNoContable m_septumWidth;

		[SerializeField]
		private Interpretacion.Capacidad m_noseSeptumHeight;

		[SerializeField]
		private Interpretacion.Capacidad m_philtrumConcave;

		[AplicaAConjuntoDeFisico(para = "nose", weigth = 10)]
		[LabelLocalizado("Size", "US")]
		public Interpretacion.Size size
		{
			get
			{
				return m_noseSize;
			}
			set
			{
				m_noseSize = value;
			}
		}

		[LabelLocalizado("Height", "US")]
		public Interpretacion.Capacidad height
		{
			get
			{
				return m_noseHeight;
			}
			set
			{
				m_noseHeight = value;
			}
		}

		[LabelLocalizado("Projection", "US")]
		public Interpretacion.Capacidad proyection
		{
			get
			{
				return m_noseProyection;
			}
			set
			{
				m_noseProyection = value;
			}
		}

		[LabelLocalizado("Pinch", "US")]
		public Interpretacion.Capacidad pinch
		{
			get
			{
				return m_nosePinch;
			}
			set
			{
				m_nosePinch = value;
			}
		}

		[LabelLocalizado("Chisel", "US")]
		public Interpretacion.Capacidad chisel
		{
			get
			{
				return m_chisel;
			}
			set
			{
				m_chisel = value;
			}
		}

		[LabelLocalizado("Bridge Thickness", "US")]
		public Interpretacion.Thickness bridgeThickness
		{
			get
			{
				return m_noseBridgeThickness;
			}
			set
			{
				m_noseBridgeThickness = value;
			}
		}

		[LabelLocalizado("Bridge Height", "US")]
		public Interpretacion.Capacidad bridgeHeight
		{
			get
			{
				return m_noseBridgeHeight;
			}
			set
			{
				m_noseBridgeHeight = value;
			}
		}

		[LabelLocalizado("Bridge Depth", "US")]
		public Interpretacion.Depth bridgeDepth
		{
			get
			{
				return m_noseBridgeDepth;
			}
			set
			{
				m_noseBridgeDepth = value;
			}
		}

		[LabelLocalizado("Bridge Smoothness", "US")]
		public Interpretacion.Capacidad bridgeSmoothness
		{
			get
			{
				return m_bridgeSmoothness;
			}
			set
			{
				m_bridgeSmoothness = value;
			}
		}

		[LabelLocalizado("Ridge Bump", "US")]
		public Interpretacion.Size ridgeBump
		{
			get
			{
				return m_noseRidgeBump;
			}
			set
			{
				m_noseRidgeBump = value;
			}
		}

		[LabelLocalizado("Ridge Slope", "US")]
		public Interpretacion.CantidadNoContable ridgeSlope
		{
			get
			{
				return m_noseRidgeSlope;
			}
			set
			{
				m_noseRidgeSlope = value;
			}
		}

		[LabelLocalizado("Tip Roundness", "US")]
		public Interpretacion.CantidadNoContable tipRoundness
		{
			get
			{
				return m_noseTipRoundness;
			}
			set
			{
				m_noseTipRoundness = value;
			}
		}

		[LabelLocalizado("Tip Thickness", "US")]
		public Interpretacion.Thickness tipThickness
		{
			get
			{
				return m_noseTipThickness;
			}
			set
			{
				m_noseTipThickness = value;
			}
		}

		[LabelLocalizado("Tip Depth", "US")]
		public Interpretacion.Depth tipDepth
		{
			get
			{
				return m_noseTipDepth;
			}
			set
			{
				m_noseTipDepth = value;
			}
		}

		[LabelLocalizado("Tip Height", "US")]
		public Interpretacion.Capacidad tipHeight
		{
			get
			{
				return m_noseTipHeight;
			}
			set
			{
				m_noseTipHeight = value;
			}
		}

		[LabelLocalizado("Tip Slope", "US")]
		public Interpretacion.Capacidad tipSlope
		{
			get
			{
				return m_tipSlope;
			}
			set
			{
				m_tipSlope = value;
			}
		}

		[LabelLocalizado("Nostril Thickness", "US")]
		public Interpretacion.Thickness nostrilThickness
		{
			get
			{
				return m_noseNostrilThickness;
			}
			set
			{
				m_noseNostrilThickness = value;
			}
		}

		[LabelLocalizado("Nostril Depth", "US")]
		public Interpretacion.Depth nostrilDepth
		{
			get
			{
				return m_nostrilDepth;
			}
			set
			{
				m_nostrilDepth = value;
			}
		}

		[LabelLocalizado("Nostril Angle", "US")]
		public Interpretacion.AngleDirection nostrilAngle
		{
			get
			{
				return m_nostrilAngle;
			}
			set
			{
				m_nostrilAngle = value;
			}
		}

		[LabelLocalizado("Nostril Size", "US")]
		public Interpretacion.Size nostrilSize
		{
			get
			{
				return m_nostrilSize;
			}
			set
			{
				m_nostrilSize = value;
			}
		}

		[LabelLocalizado("Nostril Collapse", "US")]
		public Interpretacion.Capacidad nostrilCollapse
		{
			get
			{
				return m_nostrilCollapse;
			}
			set
			{
				m_nostrilCollapse = value;
			}
		}

		[LabelLocalizado("Nostril Collapse", "US")]
		public Interpretacion.Height nostrilHeight
		{
			get
			{
				return m_nostrilHeight;
			}
			set
			{
				m_nostrilHeight = value;
			}
		}

		[LabelLocalizado("Septum Width", "US")]
		public Interpretacion.CantidadNoContable septumWidth
		{
			get
			{
				return m_septumWidth;
			}
			set
			{
				m_septumWidth = value;
			}
		}

		[LabelLocalizado("Septum Height", "US")]
		public Interpretacion.Capacidad septumHeight
		{
			get
			{
				return m_noseSeptumHeight;
			}
			set
			{
				m_noseSeptumHeight = value;
			}
		}

		[LabelLocalizado("Philtrum Concave", "US")]
		public Interpretacion.Capacidad philtrumConcave
		{
			get
			{
				return m_philtrumConcave;
			}
			set
			{
				m_philtrumConcave = value;
			}
		}

		public int sizeValor
		{
			get
			{
				return (int)m_noseSize;
			}
			set
			{
				m_noseSize = (Interpretacion.Size)value;
			}
		}

		public int heightValor
		{
			get
			{
				return (int)m_noseHeight;
			}
			set
			{
				m_noseHeight = (Interpretacion.Capacidad)value;
			}
		}

		public int proyectionValor
		{
			get
			{
				return (int)m_noseProyection;
			}
			set
			{
				m_noseProyection = (Interpretacion.Capacidad)value;
			}
		}

		public int pinchValor
		{
			get
			{
				return (int)m_nosePinch;
			}
			set
			{
				m_nosePinch = (Interpretacion.Capacidad)value;
			}
		}

		public int bridgeThicknessValor
		{
			get
			{
				return (int)m_noseBridgeThickness;
			}
			set
			{
				m_noseBridgeThickness = (Interpretacion.Thickness)value;
			}
		}

		public int bridgeHeightValor
		{
			get
			{
				return (int)m_noseBridgeHeight;
			}
			set
			{
				m_noseBridgeHeight = (Interpretacion.Capacidad)value;
			}
		}

		public int bridgeDepthValor
		{
			get
			{
				return (int)m_noseBridgeDepth;
			}
			set
			{
				m_noseBridgeDepth = (Interpretacion.Depth)value;
			}
		}

		public int ridgeBumpValor
		{
			get
			{
				return (int)m_noseRidgeBump;
			}
			set
			{
				m_noseRidgeBump = (Interpretacion.Size)value;
			}
		}

		public int ridgeSlopeValor
		{
			get
			{
				return (int)m_noseRidgeSlope;
			}
			set
			{
				m_noseRidgeSlope = (Interpretacion.CantidadNoContable)value;
			}
		}

		public int tipRoundnessValor
		{
			get
			{
				return (int)m_noseTipRoundness;
			}
			set
			{
				m_noseTipRoundness = (Interpretacion.CantidadNoContable)value;
			}
		}

		public int tipThicknessValor
		{
			get
			{
				return (int)m_noseTipThickness;
			}
			set
			{
				m_noseTipThickness = (Interpretacion.Thickness)value;
			}
		}

		public int tipDepthValor
		{
			get
			{
				return (int)m_noseTipDepth;
			}
			set
			{
				m_noseTipDepth = (Interpretacion.Depth)value;
			}
		}

		public int tipHeightValor
		{
			get
			{
				return (int)m_noseTipHeight;
			}
			set
			{
				m_noseTipHeight = (Interpretacion.Capacidad)value;
			}
		}

		public int nostrilThicknessValor
		{
			get
			{
				return (int)m_noseNostrilThickness;
			}
			set
			{
				m_noseNostrilThickness = (Interpretacion.Thickness)value;
			}
		}

		public int septumHeightValor
		{
			get
			{
				return (int)m_noseSeptumHeight;
			}
			set
			{
				m_noseSeptumHeight = (Interpretacion.Capacidad)value;
			}
		}
	}
}

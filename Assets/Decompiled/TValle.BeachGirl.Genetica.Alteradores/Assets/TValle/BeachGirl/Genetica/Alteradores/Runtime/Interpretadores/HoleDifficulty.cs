using System;
using Assets.Base.Plugins.Runtime.UI;
using Assets.TValle.BeachGirl.Genetica.Alteradores.Runtime.Conjuntos;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Genetica.Alteradores.Runtime.Interpretadores
{
	[Serializable]
	[PanelLayout(alturaMinima = 300f, alturaPreferida = 300f)]
	[FontProConfigUI(alignmentUnity = TextAnchor.MiddleLeft, fontSize = 15)]
	[LayoutConfigUI(height = 20)]
	[Modelo]
	[NestedInterpretacion]
	public struct HoleDifficulty
	{
		[SerializeField]
		private Interpretacion.Capacidad m_painSensitivity;

		[SerializeField]
		private Interpretacion.Capacidad m_pleasureSensitivity;

		[SerializeField]
		private Interpretacion.Capacidad m_painGain;

		[SerializeField]
		private Interpretacion.Capacidad m_pleasureGain;

		[SerializeField]
		private Interpretacion.Capacidad m_anoyanceGain;

		[SerializeField]
		private Interpretacion.Capacidad m_maxPleasure;

		[SerializeField]
		private Interpretacion.Capacidad m_favorabilityRequirementVisual;

		[SerializeField]
		private Interpretacion.Capacidad m_favorabilityRequirementTactile;

		[SerializeField]
		private Interpretacion.Capacidad m_favorabilityRequirementExposure;

		[SerializeField]
		private Interpretacion.Capacidad m_favorabilityRequirementCoital;

		[AplicaAConjuntoDePersonalidad(para = "painTolerance")]
		[LabelLocalizado("Pain Sensitivity", "US")]
		public Interpretacion.Capacidad painSensitivity
		{
			get
			{
				return m_painSensitivity;
			}
			set
			{
				m_painSensitivity = value;
			}
		}

		[AplicaAConjuntoDePersonalidad(para = "slutness")]
		[LabelLocalizado("Pleasure Sensitivity", "US")]
		public Interpretacion.Capacidad pleasureSensitivity
		{
			get
			{
				return m_pleasureSensitivity;
			}
			set
			{
				m_pleasureSensitivity = value;
			}
		}

		[AplicaAConjuntoDePersonalidad(para = "painTolerance")]
		[LabelLocalizado("Pain Gain", "US")]
		public Interpretacion.Capacidad painGain
		{
			get
			{
				return m_painGain;
			}
			set
			{
				m_painGain = value;
			}
		}

		[AplicaAConjuntoDePersonalidad(para = "slutness")]
		[LabelLocalizado("Pleasure Gain", "US")]
		public Interpretacion.Capacidad pleasureGain
		{
			get
			{
				return m_pleasureGain;
			}
			set
			{
				m_pleasureGain = value;
			}
		}

		[AplicaAConjuntoDePersonalidad(para = "angerManagement")]
		[LabelLocalizado("Anoyance Gain", "US")]
		public Interpretacion.Capacidad anoyanceGain
		{
			get
			{
				return m_anoyanceGain;
			}
			set
			{
				m_anoyanceGain = value;
			}
		}

		[AplicaAConjuntoDePersonalidad(para = "slutness")]
		[LabelLocalizado("Max Pleasure", "US")]
		public Interpretacion.Capacidad maxPleasure
		{
			get
			{
				return m_maxPleasure;
			}
			set
			{
				m_maxPleasure = value;
			}
		}

		[AplicaAConjuntoDePersonalidad(para = "exhibitionism")]
		[LabelLocalizado("Favorability Requirement Visual", "US")]
		public Interpretacion.Capacidad favorabilityRequirementVisual
		{
			get
			{
				return m_favorabilityRequirementVisual;
			}
			set
			{
				m_favorabilityRequirementVisual = value;
			}
		}

		[AplicaAConjuntoDePersonalidad(para = "slutness")]
		[LabelLocalizado("Favorability Requirement Tactile", "US")]
		public Interpretacion.Capacidad favorabilityRequirementTactile
		{
			get
			{
				return m_favorabilityRequirementTactile;
			}
			set
			{
				m_favorabilityRequirementTactile = value;
			}
		}

		[AplicaAConjuntoDePersonalidad(para = "exhibitionism")]
		[LabelLocalizado("Favorability Requirement Exposure", "US")]
		public Interpretacion.Capacidad favorabilityRequirementExposure
		{
			get
			{
				return m_favorabilityRequirementExposure;
			}
			set
			{
				m_favorabilityRequirementExposure = value;
			}
		}

		[AplicaAConjuntoDePersonalidad(para = "slutness")]
		[LabelLocalizado("Favorability Requirement Coital", "US")]
		public Interpretacion.Capacidad favorabilityRequirementCoital
		{
			get
			{
				return m_favorabilityRequirementCoital;
			}
			set
			{
				m_favorabilityRequirementCoital = value;
			}
		}

		public int painSensitivityValor
		{
			get
			{
				return (int)m_painSensitivity;
			}
			set
			{
				m_painSensitivity = (Interpretacion.Capacidad)value;
			}
		}

		public int pleasureSensitivityValor
		{
			get
			{
				return (int)m_pleasureSensitivity;
			}
			set
			{
				m_pleasureSensitivity = (Interpretacion.Capacidad)value;
			}
		}

		public int painGainValor
		{
			get
			{
				return (int)m_painGain;
			}
			set
			{
				m_painGain = (Interpretacion.Capacidad)value;
			}
		}

		public int pleasureGainValor
		{
			get
			{
				return (int)m_pleasureGain;
			}
			set
			{
				m_pleasureGain = (Interpretacion.Capacidad)value;
			}
		}

		public int anoyanceGainValor
		{
			get
			{
				return (int)m_anoyanceGain;
			}
			set
			{
				m_anoyanceGain = (Interpretacion.Capacidad)value;
			}
		}

		public int favorabilityRequirementVisualValor
		{
			get
			{
				return (int)m_favorabilityRequirementVisual;
			}
			set
			{
				m_favorabilityRequirementVisual = (Interpretacion.Capacidad)value;
			}
		}

		public int favorabilityRequirementTactileValor
		{
			get
			{
				return (int)m_favorabilityRequirementTactile;
			}
			set
			{
				m_favorabilityRequirementTactile = (Interpretacion.Capacidad)value;
			}
		}

		public int favorabilityRequirementExposureValor
		{
			get
			{
				return (int)m_favorabilityRequirementExposure;
			}
			set
			{
				m_favorabilityRequirementExposure = (Interpretacion.Capacidad)value;
			}
		}

		public int favorabilityRequirementCoitalValor
		{
			get
			{
				return (int)m_favorabilityRequirementCoital;
			}
			set
			{
				m_favorabilityRequirementCoital = (Interpretacion.Capacidad)value;
			}
		}
	}
}

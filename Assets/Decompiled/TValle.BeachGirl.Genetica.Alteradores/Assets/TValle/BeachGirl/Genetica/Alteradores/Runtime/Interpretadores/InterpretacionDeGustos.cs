using System;
using Assets.Base.Plugins.Runtime.UI;
using Assets.TValle.BeachGirl.Genetica.Alteradores.Runtime.Conjuntos;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Genetica.Alteradores.Runtime.Interpretadores
{
	[Serializable]
	public struct InterpretacionDeGustos
	{
		[SerializeField]
		private Interpretacion.CantidadNoContable m_facialInitial;

		[SerializeField]
		private Interpretacion.CantidadNoContable m_crotchInitial;

		[SerializeField]
		private Interpretacion.CantidadNoContable m_assInitial;

		[SerializeField]
		private Interpretacion.Capacidad m_facialGain;

		[SerializeField]
		private Interpretacion.Capacidad m_crotchGain;

		[SerializeField]
		private Interpretacion.Capacidad m_assGain;

		[SerializeField]
		private Interpretacion.Capacidad m_deseoByVisual;

		[SerializeField]
		private Interpretacion.Capacidad m_deseoByVerbal;

		[SerializeField]
		private Interpretacion.Capacidad m_deseoByTouch;

		[SerializeField]
		private Interpretacion.Capacidad m_deseoByExposure;

		[SerializeField]
		private Interpretacion.Capacidad m_deseoByCoital;

		[SerializeField]
		private Interpretacion.Capacidad m_deseoGainIndirecto;

		[SerializeField]
		private Interpretacion.Capacidad m_corruptionByDesires;

		[SerializeField]
		private Interpretacion.Capacidad m_deseosResiliance;

		[SerializeField]
		private Interpretacion.Capacidad m_dispuestaAChupar;

		[SerializeField]
		private Interpretacion.Capacidad m_dispuestaARiding;

		[SerializeField]
		private Interpretacion.Capacidad m_dispuestaARidingAnal;

		[SerializeField]
		private Interpretacion.Capacidad m_gustoPorPervertidos;

		[SerializeField]
		private Interpretacion.Capacidad m_gustoPorTimidos;

		[SerializeField]
		private Interpretacion.Capacidad m_gustoPorPatanes;

		[SerializeField]
		private Interpretacion.Capacidad m_gustoPorIntelectuales;

		[SerializeField]
		private Interpretacion.Capacidad m_gustoPorConfiados;

		[SerializeField]
		private Interpretacion.Capacidad m_gustoPorAutistas;

		[SerializeField]
		private Interpretacion.Capacidad m_gustoPorDinero;

		[SerializeField]
		private Interpretacion.Capacidad m_gustoPorHumildad;

		[SerializeField]
		private Interpretacion.Capacidad m_gustoPorGordos;

		[SerializeField]
		private Interpretacion.Capacidad m_gustoPorViejos;

		[SerializeField]
		private Interpretacion.Capacidad m_gustoPorDelgados;

		[SerializeField]
		private Interpretacion.Capacidad m_gustoPorMusculosos;

		[SerializeField]
		private Interpretacion.Capacidad m_gustoPorJovenes;

		[AplicaAConjuntoDePersonalidad(para = "servicing")]
		[LabelLocalizado("Initial mouth desire", "US")]
		public Interpretacion.CantidadNoContable facialInitial
		{
			get
			{
				return m_facialInitial;
			}
			set
			{
				m_facialInitial = value;
			}
		}

		[AplicaAConjuntoDePersonalidad(para = "servicing")]
		[LabelLocalizado("Initial crotch desire", "US")]
		public Interpretacion.CantidadNoContable crotchInitial
		{
			get
			{
				return m_crotchInitial;
			}
			set
			{
				m_crotchInitial = value;
			}
		}

		[AplicaAConjuntoDePersonalidad(para = "servicing")]
		[LabelLocalizado("Initial butt desire", "US")]
		public Interpretacion.CantidadNoContable assInitial
		{
			get
			{
				return m_assInitial;
			}
			set
			{
				m_assInitial = value;
			}
		}

		[AplicaAConjuntoDePersonalidad(para = "servicing")]
		[LabelLocalizado("mouth desire gain", "US")]
		public Interpretacion.Capacidad facialGain
		{
			get
			{
				return m_facialGain;
			}
			set
			{
				m_facialGain = value;
			}
		}

		[AplicaAConjuntoDePersonalidad(para = "servicing")]
		[LabelLocalizado("Crotch desire gain", "US")]
		public Interpretacion.Capacidad crotchGain
		{
			get
			{
				return m_crotchGain;
			}
			set
			{
				m_crotchGain = value;
			}
		}

		[AplicaAConjuntoDePersonalidad(para = "servicing")]
		[LabelLocalizado("Butt desire gain", "US")]
		public Interpretacion.Capacidad assGain
		{
			get
			{
				return m_assGain;
			}
			set
			{
				m_assGain = value;
			}
		}

		[AplicaAConjuntoDePersonalidad(para = "servicing")]
		[LabelLocalizado("Desire gain when seen", "US")]
		public Interpretacion.Capacidad deseoByVisual
		{
			get
			{
				return m_deseoByVisual;
			}
			set
			{
				m_deseoByVisual = value;
			}
		}

		[AplicaAConjuntoDePersonalidad(para = "servicing")]
		[LabelLocalizado("Desire gain when listening", "US")]
		public Interpretacion.Capacidad deseoByVerbal
		{
			get
			{
				return m_deseoByVerbal;
			}
			set
			{
				m_deseoByVerbal = value;
			}
		}

		[AplicaAConjuntoDePersonalidad(para = "servicing")]
		[LabelLocalizado("Desire gain when touched", "US")]
		public Interpretacion.Capacidad deseoByTouch
		{
			get
			{
				return m_deseoByTouch;
			}
			set
			{
				m_deseoByTouch = value;
			}
		}

		[AplicaAConjuntoDePersonalidad(para = "servicing")]
		[LabelLocalizado("Desire gain when exposed", "US")]
		public Interpretacion.Capacidad deseoByExposure
		{
			get
			{
				return m_deseoByExposure;
			}
			set
			{
				m_deseoByExposure = value;
			}
		}

		[AplicaAConjuntoDePersonalidad(para = "servicing")]
		[LabelLocalizado("Desire gain when fucked", "US")]
		public Interpretacion.Capacidad deseoByCoital
		{
			get
			{
				return m_deseoByCoital;
			}
			set
			{
				m_deseoByCoital = value;
			}
		}

		[AplicaAConjuntoDePersonalidad(para = "servicing")]
		[DescripcionLocalizado("Desire gain when not directly interacting with the corresponding main body part.", "US")]
		[LabelLocalizado("Indirect desire gain", "US")]
		public Interpretacion.Capacidad deseoGainIndirecto
		{
			get
			{
				return m_deseoGainIndirecto;
			}
			set
			{
				m_deseoGainIndirecto = value;
			}
		}

		[AplicaAConjuntoDePersonalidad(para = "servicing")]
		[DescripcionLocalizado("Desire gain on non-consensual interactions.", "US")]
		[LabelLocalizado("corruption by desires (partially implemented)", "US")]
		public Interpretacion.Capacidad corruptionByDesires
		{
			get
			{
				return m_corruptionByDesires;
			}
			set
			{
				m_corruptionByDesires = value;
			}
		}

		[AplicaAConjuntoDePersonalidad(para = "servicing")]
		[DescripcionLocalizado("How much desire does she keep after she is satisfied (by orgasms).", "US")]
		[LabelLocalizado("Desire resilience", "US")]
		public Interpretacion.Capacidad deseosResiliance
		{
			get
			{
				return m_deseosResiliance;
			}
			set
			{
				m_deseosResiliance = value;
			}
		}

		[AplicaAConjuntoDePersonalidad(para = "servicing")]
		[LabelLocalizado("willing to suck", "US")]
		public Interpretacion.Capacidad dispuestaAChupar
		{
			get
			{
				return m_dispuestaAChupar;
			}
			set
			{
				m_dispuestaAChupar = value;
			}
		}

		[AplicaAConjuntoDePersonalidad(para = "servicing")]
		[DescripcionLocalizado("Willing to do it herself.", "US")]
		[LabelLocalizado("Willing to ride", "US")]
		public Interpretacion.Capacidad dispuestaARiding
		{
			get
			{
				return m_dispuestaARiding;
			}
			set
			{
				m_dispuestaARiding = value;
			}
		}

		[AplicaAConjuntoDePersonalidad(para = "servicing")]
		[DescripcionLocalizado("willing to do it herself through the other hole", "US")]
		[LabelLocalizado("Willing to ride *", "US")]
		public Interpretacion.Capacidad dispuestaARidingAnal
		{
			get
			{
				return m_dispuestaARidingAnal;
			}
			set
			{
				m_dispuestaARidingAnal = value;
			}
		}

		[AplicaAConjuntoDePersonalidad(para = "angerManagement")]
		[LabelLocalizado("Taste for Perverts", "US")]
		public Interpretacion.Capacidad gustoPorPervertidos
		{
			get
			{
				return m_gustoPorPervertidos;
			}
			set
			{
				m_gustoPorPervertidos = value;
			}
		}

		[AplicaAConjuntoDePersonalidad(para = "angerManagement")]
		[LabelLocalizado("Taste for Shy Men", "US")]
		public Interpretacion.Capacidad gustoPorTimidos
		{
			get
			{
				return m_gustoPorTimidos;
			}
			set
			{
				m_gustoPorTimidos = value;
			}
		}

		[AplicaAConjuntoDePersonalidad(para = "angerManagement")]
		[LabelLocalizado("Taste for Assholes", "US")]
		public Interpretacion.Capacidad gustoPorPatanes
		{
			get
			{
				return m_gustoPorPatanes;
			}
			set
			{
				m_gustoPorPatanes = value;
			}
		}

		[AplicaAConjuntoDePersonalidad(para = "angerManagement")]
		[LabelLocalizado("Taste for Intellectuals", "US")]
		public Interpretacion.Capacidad gustoPorIntelectuales
		{
			get
			{
				return m_gustoPorIntelectuales;
			}
			set
			{
				m_gustoPorIntelectuales = value;
			}
		}

		[AplicaAConjuntoDePersonalidad(para = "angerManagement")]
		[LabelLocalizado("Taste for Confident Men", "US")]
		public Interpretacion.Capacidad gustoPorConfiados
		{
			get
			{
				return m_gustoPorConfiados;
			}
			set
			{
				m_gustoPorConfiados = value;
			}
		}

		[AplicaAConjuntoDePersonalidad(para = "angerManagement")]
		[LabelLocalizado("Taste for Weirdos", "US")]
		public Interpretacion.Capacidad gustoPorAutistas
		{
			get
			{
				return m_gustoPorAutistas;
			}
			set
			{
				m_gustoPorAutistas = value;
			}
		}

		[AplicaAConjuntoDePersonalidad(para = "angerManagement")]
		[LabelLocalizado("Taste for Money", "US")]
		public Interpretacion.Capacidad gustoPorDinero
		{
			get
			{
				return m_gustoPorDinero;
			}
			set
			{
				m_gustoPorDinero = value;
			}
		}

		[AplicaAConjuntoDePersonalidad(para = "angerManagement")]
		[LabelLocalizado("Taste for Humility", "US")]
		public Interpretacion.Capacidad gustoPorHumildad
		{
			get
			{
				return m_gustoPorHumildad;
			}
			set
			{
				m_gustoPorHumildad = value;
			}
		}

		[AplicaAConjuntoDePersonalidad(para = "angerManagement")]
		[LabelLocalizado("Taste for Fat Men", "US")]
		public Interpretacion.Capacidad gustoPorGordos
		{
			get
			{
				return m_gustoPorGordos;
			}
			set
			{
				m_gustoPorGordos = value;
			}
		}

		[AplicaAConjuntoDePersonalidad(para = "angerManagement")]
		[LabelLocalizado("Taste for Old Men", "US")]
		public Interpretacion.Capacidad gustoPorViejos
		{
			get
			{
				return m_gustoPorViejos;
			}
			set
			{
				m_gustoPorViejos = value;
			}
		}

		[AplicaAConjuntoDePersonalidad(para = "angerManagement")]
		[LabelLocalizado("Taste for Thin Men", "US")]
		public Interpretacion.Capacidad gustoPorDelgados
		{
			get
			{
				return m_gustoPorDelgados;
			}
			set
			{
				m_gustoPorDelgados = value;
			}
		}

		[AplicaAConjuntoDePersonalidad(para = "angerManagement")]
		[LabelLocalizado("Taste for Muscle Men", "US")]
		public Interpretacion.Capacidad gustoPorMusculosos
		{
			get
			{
				return m_gustoPorMusculosos;
			}
			set
			{
				m_gustoPorMusculosos = value;
			}
		}

		[AplicaAConjuntoDePersonalidad(para = "angerManagement")]
		[LabelLocalizado("Taste for Young Men", "US")]
		public Interpretacion.Capacidad gustoPorJovenes
		{
			get
			{
				return m_gustoPorJovenes;
			}
			set
			{
				m_gustoPorJovenes = value;
			}
		}

		[AplicaAConjuntoDePersonalidad(para = "angerManagement")]
		[UIElementDisabled]
		[LabelLocalizado("Taste for Tall Men (Not implemented)", "US")]
		public Interpretacion.Capacidad gustoPorAltos { get; set; }

		[AplicaAConjuntoDePersonalidad(para = "angerManagement")]
		[UIElementDisabled]
		[LabelLocalizado("Taste for Good Looking Men (Not implemented)", "US")]
		public Interpretacion.Capacidad gustoPorBuenaPresencia { get; set; }
	}
}

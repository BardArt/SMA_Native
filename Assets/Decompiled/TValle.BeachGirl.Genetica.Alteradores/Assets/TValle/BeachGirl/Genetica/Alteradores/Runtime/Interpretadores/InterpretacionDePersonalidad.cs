using System;
using Assets.Base.Plugins.Runtime.UI;
using Assets.TValle.BeachGirl.Genetica.Alteradores.Runtime.Conjuntos;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Genetica.Alteradores.Runtime.Interpretadores
{
	[Serializable]
	[AplicaAConjuntoDePersonalidad(para = "summarizing")]
	public struct InterpretacionDePersonalidad
	{
		[SerializeField]
		private Interpretacion.Capacidad m_patience;

		[SerializeField]
		private Interpretacion.Capacidad m_estandaresAltos;

		[SerializeField]
		private Interpretacion.Capacidad m_responsiveness;

		[SerializeField]
		private Interpretacion.Capacidad m_expressiveness;

		[DescripcionLocalizado("It is not recommended to have them all on high or all on low. Select some to be high, and some others to be lower.", "US")]
		[LabelLocalizado("Traits", "US")]
		public PersonalidadTraits traits;

		[DescripcionLocalizado("Less likely to leave.", "US")]
		[LabelLocalizado("Patience", "US")]
		public Interpretacion.Capacidad patience
		{
			get
			{
				return m_patience;
			}
			set
			{
				m_patience = value;
			}
		}

		[Ignore]
		[DescripcionLocalizado("Boredom gain. (obsolete)", "US")]
		[LabelLocalizado("High standards (obsolete)", "US")]
		public Interpretacion.Capacidad estandaresAltos
		{
			get
			{
				return m_estandaresAltos;
			}
			set
			{
				m_estandaresAltos = value;
			}
		}

		[DescripcionLocalizado("Wil reacts more frequently to interactions.", "US")]
		[LabelLocalizado("Responsiveness", "US")]
		public Interpretacion.Capacidad responsiveness
		{
			get
			{
				return m_responsiveness;
			}
			set
			{
				m_responsiveness = value;
			}
		}

		[DescripcionLocalizado("Will have more facial expressions .", "US")]
		[LabelLocalizado("Expressiveness", "US")]
		public Interpretacion.Capacidad expressiveness
		{
			get
			{
				return m_expressiveness;
			}
			set
			{
				m_expressiveness = value;
			}
		}

		[UIElementDisabled]
		[AplicaAConjuntoDePersonalidad(para = "slutness")]
		[LabelLocalizado("Consent Consistency (Not implemented)", "US")]
		public Interpretacion.Capacidad consentConsistency { get; set; }
	}
}

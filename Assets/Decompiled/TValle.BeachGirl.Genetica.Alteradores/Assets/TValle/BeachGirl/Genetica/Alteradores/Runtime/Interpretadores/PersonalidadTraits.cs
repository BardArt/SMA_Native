using System;
using Assets.Base.Plugins.Runtime.UI;
using Assets.TValle.BeachGirl.Genetica.Alteradores.Runtime.Conjuntos;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Genetica.Alteradores.Runtime.Interpretadores
{
	[Serializable]
	[AplicaAConjuntoDePersonalidad(para = "summarizing")]
	[PanelLayout(alturaMinima = 360f, alturaPreferida = 360f)]
	[FontProConfigUI(alignmentUnity = TextAnchor.MiddleLeft, fontSize = 15)]
	[LayoutConfigUI(height = 20)]
	[Modelo]
	public struct PersonalidadTraits
	{
		[SerializeField]
		private Interpretacion.Capacidad m_perverted;

		[SerializeField]
		private Interpretacion.Capacidad m_honest;

		[SerializeField]
		private Interpretacion.Capacidad m_exhibitionist;

		[SerializeField]
		private Interpretacion.Capacidad m_extroverted;

		[SerializeField]
		private Interpretacion.Capacidad m_optimistic;

		[SerializeField]
		private Interpretacion.Capacidad m_respectful;

		[SerializeField]
		private Interpretacion.Capacidad m_shy;

		[SerializeField]
		private Interpretacion.Capacidad m_rude;

		[SerializeField]
		private Interpretacion.Capacidad m_masochist;

		[SerializeField]
		private Interpretacion.Capacidad m_passive;

		[SerializeField]
		private Interpretacion.Capacidad m_submissive;

		[AplicaAConjuntoDePersonalidad(para = "summarizing", weigth = 5)]
		[DescripcionLocalizado("More willing to undress, to change poses, to talk dirty.", "US")]
		[LabelLocalizado("Perverted", "US")]
		public Interpretacion.Capacidad perverted
		{
			get
			{
				return m_perverted;
			}
			set
			{
				m_perverted = value;
			}
		}

		[DescripcionLocalizado("Less willing to tell lies.", "US")]
		[LabelLocalizado("Honest", "US")]
		public Interpretacion.Capacidad honest
		{
			get
			{
				return m_honest;
			}
			set
			{
				m_honest = value;
			}
		}

		[AplicaAConjuntoDePersonalidad(para = "summarizing", weigth = 5)]
		[DescripcionLocalizado("Much more willing to undress.", "US")]
		[LabelLocalizado("Exhibitionist", "US")]
		public Interpretacion.Capacidad exhibitionist
		{
			get
			{
				return m_exhibitionist;
			}
			set
			{
				m_exhibitionist = value;
			}
		}

		[DescripcionLocalizado("She will talk much more.", "US")]
		[LabelLocalizado("Extroverted", "US")]
		public Interpretacion.Capacidad extroverted
		{
			get
			{
				return m_extroverted;
			}
			set
			{
				m_extroverted = value;
			}
		}

		[DescripcionLocalizado("Less likely to have negative responses. Negative interactions have a longer buffer time before taking effect on her.", "US")]
		[LabelLocalizado("Optimistic", "US")]
		public Interpretacion.Capacidad optimistic
		{
			get
			{
				return m_optimistic;
			}
			set
			{
				m_optimistic = value;
			}
		}

		[DescripcionLocalizado("Less willing to talk about private things.", "US")]
		[LabelLocalizado("Respectful", "US")]
		public Interpretacion.Capacidad respectful
		{
			get
			{
				return m_respectful;
			}
			set
			{
				m_respectful = value;
			}
		}

		[AplicaAConjuntoDePersonalidad(para = "summarizing", weigth = 5)]
		[DescripcionLocalizado("More willing to cover herself when exposed, when caressed, when observed.", "US")]
		[LabelLocalizado("Shy", "US")]
		public Interpretacion.Capacidad shy
		{
			get
			{
				return m_shy;
			}
			set
			{
				m_shy = value;
			}
		}

		[AplicaAConjuntoDePersonalidad(para = "summarizing", weigth = 10)]
		[DescripcionLocalizado("Conflict excites her.", "US")]
		[LabelLocalizado("Dominant", "US")]
		public Interpretacion.Capacidad rude
		{
			get
			{
				return m_rude;
			}
			set
			{
				m_rude = value;
			}
		}

		[AplicaAConjuntoDePersonalidad(para = "summarizing", weigth = 10)]
		[DescripcionLocalizado("Rough treatment excites her.", "US")]
		[LabelLocalizado("Masochist", "US")]
		public Interpretacion.Capacidad masochist
		{
			get
			{
				return m_masochist;
			}
			set
			{
				m_masochist = value;
			}
		}

		[AplicaAConjuntoDePersonalidad(para = "summarizing", weigth = 10)]
		[DescripcionLocalizado("Bad boys have a pull on her.", "US")]
		[LabelLocalizado("Hybristophilia", "US")]
		public Interpretacion.Capacidad passive
		{
			get
			{
				return m_passive;
			}
			set
			{
				m_passive = value;
			}
		}

		[AplicaAConjuntoDePersonalidad(para = "summarizing", weigth = 10)]
		[DescripcionLocalizado("She enjoys surrendering to a stronger will.", "US")]
		[LabelLocalizado("Submissive", "US")]
		public Interpretacion.Capacidad submissive
		{
			get
			{
				return m_submissive;
			}
			set
			{
				m_submissive = value;
			}
		}
	}
}

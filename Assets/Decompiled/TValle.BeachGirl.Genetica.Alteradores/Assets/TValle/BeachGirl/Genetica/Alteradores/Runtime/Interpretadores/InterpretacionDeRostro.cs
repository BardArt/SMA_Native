using System;
using Assets.TValle.BeachGirl.Genetica.Alteradores.Runtime.Conjuntos;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Genetica.Alteradores.Runtime.Interpretadores
{
	[Serializable]
	[AplicaAConjuntoDeFisico(para = "face")]
	public struct InterpretacionDeRostro
	{
		[SerializeField]
		private Interpretacion.Capacidad m_facialCollapse;

		[SerializeField]
		private Interpretacion.Capacidad m_facialAging;

		[SerializeField]
		private Interpretacion.Thickness m_faceThickness;

		[SerializeField]
		private Interpretacion.Capacidad m_square;

		[SerializeField]
		private Interpretacion.Capacidad m_heart;

		[SerializeField]
		private Interpretacion.Capacidad m_round;

		[SerializeField]
		private Interpretacion.CantidadNoContable m_foreHeadWidth;

		[SerializeField]
		private Interpretacion.CantidadNoContable m_foreHeadProjection;

		[LabelLocalizado("Collapse", "US")]
		public Interpretacion.Capacidad collapse
		{
			get
			{
				return m_facialCollapse;
			}
			set
			{
				m_facialCollapse = value;
			}
		}

		[AplicaAConjuntoDeFisico(para = "face", weigth = 10)]
		[LabelLocalizado("Aging", "US")]
		public Interpretacion.Capacidad aging
		{
			get
			{
				return m_facialAging;
			}
			set
			{
				m_facialAging = value;
			}
		}

		[AplicaAConjuntoDeFisico(para = "face", weigth = 50)]
		[LabelLocalizado("Thickness", "US")]
		public Interpretacion.Thickness thickness
		{
			get
			{
				return m_faceThickness;
			}
			set
			{
				m_faceThickness = value;
			}
		}

		[AplicaAConjuntoDeFisico(para = "face", weigth = 50)]
		[LabelLocalizado("Square Shape", "US")]
		public Interpretacion.Capacidad square
		{
			get
			{
				return m_square;
			}
			set
			{
				m_square = value;
			}
		}

		[AplicaAConjuntoDeFisico(para = "face", weigth = 50)]
		[LabelLocalizado("Heart Shape", "US")]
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

		[AplicaAConjuntoDeFisico(para = "face", weigth = 50)]
		[LabelLocalizado("Round Shape", "US")]
		public Interpretacion.Capacidad round
		{
			get
			{
				return m_round;
			}
			set
			{
				m_round = value;
			}
		}

		[AplicaAConjuntoDeFisico(para = "head")]
		[LabelLocalizado("Forehead Size", "US")]
		public Interpretacion.CantidadNoContable foreHeadWidth
		{
			get
			{
				return m_foreHeadWidth;
			}
			set
			{
				m_foreHeadWidth = value;
			}
		}

		[AplicaAConjuntoDeFisico(para = "head")]
		[LabelLocalizado("Forehead Size", "US")]
		public Interpretacion.CantidadNoContable foreHeadProjection
		{
			get
			{
				return m_foreHeadProjection;
			}
			set
			{
				m_foreHeadProjection = value;
			}
		}
	}
}

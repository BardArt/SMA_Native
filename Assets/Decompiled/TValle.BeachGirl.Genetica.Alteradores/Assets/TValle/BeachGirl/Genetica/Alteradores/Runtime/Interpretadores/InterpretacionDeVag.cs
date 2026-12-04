using System;
using Assets.TValle.BeachGirl.Genetica.Alteradores.Runtime.Conjuntos;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Genetica.Alteradores.Runtime.Interpretadores
{
	[Serializable]
	[AplicaAConjuntoDeFisico(para = "crotch")]
	public struct InterpretacionDeVag
	{
		[SerializeField]
		private Interpretacion.Opening m_lipsOpening;

		[SerializeField]
		private Interpretacion.Thickness m_outerLabiaThickness;

		[SerializeField]
		private Interpretacion.Capacidad m_outerLabiaFat;

		[SerializeField]
		private Interpretacion.Length m_clitLength;

		[SerializeField]
		private Interpretacion.CantidadNoContable m_clitExtrude;

		[SerializeField]
		private Interpretacion.Thickness m_innerLabiaThickness;

		[SerializeField]
		private Interpretacion.HoleDepth m_vaginalProfundidad;

		[SerializeField]
		private Interpretacion.Tightness m_vaginalAnchura;

		[LabelLocalizado("Difficulty", "US")]
		public HoleDifficulty difficulty;

		[LabelLocalizado("Lips Opening", "US")]
		public Interpretacion.Opening lipsOpening
		{
			get
			{
				return m_lipsOpening;
			}
			set
			{
				m_lipsOpening = value;
			}
		}

		[LabelLocalizado("Outer Labia Thickness", "US")]
		public Interpretacion.Thickness outerLabiaThickness
		{
			get
			{
				return m_outerLabiaThickness;
			}
			set
			{
				m_outerLabiaThickness = value;
			}
		}

		[LabelLocalizado("Outer Labia Fat", "US")]
		public Interpretacion.Capacidad outerLabiaFat
		{
			get
			{
				return m_outerLabiaFat;
			}
			set
			{
				m_outerLabiaFat = value;
			}
		}

		[LabelLocalizado("Clit Length", "US")]
		public Interpretacion.Length clitLength
		{
			get
			{
				return m_clitLength;
			}
			set
			{
				m_clitLength = value;
			}
		}

		[LabelLocalizado("Clit Extrude", "US")]
		public Interpretacion.CantidadNoContable clitExtrude
		{
			get
			{
				return m_clitExtrude;
			}
			set
			{
				m_clitExtrude = value;
			}
		}

		[LabelLocalizado("Inner Labia Thickness", "US")]
		public Interpretacion.Thickness innerLabiaThickness
		{
			get
			{
				return m_innerLabiaThickness;
			}
			set
			{
				m_innerLabiaThickness = value;
			}
		}

		[AplicaAConjuntoDeFisico(para = "crotch", weigth = 5)]
		[LabelLocalizado("Depth", "US")]
		public Interpretacion.HoleDepth profundidad
		{
			get
			{
				return m_vaginalProfundidad;
			}
			set
			{
				m_vaginalProfundidad = value;
			}
		}

		[AplicaAConjuntoDeFisico(para = "crotch", weigth = 5)]
		[LabelLocalizado("Tightness", "US")]
		public Interpretacion.Tightness anchura
		{
			get
			{
				return m_vaginalAnchura;
			}
			set
			{
				m_vaginalAnchura = value;
			}
		}
	}
}

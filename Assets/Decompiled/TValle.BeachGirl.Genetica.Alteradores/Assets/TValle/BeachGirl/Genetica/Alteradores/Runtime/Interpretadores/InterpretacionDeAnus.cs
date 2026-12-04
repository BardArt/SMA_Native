using System;
using Assets.TValle.BeachGirl.Genetica.Alteradores.Runtime.Conjuntos;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Genetica.Alteradores.Runtime.Interpretadores
{
	[Serializable]
	[AplicaAConjuntoDeFisico(para = "buttocks")]
	public struct InterpretacionDeAnus
	{
		[SerializeField]
		private Interpretacion.Size m_size;

		[SerializeField]
		private Interpretacion.Opening m_opening;

		[SerializeField]
		private Interpretacion.HoleDepth m_analProfundidad;

		[SerializeField]
		private Interpretacion.Tightness m_analAnchura;

		[LabelLocalizado("Difficulty", "US")]
		public HoleDifficulty difficulty;

		[LabelLocalizado("Size", "US")]
		public Interpretacion.Size size
		{
			get
			{
				return m_size;
			}
			set
			{
				m_size = value;
			}
		}

		[LabelLocalizado("Opening", "US")]
		public Interpretacion.Opening opening
		{
			get
			{
				return m_opening;
			}
			set
			{
				m_opening = value;
			}
		}

		[AplicaAConjuntoDeFisico(para = "crotch", weigth = 3)]
		[LabelLocalizado("Depth", "US")]
		public Interpretacion.HoleDepth profundidad
		{
			get
			{
				return m_analProfundidad;
			}
			set
			{
				m_analProfundidad = value;
			}
		}

		[AplicaAConjuntoDeFisico(para = "crotch", weigth = 3)]
		[LabelLocalizado("Tightness", "US")]
		public Interpretacion.Tightness anchura
		{
			get
			{
				return m_analAnchura;
			}
			set
			{
				m_analAnchura = value;
			}
		}

		public int sizeValor
		{
			get
			{
				return (int)m_size;
			}
			set
			{
				m_size = (Interpretacion.Size)value;
			}
		}

		public int openingValor
		{
			get
			{
				return (int)m_opening;
			}
			set
			{
				m_opening = (Interpretacion.Opening)value;
			}
		}

		public int profundidadValor
		{
			get
			{
				return (int)m_analProfundidad;
			}
			set
			{
				m_analProfundidad = (Interpretacion.HoleDepth)value;
			}
		}

		public int anchuraValor
		{
			get
			{
				return (int)m_analAnchura;
			}
			set
			{
				m_analAnchura = (Interpretacion.Tightness)value;
			}
		}
	}
}

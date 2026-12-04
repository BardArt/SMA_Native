using System;
using Assets.TValle.BeachGirl.Genetica.Alteradores.Runtime.Conjuntos;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Genetica.Alteradores.Runtime.Interpretadores
{
	[Serializable]
	[AplicaAConjuntoDeFisico(para = "buttocks")]
	public struct InterpretacionDeAss
	{
		[SerializeField]
		private Interpretacion.Size m_size;

		[SerializeField]
		private Interpretacion.Capacidad m_projection;

		[SerializeField]
		private Interpretacion.Size m_anusGap;

		[SerializeField]
		private Interpretacion.Capacidad m_sagginess;

		[LabelLocalizado("Difficulty", "US")]
		public SkinDifficulty difficulty;

		[AplicaAConjuntoDeFisico(para = "buttocks", weigth = 20)]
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

		[LabelLocalizado("Projection", "US")]
		public Interpretacion.Capacidad projection
		{
			get
			{
				return m_projection;
			}
			set
			{
				m_projection = value;
			}
		}

		[LabelLocalizado("Anus Gap", "US")]
		public Interpretacion.Size anusGap
		{
			get
			{
				return m_anusGap;
			}
			set
			{
				m_anusGap = value;
			}
		}

		[LabelLocalizado("Sagginess", "US")]
		public Interpretacion.Capacidad sagginess
		{
			get
			{
				return m_sagginess;
			}
			set
			{
				m_sagginess = value;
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

		public int projectionValor
		{
			get
			{
				return (int)m_projection;
			}
			set
			{
				m_projection = (Interpretacion.Capacidad)value;
			}
		}

		public int anusGapValor
		{
			get
			{
				return (int)m_anusGap;
			}
			set
			{
				m_anusGap = (Interpretacion.Size)value;
			}
		}

		public int sagginessValor
		{
			get
			{
				return (int)m_sagginess;
			}
			set
			{
				m_sagginess = (Interpretacion.Capacidad)value;
			}
		}
	}
}

using System;
using Assets.TValle.BeachGirl.Genetica.Alteradores.Runtime.Conjuntos;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Genetica.Alteradores.Runtime.Interpretadores
{
	[Serializable]
	[AplicaAConjuntoDeFisico(para = "hair")]
	public struct InterpretacionDeHair
	{
		[SerializeField]
		private Interpretacion.Length m_length;

		[SerializeField]
		private Interpretacion.Capacidad m_volume;

		[SerializeField]
		private Interpretacion.Capacidad m_curls;

		[AplicaAConjuntoDeFisico(para = "hair", weigth = 30)]
		[LabelLocalizado("Color", "US")]
		public FreeColor color;

		[AplicaAConjuntoDeFisico(para = "hair", weigth = 100)]
		[LabelLocalizado("Length", "US")]
		public Interpretacion.Length length
		{
			get
			{
				return m_length;
			}
			set
			{
				m_length = value;
			}
		}

		[LabelLocalizado("Volume", "US")]
		public Interpretacion.Capacidad volume
		{
			get
			{
				return m_volume;
			}
			set
			{
				m_volume = value;
			}
		}

		[AplicaAConjuntoDeFisico(para = "hair", weigth = 10)]
		[LabelLocalizado("Curls", "US")]
		public Interpretacion.Capacidad curls
		{
			get
			{
				return m_curls;
			}
			set
			{
				m_curls = value;
			}
		}

		public int lengthValor
		{
			get
			{
				return (int)m_length;
			}
			set
			{
				m_length = (Interpretacion.Length)value;
			}
		}

		public int volumeValor
		{
			get
			{
				return (int)m_volume;
			}
			set
			{
				m_volume = (Interpretacion.Capacidad)value;
			}
		}

		public int curlsValor
		{
			get
			{
				return (int)m_curls;
			}
			set
			{
				m_curls = (Interpretacion.Capacidad)value;
			}
		}
	}
}

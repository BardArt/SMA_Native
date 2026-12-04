using System;
using Assets.TValle.BeachGirl.Genetica.Alteradores.Runtime.Conjuntos;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Genetica.Alteradores.Runtime.Interpretadores
{
	[Serializable]
	[AplicaAConjuntoDeFisico(para = "breast")]
	public struct InterpretacionDeSenos
	{
		[SerializeField]
		private Interpretacion.Size m_size;

		[SerializeField]
		private Interpretacion.Capacidad m_projection;

		[SerializeField]
		private Interpretacion.Distance m_distance;

		[SerializeField]
		private Interpretacion.Capacidad m_sagginess;

		[SerializeField]
		private Interpretacion.Size m_nippleSize;

		[SerializeField]
		private Interpretacion.Size m_areolaSize;

		[AplicaAConjuntoDeFisico(para = "breast", weigth = 3)]
		[LabelLocalizado("Nipple Color", "US")]
		public FreeColor nippleColor;

		[LabelLocalizado("Difficulty", "US")]
		public SkinDifficulty difficulty;

		[AplicaAConjuntoDeFisico(para = "breast", weigth = 50)]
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

		[LabelLocalizado("Distance", "US")]
		public Interpretacion.Distance distance
		{
			get
			{
				return m_distance;
			}
			set
			{
				m_distance = value;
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

		[LabelLocalizado("Nipple Size", "US")]
		public Interpretacion.Size nippleSize
		{
			get
			{
				return m_nippleSize;
			}
			set
			{
				m_nippleSize = value;
			}
		}

		[LabelLocalizado("Areola Size", "US")]
		public Interpretacion.Size areolaSize
		{
			get
			{
				return m_areolaSize;
			}
			set
			{
				m_areolaSize = value;
			}
		}
	}
}

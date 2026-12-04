using System;
using Assets.TValle.BeachGirl.Genetica.Alteradores.Runtime.Conjuntos;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Genetica.Alteradores.Runtime.Interpretadores
{
	[Serializable]
	[AplicaAConjuntoDeFisico(para = "hair")]
	public struct InterpretacionDePubicHair
	{
		[SerializeField]
		private Interpretacion.Capacidad m_density;

		[AplicaAConjuntoDeFisico(para = "hair", weigth = 10)]
		[LabelLocalizado("Color", "US")]
		public FreeColor color;

		[AplicaAConjuntoDeFisico(para = "hair", weigth = 50)]
		[LabelLocalizado("Density", "US")]
		public Interpretacion.Capacidad density
		{
			get
			{
				return m_density;
			}
			set
			{
				m_density = value;
			}
		}
	}
}

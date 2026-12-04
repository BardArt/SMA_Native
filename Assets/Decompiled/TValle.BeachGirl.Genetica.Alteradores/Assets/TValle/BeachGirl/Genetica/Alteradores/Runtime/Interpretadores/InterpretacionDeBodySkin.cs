using System;
using Assets.TValle.BeachGirl.Genetica.Alteradores.Runtime.Conjuntos;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Genetica.Alteradores.Runtime.Interpretadores
{
	[Serializable]
	[AplicaAConjuntoDeFisico(para = "skin")]
	public struct InterpretacionDeBodySkin
	{
		[SerializeField]
		private Interpretacion.SkinTone m_skinTone;

		[SerializeField]
		private Interpretacion.Capacidad m_tanLines;

		[SerializeField]
		private Interpretacion.Capacidad m_uniformity;

		[LabelLocalizado("Difficulty", "US")]
		public SkinDifficulty difficulty;

		[LabelLocalizado("Finger Nail Color", "US")]
		public FreeColor fingerNailColor;

		[LabelLocalizado("Toe Nail Color", "US")]
		public FreeColor toeNailColor;

		[AplicaAConjuntoDeFisico(para = "skin", weigth = 100)]
		[LabelLocalizado("Skin Tone", "US")]
		public Interpretacion.SkinTone skinTone
		{
			get
			{
				return m_skinTone;
			}
			set
			{
				m_skinTone = value;
			}
		}

		[AplicaAConjuntoDeFisico(para = "skin", weigth = 2)]
		[LabelLocalizado("Tan Lines", "US")]
		public Interpretacion.Capacidad tanLines
		{
			get
			{
				return m_tanLines;
			}
			set
			{
				m_tanLines = value;
			}
		}

		[LabelLocalizado("Skin Uniformity", "US")]
		public Interpretacion.Capacidad uniformity
		{
			get
			{
				return m_uniformity;
			}
			set
			{
				m_uniformity = value;
			}
		}

		public int skinToneValor
		{
			get
			{
				return (int)m_skinTone;
			}
			set
			{
				m_skinTone = (Interpretacion.SkinTone)value;
			}
		}

		public int tanLinesValor
		{
			get
			{
				return (int)m_tanLines;
			}
			set
			{
				m_tanLines = (Interpretacion.Capacidad)value;
			}
		}

		public int uniformityValor
		{
			get
			{
				return (int)m_uniformity;
			}
			set
			{
				m_uniformity = (Interpretacion.Capacidad)value;
			}
		}
	}
}

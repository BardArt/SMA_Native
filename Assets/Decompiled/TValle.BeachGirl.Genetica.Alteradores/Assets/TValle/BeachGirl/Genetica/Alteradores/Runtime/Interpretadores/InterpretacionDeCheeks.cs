using System;
using Assets.TValle.BeachGirl.Genetica.Alteradores.Runtime.Conjuntos;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Genetica.Alteradores.Runtime.Interpretadores
{
	[Serializable]
	[AplicaAConjuntoDeFisico(para = "face")]
	public struct InterpretacionDeCheeks
	{
		[SerializeField]
		private Interpretacion.Size m_cheekBonesSize;

		[SerializeField]
		private Interpretacion.Capacidad m_cheekBonesHeight;

		[SerializeField]
		private Interpretacion.CantidadNoContable m_cheesFat;

		[SerializeField]
		private Interpretacion.Capacidad m_cheeksSink;

		[LabelLocalizado("Cheek Bone Size", "US")]
		public Interpretacion.Size cheekBonesSize
		{
			get
			{
				return m_cheekBonesSize;
			}
			set
			{
				m_cheekBonesSize = value;
			}
		}

		[LabelLocalizado("Cheek Bone Height", "US")]
		public Interpretacion.Capacidad cheekBonesHeight
		{
			get
			{
				return m_cheekBonesHeight;
			}
			set
			{
				m_cheekBonesHeight = value;
			}
		}

		[AplicaAConjuntoDeFisico(para = "face", weigth = 2)]
		[LabelLocalizado("Cheeks Fat", "US")]
		public Interpretacion.CantidadNoContable fat
		{
			get
			{
				return m_cheesFat;
			}
			set
			{
				m_cheesFat = value;
			}
		}

		[AplicaAConjuntoDeFisico(para = "face", weigth = 2)]
		[LabelLocalizado("Hollow Cheeks", "US")]
		public Interpretacion.Capacidad sink
		{
			get
			{
				return m_cheeksSink;
			}
			set
			{
				m_cheeksSink = value;
			}
		}

		public int cheekBonesSizeValor
		{
			get
			{
				return (int)m_cheekBonesSize;
			}
			set
			{
				m_cheekBonesSize = (Interpretacion.Size)value;
			}
		}

		public int cheekBonesHeightValor
		{
			get
			{
				return (int)m_cheekBonesHeight;
			}
			set
			{
				m_cheekBonesHeight = (Interpretacion.Capacidad)value;
			}
		}

		public int fatValor
		{
			get
			{
				return (int)m_cheesFat;
			}
			set
			{
				m_cheesFat = (Interpretacion.CantidadNoContable)value;
			}
		}

		public int sinkValor
		{
			get
			{
				return (int)m_cheeksSink;
			}
			set
			{
				m_cheeksSink = (Interpretacion.Capacidad)value;
			}
		}
	}
}

using System;
using Assets.TValle.BeachGirl.Genetica.Alteradores.Runtime.Conjuntos;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Genetica.Alteradores.Runtime.Interpretadores
{
	[Serializable]
	public struct InterpretacionDeBodySuperficial
	{
		[SerializeField]
		private Interpretacion.Height m_altura;

		[SerializeField]
		private Interpretacion.Capacidad m_bodyfat;

		[SerializeField]
		private Interpretacion.Thickness m_ribcageThickness;

		[SerializeField]
		private Interpretacion.Size m_headsize;

		[SerializeField]
		private Interpretacion.Thickness m_neckThickness;

		[SerializeField]
		private Interpretacion.Length m_neckLength;

		[SerializeField]
		private Interpretacion.Thickness m_armsThickness;

		[SerializeField]
		private Interpretacion.Thickness m_forearmsThickness;

		[SerializeField]
		private Interpretacion.Size m_handsSize;

		[SerializeField]
		private Interpretacion.Thickness m_cinturaThickness;

		[SerializeField]
		private Interpretacion.Thickness m_caderaThickness;

		[SerializeField]
		private Interpretacion.Capacidad m_caderaAltura;

		[SerializeField]
		private Interpretacion.Size m_thighgap;

		[SerializeField]
		private Interpretacion.Thickness m_thighThickness;

		[SerializeField]
		private Interpretacion.Thickness m_calfThickness;

		[SerializeField]
		private Interpretacion.Size m_feetSize;

		[AplicaAConjuntoDeFisico(para = "height")]
		[LabelLocalizado("Height", "US")]
		public Interpretacion.Height altura
		{
			get
			{
				return m_altura;
			}
			set
			{
				m_altura = value;
			}
		}

		[AplicaAConjuntoDeFisico(para = "body", weigth = 10)]
		[LabelLocalizado("Body Fat", "US")]
		public Interpretacion.Capacidad bodyfat
		{
			get
			{
				return m_bodyfat;
			}
			set
			{
				m_bodyfat = value;
			}
		}

		[AplicaAConjuntoDeFisico(para = "body")]
		[LabelLocalizado("Rib cage Thickness", "US")]
		public Interpretacion.Thickness ribcageThickness
		{
			get
			{
				return m_ribcageThickness;
			}
			set
			{
				m_ribcageThickness = value;
			}
		}

		[AplicaAConjuntoDeFisico(para = "head")]
		[LabelLocalizado("Head Size", "US")]
		public Interpretacion.Size headsize
		{
			get
			{
				return m_headsize;
			}
			set
			{
				m_headsize = value;
			}
		}

		[AplicaAConjuntoDeFisico(para = "head")]
		[LabelLocalizado("Neck Thickness", "US")]
		public Interpretacion.Thickness neckThickness
		{
			get
			{
				return m_neckThickness;
			}
			set
			{
				m_neckThickness = value;
			}
		}

		[AplicaAConjuntoDeFisico(para = "head")]
		[LabelLocalizado("Neck Length", "US")]
		public Interpretacion.Length neckLength
		{
			get
			{
				return m_neckLength;
			}
			set
			{
				m_neckLength = value;
			}
		}

		[AplicaAConjuntoDeFisico(para = "arms")]
		[LabelLocalizado("Arms Thickness", "US")]
		public Interpretacion.Thickness armsThickness
		{
			get
			{
				return m_armsThickness;
			}
			set
			{
				m_armsThickness = value;
			}
		}

		[AplicaAConjuntoDeFisico(para = "arms")]
		[LabelLocalizado("Forearms Thickness", "US")]
		public Interpretacion.Thickness forearmsThickness
		{
			get
			{
				return m_forearmsThickness;
			}
			set
			{
				m_forearmsThickness = value;
			}
		}

		[AplicaAConjuntoDeFisico(para = "arms")]
		[LabelLocalizado("Hands Size", "US")]
		public Interpretacion.Size handsSize
		{
			get
			{
				return m_handsSize;
			}
			set
			{
				m_handsSize = value;
			}
		}

		[AplicaAConjuntoDeFisico(para = "waist_hip")]
		[LabelLocalizado("Waist Thickness", "US")]
		public Interpretacion.Thickness cinturaThickness
		{
			get
			{
				return m_cinturaThickness;
			}
			set
			{
				m_cinturaThickness = value;
			}
		}

		[AplicaAConjuntoDeFisico(para = "waist_hip")]
		[LabelLocalizado("Hips Thickness", "US")]
		public Interpretacion.Thickness caderaThickness
		{
			get
			{
				return m_caderaThickness;
			}
			set
			{
				m_caderaThickness = value;
			}
		}

		[AplicaAConjuntoDeFisico(para = "waist_hip")]
		[LabelLocalizado("Hips Height", "US")]
		public Interpretacion.Capacidad caderaAltura
		{
			get
			{
				return m_caderaAltura;
			}
			set
			{
				m_caderaAltura = value;
			}
		}

		[AplicaAConjuntoDeFisico(para = "crotch", weigth = 10)]
		[LabelLocalizado("Thigh Gap", "US")]
		public Interpretacion.Size thighgap
		{
			get
			{
				return m_thighgap;
			}
			set
			{
				m_thighgap = value;
			}
		}

		[AplicaAConjuntoDeFisico(para = "legs")]
		[LabelLocalizado("Legs Thickness", "US")]
		public Interpretacion.Thickness thighThickness
		{
			get
			{
				return m_thighThickness;
			}
			set
			{
				m_thighThickness = value;
			}
		}

		[AplicaAConjuntoDeFisico(para = "legs")]
		[LabelLocalizado("Calves Thickness", "US")]
		public Interpretacion.Thickness calfThickness
		{
			get
			{
				return m_calfThickness;
			}
			set
			{
				m_calfThickness = value;
			}
		}

		[AplicaAConjuntoDeFisico(para = "legs")]
		[LabelLocalizado("Feet Size", "US")]
		public Interpretacion.Size feetSize
		{
			get
			{
				return m_feetSize;
			}
			set
			{
				m_feetSize = value;
			}
		}
	}
}

using System;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Genetica.Alteradores.Runtime.Interpretadores
{
	[Serializable]
	public struct InterpretacionDeRaza
	{
		[SerializeField]
		private Interpretacion.CantidadNoContable m_african;

		[SerializeField]
		private Interpretacion.CantidadNoContable m_nordic;

		[SerializeField]
		private Interpretacion.CantidadNoContable m_asian;

		[SerializeField]
		private Interpretacion.CantidadNoContable m_hispanic;

		[SerializeField]
		private Interpretacion.CantidadNoContable m_elf;

		[LabelLocalizado("African Descent", "US")]
		public Interpretacion.CantidadNoContable african
		{
			get
			{
				return m_african;
			}
			set
			{
				m_african = value;
			}
		}

		[LabelLocalizado("Nordic Descent", "US")]
		public Interpretacion.CantidadNoContable nordic
		{
			get
			{
				return m_nordic;
			}
			set
			{
				m_nordic = value;
			}
		}

		[LabelLocalizado("Asian Descent", "US")]
		public Interpretacion.CantidadNoContable asian
		{
			get
			{
				return m_asian;
			}
			set
			{
				m_asian = value;
			}
		}

		[LabelLocalizado("Hispanic Descent", "US")]
		public Interpretacion.CantidadNoContable hispanic
		{
			get
			{
				return m_hispanic;
			}
			set
			{
				m_hispanic = value;
			}
		}

		[LabelLocalizado("Elvish Descent", "US")]
		public Interpretacion.CantidadNoContable elf
		{
			get
			{
				return m_elf;
			}
			set
			{
				m_elf = value;
			}
		}
	}
}

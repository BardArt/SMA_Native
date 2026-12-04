using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Genetica.Alteradores.Runtime.Interpretadores
{
	[Serializable]
	public struct InterpretacionDeAparienciaFisica : IIntrepretacion
	{
		[NonSerialized]
		private static bool m_initProperties;

		[NonSerialized]
		private static bool m_initDisplays;

		private static readonly Dictionary<string, (PropertyInfo, InterpretacionHelper.PropGetter<InterpretacionDeAparienciaFisica>)> m_getters = new Dictionary<string, (PropertyInfo, InterpretacionHelper.PropGetter<InterpretacionDeAparienciaFisica>)>();

		private static readonly Dictionary<string, (PropertyInfo, InterpretacionHelper.PropSetter<InterpretacionDeAparienciaFisica>)> m_setters = new Dictionary<string, (PropertyInfo, InterpretacionHelper.PropSetter<InterpretacionDeAparienciaFisica>)>();

		private static readonly Dictionary<string, Dictionary<string, string>> m_displays = new Dictionary<string, Dictionary<string, string>>();

		[SerializeField]
		private Interpretacion.Size m_culo;

		[SerializeField]
		private Interpretacion.Size m_tetas;

		[SerializeField]
		private Interpretacion.Size m_estatura;

		[SerializeField]
		private Interpretacion.Capacidad m_bodyFat;

		[SerializeField]
		private Interpretacion.Capacidad m_thickness;

		[SerializeField]
		private Interpretacion.Tono m_tonoPiel;

		[SerializeField]
		private Interpretacion.Capacidad m_pielTrigena;

		[SerializeField]
		private Interpretacion.Tono m_tonoCabello;

		[SerializeField]
		private Interpretacion.Tono m_tonoOjos;

		[LabelLocalizado("Butt size", "US")]
		public Interpretacion.Size culo
		{
			get
			{
				return m_culo;
			}
			set
			{
				m_culo = value;
			}
		}

		[LabelLocalizado("Breasts size", "US")]
		public Interpretacion.Size tetas
		{
			get
			{
				return m_tetas;
			}
			set
			{
				m_tetas = value;
			}
		}

		[LabelLocalizado("Height size", "US")]
		public Interpretacion.Size estatura
		{
			get
			{
				return m_estatura;
			}
			set
			{
				m_estatura = value;
			}
		}

		[LabelLocalizado("Body fat", "US")]
		public Interpretacion.Capacidad bodyFat
		{
			get
			{
				return m_bodyFat;
			}
			set
			{
				m_bodyFat = value;
			}
		}

		[LabelLocalizado("Thickness", "US")]
		public Interpretacion.Capacidad thickness
		{
			get
			{
				return m_thickness;
			}
			set
			{
				m_thickness = value;
			}
		}

		[LabelLocalizado("Skin tone", "US")]
		public Interpretacion.Tono tonoPiel
		{
			get
			{
				return m_tonoPiel;
			}
			set
			{
				m_tonoPiel = value;
			}
		}

		[LabelLocalizado("Brown Skin", "US")]
		public Interpretacion.Capacidad pielTrigena
		{
			get
			{
				return m_pielTrigena;
			}
			set
			{
				m_pielTrigena = value;
			}
		}

		[LabelLocalizado("Hair tone", "US")]
		public Interpretacion.Tono tonoCabello
		{
			get
			{
				return m_tonoCabello;
			}
			set
			{
				m_tonoCabello = value;
			}
		}

		[LabelLocalizado("Eyes tone", "US")]
		public Interpretacion.Tono tonoOjos
		{
			get
			{
				return m_tonoOjos;
			}
			set
			{
				m_tonoOjos = value;
			}
		}

		public int culoValor
		{
			get
			{
				return (int)m_culo;
			}
			set
			{
				m_culo = (Interpretacion.Size)value;
			}
		}

		public int tetasValor
		{
			get
			{
				return (int)m_tetas;
			}
			set
			{
				m_tetas = (Interpretacion.Size)value;
			}
		}

		public int estaturaValor
		{
			get
			{
				return (int)m_estatura;
			}
			set
			{
				m_estatura = (Interpretacion.Size)value;
			}
		}

		public int bodyFatValor
		{
			get
			{
				return (int)m_bodyFat;
			}
			set
			{
				m_bodyFat = (Interpretacion.Capacidad)value;
			}
		}

		public int thicknessValor
		{
			get
			{
				return (int)m_thickness;
			}
			set
			{
				m_thickness = (Interpretacion.Capacidad)value;
			}
		}

		public int tonoPielValor
		{
			get
			{
				return (int)m_tonoPiel;
			}
			set
			{
				m_tonoPiel = (Interpretacion.Tono)value;
			}
		}

		public int pielTrigenaValor
		{
			get
			{
				return (int)m_pielTrigena;
			}
			set
			{
				m_pielTrigena = (Interpretacion.Capacidad)value;
			}
		}

		public int tonoCabelloValor
		{
			get
			{
				return (int)m_tonoCabello;
			}
			set
			{
				m_tonoCabello = (Interpretacion.Tono)value;
			}
		}

		public int tonoOjosValor
		{
			get
			{
				return (int)m_tonoOjos;
			}
			set
			{
				m_tonoOjos = (Interpretacion.Tono)value;
			}
		}

		private static void InitProperties()
		{
			if (!m_initProperties)
			{
				InterpretacionHelper.InitProperties(m_getters, m_setters, "Valor");
				m_initProperties = true;
			}
		}

		private static void InitDisplays()
		{
			if (!m_initDisplays)
			{
				InterpretacionHelper.InitDisplays<InterpretacionDeAparienciaFisica>(m_displays);
				m_initDisplays = true;
			}
		}

		public static string Localizado(string field, string localizacion)
		{
			InitDisplays();
			try
			{
				Dictionary<string, string> dictionary = m_displays[field];
				if (dictionary.TryGetValue(localizacion, out var value))
				{
					return value;
				}
				return dictionary[Localizacion.US.ToString()];
			}
			catch (Exception)
			{
				throw;
			}
		}

		public int GetValor(string field)
		{
			InitProperties();
			try
			{
				return m_getters[field].Item2(ref this);
			}
			catch (Exception)
			{
				throw;
			}
		}

		public void SetValor(string field, int valor)
		{
			InitProperties();
			try
			{
				m_setters[field].Item2(ref this, valor);
			}
			catch (Exception)
			{
				throw;
			}
		}

		[Obsolete("", true)]
		public bool Cumple(IInterpretacionDeAparienciaFisica condiciones)
		{
			if (!condiciones.culo.Contains(m_culo))
			{
				return false;
			}
			if (!condiciones.tetas.Contains(m_tetas))
			{
				return false;
			}
			if (!condiciones.estatura.Contains(m_estatura))
			{
				return false;
			}
			if (!condiciones.bodyFat.Contains(m_bodyFat))
			{
				return false;
			}
			if (!condiciones.thickness.Contains(m_thickness))
			{
				return false;
			}
			if (!condiciones.tonoPiel.Contains(m_tonoPiel))
			{
				return false;
			}
			if (!condiciones.pielTrigena.Contains(m_pielTrigena))
			{
				return false;
			}
			if (!condiciones.tonoCabello.Contains(m_tonoCabello))
			{
				return false;
			}
			if (!condiciones.tonoOjos.Contains(m_tonoOjos))
			{
				return false;
			}
			return true;
		}

		public int GetValor(string subInterpretacion, string field)
		{
			throw new NotImplementedException();
		}

		public void SetValor(string subInterpretacion, string field, int valor)
		{
			throw new NotImplementedException();
		}
	}
}

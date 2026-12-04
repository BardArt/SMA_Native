using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Genetica.Alteradores.Runtime.Interpretadores
{
	[Serializable]
	[Obsolete("dividir En Varios")]
	public struct InterpretacionDePersonalidad_DELETE : IIntrepretacion
	{
		[NonSerialized]
		private static bool m_initProperties;

		[NonSerialized]
		private static bool m_initDisplays;

		private static readonly Dictionary<string, (PropertyInfo, InterpretacionHelper.PropGetter<InterpretacionDePersonalidad_DELETE>)> m_getters = new Dictionary<string, (PropertyInfo, InterpretacionHelper.PropGetter<InterpretacionDePersonalidad_DELETE>)>();

		private static readonly Dictionary<string, (PropertyInfo, InterpretacionHelper.PropSetter<InterpretacionDePersonalidad_DELETE>)> m_setters = new Dictionary<string, (PropertyInfo, InterpretacionHelper.PropSetter<InterpretacionDePersonalidad_DELETE>)>();

		private static readonly Dictionary<string, Dictionary<string, string>> m_displays = new Dictionary<string, Dictionary<string, string>>();

		[SerializeField]
		private Interpretacion.Size m_vaginalProfundidadQueen;

		[SerializeField]
		private Interpretacion.Size m_analProfundidadQueen;

		[SerializeField]
		private Interpretacion.Size m_oralProfundidadQueen;

		[SerializeField]
		private Interpretacion.Size m_vaginalAnchuraQueen;

		[SerializeField]
		private Interpretacion.Size m_analAnchuraQueen;

		[SerializeField]
		private Interpretacion.Size m_oralAnchuraQueen;

		[SerializeField]
		private Interpretacion.Capacidad m_vaginalConsent;

		[SerializeField]
		private Interpretacion.Capacidad m_analConsent;

		[SerializeField]
		private Interpretacion.Capacidad m_oralConsent;

		[SerializeField]
		private Interpretacion.Capacidad m_watchedConsent;

		[SerializeField]
		private Interpretacion.Capacidad m_watchedPrivatesConsent;

		[SerializeField]
		private Interpretacion.Capacidad m_touchedConsent;

		[SerializeField]
		private Interpretacion.Capacidad m_touchedPrivatesConsent;

		[SerializeField]
		private Interpretacion.Capacidad m_undressedConsent;

		[SerializeField]
		private Interpretacion.Capacidad m_undressedPrivatesConsent;

		[LabelLocalizado("Vaginal capacity –deepness", "US")]
		public Interpretacion.Size vaginalProfundidadQueen
		{
			get
			{
				return m_vaginalProfundidadQueen;
			}
			set
			{
				m_vaginalProfundidadQueen = value;
			}
		}

		[LabelLocalizado("Anal capacity –deepness", "US")]
		public Interpretacion.Size analProfundidadQueen
		{
			get
			{
				return m_analProfundidadQueen;
			}
			set
			{
				m_analProfundidadQueen = value;
			}
		}

		[LabelLocalizado("Oral capacity –deepness", "US")]
		public Interpretacion.Size oralProfundidadQueen
		{
			get
			{
				return m_oralProfundidadQueen;
			}
			set
			{
				m_oralProfundidadQueen = value;
			}
		}

		[LabelLocalizado("Vaginal capacity –wideness", "US")]
		public Interpretacion.Size vaginalAnchuraQueen
		{
			get
			{
				return m_vaginalAnchuraQueen;
			}
			set
			{
				m_vaginalAnchuraQueen = value;
			}
		}

		[LabelLocalizado("Anal capacity –wideness", "US")]
		public Interpretacion.Size analAnchuraQueen
		{
			get
			{
				return m_analAnchuraQueen;
			}
			set
			{
				m_analAnchuraQueen = value;
			}
		}

		[LabelLocalizado("Oral capacity –wideness", "US")]
		public Interpretacion.Size oralAnchuraQueen
		{
			get
			{
				return m_oralAnchuraQueen;
			}
			set
			{
				m_oralAnchuraQueen = value;
			}
		}

		[LabelLocalizado("Vaginal sex permission", "US")]
		public Interpretacion.Capacidad vaginalConsent
		{
			get
			{
				return m_vaginalConsent;
			}
			set
			{
				m_vaginalConsent = value;
			}
		}

		[LabelLocalizado("Anal sex permission", "US")]
		public Interpretacion.Capacidad analConsent
		{
			get
			{
				return m_analConsent;
			}
			set
			{
				m_analConsent = value;
			}
		}

		[LabelLocalizado("Oral sex permission", "US")]
		public Interpretacion.Capacidad oralConsent
		{
			get
			{
				return m_oralConsent;
			}
			set
			{
				m_oralConsent = value;
			}
		}

		[LabelLocalizado("Photoshooting permission", "US")]
		public Interpretacion.Capacidad watchedConsent
		{
			get
			{
				return m_watchedConsent;
			}
			set
			{
				m_watchedConsent = value;
			}
		}

		[LabelLocalizado("Photoshooting privates permission", "US")]
		public Interpretacion.Capacidad watchedPrivatesConsent
		{
			get
			{
				return m_watchedPrivatesConsent;
			}
			set
			{
				m_watchedPrivatesConsent = value;
			}
		}

		[LabelLocalizado("Cuddling permission", "US")]
		public Interpretacion.Capacidad touchedConsent
		{
			get
			{
				return m_touchedConsent;
			}
			set
			{
				m_touchedConsent = value;
			}
		}

		[LabelLocalizado("Fondling permission", "US")]
		public Interpretacion.Capacidad touchedPrivatesConsent
		{
			get
			{
				return m_touchedPrivatesConsent;
			}
			set
			{
				m_touchedPrivatesConsent = value;
			}
		}

		[LabelLocalizado("Wearing swimsuit / just–underwar permission", "US")]
		public Interpretacion.Capacidad undressedConsent
		{
			get
			{
				return m_undressedConsent;
			}
			set
			{
				m_undressedConsent = value;
			}
		}

		[LabelLocalizado("Stripping permission", "US")]
		public Interpretacion.Capacidad undressedPrivatesConsent
		{
			get
			{
				return m_undressedPrivatesConsent;
			}
			set
			{
				m_undressedPrivatesConsent = value;
			}
		}

		public int vaginalProfundidadQueenValor
		{
			get
			{
				return (int)m_vaginalProfundidadQueen;
			}
			set
			{
				m_vaginalProfundidadQueen = (Interpretacion.Size)value;
			}
		}

		public int analProfundidadQueenValor
		{
			get
			{
				return (int)m_analProfundidadQueen;
			}
			set
			{
				m_analProfundidadQueen = (Interpretacion.Size)value;
			}
		}

		public int oralProfundidadQueenValor
		{
			get
			{
				return (int)m_oralProfundidadQueen;
			}
			set
			{
				m_oralProfundidadQueen = (Interpretacion.Size)value;
			}
		}

		public int vaginalAnchuraQueenValor
		{
			get
			{
				return (int)m_vaginalAnchuraQueen;
			}
			set
			{
				m_vaginalAnchuraQueen = (Interpretacion.Size)value;
			}
		}

		public int analAnchuraQueenValor
		{
			get
			{
				return (int)m_analAnchuraQueen;
			}
			set
			{
				m_analAnchuraQueen = (Interpretacion.Size)value;
			}
		}

		public int oralAnchuraQueenValor
		{
			get
			{
				return (int)m_oralAnchuraQueen;
			}
			set
			{
				m_oralAnchuraQueen = (Interpretacion.Size)value;
			}
		}

		public int vaginalConsentValor
		{
			get
			{
				return (int)m_vaginalConsent;
			}
			set
			{
				m_vaginalConsent = (Interpretacion.Capacidad)value;
			}
		}

		public int analConsentValor
		{
			get
			{
				return (int)m_analConsent;
			}
			set
			{
				m_analConsent = (Interpretacion.Capacidad)value;
			}
		}

		public int oralConsentValor
		{
			get
			{
				return (int)m_oralConsent;
			}
			set
			{
				m_oralConsent = (Interpretacion.Capacidad)value;
			}
		}

		public int watchedConsentValor
		{
			get
			{
				return (int)m_watchedConsent;
			}
			set
			{
				m_watchedConsent = (Interpretacion.Capacidad)value;
			}
		}

		public int watchedPrivatesConsentValor
		{
			get
			{
				return (int)m_watchedPrivatesConsent;
			}
			set
			{
				m_watchedPrivatesConsent = (Interpretacion.Capacidad)value;
			}
		}

		public int touchedConsentValor
		{
			get
			{
				return (int)m_touchedConsent;
			}
			set
			{
				m_touchedConsent = (Interpretacion.Capacidad)value;
			}
		}

		public int touchedPrivatesConsentValor
		{
			get
			{
				return (int)m_touchedPrivatesConsent;
			}
			set
			{
				m_touchedPrivatesConsent = (Interpretacion.Capacidad)value;
			}
		}

		public int undressedConsentValor
		{
			get
			{
				return (int)m_undressedConsent;
			}
			set
			{
				m_undressedConsent = (Interpretacion.Capacidad)value;
			}
		}

		public int undressedPrivatesConsentValor
		{
			get
			{
				return (int)m_undressedPrivatesConsent;
			}
			set
			{
				m_undressedPrivatesConsent = (Interpretacion.Capacidad)value;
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
				InterpretacionHelper.InitDisplays<InterpretacionDePersonalidad_DELETE>(m_displays);
				m_initDisplays = true;
			}
		}

		public static string Localizado(string field, string localizacion)
		{
			InitDisplays();
			try
			{
				return m_displays[field][localizacion];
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
		public bool Cumple(IInterpretacionDePersonalidadCondiciones condiciones)
		{
			if (!condiciones.vaginalProfundidadQueen.Contains(m_vaginalProfundidadQueen))
			{
				return false;
			}
			if (!condiciones.analProfundidadQueen.Contains(m_analProfundidadQueen))
			{
				return false;
			}
			if (!condiciones.oralProfundidadQueen.Contains(m_oralProfundidadQueen))
			{
				return false;
			}
			if (!condiciones.vaginalAnchuraQueen.Contains(m_vaginalAnchuraQueen))
			{
				return false;
			}
			if (!condiciones.analAnchuraQueen.Contains(m_analAnchuraQueen))
			{
				return false;
			}
			if (!condiciones.oralAnchuraQueen.Contains(m_oralAnchuraQueen))
			{
				return false;
			}
			if (!condiciones.vaginalConsent.Contains(m_vaginalConsent))
			{
				return false;
			}
			if (!condiciones.analConsent.Contains(m_analConsent))
			{
				return false;
			}
			if (!condiciones.oralConsent.Contains(m_oralConsent))
			{
				return false;
			}
			if (!condiciones.watchedConsent.Contains(m_watchedConsent))
			{
				return false;
			}
			if (!condiciones.watchedPrivatesConsent.Contains(m_watchedPrivatesConsent))
			{
				return false;
			}
			if (!condiciones.touchedConsent.Contains(m_touchedConsent))
			{
				return false;
			}
			if (!condiciones.touchedPrivatesConsent.Contains(m_touchedPrivatesConsent))
			{
				return false;
			}
			if (!condiciones.undressedConsent.Contains(m_undressedConsent))
			{
				return false;
			}
			if (!condiciones.undressedPrivatesConsent.Contains(m_undressedPrivatesConsent))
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

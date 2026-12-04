using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Assets._ReusableScripts.Textos;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dialogos
{
	[Serializable]
	public class DialogoInfo : IDialogoInfoTextMods, DiccionarioDeSinonimos.IMutable
	{
		[Serializable]
		public class Seccion
		{
			public enum Tipo
			{
				None,
				palabra,
				espacio,
				puntuacion,
				numero
			}

			[Flags]
			public enum Condicion
			{
				None = 0,
				last = 1,
				noLast = 2,
				US = 4,
				ES = 8,
				recibida = 0x10,
				dada = 0x20
			}

			[ReadOnlyUI]
			[SerializeField]
			protected char m_char;

			[ReadOnlyUI]
			[SerializeField]
			protected string m_original;

			[ReadOnlyUI]
			[SerializeField]
			protected bool m_primeraEsMayuscula;

			[ReadOnlyUI]
			[SerializeField]
			protected bool m_mutable;

			private bool? m_mutableDefinido;

			[ReadOnlyUI]
			[SerializeField]
			protected Tipo m_Tipo;

			[ReadOnlyUI]
			[SerializeField]
			protected Condicion m_condiciones;

			[SerializeField]
			protected StringBuilder m_builded;

			public virtual bool isPalabraEmpty
			{
				get
				{
					if (m_Tipo == Tipo.palabra)
					{
						return string.IsNullOrEmpty(m_original);
					}
					return false;
				}
			}

			public virtual int count => 1;

			public Condicion condiciones => m_condiciones;

			public Tipo tipo => m_Tipo;

			public string original => m_original;

			public Seccion(char c, Tipo tipo, Condicion condiciones)
			{
				m_condiciones = condiciones;
				m_char = c;
				m_Tipo = tipo;
			}

			public Seccion(List<char> cs, Tipo tipo, Condicion condiciones, bool mutable)
			{
				m_condiciones = condiciones;
				if (cs.Count == 0)
				{
					throw new InvalidOperationException();
				}
				m_builded = new StringBuilder();
				for (int i = 0; i < cs.Count; i++)
				{
					char c = cs[i];
					m_builded.Append(c);
					if (i == 0)
					{
						m_primeraEsMayuscula = char.IsUpper(c);
					}
				}
				m_Tipo = tipo;
				m_original = m_builded.ToString(0, m_builded.Length);
				m_mutable = mutable;
			}

			public virtual bool EsMutable(EsMutableString delegado)
			{
				if (delegado == null)
				{
					throw new ArgumentNullException("delegado", "delegado null reference.");
				}
				if (m_mutable && m_Tipo == Tipo.palabra)
				{
					if (!m_mutableDefinido.HasValue)
					{
						m_mutableDefinido = delegado(m_original);
					}
					return m_mutableDefinido.Value;
				}
				return false;
			}

			public void AppendToOriginal(StringBuilder str)
			{
				if (m_builded != null && m_original != null)
				{
					str.Append(m_builded);
				}
				else
				{
					str.Append(m_char);
				}
			}

			protected virtual bool EsExcluidaPorCondiciones(StringBuilder str, Seccion previous, Localizacion local, int cantidadDeSeccionesTotal, int myIndex, bool isLastItem, bool isLastPalabra, int direccion, bool isLastAntesDePunbtuacion, TryMutarStringHandlerConRestriccion mutador = null, RestriccionDeEdad? restriccion = null, Sexo? sexRestriction = null)
			{
				if (m_condiciones == Condicion.None)
				{
					return false;
				}
				int flags = (int)m_condiciones;
				if (isLastItem || isLastPalabra || isLastAntesDePunbtuacion)
				{
					if (flags.HasFlag(2))
					{
						return true;
					}
				}
				else if (flags.HasFlag(1))
				{
					return true;
				}
				if (flags.HasFlag(16) && direccion != 0)
				{
					return true;
				}
				if (flags.HasFlag(32) && direccion != 1)
				{
					return true;
				}
				if (flags.HasFlag(4) && local != Localizacion.US)
				{
					return true;
				}
				if (flags.HasFlag(8) && local != Localizacion.ES)
				{
					return true;
				}
				return false;
			}

			public virtual void AppendTo(StringBuilder str, Seccion previous, Localizacion local, int cantidadDeSeccionesTotal, int myIndex, bool isLastItem, bool isLastPalabra, int direccion, bool isLastAntesDePunbtuacion, TryMutarStringHandlerConRestriccion mutador = null, RestriccionDeEdad? restriccion = null, Sexo? sexRestriction = null)
			{
				if ((previous != null && previous.isPalabraEmpty && m_Tipo == Tipo.espacio) || EsExcluidaPorCondiciones(str, previous, local, cantidadDeSeccionesTotal, myIndex, isLastItem, isLastPalabra, direccion, isLastAntesDePunbtuacion, mutador, restriccion, sexRestriction))
				{
					return;
				}
				if (m_builded != null && m_original != null)
				{
					if (m_original.Equals("PlayerName", StringComparison.InvariantCultureIgnoreCase))
					{
						string value = CurrentMainCharacter<CurrentMainChar, MainChar>.current?.character?.apellido ?? CurrentMainCharacter<CurrentMainChar, MainChar>.current?.character?.nombre;
						if (!string.IsNullOrWhiteSpace(value))
						{
							str.Append(value);
						}
						return;
					}
					RestriccionDeEdad maskDeRestriccion = (restriccion.HasValue ? restriccion.Value : RestriccionDeEdad.None);
					Sexo sexRestriction2 = (sexRestriction.HasValue ? sexRestriction.Value : Sexo.noDefinido);
					if (m_mutable && m_Tipo == Tipo.palabra && mutador != null && mutador(m_original, m_primeraEsMayuscula, maskDeRestriccion, sexRestriction2, out var resultado) && resultado != null && resultado != m_original)
					{
						str.Append(resultado);
						return;
					}
					m_builded.Replace('-', ' ');
					str.Append(m_builded.ToString(0, m_builded.Length));
				}
				else
				{
					str.Append(m_char);
				}
			}
		}

		private const float minChance = 0.0001f;

		[SerializeField]
		[TextArea]
		private string text;

		private string m_textSeccionado;

		[Range(0.0001f, 100f)]
		public float chance = 50f;

		[NonSerialized]
		private bool m_isInit;

		[NonSerialized]
		private float m_normalizedChance;

		[NonSerialized]
		private int m_index;

		[NonSerialized]
		private float m_chanceRangeInferior;

		[NonSerialized]
		private string m_ownerName;

		[NonSerialized]
		private List<Seccion> m_secciones;

		private StringBuilder m_tempStringBuilder = new StringBuilder();

		[NonSerialized]
		[Obsolete("Solo las palabras pueden terner un estado de motable definido", true)]
		private bool? m_esMutable;

		public int cantidadDeCaracteres => text.Length;

		public string seccionado => m_textSeccionado;

		public int index => m_index;

		public float chanceRangeInferior => m_chanceRangeInferior;

		public float chanceRangeSuperior => m_chanceRangeInferior + m_normalizedChance;

		public bool isInit => m_isInit;

		public string ownerName => m_ownerName;

		string IDialogoInfoTextMods.text
		{
			get
			{
				return text;
			}
			set
			{
				text = value;
			}
		}

		public IReadOnlyList<Seccion> secciones => m_secciones;

		[Obsolete("Solo las palabras pueden terner un estado de motable definido", true)]
		bool DiccionarioDeSinonimos.IMutable.mutableInit => m_esMutable.HasValue;

		[Obsolete("Solo las palabras pueden terner un estado de motable definido", true)]
		bool DiccionarioDeSinonimos.IMutable.esMutable => m_esMutable == true;

		public T CloneNoInicializado<T>() where T : DialogoInfo, new()
		{
			T val = new T
			{
				text = text,
				chance = chance
			};
			OnCloneNoInicializado(val);
			return val;
		}

		public T CloneNoInicializado<T>(string ownerName) where T : DialogoInfo, new()
		{
			T val = new T
			{
				text = text,
				chance = chance,
				m_ownerName = ownerName
			};
			OnCloneNoInicializado(val);
			return val;
		}

		protected virtual void OnCloneNoInicializado<T>(T clonado) where T : DialogoInfo, new()
		{
		}

		public virtual void Init(string OwnerName, float provTotal, int index, IList<DialogoInfo> anteriores)
		{
			if (m_isInit)
			{
				throw new InvalidOperationException();
			}
			FixChance();
			if (provTotal <= 0f)
			{
				throw new InvalidOperationException();
			}
			m_index = index;
			m_normalizedChance = chance / provTotal;
			if (!string.IsNullOrWhiteSpace(OwnerName))
			{
				m_ownerName = OwnerName;
			}
			m_chanceRangeInferior = 0f;
			if (anteriores != null)
			{
				for (int i = 0; i < anteriores.Count; i++)
				{
					m_chanceRangeInferior += anteriores[i].m_normalizedChance;
				}
			}
			if (chanceRangeSuperior > 1f)
			{
				m_chanceRangeInferior = 1f - m_normalizedChance;
			}
			if (chanceRangeInferior >= 1f)
			{
				throw new InvalidOperationException();
			}
			m_secciones = ObtenerSerciones(text, InstanciarSeccion);
			m_textSeccionado = string.Empty;
			try
			{
				for (int j = 0; j < m_secciones.Count; j++)
				{
					m_secciones[j].AppendToOriginal(m_tempStringBuilder);
				}
				m_textSeccionado = m_tempStringBuilder.ToString(0, m_tempStringBuilder.Length);
			}
			finally
			{
				m_tempStringBuilder.Length = 0;
			}
			m_isInit = true;
		}

		public void FixChance()
		{
			if (chance < 0.0001f)
			{
				chance = 0.0001f;
			}
		}

		public void FixText()
		{
		}

		public bool EsMutable(EsMutableString delegado)
		{
			if (delegado == null)
			{
				throw new ArgumentNullException("delegado", "delegado null reference.");
			}
			for (int i = 0; i < m_secciones.Count; i++)
			{
				if (m_secciones[i].EsMutable(delegado))
				{
					return true;
				}
			}
			return false;
		}

		[Obsolete("Solo las palabras pueden terner un estado de motable definido", true)]
		void DiccionarioDeSinonimos.IMutable.InitMutable(EsMutableString delegado)
		{
			if (delegado == null)
			{
				throw new ArgumentNullException("delegado", "delegado null reference.");
			}
			for (int i = 0; i < m_secciones.Count; i++)
			{
				if (m_secciones[i].EsMutable(delegado))
				{
					m_esMutable = true;
					return;
				}
			}
			m_esMutable = false;
		}

		public string Mutado(TryMutarStringHandlerConRestriccion mutador, Localizacion local, RestriccionDeEdad restriccion, int direccion, Sexo sexRestriction)
		{
			if (mutador == null)
			{
				throw new ArgumentNullException("mutador", "mutador null reference.");
			}
			try
			{
				Seccion seccion = null;
				Seccion seccion2 = null;
				Seccion seccion3 = m_secciones.LastOrDefault((Seccion x) => x.tipo == Seccion.Tipo.palabra);
				int num = 0;
				for (int num2 = 0; num2 < m_secciones.Count; num2++)
				{
					num += m_secciones[num2].count;
				}
				for (int num3 = 0; num3 < m_secciones.Count; num3++)
				{
					seccion = ((num3 <= 0) ? null : m_secciones[num3 - 1]);
					seccion2 = (num3.IsLastIndex(m_secciones.Count) ? null : m_secciones[num3 + 1]);
					Seccion seccion4 = m_secciones[num3];
					seccion4.AppendTo(m_tempStringBuilder, seccion, local, num, num3, num3 == m_secciones.Count - 1, seccion3 == seccion4, direccion, (seccion2?.tipo ?? Seccion.Tipo.None) == Seccion.Tipo.puntuacion, mutador, restriccion, sexRestriction);
				}
				return m_tempStringBuilder.ToString(0, m_tempStringBuilder.Length);
			}
			finally
			{
				m_tempStringBuilder.Length = 0;
			}
		}

		public string NoMutado(int direccion, Localizacion local)
		{
			try
			{
				Seccion seccion = null;
				Seccion seccion2 = null;
				Seccion seccion3 = m_secciones.LastOrDefault((Seccion x) => x.tipo == Seccion.Tipo.palabra);
				int num = 0;
				for (int num2 = 0; num2 < m_secciones.Count; num2++)
				{
					num += m_secciones[num2].count;
				}
				for (int num3 = 0; num3 < m_secciones.Count; num3++)
				{
					seccion = ((num3 <= 0) ? null : m_secciones[num3 - 1]);
					seccion2 = (num3.IsLastIndex(m_secciones.Count) ? null : m_secciones[num3 + 1]);
					Seccion seccion4 = m_secciones[num3];
					seccion4.AppendTo(m_tempStringBuilder, seccion, local, num, num3, num3 == m_secciones.Count - 1, seccion3 == seccion4, direccion, (seccion2?.tipo ?? Seccion.Tipo.None) == Seccion.Tipo.puntuacion);
				}
				return m_tempStringBuilder.ToString(0, m_tempStringBuilder.Length);
			}
			finally
			{
				m_tempStringBuilder.Length = 0;
			}
		}

		public static List<Seccion> ObtenerSerciones(string text, Func<List<char>, Seccion.Tipo, Seccion.Condicion, bool, bool, Seccion> instanciador)
		{
			List<Seccion> list = new List<Seccion>();
			List<char> list2 = new List<char>();
			List<char> list3 = new List<char>();
			bool mutable = true;
			bool generic = false;
			bool esNumero = false;
			bool esPalabra = false;
			bool flag = false;
			Seccion.Condicion condiciones = Seccion.Condicion.None;
			foreach (char c in text)
			{
				if (flag)
				{
					if (c == ']')
					{
						flag = false;
						ProcesarCondiciones(list3, ref condiciones);
						list3.Clear();
					}
					else
					{
						list3.Add(c);
					}
					continue;
				}
				if (char.IsWhiteSpace(c))
				{
					ProcesarAcumulados(list, list2, ref condiciones, ref mutable, ref esNumero, ref esPalabra, ref generic, instanciador);
					list.Add(new Seccion(c, Seccion.Tipo.espacio, condiciones));
					continue;
				}
				switch (c)
				{
				case '[':
					ProcesarAcumulados(list, list2, ref condiciones, ref mutable, ref esNumero, ref esPalabra, ref generic, instanciador);
					flag = true;
					continue;
				case '}':
					ProcesarAcumulados(list, list2, ref condiciones, ref mutable, ref esNumero, ref esPalabra, ref generic, instanciador);
					continue;
				}
				if (generic)
				{
					esPalabra = true;
					list2.Add(c);
					continue;
				}
				switch (c)
				{
				case '{':
					ProcesarAcumulados(list, list2, ref condiciones, ref mutable, ref esNumero, ref esPalabra, ref generic, instanciador);
					generic = true;
					continue;
				case '*':
					ProcesarAcumulados(list, list2, ref condiciones, ref mutable, ref esNumero, ref esPalabra, ref generic, instanciador);
					mutable = false;
					continue;
				default:
					if (!char.IsPunctuation(c))
					{
						break;
					}
					ProcesarAcumulados(list, list2, ref condiciones, ref mutable, ref esNumero, ref esPalabra, ref generic, instanciador);
					list.Add(new Seccion(c, Seccion.Tipo.puntuacion, condiciones));
					continue;
				case '-':
					break;
				}
				if (char.IsDigit(c))
				{
					if (esPalabra)
					{
						ProcesarAcumulados(list, list2, ref condiciones, ref mutable, ref esNumero, ref esPalabra, ref generic, instanciador);
					}
					esNumero = true;
					list2.Add(c);
				}
				else if (c == '-' || char.IsLetter(c))
				{
					if (esNumero)
					{
						ProcesarAcumulados(list, list2, ref condiciones, ref mutable, ref esNumero, ref esPalabra, ref generic, instanciador);
					}
					esPalabra = true;
					list2.Add(c);
				}
			}
			ProcesarAcumulados(list, list2, ref condiciones, ref mutable, ref esNumero, ref esPalabra, ref generic, instanciador);
			Seccion seccion = ((list.Count > 0) ? list.Last() : null);
			while (seccion != null && seccion.tipo == Seccion.Tipo.espacio)
			{
				list.Remove(seccion);
				seccion = ((list.Count > 0) ? list.Last() : null);
			}
			return list;
		}

		public static void ProcesarCondiciones(List<char> condicionesChras, ref Seccion.Condicion condiciones)
		{
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < condicionesChras.Count; i++)
			{
				stringBuilder.Append(condicionesChras[i]);
			}
			string[] array = stringBuilder.ToString().Split(',');
			for (int j = 0; j < array.Length; j++)
			{
				if (Enum.TryParse<Seccion.Condicion>(array[j], out var result))
				{
					condiciones |= result;
				}
			}
		}

		public static void ProcesarAcumulados(List<Seccion> r, List<char> acumulados, ref Seccion.Condicion condiciones, ref bool mutable, ref bool esNumero, ref bool esPalabra, ref bool generic, Func<List<char>, Seccion.Tipo, Seccion.Condicion, bool, bool, Seccion> instanciador)
		{
			if (acumulados.Count == 0)
			{
				return;
			}
			try
			{
				if (esNumero == esPalabra)
				{
					throw new InvalidOperationException();
				}
				Seccion.Tipo tipo = Seccion.Tipo.None;
				if (esNumero)
				{
					tipo = Seccion.Tipo.numero;
				}
				if (esPalabra)
				{
					tipo = Seccion.Tipo.palabra;
				}
				if (tipo == Seccion.Tipo.None)
				{
					throw new InvalidOperationException();
				}
				Seccion item = instanciador(acumulados, tipo, condiciones, mutable, generic);
				r.Add(item);
			}
			finally
			{
				condiciones = Seccion.Condicion.None;
				esPalabra = false;
				esNumero = false;
				acumulados.Clear();
				mutable = true;
				generic = false;
			}
		}

		protected virtual Seccion InstanciarSeccion(List<char> acumulados, Seccion.Tipo tipo, Seccion.Condicion condiciones, bool mutable, bool generico)
		{
			return new Seccion(acumulados, tipo, condiciones, mutable);
		}
	}
}

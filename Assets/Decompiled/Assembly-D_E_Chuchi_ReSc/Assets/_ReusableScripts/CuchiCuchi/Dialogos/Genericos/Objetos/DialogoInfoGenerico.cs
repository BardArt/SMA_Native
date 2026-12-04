using System;
using System.Collections.Generic;
using System.Text;
using Assets._ReusableScripts.Textos;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dialogos.Genericos.Objetos
{
	[Serializable]
	public class DialogoInfoGenerico : DialogoInfo
	{
		[Serializable]
		public sealed class SeccionGenerica : Seccion
		{
			[ReadOnlyUI]
			[SerializeField]
			private TipoDePalabraGenerica m_tipoGenerico;

			[ReadOnlyUI]
			[SerializeField]
			private Localizacion m_paraLocal;

			[ReadOnlyUI]
			[SerializeField]
			private int m_paraPositivoONegativo;

			[ReadOnlyUI]
			[SerializeField]
			private List<DialogoInfo> m_nested = new List<DialogoInfo>();

			public override int count => m_nested.Count;

			public TipoDePalabraGenerica tipoGenerico => m_tipoGenerico;

			public Localizacion paraLocal => m_paraLocal;

			public override bool isPalabraEmpty
			{
				get
				{
					if (m_nested == null)
					{
						return true;
					}
					for (int i = 0; i < m_nested.Count; i++)
					{
						DialogoInfo dialogoInfo = m_nested[i];
						if (dialogoInfo == null)
						{
							continue;
						}
						for (int j = 0; j < dialogoInfo.secciones.Count; j++)
						{
							if (!dialogoInfo.secciones[j].isPalabraEmpty)
							{
								return false;
							}
						}
					}
					return true;
				}
			}

			public SeccionGenerica(List<char> cs, Tipo tipo, Condicion condiciones, bool mutable)
				: base(cs, tipo, condiciones, mutable)
			{
				string[] array = m_original.Split('=');
				if (array.Length == 1)
				{
					InitTipoDePalabra(m_original);
					m_paraLocal = (Localizacion)(-1);
					return;
				}
				InitLocal(array[0]);
				InitTipoDePalabra(array[1]);
				if (array.Length > 2)
				{
					InitPositivoONegatico(array[2]);
				}
			}

			private void InitTipoDePalabra(string enumString)
			{
				if (!Enum.TryParse<TipoDePalabraGenerica>(enumString, out m_tipoGenerico))
				{
					Debug.LogError("No se puedo obtener TipoDePalabraGenerica de texto " + m_original);
					m_tipoGenerico = TipoDePalabraGenerica.None;
				}
			}

			private void InitLocal(string enumString)
			{
				if (!Enum.TryParse<Localizacion>(enumString, out m_paraLocal))
				{
					Debug.LogError("No se puedo obtener Localizacion de texto " + m_original);
					m_paraLocal = Localizacion.None;
				}
			}

			private void InitPositivoONegatico(string enumString)
			{
				if (string.Equals(enumString, "N", StringComparison.InvariantCultureIgnoreCase))
				{
					m_paraPositivoONegativo = 1;
				}
				else if (string.Equals(enumString, "P", StringComparison.InvariantCultureIgnoreCase))
				{
					m_paraPositivoONegativo = 2;
				}
			}

			public bool EsParaLocal(Localizacion localizacion)
			{
				return ((int)m_paraLocal).IsAnyFlagSet((int)localizacion);
			}

			public bool EsParanNegativoOPositivo(bool esNegativo)
			{
				if (m_paraPositivoONegativo == 0)
				{
					return true;
				}
				if (esNegativo)
				{
					return m_paraPositivoONegativo == 1;
				}
				if (!esNegativo)
				{
					return m_paraPositivoONegativo == 2;
				}
				throw new ArgumentOutOfRangeException();
			}

			[Obsolete("", true)]
			public void ActualizarConString(string palabra)
			{
				if (palabra == null)
				{
					throw new InvalidOperationException();
				}
				if (m_builded == null)
				{
					m_builded = new StringBuilder();
				}
				m_builded.Length = 0;
				m_builded.Append(palabra);
				m_original = m_builded.ToString(0, m_builded.Length);
			}

			public void Actualizar(DialogoInfo nested)
			{
				m_nested.Clear();
				if (nested != null && !nested.isInit)
				{
					throw new InvalidOperationException("nested DialogoInfo no esta init");
				}
				if (nested != null)
				{
					m_nested.Add(nested);
				}
			}

			public void ActualizarMany(DialogoInfo a, DialogoInfo b)
			{
				m_nested.Clear();
				if (a != null && !a.isInit)
				{
					throw new InvalidOperationException("nested DialogoInfo no esta init");
				}
				if (b != null && !b.isInit)
				{
					throw new InvalidOperationException("nested DialogoInfo no esta init");
				}
				if (a != null)
				{
					m_nested.Add(a);
				}
				if (a != null)
				{
					m_nested.Add(b);
				}
			}

			public void ActualizarMany(IList<DialogoInfo> nesteds)
			{
				m_nested.Clear();
				for (int i = 0; i < nesteds.Count; i++)
				{
					DialogoInfo dialogoInfo = nesteds[i];
					if (dialogoInfo != null && !dialogoInfo.isInit)
					{
						throw new InvalidOperationException("nested DialogoInfo no esta init");
					}
					if (dialogoInfo != null)
					{
						m_nested.Add(dialogoInfo);
					}
				}
			}

			public override bool EsMutable(EsMutableString delegado)
			{
				if (m_nested.Count == 0 || !m_mutable)
				{
					return false;
				}
				if (delegado == null)
				{
					throw new ArgumentNullException("delegado", "delegado null reference.");
				}
				for (int i = 0; i < m_nested.Count; i++)
				{
					DialogoInfo dialogoInfo = m_nested[i];
					if (dialogoInfo == null)
					{
						continue;
					}
					for (int j = 0; j < dialogoInfo.secciones.Count; j++)
					{
						if (dialogoInfo.secciones[j].EsMutable(delegado))
						{
							return true;
						}
					}
				}
				return false;
			}

			public override void AppendTo(StringBuilder str, Seccion previous, Localizacion local, int cantidadDeSeccionesTotal, int myIndex, bool isLastItem, bool isLastPalabra, int direccion, bool isLastAntesDePuntuacion, TryMutarStringHandlerConRestriccion mutador = null, RestriccionDeEdad? restriccion = null, Sexo? sexRestriction = null)
			{
				if (m_nested.Count != 0 && !EsExcluidaPorCondiciones(str, previous, local, cantidadDeSeccionesTotal, myIndex, isLastItem, isLastPalabra, direccion, isLastAntesDePuntuacion, mutador, restriccion, sexRestriction))
				{
					Seccion previous2 = previous;
					int myIndex2 = myIndex;
					for (int i = 0; i < m_nested.Count; i++)
					{
						AppendTo(m_nested[i], str, local, ref previous2, cantidadDeSeccionesTotal, ref myIndex2, isLastPalabra, direccion, isLastAntesDePuntuacion, mutador, restriccion, sexRestriction);
					}
				}
			}

			private static void AppendTo(DialogoInfo nested, StringBuilder str, Localizacion local, ref Seccion previous, int cantidadDeSeccionesTotal, ref int myIndex, bool isLastPalabra, int direccion, bool isLastAntesDePuntuacion, TryMutarStringHandlerConRestriccion mutador = null, RestriccionDeEdad? restriccion = null, Sexo? sexRestriction = null)
			{
				if (nested != null)
				{
					for (int i = 0; i < nested.secciones.Count; i++)
					{
						myIndex += i;
						bool isLastItem = myIndex == cantidadDeSeccionesTotal - 1;
						nested.secciones[i].AppendTo(str, previous, local, cantidadDeSeccionesTotal, myIndex, isLastItem, isLastPalabra, direccion, isLastAntesDePuntuacion, mutador, restriccion, sexRestriction);
						previous = nested.secciones[i];
					}
				}
			}
		}

		private Dictionary<int, int> m_indexDeTipoDePalabraGenerica = new Dictionary<int, int>();

		protected override Seccion InstanciarSeccion(List<char> acumulados, Seccion.Tipo tipo, Seccion.Condicion condiciones, bool mutable, bool generico)
		{
			if (!generico)
			{
				return base.InstanciarSeccion(acumulados, tipo, condiciones, mutable, generico);
			}
			return new SeccionGenerica(acumulados, tipo, condiciones, mutable);
		}

		public override void Init(string OwnerName, float provTotal, int index, IList<DialogoInfo> anteriores)
		{
			base.Init(OwnerName, provTotal, index, anteriores);
			for (int i = 0; i < base.secciones.Count; i++)
			{
				if (base.secciones[i] is SeccionGenerica seccionGenerica)
				{
					if (m_indexDeTipoDePalabraGenerica.ContainsKey((int)seccionGenerica.tipoGenerico))
					{
						m_indexDeTipoDePalabraGenerica[(int)seccionGenerica.tipoGenerico] = i;
					}
					else
					{
						m_indexDeTipoDePalabraGenerica.Add((int)seccionGenerica.tipoGenerico, i);
					}
				}
			}
		}

		public int LastIndexOf(TipoDePalabraGenerica tipoDePalabraGenerica)
		{
			return m_indexDeTipoDePalabraGenerica[(int)tipoDePalabraGenerica];
		}

		public bool Contiene(TipoDePalabraGenerica tipoDePalabraGenerica)
		{
			return m_indexDeTipoDePalabraGenerica.ContainsKey((int)tipoDePalabraGenerica);
		}

		public bool ContieneEnOrden(TipoDePalabraGenerica a, TipoDePalabraGenerica b, TipoDePalabraGenerica c, bool advertirRepedidos)
		{
			int num = -1;
			int num2 = -1;
			int num3 = -1;
			int num4 = 0;
			int num5 = 0;
			int num6 = 0;
			for (int i = 0; i < base.secciones.Count; i++)
			{
				if (!(base.secciones[i] is SeccionGenerica { tipoGenerico: not TipoDePalabraGenerica.None } seccionGenerica))
				{
					continue;
				}
				if (a == seccionGenerica.tipoGenerico)
				{
					num4++;
					if (num < 0)
					{
						num = i;
					}
				}
				if (b == seccionGenerica.tipoGenerico)
				{
					num5++;
					if (num2 < 0)
					{
						num2 = i;
					}
				}
				if (c == seccionGenerica.tipoGenerico)
				{
					num6++;
					if (num3 < 0)
					{
						num3 = i;
					}
				}
			}
			if (num < 0 || num2 < 0 || num3 < 0)
			{
				return false;
			}
			if (num < num2)
			{
				return num2 < num3;
			}
			return false;
		}

		public bool ContieneEnOrdenLast(TipoDePalabraGenerica a, TipoDePalabraGenerica b, TipoDePalabraGenerica c)
		{
			int num = -1;
			int num2 = -1;
			int num3 = -1;
			for (int i = 0; i < base.secciones.Count; i++)
			{
				if (base.secciones[i] is SeccionGenerica { tipoGenerico: not TipoDePalabraGenerica.None } seccionGenerica)
				{
					if (a == seccionGenerica.tipoGenerico)
					{
						num = i;
					}
					if (b == seccionGenerica.tipoGenerico)
					{
						num2 = i;
					}
					if (c == seccionGenerica.tipoGenerico)
					{
						num3 = i;
					}
				}
			}
			if (num < 0 || num2 < 0 || num3 < 0)
			{
				return false;
			}
			if (num < num2)
			{
				return num2 < num3;
			}
			return false;
		}

		public bool ContieneEnOrden(TipoDePalabraGenerica a, TipoDePalabraGenerica b)
		{
			int num = -1;
			int num2 = -1;
			for (int i = 0; i < base.secciones.Count; i++)
			{
				if (base.secciones[i] is SeccionGenerica { tipoGenerico: not TipoDePalabraGenerica.None } seccionGenerica)
				{
					if (num < 0 && a == seccionGenerica.tipoGenerico)
					{
						num = i;
					}
					if (num2 < 0 && b == seccionGenerica.tipoGenerico)
					{
						num2 = i;
					}
				}
			}
			if (num < 0 || num2 < 0)
			{
				return false;
			}
			return num < num2;
		}

		public SeccionGenerica TryGetLastSeccion(TipoDePalabraGenerica tipoDePalabraGenerica)
		{
			if (!Contiene(tipoDePalabraGenerica, out var num))
			{
				return null;
			}
			return base.secciones[num] as SeccionGenerica;
		}

		public bool ContieneRefIndex(TipoDePalabraGenerica tipoDePalabraGenerica, ref int index)
		{
			if (m_indexDeTipoDePalabraGenerica.ContainsKey((int)tipoDePalabraGenerica))
			{
				index = LastIndexOf(tipoDePalabraGenerica);
				return true;
			}
			return false;
		}

		public bool Contiene(TipoDePalabraGenerica tipoDePalabraGenerica, out int index)
		{
			index = -1;
			if (m_indexDeTipoDePalabraGenerica.ContainsKey((int)tipoDePalabraGenerica))
			{
				index = LastIndexOf(tipoDePalabraGenerica);
				return true;
			}
			return false;
		}

		public bool ContieneTodas(IList<TipoDePalabraGenerica> tiposDePalabrasGenerica)
		{
			bool result = true;
			for (int i = 0; i < tiposDePalabrasGenerica.Count; i++)
			{
				if (!Contiene(tiposDePalabrasGenerica[i]))
				{
					result = false;
					break;
				}
			}
			return result;
		}

		public bool ContieneAlguna(IList<TipoDePalabraGenerica> tiposDePalabrasGenerica)
		{
			for (int i = 0; i < tiposDePalabrasGenerica.Count; i++)
			{
				if (Contiene(tiposDePalabrasGenerica[i]))
				{
					return true;
				}
			}
			return false;
		}
	}
}

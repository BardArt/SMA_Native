using System;
using System.Collections.Generic;
using System.Text;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Controllers.Discursos.LipSync
{
	[Serializable]
	public class TextoPronunciable : IClearable
	{
		[Serializable]
		public class Palabra : IClearable
		{
			[SerializeField]
			private List<SilabaPronunciableEnTiempo> m_silabas = new List<SilabaPronunciableEnTiempo>();

			public string texto
			{
				get
				{
					string text = string.Empty;
					foreach (SilabaPronunciableEnTiempo silaba in m_silabas)
					{
						foreach (Casilla item in silaba.silabaPronunciable.silaba)
						{
							foreach (CasillaDeCharacters item2 in item)
							{
								char c = item2.@char;
								int largo = item2.largo;
								for (int i = 0; i < largo; i++)
								{
									text += c;
								}
							}
						}
					}
					return text;
				}
			}

			public IReadOnlyList<SilabaPronunciableEnTiempo> silabas => m_silabas;

			public float ObtenerDuracion()
			{
				float num = 0f;
				for (int i = 0; i < m_silabas.Count; i++)
				{
					num += m_silabas[i].duration;
				}
				return num;
			}

			public void ObtenerTexto(StringBuilder result)
			{
				for (int i = 0; i < m_silabas.Count; i++)
				{
					foreach (Casilla item in m_silabas[i].silabaPronunciable.silaba)
					{
						foreach (CasillaDeCharacters item2 in item)
						{
							char value = item2.@char;
							int largo = item2.largo;
							for (int j = 0; j < largo; j++)
							{
								result.Append(value);
							}
						}
					}
				}
			}

			public void ObtenerTextoAlterado(StringBuilder result, CharacterEstadoDeBoca usoDeBoca)
			{
				if (usoDeBoca == CharacterEstadoDeBoca.None)
				{
					ObtenerTexto(result);
					return;
				}
				for (int i = 0; i < m_silabas.Count; i++)
				{
					foreach (Casilla item in m_silabas[i].silabaPronunciable.silaba)
					{
						foreach (CasillaDeCharacters item2 in item)
						{
							char value;
							switch (item2.tipo)
							{
							case TipoDeCharacter.espacio:
							case TipoDeCharacter.coma:
							case TipoDeCharacter.punto:
							case TipoDeCharacter.dosPuntos:
							case TipoDeCharacter.puntoYComa:
							case TipoDeCharacter.simbolo:
								value = item2.@char;
								break;
							case TipoDeCharacter.consonante:
								value = ObtenerConsonanteDeCasilla(item2, usoDeBoca);
								break;
							case TipoDeCharacter.vocal:
								value = ObtenerVocalDeCasilla(item2, usoDeBoca);
								break;
							default:
								throw new ArgumentOutOfRangeException(item2.tipo.ToString());
							}
							int largo = item2.largo;
							for (int j = 0; j < largo; j++)
							{
								result.Append(value);
							}
						}
					}
				}
			}

			private char ObtenerVocalDeCasilla(CasillaDeCharacters casillaDeCharacters, CharacterEstadoDeBoca usoDeBoca)
			{
				switch (usoDeBoca)
				{
				case CharacterEstadoDeBoca.None:
					return casillaDeCharacters.@char;
				case CharacterEstadoDeBoca.sellada:
					return 'M';
				case CharacterEstadoDeBoca.abiertaSinEnergia:
					switch (casillaDeCharacters.upper)
					{
					case 'O':
					case 'U':
						return 'a';
					case 'I':
						return 'e';
					default:
						return casillaDeCharacters.@char;
					}
				case CharacterEstadoDeBoca.abierta:
					switch (casillaDeCharacters.upper)
					{
					case 'I':
					case 'O':
					case 'U':
						return 'a';
					default:
						return casillaDeCharacters.lower.Value;
					}
				default:
					throw new ArgumentOutOfRangeException(usoDeBoca.ToString());
				}
			}

			private char ObtenerConsonanteDeCasilla(CasillaDeCharacters casillaDeCharacters, CharacterEstadoDeBoca usoDeBoca)
			{
				switch (usoDeBoca)
				{
				case CharacterEstadoDeBoca.None:
					return casillaDeCharacters.@char;
				case CharacterEstadoDeBoca.sellada:
					return 'm';
				case CharacterEstadoDeBoca.abiertaSinEnergia:
					if (!(UnityEngine.Random.value > 0.85f))
					{
						return 'h';
					}
					return ' ';
				case CharacterEstadoDeBoca.abierta:
					switch (casillaDeCharacters.upper)
					{
					case 'G':
					case 'H':
					case 'J':
					case 'K':
					case 'Q':
						return casillaDeCharacters.lower.Value;
					default:
						switch (Singleton<ConfiguracionGeneralDeIdioma>.instance.idioma.id)
						{
						case Localizacion.US:
							if (!(UnityEngine.Random.value > 0.75f))
							{
								return 'a';
							}
							return 'h';
						case Localizacion.ES:
							if (!(UnityEngine.Random.value > 0.75f))
							{
								return 'a';
							}
							return 'j';
						default:
							throw new ArgumentOutOfRangeException(Singleton<ConfiguracionGeneralDeIdioma>.instance.idioma.id.ToString());
						}
					}
				default:
					throw new ArgumentOutOfRangeException(usoDeBoca.ToString());
				}
			}

			public void Add(SilabaPronunciableEnTiempo silaba)
			{
				m_silabas.Add(silaba);
			}

			public void AddRange(IEnumerable<SilabaPronunciableEnTiempo> silabas)
			{
				m_silabas.AddRange(silabas);
			}

			public void Clear()
			{
				m_silabas.Clear();
			}
		}

		[SerializeField]
		[ReadOnlyUI]
		private bool m_initiated;

		private SimplePoolDeClearables<Palabra> m_poolDePalabras;

		[SerializeField]
		private List<SilabaPronunciableEnTiempo> m_casillasDebug;

		[SerializeField]
		private List<Palabra> m_listaDePalabras = new List<Palabra>();

		public Queue<(SilabaPronunciableEnTiempo, Palabra)> queue;

		public float duracionTotal;

		private StringBuilder m_StringBuilder = new StringBuilder();

		public IReadOnlyList<Palabra> palabras => m_listaDePalabras;

		private static void CheckCurrentPalabra(ref Palabra currentPlabra, SimplePoolDeClearables<Palabra> pool)
		{
			if (currentPlabra == null)
			{
				currentPlabra = pool.GetItem();
			}
		}

		private static void AcumularSilaba(ref Palabra currentPlabra, SilabaPronunciableEnTiempo silaba)
		{
			currentPlabra.Add(silaba);
		}

		private static Palabra FinalizarPalabra(ref Palabra currentPlabra, IList<Palabra> target)
		{
			if (currentPlabra == null)
			{
				throw new ArgumentNullException("currentPlabra", "currentPlabra null reference.");
			}
			if (currentPlabra.silabas.Count > 0)
			{
				target.Add(currentPlabra);
				Palabra result = currentPlabra;
				currentPlabra = null;
				return result;
			}
			return null;
		}

		[Obsolete]
		private static void VaciarSilabasAcumuladas(ref Palabra currentPlabra, List<SilabaPronunciableEnTiempo> acumuladas, List<Palabra> target, SimplePoolDeClearables<Palabra> pool)
		{
			if (acumuladas.Count != 0)
			{
				Palabra item = pool.GetItem();
				item.AddRange(acumuladas);
				target.Add(item);
				acumuladas.Clear();
				currentPlabra = item;
			}
		}

		public void Init(List<SilabaPronunciable> silabas)
		{
			if (m_initiated)
			{
				throw new InvalidOperationException();
			}
			duracionTotal = 0f;
			queue = new Queue<(SilabaPronunciableEnTiempo, Palabra)>(silabas.Count);
			m_poolDePalabras = new SimplePoolDeClearables<Palabra>();
			Palabra currentPlabra = null;
			for (int i = 0; i < silabas.Count; i++)
			{
				SilabaPronunciable silabaPronunciable = silabas[i];
				float duration = silabaPronunciable.duration;
				SilabaPronunciableEnTiempo silabaPronunciableEnTiempo = new SilabaPronunciableEnTiempo(silabaPronunciable, duracionTotal);
				CheckCurrentPalabra(ref currentPlabra, m_poolDePalabras);
				Palabra palabra;
				switch (silabaPronunciable.silaba.tipo)
				{
				case TipoDeSilaba.simbolo:
				case TipoDeSilaba.espacio:
					palabra = FinalizarPalabra(ref currentPlabra, m_listaDePalabras);
					CheckCurrentPalabra(ref currentPlabra, m_poolDePalabras);
					AcumularSilaba(ref currentPlabra, silabaPronunciableEnTiempo);
					palabra = FinalizarPalabra(ref currentPlabra, m_listaDePalabras);
					break;
				case TipoDeSilaba.unaVocal:
				case TipoDeSilaba.unaConsonante:
				case TipoDeSilaba.consonanteCompuesta:
				case TipoDeSilaba.unaConsonanteConUnaVocal:
				case TipoDeSilaba.consonanteCompuestaConUnaVocal:
				case TipoDeSilaba.unaVocalConUnaConsonante:
				case TipoDeSilaba.unaVocalConConsonanteCompuesta:
					AcumularSilaba(ref currentPlabra, silabaPronunciableEnTiempo);
					palabra = currentPlabra;
					if (silabas.Count - 1 == i)
					{
						palabra = FinalizarPalabra(ref currentPlabra, m_listaDePalabras);
					}
					break;
				default:
					throw new ArgumentOutOfRangeException(silabaPronunciable.silaba.tipo.ToString());
				}
				if (palabra == null || palabra.silabas.Count == 0)
				{
					throw new ArgumentNullException("current", "current null reference.");
				}
				if (Application.isEditor)
				{
					if (m_casillasDebug == null)
					{
						m_casillasDebug = new List<SilabaPronunciableEnTiempo>(silabas.Count);
					}
					m_casillasDebug.Add(silabaPronunciableEnTiempo);
				}
				queue.Enqueue((silabaPronunciableEnTiempo, palabra));
				duracionTotal += duration;
			}
			if (m_listaDePalabras.Count == 0)
			{
				throw new InvalidOperationException();
			}
			m_initiated = true;
		}

		public void Clear()
		{
			m_casillasDebug?.Clear();
			queue?.Clear();
			duracionTotal = 0f;
			m_StringBuilder.Clear();
			for (int i = 0; i < m_listaDePalabras.Count; i++)
			{
				m_poolDePalabras.ReturnItem(m_listaDePalabras[i]);
			}
			m_listaDePalabras.Clear();
			m_initiated = false;
		}

		public void ObtenerTextoAlterado(StringBuilder result, CharacterEstadoDeBoca uso)
		{
			if (uso == CharacterEstadoDeBoca.None)
			{
				ObtenerTexto(result);
				return;
			}
			for (int i = 0; i < m_listaDePalabras.Count; i++)
			{
				m_listaDePalabras[i].ObtenerTextoAlterado(result, uso);
			}
		}

		private static bool SilabaEsLetras(ref Silaba silaba)
		{
			switch (silaba.tipo)
			{
			case TipoDeSilaba.simbolo:
				return false;
			case TipoDeSilaba.espacio:
				return false;
			case TipoDeSilaba.unaVocal:
			case TipoDeSilaba.unaConsonante:
			case TipoDeSilaba.consonanteCompuesta:
			case TipoDeSilaba.unaConsonanteConUnaVocal:
			case TipoDeSilaba.consonanteCompuestaConUnaVocal:
				return true;
			default:
				throw new ArgumentOutOfRangeException(silaba.tipo.ToString());
			}
		}

		public float TimepotranscurridoModABuscandoTime(float timepotranscurridoMod)
		{
			timepotranscurridoMod = Mathf.Clamp01(timepotranscurridoMod);
			return timepotranscurridoMod * duracionTotal;
		}

		public void ObtenerTexto(StringBuilder texto)
		{
			for (int i = 0; i < m_listaDePalabras.Count; i++)
			{
				m_listaDePalabras[i].ObtenerTexto(texto);
			}
		}

		public string ObtenerTexto()
		{
			try
			{
				for (int i = 0; i < m_listaDePalabras.Count; i++)
				{
					m_listaDePalabras[i].ObtenerTexto(m_StringBuilder);
				}
				return m_StringBuilder.ToString();
			}
			finally
			{
				m_StringBuilder.Clear();
			}
		}

		public string ObtenerPronunciacion(bool isDebug)
		{
			try
			{
				foreach (var item in queue)
				{
					foreach (CasillaPronunciable item2 in item.Item1.silabaPronunciable)
					{
						Casilla casilla = item2.casilla;
						foreach (CasillaDeCharacters item3 in casilla)
						{
							char value = item3.@char;
							int largo = item3.largo;
							for (int i = 0; i < largo; i++)
							{
								m_StringBuilder.Append(value);
							}
						}
						if (isDebug && item2.tipo != TipoDeCasillaPronunciable.None)
						{
							m_StringBuilder.Append('`');
							m_StringBuilder.Append(item2.duration.ToString("F1"));
							m_StringBuilder.Append('`');
						}
					}
					if (isDebug)
					{
						m_StringBuilder.Append('|');
					}
				}
				return m_StringBuilder.ToString();
			}
			finally
			{
				m_StringBuilder.Clear();
			}
		}

		public bool Dequeue(float timepotranscurridoMod, out Palabra palabra, out SilabaPronunciableEnTiempo silaba, out CasillaPronunciable casilla, out RangeValueV2 casillaRange, out bool PronunciandoSegunda, out CasillaPronunciable segundaCasilla, out RangeValueV2 segundoRange, out bool primeraEsVocal, out bool segundaEsVocal)
		{
			float num = TimepotranscurridoModABuscandoTime(timepotranscurridoMod);
			while (queue.Count > 0)
			{
				(SilabaPronunciableEnTiempo, Palabra) tuple = queue.Peek();
				SilabaPronunciableEnTiempo item = tuple.Item1;
				float tiempo = item.tiempo;
				float num2 = tiempo + item.duration;
				if (num >= num2)
				{
					queue.Dequeue();
					continue;
				}
				switch (item.silabaPronunciable.silaba.tipo)
				{
				case TipoDeSilaba.simbolo:
				case TipoDeSilaba.espacio:
					segundaEsVocal = (primeraEsVocal = false);
					break;
				case TipoDeSilaba.unaVocal:
					primeraEsVocal = true;
					segundaEsVocal = false;
					break;
				case TipoDeSilaba.unaConsonante:
				case TipoDeSilaba.consonanteCompuesta:
					primeraEsVocal = false;
					segundaEsVocal = false;
					break;
				case TipoDeSilaba.unaConsonanteConUnaVocal:
				case TipoDeSilaba.consonanteCompuestaConUnaVocal:
					primeraEsVocal = false;
					segundaEsVocal = true;
					break;
				case TipoDeSilaba.unaVocalConUnaConsonante:
				case TipoDeSilaba.unaVocalConConsonanteCompuesta:
					primeraEsVocal = true;
					segundaEsVocal = false;
					break;
				default:
					throw new ArgumentOutOfRangeException(item.silabaPronunciable.silaba.tipo.ToString());
				}
				switch (item.silabaPronunciable.silaba.tipo)
				{
				case TipoDeSilaba.simbolo:
				case TipoDeSilaba.espacio:
				case TipoDeSilaba.unaVocal:
				case TipoDeSilaba.unaConsonante:
				case TipoDeSilaba.consonanteCompuesta:
					palabra = tuple.Item2;
					silaba = item;
					casilla = silaba.silabaPronunciable.primera;
					casillaRange = new RangeValueV2(tiempo, num2);
					PronunciandoSegunda = false;
					segundaCasilla = default(CasillaPronunciable);
					segundoRange = default(RangeValueV2);
					return true;
				case TipoDeSilaba.unaConsonanteConUnaVocal:
				case TipoDeSilaba.consonanteCompuestaConUnaVocal:
				case TipoDeSilaba.unaVocalConUnaConsonante:
				case TipoDeSilaba.unaVocalConConsonanteCompuesta:
				{
					palabra = tuple.Item2;
					silaba = item;
					float num3 = item.tiempo + silaba.silabaPronunciable.primera.duration;
					casilla = silaba.silabaPronunciable.primera;
					casillaRange = new RangeValueV2(tiempo, num2);
					if (num > num3)
					{
						PronunciandoSegunda = true;
						segundaCasilla = silaba.silabaPronunciable.segunda;
						segundoRange = new RangeValueV2(num3, num2);
					}
					else
					{
						PronunciandoSegunda = false;
						segundaCasilla = default(CasillaPronunciable);
						segundoRange = default(RangeValueV2);
					}
					return true;
				}
				default:
					throw new ArgumentOutOfRangeException(item.silabaPronunciable.silaba.tipo.ToString());
				}
			}
			palabra = null;
			casilla = default(CasillaPronunciable);
			silaba = default(SilabaPronunciableEnTiempo);
			casillaRange = default(RangeValueV2);
			PronunciandoSegunda = false;
			segundaCasilla = default(CasillaPronunciable);
			segundoRange = default(RangeValueV2);
			segundaEsVocal = (primeraEsVocal = false);
			return false;
		}
	}
}

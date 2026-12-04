using System;
using System.Collections.Generic;
using System.Linq;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Controllers.Discursos.LipSync
{
	public static class DecoDeTexto
	{
		private static DecoDeCharacters m_decoDeCharacters;

		private static DecoDeCasilla m_DecoDeCasilla;

		private static List<Casilla> m_Casillas = new List<Casilla>();

		private static List<CasillaDeCharacters> m_CasillasDeUnSoloChar = new List<CasillaDeCharacters>();

		private static List<Silaba> m_Silabas = new List<Silaba>();

		private static List<SilabaPronunciable> m_SilabasPronunciables = new List<SilabaPronunciable>();

		private static List<CasillaDeCharacters> m_TempAcumulados = new List<CasillaDeCharacters>();

		private static List<Casilla> m_TempAcumulados2 = new List<Casilla>();

		public static DecoDeCharacters decoDeCharacters
		{
			get
			{
				if (m_decoDeCharacters == null)
				{
					m_decoDeCharacters = new DecoDeCharacters();
				}
				return m_decoDeCharacters;
			}
		}

		public static DecoDeCasilla decoDeCasilla
		{
			get
			{
				if (m_DecoDeCasilla == null)
				{
					m_DecoDeCasilla = new DecoDeCasilla();
				}
				return m_DecoDeCasilla;
			}
		}

		public static TextoPronunciable Decodificar(string texto, SimplePoolDeClearables<TextoPronunciable> pool)
		{
			try
			{
				if (string.IsNullOrEmpty(texto))
				{
					throw new InvalidOperationException(texto);
				}
				LoadCasillasUnChar(texto);
				LoadCasillas();
				LoadSilabas();
				LoadSilabasPronunciables();
				TextoPronunciable textoPronunciable;
				if (pool == null)
				{
					if (Application.isPlaying)
					{
						throw new NullReferenceException();
					}
					textoPronunciable = new TextoPronunciable();
				}
				else
				{
					textoPronunciable = pool.GetItem();
				}
				textoPronunciable.Init(m_SilabasPronunciables);
				return textoPronunciable;
			}
			catch (Exception exception)
			{
				Debug.LogWarning("Texto fallo: " + texto);
				Debug.LogException(exception);
				return null;
			}
			finally
			{
				m_TempAcumulados.Clear();
				m_TempAcumulados2.Clear();
				m_SilabasPronunciables.Clear();
				m_CasillasDeUnSoloChar.Clear();
				m_Casillas.Clear();
				m_Silabas.Clear();
			}
		}

		private static void LoadCasillas()
		{
			if (m_CasillasDeUnSoloChar.Count == 1)
			{
				m_Casillas.Add(new Casilla(m_CasillasDeUnSoloChar[0]));
				return;
			}
			for (int i = 0; i < m_CasillasDeUnSoloChar.Count; i++)
			{
				CasillaDeCharacters casillaDeCharacters = m_CasillasDeUnSoloChar[i];
				if (i == 0)
				{
					m_TempAcumulados.Add(casillaDeCharacters);
					continue;
				}
				CasillaDeCharacters casillaDeCharacters2 = m_CasillasDeUnSoloChar[i - 1];
				bool flag = m_CasillasDeUnSoloChar.Count - 1 == i;
				if (!flag)
				{
					if (casillaDeCharacters2.@char == casillaDeCharacters.@char)
					{
						throw new NotSupportedException();
					}
					if (AcumuladosCasillasPorLenguaje(m_TempAcumulados, casillaDeCharacters))
					{
						m_TempAcumulados.Add(casillaDeCharacters);
						continue;
					}
				}
				VaciarCasillasAcumulados();
				m_TempAcumulados.Add(casillaDeCharacters);
				if (flag)
				{
					VaciarCasillasAcumulados();
				}
			}
			if (m_TempAcumulados.Count <= 0)
			{
				return;
			}
			throw new InvalidOperationException();
		}

		private static void VaciarCasillasAcumulados()
		{
			try
			{
				if (m_TempAcumulados.Count == 0)
				{
					return;
				}
				Casilla item;
				if (m_TempAcumulados.Count == 1)
				{
					item = new Casilla(m_TempAcumulados[0]);
				}
				else
				{
					if (m_TempAcumulados.Count != 2)
					{
						throw new NotSupportedException();
					}
					item = new Casilla(m_TempAcumulados[0], m_TempAcumulados[1]);
				}
				m_Casillas.Add(item);
			}
			finally
			{
				m_TempAcumulados.Clear();
			}
		}

		private static void LoadCasillasUnChar(string texto)
		{
			CasillaDeCharacters casillaDeCharacters = default(CasillaDeCharacters);
			int index = -1;
			for (int i = 0; i < texto.Length; i++)
			{
				char c = texto[i];
				if (i > 0 && c == casillaDeCharacters.@char)
				{
					casillaDeCharacters = m_CasillasDeUnSoloChar[index];
					casillaDeCharacters.largo++;
					m_CasillasDeUnSoloChar[index] = casillaDeCharacters;
				}
				else
				{
					casillaDeCharacters = new CasillaDeCharacters(decoDeCharacters.Decodificar(c), c);
					index = m_CasillasDeUnSoloChar.Count;
					m_CasillasDeUnSoloChar.Add(casillaDeCharacters);
				}
			}
		}

		private static void LoadSilabasPronunciables()
		{
			for (int i = 0; i < m_Silabas.Count; i++)
			{
				m_SilabasPronunciables.Add(new SilabaPronunciable(m_Silabas[i], decoDeCasilla));
			}
		}

		private static void LoadSilabas()
		{
			if (m_Casillas.Count == 1)
			{
				Casilla casilla = m_Casillas[0];
				m_Silabas.Add(new Silaba(casilla));
				return;
			}
			for (int i = 0; i < m_Casillas.Count; i++)
			{
				Casilla casilla2 = m_Casillas[i];
				if (i == 0)
				{
					m_TempAcumulados2.Add(casilla2);
					continue;
				}
				_ = m_Casillas[i - 1];
				bool flag = m_Casillas.Count - 1 == i;
				if (AcumuladosSilabasPorLenguaje(m_TempAcumulados2, casilla2))
				{
					m_TempAcumulados2.Add(casilla2);
					if (flag)
					{
						VaciarSilabasAcumulados();
					}
					continue;
				}
				VaciarSilabasAcumulados();
				m_TempAcumulados2.Add(casilla2);
				if (flag)
				{
					VaciarSilabasAcumulados();
				}
			}
			if (m_TempAcumulados.Count <= 0)
			{
				return;
			}
			throw new InvalidOperationException();
		}

		private static void VaciarSilabasAcumulados()
		{
			try
			{
				if (m_TempAcumulados2.Count == 0)
				{
					return;
				}
				Silaba item;
				if (m_TempAcumulados2.Count == 1)
				{
					item = new Silaba(m_TempAcumulados2[0]);
				}
				else if (m_TempAcumulados2.Count == 2)
				{
					item = new Silaba(m_TempAcumulados2[0], m_TempAcumulados2[1]);
				}
				else if (m_TempAcumulados2.Count == 3)
				{
					item = new Silaba(m_TempAcumulados2[0], m_TempAcumulados2[1]);
				}
				else
				{
					item = new Silaba(m_TempAcumulados2[0], m_TempAcumulados2[1]);
					Debug.LogException(new NotSupportedException("mas de tres silabas acumuladas: " + string.Join("+", m_TempAcumulados2.Select((Casilla ac) => ac.ToString()))));
				}
				m_Silabas.Add(item);
			}
			finally
			{
				m_TempAcumulados2.Clear();
			}
		}

		private static bool AcumuladosCasillasPorLenguaje(List<CasillaDeCharacters> acumulados, CasillaDeCharacters current)
		{
			if (acumulados.Count > 0 && current.esLetra)
			{
				if (current.upper.Value == 'H')
				{
					CasillaDeCharacters casillaDeCharacters = acumulados[acumulados.Count - 1];
					if (casillaDeCharacters.esLetra)
					{
						if (casillaDeCharacters.upper.Value == 'T')
						{
							return true;
						}
						if (casillaDeCharacters.upper.Value == 'S')
						{
							return true;
						}
						if (casillaDeCharacters.upper.Value == 'C')
						{
							return true;
						}
						if (casillaDeCharacters.upper.Value == 'P')
						{
							return true;
						}
					}
				}
				if (current.upper.Value == 'C')
				{
					CasillaDeCharacters casillaDeCharacters2 = acumulados[acumulados.Count - 1];
					if (casillaDeCharacters2.esLetra && casillaDeCharacters2.upper.Value == 'K')
					{
						return true;
					}
				}
				if (Singleton<ConfiguracionGeneralDeIdioma>.instance.idioma.id == Localizacion.ES)
				{
					if (current.upper.Value == 'U')
					{
						CasillaDeCharacters casillaDeCharacters3 = acumulados[acumulados.Count - 1];
						if (casillaDeCharacters3.esLetra && casillaDeCharacters3.upper.Value == 'Q')
						{
							return true;
						}
					}
					if (current.upper.Value == 'U')
					{
						CasillaDeCharacters casillaDeCharacters4 = acumulados[acumulados.Count - 1];
						if (casillaDeCharacters4.esLetra && casillaDeCharacters4.upper.Value == 'Q')
						{
							return true;
						}
						if (casillaDeCharacters4.esLetra && casillaDeCharacters4.upper.Value == 'G')
						{
							return true;
						}
					}
				}
			}
			return false;
		}

		private static bool AcumuladosSilabasPorLenguaje(List<Casilla> acumulados, Casilla current)
		{
			if (acumulados.Count > 0 && current.tipo == TipoDeCasilla.simple)
			{
				if (current.primer.tipo == TipoDeCharacter.vocal)
				{
					Casilla casilla = acumulados[acumulados.Count - 1];
					if (casilla.tipo == TipoDeCasilla.consonanteCompuesta)
					{
						return true;
					}
					return casilla.primer.tipo == TipoDeCharacter.consonante;
				}
				if (current.primer.tipo == TipoDeCharacter.consonante)
				{
					switch (current.primer.upper.Value)
					{
					case 'Y':
					{
						Casilla casilla4 = acumulados[acumulados.Count - 1];
						if (casilla4.tipo == TipoDeCasilla.consonanteCompuesta)
						{
							return true;
						}
						return casilla4.primer.tipo == TipoDeCharacter.consonante;
					}
					case 'H':
					{
						Casilla casilla2 = acumulados[acumulados.Count - 1];
						if (casilla2.tipo == TipoDeCasilla.simple && casilla2.primer.tipo == TipoDeCharacter.vocal)
						{
							if (acumulados.Count <= 1)
							{
								return true;
							}
							Casilla casilla3 = acumulados[acumulados.Count - 2];
							if (casilla3.tipo == TipoDeCasilla.simple && casilla3.primer.tipo == TipoDeCharacter.vocal)
							{
								return true;
							}
						}
						return false;
					}
					default:
						return false;
					}
				}
			}
			return false;
		}
	}
}

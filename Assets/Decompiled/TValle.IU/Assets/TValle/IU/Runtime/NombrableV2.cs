using System;
using System.Collections.Generic;
using System.Linq;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using UnityEngine;

namespace Assets.TValle.IU.Runtime
{
	public class NombrableV2 : AplicableCustomMonobehaviour, INombrable
	{
		[Serializable]
		public class Item
		{
			[SerializeField]
			internal DisplayLocalizacion m_para;

			[SerializeField]
			private string m_text;

			[SerializeField]
			private bool m_esPlural;

			[SerializeField]
			private bool m_esFemenino;

			[NonSerialized]
			private string m_lower;

			[NonSerialized]
			private string m_firstUpper;

			[NonSerialized]
			private string m_upper;

			public DisplayLocalizacion para => m_para;

			public string original => m_text;

			public string lower
			{
				get
				{
					if (m_lower == null)
					{
						m_lower = m_text.Trim().ToLowerInvariant();
					}
					return m_lower;
				}
			}

			public string firstUpper
			{
				get
				{
					if (m_firstUpper == null)
					{
						m_firstUpper = m_text.FirstLetterToUpperCaseOthersToLowerNoOptimizado();
					}
					return m_firstUpper;
				}
			}

			public string upper
			{
				get
				{
					if (m_upper == null)
					{
						m_upper = m_text.Trim().ToUpperInvariant();
					}
					return m_upper;
				}
			}

			public bool esPlural => m_esPlural;

			public bool esFemenino => m_esFemenino;

			public string Obtener(NombrableResult resultado)
			{
				return resultado switch
				{
					NombrableResult.original => original, 
					NombrableResult.lower => lower, 
					NombrableResult.firstUpper => firstUpper, 
					NombrableResult.upper => upper, 
					_ => throw new ArgumentOutOfRangeException(resultado.ToString()), 
				};
			}
		}

		[Serializable]
		public class ItemArea
		{
			[SerializeField]
			internal DisplayLocalizacion m_para;

			[SerializeField]
			[TextArea]
			private string m_text;

			[SerializeField]
			private bool m_esPlural;

			[SerializeField]
			private bool m_esFemenino;

			[NonSerialized]
			private string m_lower;

			[NonSerialized]
			private string m_firstUpper;

			[NonSerialized]
			private string m_upper;

			public DisplayLocalizacion para => m_para;

			public string original => m_text;

			public string lower
			{
				get
				{
					if (m_lower == null)
					{
						m_lower = m_text.Trim().ToLowerInvariant();
					}
					return m_lower;
				}
			}

			public string firstUpper
			{
				get
				{
					if (m_firstUpper == null)
					{
						m_firstUpper = m_text.FirstLetterToUpperCaseOthersToLowerNoOptimizado();
					}
					return m_firstUpper;
				}
			}

			public string upper
			{
				get
				{
					if (m_upper == null)
					{
						m_upper = m_text.Trim().ToUpperInvariant();
					}
					return m_upper;
				}
			}

			public bool esPlural => m_esPlural;

			public bool esFemenino => m_esFemenino;

			public string Obtener(NombrableResult resultado)
			{
				return resultado switch
				{
					NombrableResult.original => original, 
					NombrableResult.lower => lower, 
					NombrableResult.firstUpper => firstUpper, 
					NombrableResult.upper => upper, 
					_ => throw new ArgumentOutOfRangeException(resultado.ToString()), 
				};
			}
		}

		[Serializable]
		public class Class : INombrableLocalizado, INombrable, INombrableLocalizadoSimple
		{
			[SerializeField]
			private List<Item> m_Localizados = new List<Item>();

			[NonSerialized]
			private DiccionaryEnum<DisplayLocalizacion, Item> m_iniciadoDicc;

			public bool esPlural => ObtenerDeCurrentLocalization()?.esPlural ?? false;

			public bool esFemenino => ObtenerDeCurrentLocalization()?.esFemenino ?? false;

			public string nombre => ObtenerDeCurrentLocalization().original;

			private void CheckInit()
			{
				if (m_iniciadoDicc != null)
				{
					return;
				}
				m_iniciadoDicc = new DiccionaryEnum<DisplayLocalizacion, Item>(m_Localizados.Count, (DisplayLocalizacion x) => (int)x);
				foreach (Item localizado in m_Localizados)
				{
					if (m_iniciadoDicc.ContainsKey(localizado.para))
					{
						Debug.LogError("Localizacion repetida");
					}
					else
					{
						m_iniciadoDicc.Add(localizado.para, localizado);
					}
				}
			}

			public Item ObtenerDeCurrentLocalization()
			{
				CheckInit();
				DisplayLocalizacion key = ((!Singleton<ConfiguracionGeneralDeIdioma>.IsInScene) ? DisplayLocalizacion.US : Singleton<ConfiguracionGeneralDeIdioma>.instance.idioma.displayId);
				if (!m_iniciadoDicc.TryGetValue(key, out var value))
				{
					return m_Localizados.FirstOrDefault();
				}
				return value;
			}

			public bool TryGetNombre(out string nombre)
			{
				CheckInit();
				DisplayLocalizacion key = ((!Singleton<ConfiguracionGeneralDeIdioma>.IsInScene) ? DisplayLocalizacion.US : Singleton<ConfiguracionGeneralDeIdioma>.instance.idioma.displayId);
				if (!m_iniciadoDicc.TryGetValue(key, out var value))
				{
					nombre = string.Empty;
					return false;
				}
				nombre = value.original;
				return true;
			}

			public string ObtenerNombreDeCurrentLocalization(NombrableResult resultado)
			{
				Item item = ObtenerDeCurrentLocalization();
				if (item == null)
				{
					return "NO NAME";
				}
				return item.Obtener(resultado);
			}

			public void UpdateName()
			{
			}

			public void AddMissingLocals()
			{
			}
		}

		[NonReorderable]
		[SerializeField]
		private List<Item> m_Localizados = new List<Item>();

		[NonSerialized]
		private DiccionaryEnum<DisplayLocalizacion, Item> m_iniciadoDicc;

		public bool esPlural => ObtenerDeCurrentLocalization()?.esPlural ?? false;

		public bool esFemenino => ObtenerDeCurrentLocalization()?.esFemenino ?? false;

		public string nombre => ObtenerDeCurrentLocalization().original;

		private void CheckInit()
		{
			if (m_iniciadoDicc != null)
			{
				return;
			}
			m_iniciadoDicc = new DiccionaryEnum<DisplayLocalizacion, Item>(m_Localizados.Count, (DisplayLocalizacion x) => (int)x);
			foreach (Item localizado in m_Localizados)
			{
				if (m_iniciadoDicc.ContainsKey(localizado.para))
				{
					Debug.LogError("Localizacion repetida", this);
				}
				else
				{
					m_iniciadoDicc.Add(localizado.para, localizado);
				}
			}
		}

		public bool TryGetNombre(out string nombre)
		{
			CheckInit();
			DisplayLocalizacion key = ((!Singleton<ConfiguracionGeneralDeIdioma>.IsInScene) ? DisplayLocalizacion.US : Singleton<ConfiguracionGeneralDeIdioma>.instance.idioma.displayId);
			if (!m_iniciadoDicc.TryGetValue(key, out var value))
			{
				nombre = string.Empty;
				return false;
			}
			nombre = value.original;
			return true;
		}

		public Item ObtenerDeCurrentLocalization()
		{
			CheckInit();
			DisplayLocalizacion key = ((!Singleton<ConfiguracionGeneralDeIdioma>.IsInScene) ? DisplayLocalizacion.US : Singleton<ConfiguracionGeneralDeIdioma>.instance.idioma.displayId);
			if (!m_iniciadoDicc.TryGetValue(key, out var value))
			{
				Debug.LogError("Local " + key.ToString() + " no se encuentra en diccionario de nombres");
				return m_Localizados.FirstOrDefault();
			}
			return value;
		}

		public string ObtenerNombreDeCurrentLocalization(NombrableResult resultado)
		{
			Item item = ObtenerDeCurrentLocalization();
			if (item == null)
			{
				return "NO NAME";
			}
			return item.Obtener(resultado);
		}

		public void UpdateName()
		{
		}

		protected override CustomMonobehaviourBotonConfig Boton2()
		{
			return new CustomMonobehaviourBotonConfig
			{
				activado = true,
				playTimeVisible = false,
				text = "Add Missing Locals"
			};
		}

		protected override void OnAplicar2()
		{
			base.OnAplicar2();
		}
	}
}

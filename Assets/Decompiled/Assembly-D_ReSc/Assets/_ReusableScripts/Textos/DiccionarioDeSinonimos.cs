using System;
using System.Collections.Generic;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.Textos.Mapa;

namespace Assets._ReusableScripts.Textos
{
	public sealed class DiccionarioDeSinonimos : Singleton<DiccionarioDeSinonimos>
	{
		public interface IMutable
		{
			[Obsolete("Solo las palabras pueden terner un estado de motable definido", true)]
			bool mutableInit { get; }

			[Obsolete("Solo las palabras pueden terner un estado de motable definido", true)]
			bool esMutable { get; }

			[Obsolete("Solo las palabras pueden terner un estado de motable definido", true)]
			void InitMutable(EsMutableString del);

			bool EsMutable(EsMutableString del);
		}

		[CoolArrayItem]
		public List<MapaDeSinonimos> mapasES = new List<MapaDeSinonimos>();

		[CoolArrayItem]
		public List<MapaDeSinonimosDirectos> mapasDirectosES = new List<MapaDeSinonimosDirectos>();

		[CoolArrayItem]
		public List<MapaDeSinonimos> mapasUS = new List<MapaDeSinonimos>();

		[CoolArrayItem]
		public List<MapaDeSinonimosDirectos> mapasDirectosUS = new List<MapaDeSinonimosDirectos>();

		private TryMutarStringHandler m_mutador;

		private TryMutarStringHandlerConRestriccion m_mutadorConRestriccion;

		private EsMutableString m_esMutableDelegado;

		private Dictionary<string, SinonimosBase> m_sinonimosDePalabraES;

		private Dictionary<string, SinonimosBase> m_sinonimosDePalabraUS;

		public EsMutableString esMutableDelegado => m_esMutableDelegado;

		public TryMutarStringHandler mutador => m_mutador;

		public TryMutarStringHandlerConRestriccion mutadorConRestriccion => m_mutadorConRestriccion;

		protected override void InitData(bool esEditorTime)
		{
			InitLocal(ref m_sinonimosDePalabraES, mapasES, mapasDirectosES);
			InitLocal(ref m_sinonimosDePalabraUS, mapasUS, mapasDirectosUS);
			m_mutador = TryMutarString;
			m_mutadorConRestriccion = TryMutarStringConRestriccion;
			m_esMutableDelegado = (string s) => DiccionarioDeLocal().ContainsKey(s);
		}

		public bool EsMutable(IMutable mutable)
		{
			return mutable?.EsMutable(m_esMutableDelegado) ?? false;
		}

		private static void InitLocal(ref Dictionary<string, SinonimosBase> m_sinonimosDePalabra, List<MapaDeSinonimos> mapas, List<MapaDeSinonimosDirectos> mapasDirectos)
		{
			m_sinonimosDePalabra = new Dictionary<string, SinonimosBase>(StringComparer.InvariantCultureIgnoreCase);
			foreach (MapaDeSinonimos mapa in mapas)
			{
				foreach (Sinonimos sinonimo in mapa.sinonimos)
				{
					foreach (PalabraConSexo itemsOriginale in sinonimo.GetItemsOriginales())
					{
						itemsOriginale.FixText();
						if (!string.IsNullOrWhiteSpace(itemsOriginale.text))
						{
							if (m_sinonimosDePalabra.ContainsKey(itemsOriginale.text))
							{
								m_sinonimosDePalabra[itemsOriginale.text].Add(sinonimo);
							}
							else
							{
								m_sinonimosDePalabra.Add(itemsOriginale.text, sinonimo);
							}
						}
					}
				}
			}
			foreach (MapaDeSinonimosDirectos mapasDirecto in mapasDirectos)
			{
				foreach (SinonimosDirecto sinonimo2 in mapasDirecto.sinonimos)
				{
					sinonimo2.FixText();
					string itemOriginal = sinonimo2.GetItemOriginal();
					if (!string.IsNullOrWhiteSpace(itemOriginal))
					{
						if (m_sinonimosDePalabra.ContainsKey(itemOriginal))
						{
							m_sinonimosDePalabra[itemOriginal].Add(sinonimo2);
						}
						else
						{
							m_sinonimosDePalabra.Add(itemOriginal, sinonimo2);
						}
					}
				}
			}
			foreach (SinonimosBase value in m_sinonimosDePalabra.Values)
			{
				value.Init();
			}
		}

		private Dictionary<string, SinonimosBase> DiccionarioDeLocal()
		{
			switch (Singleton<ConfiguracionGeneralDeIdioma>.instance.idioma.id)
			{
			case Localizacion.None:
			case Localizacion.US:
				return m_sinonimosDePalabraUS;
			case Localizacion.ES:
				return m_sinonimosDePalabraES;
			default:
				throw new ArgumentOutOfRangeException(Singleton<ConfiguracionGeneralDeIdioma>.instance.idioma.id.ToString());
			}
		}

		public bool TryMutarString(string original, bool primeraEsMayuscula, Sexo sexRestriction, out string resultado)
		{
			resultado = null;
			if (!DiccionarioDeLocal().TryGetValue(original, out var value))
			{
				return false;
			}
			resultado = value.Mutar(original, primeraEsMayuscula, sexRestriction);
			return true;
		}

		public bool TryMutarStringConRestriccion(string original, bool primeraEsMayuscula, RestriccionDeEdad maskDeRestriccion, Sexo sexRestriction, out string resultado)
		{
			resultado = null;
			if (!DiccionarioDeLocal().TryGetValue(original, out var value))
			{
				return false;
			}
			resultado = value.Mutar(original, primeraEsMayuscula, maskDeRestriccion, sexRestriction);
			return true;
		}
	}
}

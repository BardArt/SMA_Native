using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi
{
	[Serializable]
	public class PersonalidadDinamica : PersonalidadDinamicaValores
	{
		[Serializable]
		public class Par
		{
			[SerializeField]
			[ReadOnlyUI]
			private PersonalidadRasgo m_rasgo;

			private PersonalidadDinamica m_personalidad;

			public PersonalidadRasgo rasgo => m_rasgo;

			public float puntage => m_personalidad.Get(m_rasgo);

			public Par(PersonalidadDinamica personalidad, PersonalidadRasgo rasgo)
			{
				m_rasgo = rasgo;
				m_personalidad = personalidad;
			}
		}

		[NonSerialized]
		private static int? count;

		[NonSerialized]
		private Par[] m_pares;

		[NonSerialized]
		private DiccionaryEnum<PersonalidadRasgoCompleto, Modificable> m_Modificables;

		[SerializeField]
		private List<Modificable> m_ModificablesDEBUG;

		public float Pragmatismo => GetModNegativo(m_abstraccion, PersonalidadRasgoCompleto.pragmatismo);

		public float Imaginacion => GetModPositivo(m_abstraccion, PersonalidadRasgoCompleto.Imaginacion);

		public float Seguro => GetModNegativo(m_preocupacion, PersonalidadRasgoCompleto.seguro);

		public float Preocupacion => GetModPositivo(m_preocupacion, PersonalidadRasgoCompleto.Preocupacion);

		public float Sumiso => GetModNegativo(m_dominancia, PersonalidadRasgoCompleto.sumiso);

		public float Dominante => GetModPositivo(m_dominancia, PersonalidadRasgoCompleto.Dominante);

		public float Inestable => GetModNegativo(m_estabilidadEmocional, PersonalidadRasgoCompleto.inestable);

		public float Calmado => GetModPositivo(m_estabilidadEmocional, PersonalidadRasgoCompleto.Calmado);

		public float Contenido => GetModNegativo(m_vivacidad, PersonalidadRasgoCompleto.contenido);

		public float Espontaneo => GetModPositivo(m_vivacidad, PersonalidadRasgoCompleto.Espontaneo);

		public float ApegadoALoFamiliar => GetModNegativo(m_aperturaAlCambio, PersonalidadRasgoCompleto.apegadoALoFamiliar);

		public float Flexible => GetModPositivo(m_aperturaAlCambio, PersonalidadRasgoCompleto.Flexible);

		public float Indisciplinado => GetModNegativo(m_perfectionismo, PersonalidadRasgoCompleto.indisciplinado);

		public float Controlado => GetModPositivo(m_perfectionismo, PersonalidadRasgoCompleto.Controlado);

		public float Abierto => GetModNegativo(m_privacidad, PersonalidadRasgoCompleto.abierto);

		public float Discreto => GetModPositivo(m_privacidad, PersonalidadRasgoCompleto.Discreto);

		public float Concreto => GetModNegativo(m_razonamiento, PersonalidadRasgoCompleto.concreto);

		public float Abstracto => GetModPositivo(m_razonamiento, PersonalidadRasgoCompleto.Abstracto);

		public float NoConforme => GetModNegativo(m_concienciaNormativa, PersonalidadRasgoCompleto.noConforme);

		public float ConformeALasNormas => GetModPositivo(m_concienciaNormativa, PersonalidadRasgoCompleto.ConformeALasNormas);

		public float Dependencia => GetModNegativo(m_confianzaEnUnoMismo, PersonalidadRasgoCompleto.dependencia);

		public float Autosuficiencia => GetModPositivo(m_confianzaEnUnoMismo, PersonalidadRasgoCompleto.Autosuficiencia);

		public float Dureza => GetModNegativo(m_sensibilidad, PersonalidadRasgoCompleto.dureza);

		public float Calidez => GetModPositivo(m_sensibilidad, PersonalidadRasgoCompleto.Calidez);

		public float Timido => GetModNegativo(m_atrevimientoSocial, PersonalidadRasgoCompleto.timido);

		public float Desinhibido => GetModPositivo(m_atrevimientoSocial, PersonalidadRasgoCompleto.Desinhibido);

		public float Relajado => GetModNegativo(m_tension, PersonalidadRasgoCompleto.relajado);

		public float Impaciente => GetModPositivo(m_tension, PersonalidadRasgoCompleto.Impaciente);

		public float Confiado => GetModNegativo(m_vigilancia, PersonalidadRasgoCompleto.confiado);

		public float Desconfiado => GetModPositivo(m_vigilancia, PersonalidadRasgoCompleto.Desconfiado);

		public float Reservado => GetModNegativo(m_calidez, PersonalidadRasgoCompleto.reservado);

		public float Extrovertido => GetModPositivo(m_calidez, PersonalidadRasgoCompleto.Extrovertido);

		public float Sensible => GetModNegativo(m_resilianza, PersonalidadRasgoCompleto.sensible);

		public float Resistente => GetModPositivo(m_resilianza, PersonalidadRasgoCompleto.Resistente);

		public int Count
		{
			get
			{
				if (!count.HasValue)
				{
					count = typeof(PersonalidadRasgo).GetEnumCount() - 1;
				}
				return count.Value;
			}
		}

		public Par this[int i]
		{
			get
			{
				try
				{
					CheckParesInit();
					return m_pares[i];
				}
				catch (Exception)
				{
					throw;
				}
			}
		}

		private void CheckModificablesInit()
		{
			if (m_Modificables != null)
			{
				return;
			}
			m_Modificables = new DiccionaryEnum<PersonalidadRasgoCompleto, Modificable>((PersonalidadRasgoCompleto x) => (int)x);
			m_ModificablesDEBUG = new List<Modificable>();
			foreach (PersonalidadRasgoCompleto item in typeof(PersonalidadRasgoCompleto).GetEnumValoresLimpiosObject())
			{
				Modificable value = new Modificable(item);
				m_Modificables.Add(item, value);
			}
		}

		private void CheckParesInit()
		{
			if (m_pares == null)
			{
				List<Par> list = new List<Par>(Count);
				list.Add(new Par(this, PersonalidadRasgo.abstraccion));
				list.Add(new Par(this, PersonalidadRasgo.preocupacion));
				list.Add(new Par(this, PersonalidadRasgo.dominancia));
				list.Add(new Par(this, PersonalidadRasgo.estabilidadEmocional));
				list.Add(new Par(this, PersonalidadRasgo.vivacidad));
				list.Add(new Par(this, PersonalidadRasgo.aperturaAlCambio));
				list.Add(new Par(this, PersonalidadRasgo.perfectionismo));
				list.Add(new Par(this, PersonalidadRasgo.privacidad));
				list.Add(new Par(this, PersonalidadRasgo.razonamiento));
				list.Add(new Par(this, PersonalidadRasgo.concienciaNormativa));
				list.Add(new Par(this, PersonalidadRasgo.confianzaEnUnoMismo));
				list.Add(new Par(this, PersonalidadRasgo.sensibilidad));
				list.Add(new Par(this, PersonalidadRasgo.atrevimientoSocial));
				list.Add(new Par(this, PersonalidadRasgo.tension));
				list.Add(new Par(this, PersonalidadRasgo.vigilancia));
				list.Add(new Par(this, PersonalidadRasgo.calidez));
				list.Add(new Par(this, PersonalidadRasgo.resilianza));
				m_pares = list.ToArray();
			}
		}

		private void Set(ref float reff, float value)
		{
			reff = Mathf.Clamp(value, 0f, 100f);
		}

		private float Get(float value)
		{
			return Mathf.Clamp(value, 0f, 100f);
		}

		private float GetModPositivo(float value)
		{
			if (value <= 50f)
			{
				return 0f;
			}
			return Mathf.InverseLerp(50f, 100f, value);
		}

		private float GetModNegativo(float value)
		{
			if (value >= 50f)
			{
				return 0f;
			}
			return Mathf.InverseLerp(50f, 0f, value);
		}

		private float GetPorcentagePositivo(float value)
		{
			if (value <= 50f)
			{
				return 0f;
			}
			return GetModPositivo(value) * 100f;
		}

		private float GetPorcentageNegativo(float value)
		{
			if (value >= 50f)
			{
				return 0f;
			}
			return GetModNegativo(value) * 100f;
		}

		public float GetInvert(PersonalidadRasgo rasgo)
		{
			return 100f - Get(rasgo);
		}

		public float Get(PersonalidadRasgo rasgo)
		{
			return rasgo switch
			{
				PersonalidadRasgo.abstraccion => Get(m_abstraccion), 
				PersonalidadRasgo.preocupacion => Get(m_preocupacion), 
				PersonalidadRasgo.dominancia => Get(m_dominancia), 
				PersonalidadRasgo.estabilidadEmocional => Get(m_estabilidadEmocional), 
				PersonalidadRasgo.vivacidad => Get(m_vivacidad), 
				PersonalidadRasgo.aperturaAlCambio => Get(m_aperturaAlCambio), 
				PersonalidadRasgo.perfectionismo => Get(m_perfectionismo), 
				PersonalidadRasgo.privacidad => Get(m_privacidad), 
				PersonalidadRasgo.razonamiento => Get(m_razonamiento), 
				PersonalidadRasgo.concienciaNormativa => Get(m_concienciaNormativa), 
				PersonalidadRasgo.confianzaEnUnoMismo => Get(m_confianzaEnUnoMismo), 
				PersonalidadRasgo.sensibilidad => Get(m_sensibilidad), 
				PersonalidadRasgo.atrevimientoSocial => Get(m_atrevimientoSocial), 
				PersonalidadRasgo.tension => Get(m_tension), 
				PersonalidadRasgo.vigilancia => Get(m_vigilancia), 
				PersonalidadRasgo.calidez => Get(m_calidez), 
				PersonalidadRasgo.resilianza => Get(m_resilianza), 
				_ => throw new ArgumentOutOfRangeException(rasgo.ToString()), 
			};
		}

		public void Set(PersonalidadRasgo rasgo, float valor)
		{
			valor = Mathf.Clamp(valor, 0f, 100f);
			switch (rasgo)
			{
			case PersonalidadRasgo.abstraccion:
				m_abstraccion = valor;
				break;
			case PersonalidadRasgo.preocupacion:
				m_preocupacion = valor;
				break;
			case PersonalidadRasgo.dominancia:
				m_dominancia = valor;
				break;
			case PersonalidadRasgo.estabilidadEmocional:
				m_estabilidadEmocional = valor;
				break;
			case PersonalidadRasgo.vivacidad:
				m_vivacidad = valor;
				break;
			case PersonalidadRasgo.aperturaAlCambio:
				m_aperturaAlCambio = valor;
				break;
			case PersonalidadRasgo.perfectionismo:
				m_perfectionismo = valor;
				break;
			case PersonalidadRasgo.privacidad:
				m_privacidad = valor;
				break;
			case PersonalidadRasgo.razonamiento:
				m_razonamiento = valor;
				break;
			case PersonalidadRasgo.concienciaNormativa:
				m_concienciaNormativa = valor;
				break;
			case PersonalidadRasgo.confianzaEnUnoMismo:
				m_confianzaEnUnoMismo = valor;
				break;
			case PersonalidadRasgo.sensibilidad:
				m_sensibilidad = valor;
				break;
			case PersonalidadRasgo.atrevimientoSocial:
				m_atrevimientoSocial = valor;
				break;
			case PersonalidadRasgo.tension:
				m_tension = valor;
				break;
			case PersonalidadRasgo.vigilancia:
				m_vigilancia = valor;
				break;
			case PersonalidadRasgo.calidez:
				m_calidez = valor;
				break;
			case PersonalidadRasgo.resilianza:
				m_resilianza = valor;
				break;
			default:
				throw new ArgumentOutOfRangeException(rasgo.ToString());
			}
		}

		public Modificable GetMod(PersonalidadRasgoCompleto rasgo)
		{
			CheckModificablesInit();
			return m_Modificables[rasgo];
		}

		private float GetModPositivo(float value, PersonalidadRasgoCompleto rasgo)
		{
			Modificable mod = GetMod(rasgo);
			float porcentagePositivo = GetPorcentagePositivo(value);
			porcentagePositivo = mod.Sumar(porcentagePositivo);
			return mod.Multiplicar(porcentagePositivo / 100f);
		}

		private float GetModNegativo(float value, PersonalidadRasgoCompleto rasgo)
		{
			Modificable mod = GetMod(rasgo);
			float porcentageNegativo = GetPorcentageNegativo(value);
			porcentageNegativo = mod.Sumar(porcentageNegativo);
			return mod.Multiplicar(porcentageNegativo / 100f);
		}
	}
}

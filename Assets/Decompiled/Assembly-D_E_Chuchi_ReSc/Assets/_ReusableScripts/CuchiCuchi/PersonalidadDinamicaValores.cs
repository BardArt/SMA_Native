using System;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi
{
	[Serializable]
	public class PersonalidadDinamicaValores
	{
		[Tooltip("pragmatismo / Imaginación")]
		[SerializeField]
		[Range(0f, 100f)]
		protected float m_abstraccion = 50f;

		[Tooltip("seguro / Preocupación")]
		[SerializeField]
		[Range(0f, 100f)]
		protected float m_preocupacion = 50f;

		[Tooltip("sumiso / Dominante")]
		[SerializeField]
		[Range(0f, 100f)]
		protected float m_dominancia = 50f;

		[Tooltip("inestable / Calmado")]
		[SerializeField]
		[Range(0f, 100f)]
		protected float m_estabilidadEmocional = 50f;

		[Tooltip("contenido / Espontáneo")]
		[SerializeField]
		[Range(0f, 100f)]
		protected float m_vivacidad = 50f;

		[Tooltip("apegado a lo familiar / Flexible")]
		[SerializeField]
		[Range(0f, 100f)]
		protected float m_aperturaAlCambio = 50f;

		[Tooltip("indisciplinado / Controlado")]
		[SerializeField]
		[Range(0f, 100f)]
		protected float m_perfectionismo = 50f;

		[Tooltip("abierto / Discreto")]
		[SerializeField]
		[Range(0f, 100f)]
		protected float m_privacidad = 50f;

		[Tooltip("concreto /  Abstracto")]
		[SerializeField]
		[Range(0f, 100f)]
		protected float m_razonamiento = 50f;

		[Tooltip("no conforme / Conforme a las normas")]
		[SerializeField]
		[Range(0f, 100f)]
		protected float m_concienciaNormativa = 50f;

		[Tooltip("dependencia / Autosuficiencia")]
		[SerializeField]
		[Range(0f, 100f)]
		protected float m_confianzaEnUnoMismo = 50f;

		[Tooltip("dureza / Calidez")]
		[SerializeField]
		[Range(0f, 100f)]
		protected float m_sensibilidad = 50f;

		[Tooltip("tímido / Desinhibido")]
		[SerializeField]
		[Range(0f, 100f)]
		protected float m_atrevimientoSocial = 50f;

		[Tooltip("relajado / Impaciente")]
		[SerializeField]
		[Range(0f, 100f)]
		protected float m_tension = 50f;

		[Tooltip("confiado / Desconfiado")]
		[SerializeField]
		[Range(0f, 100f)]
		protected float m_vigilancia = 50f;

		[Tooltip("reservado / Extrovertido")]
		[SerializeField]
		[Range(0f, 100f)]
		protected float m_calidez = 50f;

		[Tooltip("Sensible / Resistente")]
		[SerializeField]
		[Range(0f, 100f)]
		protected float m_resilianza = 50f;
	}
}

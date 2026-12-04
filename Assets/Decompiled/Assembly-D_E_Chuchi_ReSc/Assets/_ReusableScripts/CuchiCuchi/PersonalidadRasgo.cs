using System;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi
{
	[Flags]
	public enum PersonalidadRasgo
	{
		None = 0,
		[Tooltip("pragmatismo / Imaginación")]
		abstraccion = 1,
		[Tooltip("seguro / Preocupación")]
		preocupacion = 2,
		[Tooltip("sumiso / Dominante")]
		dominancia = 4,
		[Tooltip("inestable / Calmado")]
		estabilidadEmocional = 8,
		[Tooltip("contenido / Espontáneo")]
		vivacidad = 0x10,
		[Tooltip("apegado a lo familiar / Flexible")]
		aperturaAlCambio = 0x20,
		[Tooltip("indisciplinado / Controlado")]
		perfectionismo = 0x40,
		[Tooltip("abierto / Discreto")]
		privacidad = 0x80,
		[Tooltip("concreto /  Abstracto")]
		razonamiento = 0x100,
		[Tooltip("no conforme / Conforme a las normas")]
		concienciaNormativa = 0x200,
		[Tooltip("dependencia / Autosuficiencia")]
		confianzaEnUnoMismo = 0x400,
		[Tooltip("dureza / Calidez")]
		sensibilidad = 0x800,
		[Tooltip("tímido / Desinhibido")]
		atrevimientoSocial = 0x1000,
		[Tooltip("relajado / Impaciente")]
		tension = 0x2000,
		[Tooltip("confiado / Desconfiado")]
		vigilancia = 0x4000,
		[Tooltip("reservado / Extrovertido")]
		calidez = 0x8000,
		[Tooltip("Sensible / Resistente")]
		resilianza = 0x10000
	}
}

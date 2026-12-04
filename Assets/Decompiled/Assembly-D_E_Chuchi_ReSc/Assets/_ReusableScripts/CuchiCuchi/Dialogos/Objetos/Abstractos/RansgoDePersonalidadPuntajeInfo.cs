using System;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dialogos.Objetos.Abstractos
{
	[Serializable]
	public class RansgoDePersonalidadPuntajeInfo
	{
		private static RansgoDePersonalidadPuntajeInfo m_default = new RansgoDePersonalidadPuntajeInfo
		{
			puntaje = 50f
		};

		public PersonalidadRasgo rasgo;

		[Range(0f, 100f)]
		public float puntaje = 50f;

		public static RansgoDePersonalidadPuntajeInfo @default => m_default;
	}
}

using System;

namespace Assets.TValle.Pro.Entrevista.Runtime.Economia.Agencias
{
	[MemoriaDiccionario]
	public static class KeysDeMemoriaDeOtrasAgencias
	{
		public const string agencias = "Agencias";

		public const string favorito = "EsFav";

		public const string desblockeada = "EsUnlocked";

		public const string usada = "Used";

		public const string ofertada = "Ofertada";

		public const string consentida = "Consentida";

		public const string enDudaProc = "DudaProc";

		[Obsolete("si pregunta por confirmacion se puede volver tedioso para el jugador")]
		public const string preguntoSiEsApta = "Puedo";
	}
}

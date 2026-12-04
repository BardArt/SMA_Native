using System;

namespace Assets._ReusableScripts
{
	[MemoriaDiccionario]
	public static class DiccionarioDeMemoria
	{
		public const string separador = "/";

		public const string separadorInData = ".";

		public const string root = "root";

		public const string personajes = "NPC";

		public const string aparienciaFisical = "AparienciaFisica";

		public const string portrait = "Portrait";

		public const string NPC = "NPC";

		public const string DATA = "DATA";

		public const string ID = "ID";

		public const string personalidad = "Personalidad";

		public const string conocidos = "Conocidos";

		public const string saludado = "Saludado";

		public const string favoritos = "Favoritos";

		public const string initialOutfitLoaded = "iniOutLoaded";

		public const string recuerdos = "Memorias";

		public const string fatiga = "Fatigue";

		public const string outfit = "Outfit";

		public const string referencias = "referencias";

		public const string rutaApariencia = "root/AparienciaFisica/";

		public const string rutaPersonalidad = "root/Personalidad/";

		public const string rutaNPCs = "root/NPC/";

		public const string rutaPersonajes = "root/NPC/";

		[Obsolete("", true)]
		public const string rutaPersonajesConocidos = "root/NPC/Conocidos/";

		public const string rutaPersonajesFavoritos = "root/NPC/Favoritos/";

		[Obsolete]
		public const string formatoDeRutaAparienciaFisical = "root/NPC/{0}/AparienciaFisica/";

		[Obsolete]
		public const string formatoDeRutaPersonalidad = "root/NPC/{0}/Personalidad/";

		public const string height = "height";

		public const string chest = "chest";

		public const string waist = "waist";

		public const string hips = "hips";
	}
}

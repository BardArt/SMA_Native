using System.Text;
using UnityEngine;

namespace Assets._ReusableScripts.Memorias.Archivos
{
	public static class SaveLoadGestos
	{
		public const string tvalledata = "TValleGestosData";

		private static readonly byte[] separador;

		static SaveLoadGestos()
		{
			separador = Encoding.UTF8.GetBytes("TValleGestosData");
		}

		public static void Guardar(string archivoNombre, Texture2D image, byte[] extradata)
		{
			SaveLoadImagesWithData.Guardar(GameFolders.Tipo.gestos, archivoNombre, image, extradata, separador);
		}

		public static void Cargar(string archivoNombre, out Texture2D image, out byte[] extradata)
		{
			SaveLoadImagesWithData.Cargar(archivoNombre, out image, out extradata, separador, GameFolders.Tipo.gestos);
		}

		public static void Cargar(string archivoNombre, out Texture2D image, ref string data)
		{
			SaveLoadImagesWithData.Cargar(archivoNombre, out image, out var extradata, separador, GameFolders.Tipo.gestos);
			data = Encoding.UTF8.GetString(extradata);
		}

		public static void CargarThumbnail(string archivoNombre, ref Texture2D image)
		{
			SaveLoadImagesWithData.CargarThumbnail(archivoNombre, ref image, GameFolders.Tipo.gestos);
		}
	}
}

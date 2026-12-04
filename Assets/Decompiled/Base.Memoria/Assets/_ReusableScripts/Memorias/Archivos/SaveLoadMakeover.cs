using System.Text;
using UnityEngine;

namespace Assets._ReusableScripts.Memorias.Archivos
{
	public static class SaveLoadMakeover
	{
		public const string tvalledata = "TValleMakeoverData";

		private static readonly byte[] separador;

		static SaveLoadMakeover()
		{
			separador = Encoding.UTF8.GetBytes("TValleMakeoverData");
		}

		public static void Guardar(string archivoNombre, Texture2D image, byte[] extradata)
		{
			SaveLoadImagesWithData.Guardar(GameFolders.Tipo.makeover, archivoNombre, image, extradata, separador);
		}

		public static void Cargar(string archivoNombre, out Texture2D image, out byte[] extradata)
		{
			SaveLoadImagesWithData.Cargar(archivoNombre, out image, out extradata, separador, GameFolders.Tipo.makeover);
		}

		public static void Cargar(string archivoNombre, out Texture2D image, ref string data)
		{
			SaveLoadImagesWithData.Cargar(archivoNombre, out image, out var extradata, separador, GameFolders.Tipo.makeover);
			data = Encoding.UTF8.GetString(extradata);
		}

		public static void CargarThumbnail(string archivoNombre, ref Texture2D image)
		{
			SaveLoadImagesWithData.CargarThumbnail(archivoNombre, ref image, GameFolders.Tipo.makeover);
		}
	}
}

using System.Text;
using UnityEngine;

namespace Assets._ReusableScripts.Memorias.Archivos
{
	public static class SaveLoadPoses
	{
		public const string tvalledata = "TVallePortraitData";

		private static readonly byte[] separador;

		static SaveLoadPoses()
		{
			separador = Encoding.UTF8.GetBytes("TVallePortraitData");
		}

		public static void Guardar(string archivoNombre, Texture2D image, byte[] extradata)
		{
			SaveLoadImagesWithData.Guardar(GameFolders.Tipo.poses, archivoNombre, image, extradata, separador);
		}

		public static void Cargar(string archivoNombre, out Texture2D image, out byte[] extradata)
		{
			SaveLoadImagesWithData.Cargar(archivoNombre, out image, out extradata, separador, GameFolders.Tipo.poses);
		}

		public static void Cargar(string archivoNombre, out Texture2D image, ref string data)
		{
			SaveLoadImagesWithData.Cargar(archivoNombre, out image, out var extradata, separador, GameFolders.Tipo.poses);
			data = Encoding.UTF8.GetString(extradata);
		}

		public static void CargarLocal(string archivoNombre, out Texture2D image, ref string data, string path)
		{
			SaveLoadImagesWithData.CargarLocal(archivoNombre, out image, out var extradata, separador, path);
			data = Encoding.UTF8.GetString(extradata);
		}

		public static void CargarThumbnail(string archivoNombre, ref Texture2D image)
		{
			SaveLoadImagesWithData.CargarThumbnail(archivoNombre, ref image, GameFolders.Tipo.poses);
		}
	}
}

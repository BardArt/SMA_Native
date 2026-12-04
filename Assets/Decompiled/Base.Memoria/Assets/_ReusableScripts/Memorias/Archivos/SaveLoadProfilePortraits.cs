using System.Text;
using UnityEngine;
using UnityEngine.Experimental.Rendering;

namespace Assets._ReusableScripts.Memorias.Archivos
{
	public static class SaveLoadProfilePortraits
	{
		public const string tvalledata = "TVallePortraitData";

		private static readonly byte[] separador;

		static SaveLoadProfilePortraits()
		{
			separador = Encoding.UTF8.GetBytes("TVallePortraitData");
		}

		public static bool Existe(string archivoNombre)
		{
			return SaveLoadImagesWithData.Existe(GameFolders.Tipo.autoRatingPortraitsV2, archivoNombre);
		}

		public static void Cargar(string archivoNombre, out Texture2D image, out byte[] extradata)
		{
			SaveLoadImagesWithData.Cargar(archivoNombre, out image, out extradata, separador, GameFolders.Tipo.autoRatingPortraitsV2);
		}

		public static void GetDataFromDisk(string archivoNombre, out byte[] data, out (int, int) size)
		{
			SaveLoadImagesWithData.GetDataFromDisk(archivoNombre, out data, out size, GameFolders.Tipo.autoRatingPortraitsV2);
		}

		public static void Cargar(string archivoNombre, out Texture2D image)
		{
			SaveLoadImagesWithData.Cargar(archivoNombre, out image, GameFolders.Tipo.autoRatingPortraitsV2);
		}

		public static void Cargar(byte[] data, Texture2D result)
		{
			SaveLoadImagesWithData.Cargar(data, result);
		}

		public static void CargarThumbnail(string archivoNombre, ref Texture2D image)
		{
			SaveLoadImagesWithData.CargarThumbnail(archivoNombre, ref image, GameFolders.Tipo.autoRatingPortraitsV2);
		}

		public static void Guardar(string archivoNombre, Texture2D image, byte[] extradata)
		{
			SaveLoadImagesWithData.Guardar(GameFolders.Tipo.autoRatingPortraitsV2, archivoNombre, image, extradata, separador);
		}

		public static Texture2D Create(int width, int height, GraphicsFormat? format = null)
		{
			return SaveLoadImagesWithData.Create(width, height, format);
		}

		public static Texture2D CreateAndLoad(byte[] data, (int, int) size, GraphicsFormat? format = null)
		{
			return SaveLoadImagesWithData.CreateAndLoad(data, size, format);
		}
	}
}

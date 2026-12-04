using System;
using System.IO;
using UnityEngine;
using UnityEngine.Experimental.Rendering;

namespace Assets._ReusableScripts.Memorias.Archivos
{
	public static class SaveLoadImagesWithData
	{
		public static bool Existe(GameFolders.Tipo folder, string archivoNombre)
		{
			return ArchivosEnDisco.Existe(folder, archivoNombre, ".png");
		}

		public static void Guardar(GameFolders.Tipo folder, string archivoNombre, Texture2D image, byte[] extradata, byte[] separador)
		{
			char[] invalidFileNameChars = Path.GetInvalidFileNameChars();
			foreach (char c in invalidFileNameChars)
			{
				archivoNombre = archivoNombre.Replace(c.ToString(), "");
			}
			string filePath = ArchivosEnDisco.ObtenerFilePath(folder, archivoNombre, ".png");
			byte[] array = image.EncodeToPNG();
			if (extradata != null && extradata.Length != 0)
			{
				byte[] array2 = new byte[array.Length + separador.Length + extradata.Length];
				array.CopyTo(array2, 0);
				separador.CopyTo(array2, array.Length);
				extradata.CopyTo(array2, array.Length + separador.Length);
				array = array2;
			}
			ArchivosEnDisco.GuardarADisco(filePath, array);
		}

		public static Texture2D Create(int width, int height, GraphicsFormat? format = null)
		{
			bool linear = false;
			if (format.HasValue)
			{
				linear = !GraphicsFormatUtility.IsSRGBFormat(format.Value);
			}
			return new Texture2D(width, height, TextureFormat.RGB24, mipChain: false, linear);
		}

		public static void GetDataFromDisk(string archivoNombre, out byte[] data, out (int, int) size, GameFolders.Tipo folder)
		{
			string text = ArchivosEnDisco.ObtenerFilePath(folder, archivoNombre, ".png");
			size = GetImageSize(text);
			data = ArchivosEnDisco.LeerDesdeDisco(text);
		}

		public static void GetDataFromDiskLocal(string archivoNombre, out byte[] data, out (int, int) size, string path)
		{
			string text = Path.Combine(GameFolders.Local(), path, archivoNombre + ".png");
			size = GetImageSize(text);
			data = ArchivosEnDisco.LeerDesdeDisco(text);
		}

		public static Texture2D CreateAndLoad(byte[] data, (int, int) size, GraphicsFormat? format = null)
		{
			Texture2D texture2D = Create(size.Item1, size.Item2, format);
			if (!texture2D.LoadImage(data))
			{
				throw new NotSupportedException();
			}
			return texture2D;
		}

		public static void Cargar(string archivoNombre, out Texture2D image, out byte[] extradata, byte[] separador, GameFolders.Tipo folder)
		{
			GetDataFromDisk(archivoNombre, out var data, out var size, folder);
			image = CreateAndLoad(data, size);
			int num = findSequence(data, 0, separador) + separador.Length;
			extradata = new byte[data.Length - num];
			Array.Copy(data, num, extradata, 0, extradata.Length);
		}

		public static void CargarLocal(string archivoNombre, out Texture2D image, out byte[] extradata, byte[] separador, string path)
		{
			GetDataFromDiskLocal(archivoNombre, out var data, out var size, path);
			image = CreateAndLoad(data, size);
			int num = findSequence(data, 0, separador) + separador.Length;
			extradata = new byte[data.Length - num];
			Array.Copy(data, num, extradata, 0, extradata.Length);
		}

		public static void Cargar(string archivoNombre, out Texture2D image, GameFolders.Tipo folder)
		{
			GetDataFromDisk(archivoNombre, out var data, out var size, folder);
			image = CreateAndLoad(data, size);
		}

		public static void Cargar(byte[] data, Texture2D result)
		{
			if (result == null)
			{
				throw new ArgumentNullException("result", "result null reference.");
			}
			if (!result.LoadImage(data))
			{
				throw new NotSupportedException();
			}
		}

		public static void CargarThumbnail(string archivoNombre, ref Texture2D image, GameFolders.Tipo folder)
		{
			byte[] data = null;
			(int, int) size = (0, 0);
			GetDataFromDisk(archivoNombre, out data, out size, folder);
			Texture2D texture2D = CreateAndLoad(data, size);
			try
			{
				Resize(texture2D, ref image, size.Item1 / 2, size.Item2 / 2);
			}
			finally
			{
				UnityEngine.Object.Destroy(texture2D);
			}
		}

		public static void Resize(Texture2D sorce, ref Texture2D result, int targetX, int targetY)
		{
			RenderTexture renderTexture = new RenderTexture(targetX, targetY, 0);
			try
			{
				RenderTexture.active = renderTexture;
				Graphics.Blit(sorce, renderTexture);
				result = Create(targetX, targetY);
				result.ReadPixels(new Rect(0f, 0f, targetX, targetY), 0, 0);
				result.Apply();
			}
			finally
			{
				RenderTexture.active = null;
				UnityEngine.Object.Destroy(renderTexture);
			}
		}

		private static (int, int) GetImageSize(string Filename)
		{
			try
			{
				using BinaryReader binaryReader = new BinaryReader(File.OpenRead(Filename));
				binaryReader.BaseStream.Position = 16L;
				byte[] array = new byte[4];
				for (int i = 0; i < 4; i++)
				{
					array[3 - i] = binaryReader.ReadByte();
				}
				int item = BitConverter.ToInt32(array, 0);
				byte[] array2 = new byte[4];
				for (int j = 0; j < 4; j++)
				{
					array2[3 - j] = binaryReader.ReadByte();
				}
				int item2 = BitConverter.ToInt32(array2, 0);
				return (item, item2);
			}
			catch (Exception)
			{
				throw;
			}
		}

		private static int findSequence(byte[] array, int start, byte[] sequence)
		{
			int num = array.Length - sequence.Length;
			byte b = sequence[0];
			while (start <= num)
			{
				if (array[start] == b)
				{
					int num2 = 1;
					while (true)
					{
						if (num2 == sequence.Length)
						{
							return start;
						}
						if (array[start + num2] != sequence[num2])
						{
							break;
						}
						num2++;
					}
				}
				start++;
			}
			return -1;
		}

		private static bool startWith(byte[] start, byte[] sequence)
		{
			if (start.Length == 0)
			{
				return false;
			}
			if (start.Length > sequence.Length)
			{
				return false;
			}
			for (int i = 0; i < start.Length; i++)
			{
				if (start[i] != sequence[i])
				{
					return false;
				}
			}
			return true;
		}
	}
}

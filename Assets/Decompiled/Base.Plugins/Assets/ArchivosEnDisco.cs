using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.AddressableAssets.ResourceLocators;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceLocations;

namespace Assets
{
	public static class ArchivosEnDisco
	{
		public delegate void AsyncLoaderOnErrorHandler(object context, int index, Exception e);

		public delegate void AsyncLoaderOnCompletedHandler(object context, int index, Exception e);

		public delegate void AsyncLoaderOnFailerHandler(IResourceLocation location);

		public static IEnumerator Load<TAsset>(IResourceLocation[] locations, TAsset[] loadedItems, AsyncLoaderOnFailerHandler OnFailMap, AsyncLoaderOnCompletedHandler OnMapComplete)
		{
			AsyncOperationHandle<IList<TAsset>> handle = Addressables.LoadAssetsAsync<TAsset>(locations, null, releaseDependenciesOnFailure: false);
			yield return handle;
			for (int i = 0; i < handle.Result.Count; i++)
			{
				if ((loadedItems[i] = handle.Result[i]) == null)
				{
					OnFailMap(locations[i]);
				}
				else
				{
					OnMapComplete(locations, i, null);
				}
			}
		}

		public static IEnumerator AsyncLoader(AsyncLoaderOnErrorHandler onError, AsyncLoaderOnCompletedHandler onComplete, object context, params IEnumerator[] loaders)
		{
			for (int i = 0; i < loaders.Length; i++)
			{
				IEnumerator enumerator = loaders[i];
				Exception e = null;
				while (true)
				{
					object current;
					try
					{
						if (!enumerator.MoveNext())
						{
							break;
						}
						current = enumerator.Current;
						goto IL_0086;
					}
					catch (Exception ex)
					{
						onError?.Invoke(context, i, ex);
						e = ex;
					}
					break;
					IL_0086:
					yield return current;
				}
				onComplete?.Invoke(context, i, e);
			}
		}

		public static IEnumerator LoadCatalogsParallel(AsyncLoaderOnErrorHandler onError, AsyncLoaderOnCompletedHandler onComplete, string[] catalogsPaths, List<IResourceLocator> locatorsResult)
		{
			AsyncOperationHandle<IResourceLocator>[] handles = new AsyncOperationHandle<IResourceLocator>[catalogsPaths.Length];
			for (int i = 0; i < catalogsPaths.Length; i++)
			{
				handles[i] = Addressables.LoadContentCatalogAsync(catalogsPaths[i], autoReleaseHandle: false);
			}
			for (int j = 0; j < handles.Length; j++)
			{
				AsyncOperationHandle<IResourceLocator> handle = handles[j];
				yield return handle;
				Exception ex = null;
				if (handle.Status != AsyncOperationStatus.Succeeded || handle.Result == null)
				{
					ex = handle.OperationException;
					if (ex == null)
					{
						ex = new Exception("Failed to load catalog");
					}
					onError?.Invoke(catalogsPaths, j, ex);
				}
				else
				{
					Addressables.AddResourceLocator(handle.Result);
					locatorsResult.Add(handle.Result);
				}
				onComplete?.Invoke(catalogsPaths, j, ex);
				Addressables.Release(handle);
			}
		}

		public static string[] GetDllsExitentesPaths(GameFolders.Tipo tipo)
		{
			return (from f in ExistentesDeepPorFechaModificacion(tipo, ".dll")
				select f.FullName).ToArray();
		}

		public static string[] GetCatalogosExitentesPaths(GameFolders.Tipo tipo)
		{
			return (from f in ExistentesDeepPorFechaModificacion(tipo, ".json")
				select f.FullName).ToArray();
		}

		private static bool TryReadJson(FileInfo JsonFile, ref StringBuilder result)
		{
			try
			{
				string value = File.ReadAllText(JsonFile.FullName);
				result = new StringBuilder(value);
				return true;
			}
			catch (Exception exception)
			{
				Debug.LogException(exception);
				return false;
			}
		}

		public static T GetOrSaveJsonZipped<T>(T data, GameFolders.Tipo tipo, string archivoNombre, string extencion)
		{
			bool existia;
			return GetOrSaveJsonZipped(data, tipo, archivoNombre, extencion, out existia);
		}

		public static T GetOrSaveJsonZipped<T>(T data, GameFolders.Tipo tipo, string archivoNombre, string extencion, out bool existia)
		{
			string filePath = ObtenerFilePath(GameFolders.Tipo.config, archivoNombre, extencion);
			bool flag = (existia = Existe(filePath));
			if (flag)
			{
				string text = null;
				byte[] array = LeerDesdeDisco(filePath);
				if (array != null)
				{
					text = Zipiry.Unzip(array);
				}
				if (text != null)
				{
					object obj = data;
					JsonUtility.FromJsonOverwrite(text, obj);
					return (T)obj;
				}
				flag = false;
			}
			if (!flag)
			{
				byte[] array2 = Zipiry.Zip(JsonUtility.ToJson(data));
				if (array2 != null)
				{
					GuardarADisco(filePath, array2);
				}
				return data;
			}
			throw new ArgumentOutOfRangeException();
		}

		public static string ObtenerFilePathDEBUG(string relativePath)
		{
			return Application.dataPath + relativePath.Replace("Assets", "");
		}

		public static string ObtenerFilePathDEBUG(string relativePath, string archivoNombre, string extencion)
		{
			return Path.Combine(Application.dataPath, relativePath.Replace("Assets", ""), archivoNombre + extencion);
		}

		public static string ObtenerFilePath(GameFolders.Tipo tipo, string archivoNombre, string extencion)
		{
			if (archivoNombre.Contains('/') || archivoNombre.Contains('\\'))
			{
				throw new NotSupportedException();
			}
			if (!extencion.StartsWith("."))
			{
				throw new NotSupportedException();
			}
			return Path.Combine(GameFolders.Obtener(tipo), archivoNombre + extencion);
		}

		public static string ObtenerFolderPath(GameFolders.Tipo tipo)
		{
			return GameFolders.Obtener(tipo);
		}

		public static bool Existe(string FilePath)
		{
			return File.Exists(FilePath);
		}

		public static bool Existe(GameFolders.Tipo tipo, string archivoNombre, string extencion)
		{
			return File.Exists(ObtenerFilePath(tipo, archivoNombre, extencion));
		}

		public static bool ExisteAny(GameFolders.Tipo tipo, string extencion)
		{
			return !string.IsNullOrEmpty(Directory.GetFiles(ObtenerFolderPath(tipo)).FirstOrDefault((string p) => p.EndsWith(extencion)));
		}

		public static void CopyPaste(GameFolders.Tipo tipoSorce, string archivoNombreSorce, string extencionSorce, GameFolders.Tipo tipoDestino, string archivoNombreDestino, string extencionDestino)
		{
			string sourceFileName = ObtenerFilePath(tipoSorce, archivoNombreSorce, extencionSorce);
			string destFileName = ObtenerFilePath(tipoDestino, archivoNombreDestino, extencionDestino);
			File.Copy(sourceFileName, destFileName, overwrite: true);
		}

		public static void CopyPaste(string folderSorce, string archivoNombreSorce, string extencionSorce, string folderDestino, string archivoNombreDestino, string extencionDestino)
		{
			string sourceFileName = Path.Combine(GameFolders.Local(), folderSorce, archivoNombreSorce + extencionSorce);
			string destFileName = Path.Combine(GameFolders.Local(), folderDestino, archivoNombreDestino + extencionDestino);
			File.Copy(sourceFileName, destFileName, overwrite: true);
		}

		public static string MasReciente(GameFolders.Tipo tipo, string extencion)
		{
			return (from p in new DirectoryInfo(ObtenerFolderPath(tipo)).GetFiles()
				orderby p.LastWriteTime descending
				where p.FullName.EndsWith(extencion)
				select p).FirstOrDefault()?.FullName;
		}

		public static FileInfo[] ExistentesDeepPorFechaModificacion(GameFolders.Tipo tipo, params string[] extencions)
		{
			return (from f in new DirectoryInfo(ObtenerFolderPath(tipo)).GetFiles("*.*", SearchOption.AllDirectories)
				where extencions.Contains(f.Extension)
				select f).ToArray();
		}

		public static string[] ExistentesPorFechaModificacion(string extencion, out List<string> moved, params GameFolders.Tipo[] tipos)
		{
			Dictionary<string, GameFolders.Tipo> dictionary = new Dictionary<string, GameFolders.Tipo>();
			foreach (GameFolders.Tipo tipo in tipos)
			{
				foreach (string item in from p in new DirectoryInfo(ObtenerFolderPath(tipo)).GetFiles()
					where p.Extension.Equals(extencion, StringComparison.OrdinalIgnoreCase)
					orderby p.LastWriteTime descending
					select Path.GetFileNameWithoutExtension(p.Name))
				{
					if (!string.IsNullOrWhiteSpace(item) && !dictionary.ContainsKey(item))
					{
						dictionary.Add(item, tipo);
					}
				}
			}
			GameFolders.Tipo tipo2 = tipos[0];
			List<string> list = new List<string>();
			moved = new List<string>();
			foreach (KeyValuePair<string, GameFolders.Tipo> item2 in dictionary)
			{
				if (item2.Value == tipo2)
				{
					list.Add(item2.Key);
				}
				else if (!Existe(tipo2, item2.Key, extencion))
				{
					try
					{
						CopyPaste(item2.Value, item2.Key, extencion, tipo2, item2.Key, extencion);
						list.Add(item2.Key);
						moved.Add(item2.Key);
					}
					catch (Exception exception)
					{
						Debug.LogError("No se pudo transferir archivo existente : " + item2.Key + extencion + " hacia carpeta: " + tipo2.ToString() + " desde carpeta: " + item2.Value);
						Debug.LogException(exception);
					}
				}
			}
			return list.ToArray();
		}

		public static string[] ExistentesLocalesPorFechaModificacion(string extencion, out List<string> moved, params string[] folderPaths)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			foreach (string text in folderPaths)
			{
				foreach (string item in from p in new DirectoryInfo(Path.Combine(GameFolders.Local(), text)).GetFiles()
					orderby p.LastWriteTime descending
					where p.FullName.EndsWith(extencion)
					select Path.GetFileName(p.FullName).Replace(extencion, ""))
				{
					if (!string.IsNullOrWhiteSpace(item) && !dictionary.ContainsKey(item))
					{
						dictionary.Add(item, text);
					}
				}
			}
			string text2 = folderPaths[0];
			List<string> list = new List<string>();
			moved = new List<string>();
			foreach (KeyValuePair<string, string> item2 in dictionary)
			{
				if (item2.Value == text2)
				{
					list.Add(item2.Key);
				}
				else if (!Existe(Path.Combine(GameFolders.Local(), text2, item2.Key + extencion)))
				{
					try
					{
						CopyPaste(item2.Value, item2.Key, extencion, text2, item2.Key, extencion);
						list.Add(item2.Key);
						moved.Add(item2.Key);
					}
					catch (Exception exception)
					{
						Debug.LogError("No se pudo transferir archivo existente : " + item2.Key + extencion + " hacia carpeta: " + text2 + " desde carpeta: " + item2.Value.ToString());
						Debug.LogException(exception);
					}
				}
			}
			return list.ToArray();
		}

		public static void DoBackUp(GameFolders.Tipo tipo, string archivoNombre, string extencion)
		{
			string text = ObtenerFilePath(tipo, archivoNombre, extencion);
			if (File.Exists(text))
			{
				File.Copy(text, ObtenerFilePath(tipo, archivoNombre + ".BackUp", extencion), overwrite: true);
			}
		}

		public static void GuardarADisco(string FilePath, byte[] byteArray)
		{
			try
			{
				using MemoryStream memoryStream = new MemoryStream(byteArray);
				using FileStream fileStream = new FileStream(FilePath, FileMode.Create);
				memoryStream.CopyTo(fileStream);
				fileStream.Flush();
			}
			catch (Exception exception)
			{
				Debug.LogWarning("Error ahead: Saving To Disk: " + FilePath);
				Debug.LogException(exception);
			}
		}

		public static byte[] LeerDesdeDisco(string FilePath)
		{
			try
			{
				byte[] result = null;
				using (Stream stream = File.OpenRead(FilePath))
				{
					using MemoryStream memoryStream = new MemoryStream();
					stream.CopyTo(memoryStream);
					result = memoryStream.ToArray();
				}
				return result;
			}
			catch (Exception exception)
			{
				Debug.LogWarning("Error ahead: Reading from Disk: " + FilePath);
				Debug.LogException(exception);
				return null;
			}
		}
	}
}

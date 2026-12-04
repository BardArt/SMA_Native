using System;
using System.IO;
using System.Linq;
using System.Reflection;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using UnityEngine;

namespace Assets._ReusableScripts.Modding.Singletones
{
	public sealed class CustomScriptsModsLoader : Singleton<CustomScriptsModsLoader>
	{
		[SerializeField]
		private bool m_loadMods = true;

		private static Assembly[] m_loaded;

		protected override void InitData(bool esEditorTime)
		{
			if (!m_loadMods || m_loaded != null)
			{
				return;
			}
			try
			{
				string[] dllsExitentesPaths = ArchivosEnDisco.GetDllsExitentesPaths(GameFolders.Tipo.moddingScripts);
				string[] dllsExitentesPaths2 = ArchivosEnDisco.GetDllsExitentesPaths(GameFolders.Tipo.moddingRopa);
				string[] array = dllsExitentesPaths.Union(dllsExitentesPaths2).ToArray();
				m_loaded = new Assembly[array.Length];
				for (int i = 0; i < array.Length; i++)
				{
					try
					{
						string path = array[i];
						m_loaded[i] = Assembly.Load(File.ReadAllBytes(path));
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
					}
				}
			}
			catch (Exception exception2)
			{
				Debug.LogException(exception2);
			}
		}
	}
}

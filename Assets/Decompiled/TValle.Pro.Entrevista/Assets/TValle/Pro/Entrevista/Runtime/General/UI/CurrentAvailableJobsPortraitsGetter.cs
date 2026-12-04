using System;
using System.Collections.Generic;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.IU.Runtime.Drawing.Elementos;
using Assets.TValle.IU.Runtime.Modales;
using Assets.TValle.Pro.Entrevista.Runtime.Trabajos;
using Assets.TValle.Tools.Runtime.SMA.Jobs;
using Assets.TValle.Tools.Runtime.SMA.Moddding.Jobs.Maps;
using Assets._ReusableScripts.UI.Drawing.Elementos.Abstracts;
using Assets._ReusableScripts.UI.Modales.Globales;
using UnityEngine;

namespace Assets.TValle.Pro.Entrevista.Runtime.General.UI
{
	public class CurrentAvailableJobsPortraitsGetter : CustomMonobehaviour, ICustomDePortraitsDisponibles<MultipleValorElemento<string, string, SelectablePortraitCargarThumbnailHandler, bool>>
	{
		private List<MultipleValorElemento<string, string, SelectablePortraitCargarThumbnailHandler, bool>> m_availables = new List<MultipleValorElemento<string, string, SelectablePortraitCargarThumbnailHandler, bool>>();

		List<MultipleValorElemento<string, string, SelectablePortraitCargarThumbnailHandler, bool>> ICustomDePortraitsDisponibles<MultipleValorElemento<string, string, SelectablePortraitCargarThumbnailHandler, bool>>.ObtenerDisponibles()
		{
			m_availables.Clear();
			foreach (KeyValuePair<string, SMAJobMap> jobsDisponible in AsyncSingleton<JobsGetter>.instance.jobsDisponibles)
			{
				string key = jobsDisponible.Key;
				SMAJobMap value = jobsDisponible.Value;
				if (IsUnlocked(value))
				{
					bool isPlural;
					MultipleValorElemento<string, string, SelectablePortraitCargarThumbnailHandler, bool> item = new MultipleValorElemento<string, string, SelectablePortraitCargarThumbnailHandler, bool>(key, value.GetIngameName(AsyncSingleton<JobsManager>.instance.gameLanguage, out isPlural), CargarThumbnail, Item4: false);
					m_availables.Add(item);
				}
			}
			return m_availables;
		}

		private bool IsUnlocked(SMAJobMap jobMap)
		{
			if (string.IsNullOrWhiteSpace(jobMap.IsUnlockedLogic))
			{
				return true;
			}
			Type type = Type.GetType(jobMap.IsUnlockedLogic);
			if (type == null)
			{
				Singleton<ModalWindow>.instance.AcumularErrores("Could not load custom modding script of type " + jobMap.IsUnlockedLogic);
				Debug.LogError("No se pudo cargar script de tipo: " + jobMap.IsUnlockedLogic, this);
				Debug.LogException(new InvalidOperationException("Could not load custom modding script of type " + jobMap.IsUnlockedLogic), this);
				return false;
			}
			if (!typeof(ISMAUnlockableJob).IsAssignableFrom(type))
			{
				Debug.LogError("Type : " + type.Name + " no implementa " + typeof(ISMAUnlockableJob).Name, this);
				Debug.LogException(new InvalidOperationException("Type : " + type.Name + " does not implement " + typeof(ISMAUnlockableJob).Name), this);
				return false;
			}
			return ((Activator.CreateInstance(type) as ISMAUnlockableJob) ?? throw new ArgumentNullException("instantiatedLogic", "instantiatedLogic null reference.")).IsUnlocked(AsyncSingleton<JobsManager>.instance, jobMap);
		}

		private static void CargarThumbnail(string idDeProtrait, string nombreDeProtrait, ref Texture2D loadedTexture)
		{
			loadedTexture = AsyncSingleton<JobsGetter>.instance.portraitDeJobs[idDeProtrait] as Texture2D;
		}

		public string GetToolTipOf(int index)
		{
			return string.Empty;
		}
	}
}

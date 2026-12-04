using System;
using Assets._ReusableScripts.Memorias.Archivos;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.TValle.IU.Runtime.Drawing.Elementos.AutoRatingProfilesDeGrupos
{
	public class PortraitDeGrupo : CustomMonobehaviour
	{
		public delegate void CustomLoaderHandler(string archivoNombre, ref Texture2D image);

		public enum Modo
		{
			loading,
			applyed,
			notFound,
			locked,
			manual,
			displayOnly
		}

		public RawImage portrait;

		public Transform notFound;

		public Transform manualMode;

		public Transform lockedMode;

		public RawImage loading;

		public TextMeshProUGUI nombre;

		public string nombreDeProtrait;

		private Texture2D m_loadedTexture;

		[SerializeField]
		private Modo m_Modo;

		public Modo modo => m_Modo;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			if (portrait == null)
			{
				throw new ArgumentNullException("portrait", "portrait null reference.");
			}
			if (notFound == null)
			{
				throw new ArgumentNullException("notFound", "notFound null reference.");
			}
			if (manualMode == null)
			{
				throw new ArgumentNullException("manualMode", "manualMode null reference.");
			}
			if (lockedMode == null)
			{
				throw new ArgumentNullException("lockedMode", "lockedMode null reference.");
			}
			if (loading == null)
			{
				throw new ArgumentNullException("loading", "loading null reference.");
			}
			if (nombre == null)
			{
				throw new ArgumentNullException("nombre", "nombre null reference.");
			}
			portrait.texture = null;
			nombre.text = string.Empty;
			portrait.enabled = false;
			notFound.gameObject.SetActive(value: false);
			manualMode.gameObject.SetActive(value: false);
			lockedMode.gameObject.SetActive(value: false);
			loading.enabled = true;
			m_Modo = Modo.loading;
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			if (m_loadedTexture != null)
			{
				UnityEngine.Object.Destroy(m_loadedTexture);
			}
			m_loadedTexture = null;
		}

		public void Lock()
		{
			nombreDeProtrait = null;
			DoLoad();
			manualMode.gameObject.SetActive(value: false);
			lockedMode.gameObject.SetActive(value: true);
			m_Modo = Modo.locked;
		}

		public void DoLoadAsDisplayOnly(CustomLoaderHandler customLoader = null)
		{
			DoLoad(customLoader);
			if (m_loadedTexture == null || string.IsNullOrWhiteSpace(nombreDeProtrait))
			{
				throw new NotSupportedException("solo se puede usar display only mode si existe portrait");
			}
			lockedMode.gameObject.SetActive(value: false);
			m_Modo = Modo.displayOnly;
		}

		public void DoLoad(CustomLoaderHandler customLoader = null)
		{
			m_Modo = Modo.loading;
			if (m_loadedTexture != null)
			{
				UnityEngine.Object.Destroy(m_loadedTexture);
			}
			m_loadedTexture = null;
			bool flag = !string.IsNullOrWhiteSpace(nombreDeProtrait);
			if (flag)
			{
				if (customLoader == null)
				{
					SaveLoadProfilePortraits.CargarThumbnail(nombreDeProtrait, ref m_loadedTexture);
				}
				else
				{
					customLoader(nombreDeProtrait, ref m_loadedTexture);
				}
			}
			if (m_loadedTexture != null)
			{
				portrait.texture = m_loadedTexture;
				portrait.enabled = true;
				nombre.text = nombreDeProtrait;
				notFound.gameObject.SetActive(value: false);
				manualMode.gameObject.SetActive(value: false);
				loading.enabled = false;
				m_Modo = Modo.applyed;
				return;
			}
			portrait.enabled = false;
			portrait.texture = null;
			loading.enabled = false;
			if (!flag)
			{
				nombre.text = string.Empty;
				notFound.gameObject.SetActive(value: false);
				manualMode.gameObject.SetActive(value: true);
				m_Modo = Modo.manual;
			}
			else
			{
				nombre.text = nombreDeProtrait;
				notFound.gameObject.SetActive(value: true);
				manualMode.gameObject.SetActive(value: false);
				m_Modo = Modo.notFound;
			}
		}
	}
}

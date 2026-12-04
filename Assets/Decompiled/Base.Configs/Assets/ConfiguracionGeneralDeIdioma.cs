using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using UnityEngine;

namespace Assets
{
	public class ConfiguracionGeneralDeIdioma : Singleton<ConfiguracionGeneralDeIdioma>
	{
		[Serializable]
		public struct UserData
		{
			public int local;

			public static UserData @default => new UserData
			{
				local = 1
			};
		}

		public static class Config
		{
			[Serializable]
			public class Idioma
			{
				public delegate void ChangedHandler(Idioma config, string last, string current);

				private DisplayLocalizacion? m_lastId;

				[ReadOnlyUI]
				[SerializeField]
				private string m_displayCultura;

				private ConfiguracionGeneralDeIdioma m_owner;

				public Localizacion id => Localizacion.US;

				public DisplayLocalizacion displayId => (DisplayLocalizacion)m_owner.current.local;

				public string cultura => "US";

				public string displayCultura => m_displayCultura;

				public event ChangedHandler justChanged;

				public event ChangedHandler changed;

				public void Actualizar()
				{
					if (displayId != m_lastId)
					{
						string current = displayId.ToString();
						string last = m_displayCultura;
						m_displayCultura = current;
						m_lastId = displayId;
						this.justChanged?.Invoke(this, last, current);
						this.changed?.Invoke(this, last, current);
					}
				}

				public void SetDiaplayLang(DisplayLocalizacion idlang)
				{
					m_owner.m_userData.local = (int)idlang;
					m_owner.SaveToDisk();
				}

				public void Init(ConfiguracionGeneralDeIdioma owner)
				{
					m_owner = owner;
					m_displayCultura = displayId.ToString();
					m_lastId = displayId;
				}
			}
		}

		public bool UseDiskData = true;

		[SerializeField]
		private UserData m_userData = UserData.@default;

		public Config.Idioma idioma;

		public UserData current => m_userData;

		public UserData fromDisk => ArchivosEnDisco.GetOrSaveJsonZipped(m_userData, GameFolders.Tipo.config, "Language", ".sav");

		protected override void InitData(bool esEditorTime)
		{
			if (!esEditorTime)
			{
				if (UseDiskData || !Application.isEditor)
				{
					m_userData = fromDisk;
				}
				idioma.Init(this);
			}
		}

		public void SaveToDisk()
		{
			string str = JsonUtility.ToJson(m_userData);
			string filePath = ArchivosEnDisco.ObtenerFilePath(GameFolders.Tipo.config, "Language", ".sav");
			byte[] byteArray = Zipiry.Zip(str);
			ArchivosEnDisco.GuardarADisco(filePath, byteArray);
		}

		private void Update()
		{
			idioma.Actualizar();
		}
	}
}

using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using UnityEngine;

namespace Assets
{
	public sealed class ConfiguracionGeneralDeAudio : Singleton<ConfiguracionGeneralDeAudio>
	{
		[Serializable]
		public struct UserData
		{
			public float master;

			public float ambiente;

			public float voice;

			public float breathing;

			public float skinTouch;

			public float intercouse;

			public static UserData @default => new UserData
			{
				master = 1f,
				skinTouch = 1.1f,
				intercouse = 1.1f,
				ambiente = 1f,
				voice = 0.5f,
				breathing = 0.5f
			};
		}

		public bool UseDiskData = true;

		[SerializeField]
		private UserData m_userData = UserData.@default;

		public UserData current => m_userData;

		public UserData fromDisk => ArchivosEnDisco.GetOrSaveJsonZipped(m_userData, GameFolders.Tipo.config, "Audio", ".sav");

		public float master
		{
			get
			{
				return m_userData.master;
			}
			set
			{
				m_userData.master = value;
			}
		}

		public float ambiente
		{
			get
			{
				return m_userData.ambiente;
			}
			set
			{
				m_userData.ambiente = value;
			}
		}

		public float voice
		{
			get
			{
				return m_userData.voice;
			}
			set
			{
				m_userData.voice = value;
			}
		}

		public float breathing
		{
			get
			{
				return m_userData.breathing;
			}
			set
			{
				m_userData.breathing = value;
			}
		}

		public float skinTouch
		{
			get
			{
				return m_userData.skinTouch;
			}
			set
			{
				m_userData.skinTouch = value;
			}
		}

		public float intercouse
		{
			get
			{
				return m_userData.intercouse;
			}
			set
			{
				m_userData.intercouse = value;
			}
		}

		protected override void InitData(bool esEditorTime)
		{
			if (!esEditorTime && (UseDiskData || !Application.isEditor))
			{
				m_userData = fromDisk;
			}
		}

		public void SaveToDisk()
		{
			string str = JsonUtility.ToJson(m_userData);
			string filePath = ArchivosEnDisco.ObtenerFilePath(GameFolders.Tipo.config, "Audio", ".sav");
			byte[] byteArray = Zipiry.Zip(str);
			ArchivosEnDisco.GuardarADisco(filePath, byteArray);
		}

		private void Update()
		{
			m_userData.master = Mathf.Clamp01(m_userData.master);
			if (m_userData.master != AudioListener.volume)
			{
				AudioListener.volume = m_userData.master;
			}
		}
	}
}

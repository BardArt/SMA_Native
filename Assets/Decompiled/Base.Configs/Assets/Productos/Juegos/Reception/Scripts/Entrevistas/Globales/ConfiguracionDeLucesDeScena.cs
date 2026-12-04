using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using UnityEngine;

namespace Assets.Productos.Juegos.Reception.Scripts.Entrevistas.Globales
{
	public class ConfiguracionDeLucesDeScena : Singleton<ConfiguracionDeLucesDeScena>
	{
		[Serializable]
		public struct User_Data
		{
			public float sunIntensity;

			public float indoorPrimariaIntensity;

			public float indoorSecondaryIntensity;

			public ModoDeLuz spotMode;

			public ModoDeSeguimiento spotModeFolloing;

			public static User_Data @default => new User_Data
			{
				sunIntensity = 1f,
				indoorPrimariaIntensity = 1f,
				indoorSecondaryIntensity = 1f,
				spotMode = ModoDeLuz.statica,
				spotModeFolloing = ModoDeSeguimiento.chest
			};
		}

		public enum ModoDeLuz
		{
			[LabelLocalizado("Static", "US")]
			statica,
			[LabelLocalizado("Following", "US")]
			folloing
		}

		public enum ModoDeSeguimiento
		{
			[LabelLocalizado("Face", "US")]
			face,
			[LabelLocalizado("Chest", "US")]
			chest,
			[LabelLocalizado("Hips", "US")]
			hips
		}

		[SerializeField]
		private User_Data m_User_Data = User_Data.@default;

		public ref User_Data current => ref m_User_Data;

		public User_Data fromDisk => ArchivosEnDisco.GetOrSaveJsonZipped(m_User_Data, GameFolders.Tipo.config, "SceneLighting", ".sav");

		protected override void InitData(bool esEditorTime)
		{
			if (!esEditorTime)
			{
				m_User_Data = fromDisk;
			}
		}

		public void SaveToDisk()
		{
			string str = JsonUtility.ToJson(m_User_Data);
			string filePath = ArchivosEnDisco.ObtenerFilePath(GameFolders.Tipo.config, "SceneLighting", ".sav");
			byte[] byteArray = Zipiry.Zip(str);
			ArchivosEnDisco.GuardarADisco(filePath, byteArray);
		}
	}
}

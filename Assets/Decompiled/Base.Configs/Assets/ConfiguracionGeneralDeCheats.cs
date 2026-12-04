using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using UnityEngine;

namespace Assets
{
	public sealed class ConfiguracionGeneralDeCheats : Singleton<ConfiguracionGeneralDeCheats>
	{
		[Serializable]
		public struct UserData
		{
			public bool activated;

			public bool activateDialogueCheats;

			public float heroinePainGain;

			public float heroineAngerGain;

			public bool heroineIsForgiveness;

			public float heroineReliefGain;

			public float heroineFearGain;

			public bool activatedAppearance;

			public float heroMuscular;

			public float heroFat;

			public float heroThin;

			public float heroOld;

			public float heroHeight;

			public bool activatedPenis;

			public float penisRigidez;

			public float penisLargo;

			public float penisAncho;

			public float heroSensibility;

			public bool heroIsResilience;

			public bool heroSkinActivate;

			public float heroSkinHue;

			public float heroSkinSaturation;

			public float heroSkinValue;

			public static UserData @default => new UserData
			{
				activated = false,
				activateDialogueCheats = false,
				heroinePainGain = 1f,
				heroineAngerGain = 1f,
				heroineIsForgiveness = false,
				heroineReliefGain = 1f,
				heroineFearGain = 1f,
				activatedAppearance = false,
				heroMuscular = 0f,
				heroFat = 0f,
				heroThin = 0f,
				heroOld = 0f,
				heroHeight = 1f,
				activatedPenis = false,
				penisRigidez = 1f,
				penisLargo = 1f,
				penisAncho = 1f,
				heroSensibility = 1f,
				heroIsResilience = false,
				heroSkinActivate = false,
				heroSkinHue = 0.05277778f,
				heroSkinSaturation = 0.53f,
				heroSkinValue = 1f
			};
		}

		[SerializeField]
		[ReadOnlyUI]
		private bool m_activadasCurrentFrame;

		public bool UseDiskData = true;

		[SerializeField]
		private UserData m_userData = UserData.@default;

		[SerializeField]
		private ModificableDeBool m_activadasAND = new ModificableDeBool(DefaultValueDeModificadorAlInstanciar: true);

		[ReadOnlyUI]
		[SerializeField]
		private bool m_existeiaSave;

		public UserData current => m_userData;

		public UserData fromDisk => FromDisk();

		public bool activadas => m_activadasCurrentFrame;

		public float painGainMod
		{
			get
			{
				if (!m_activadasCurrentFrame)
				{
					return 1f;
				}
				return m_userData.heroinePainGain;
			}
		}

		public float reliefGainMod
		{
			get
			{
				if (!m_activadasCurrentFrame)
				{
					return 1f;
				}
				return m_userData.heroineReliefGain;
			}
		}

		public float rageGainMod
		{
			get
			{
				if (!m_activadasCurrentFrame)
				{
					return 1f;
				}
				return m_userData.heroineAngerGain;
			}
		}

		public float fearGainMod
		{
			get
			{
				if (!m_activadasCurrentFrame)
				{
					return 1f;
				}
				return m_userData.heroineFearGain;
			}
		}

		public bool appearanceCheatActivated
		{
			get
			{
				if (activadas)
				{
					return m_userData.activatedAppearance;
				}
				return false;
			}
		}

		public bool skinCheatActivated
		{
			get
			{
				if (activadas)
				{
					return m_userData.heroSkinActivate;
				}
				return false;
			}
		}

		public bool penisCheatActivated
		{
			get
			{
				if (activadas)
				{
					return m_userData.activatedPenis;
				}
				return false;
			}
		}

		public float penisRigidezMod
		{
			get
			{
				if (!penisCheatActivated)
				{
					return 1f;
				}
				return Mathf.Clamp(m_userData.penisRigidez, 0.01f, 100f);
			}
		}

		public float penisLargoMod
		{
			get
			{
				if (!penisCheatActivated)
				{
					return 1f;
				}
				return Mathf.Clamp(m_userData.penisLargo, 0.01f, 100f);
			}
		}

		public float penisAnchoMod
		{
			get
			{
				if (!penisCheatActivated)
				{
					return 1f;
				}
				return Mathf.Clamp(m_userData.penisAncho, 0.01f, 100f);
			}
		}

		public float heroPenisPlacerGainMod
		{
			get
			{
				if (!penisCheatActivated)
				{
					return 1f;
				}
				return Mathf.Clamp(m_userData.heroSensibility, 0.01f, 100f);
			}
		}

		public bool heroResisteEyaculaciones
		{
			get
			{
				if (!penisCheatActivated)
				{
					return false;
				}
				return m_userData.heroIsResilience;
			}
		}

		public bool useCheatDialogueOptions
		{
			get
			{
				if (activadas)
				{
					return m_userData.activateDialogueCheats;
				}
				return false;
			}
		}

		public ModificableDeBool activadasAND => m_activadasAND;

		public bool primeraVez => !m_existeiaSave;

		public event Action<ConfiguracionGeneralDeCheats> changed;

		private UserData FromDisk()
		{
			bool existeiaSave;
			return FromDisk(out existeiaSave);
		}

		private UserData FromDisk(out bool existeiaSave)
		{
			return ArchivosEnDisco.GetOrSaveJsonZipped(m_userData, GameFolders.Tipo.config, "Cheats", ".sav", out existeiaSave);
		}

		protected override void InitData(bool esEditorTime)
		{
			if (!esEditorTime && (UseDiskData || !Application.isEditor))
			{
				UseDiskData = true;
				m_userData = FromDisk(out m_existeiaSave);
			}
		}

		public void SaveToDisk()
		{
			try
			{
				string str = JsonUtility.ToJson(m_userData);
				string filePath = ArchivosEnDisco.ObtenerFilePath(GameFolders.Tipo.config, "Cheats", ".sav");
				byte[] byteArray = Zipiry.Zip(str);
				ArchivosEnDisco.GuardarADisco(filePath, byteArray);
			}
			finally
			{
				OnChangedByUser();
			}
		}

		private void Update()
		{
			m_activadasCurrentFrame = m_activadasAND.And(m_userData.activated);
		}

		public void OnChangedByUser()
		{
			this.changed?.Invoke(this);
		}

		public void OverrideUserData(UserData d)
		{
			m_userData = d;
		}
	}
}

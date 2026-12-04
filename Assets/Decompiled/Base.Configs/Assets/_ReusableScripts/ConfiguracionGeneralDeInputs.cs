using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Assets._ReusableScripts
{
	public sealed class ConfiguracionGeneralDeInputs : Singleton<ConfiguracionGeneralDeInputs>
	{
		[Serializable]
		public class Axis1D : Input1DPolarizada
		{
			[SerializeField]
			private Sensivilidad1DPolarizada m_data;

			public float sensivilidadGeneral
			{
				get
				{
					return m_data.general;
				}
				set
				{
					m_data.general = value;
				}
			}

			public float sensivilidadPostiva
			{
				get
				{
					return m_data.postiva;
				}
				set
				{
					m_data.postiva = value;
				}
			}

			public float sensivilidadNegativa
			{
				get
				{
					return m_data.negativa;
				}
				set
				{
					m_data.negativa = value;
				}
			}

			public override bool inverted
			{
				get
				{
					return m_data.inverted;
				}
				set
				{
					m_data.inverted = value;
				}
			}

			protected override Sensivilidad1DPolarizada ownDat
			{
				get
				{
					return m_data;
				}
				set
				{
					m_data = value;
				}
			}

			public float Obtener(float currentAxis)
			{
				if (currentAxis > 0f)
				{
					return sensivilidadPostiva * sensivilidadGeneral;
				}
				if (currentAxis < 0f)
				{
					return sensivilidadNegativa * sensivilidadGeneral;
				}
				return 0f;
			}
		}

		[Serializable]
		public class Axis2D : Input2D
		{
			[SerializeField]
			private Sensivilidad2D m_data;

			public float sensivilidadGeneral
			{
				get
				{
					return m_data.general;
				}
				set
				{
					m_data.general = value;
				}
			}

			public float sensivilidadX
			{
				get
				{
					return m_data.x;
				}
				set
				{
					m_data.x = value;
				}
			}

			public float sensivilidadY
			{
				get
				{
					return m_data.y;
				}
				set
				{
					m_data.y = value;
				}
			}

			public override bool inverted
			{
				get
				{
					return m_data.inverted;
				}
				set
				{
					m_data.inverted = value;
				}
			}

			protected override Sensivilidad2D ownDat
			{
				get
				{
					return m_data;
				}
				set
				{
					m_data = value;
				}
			}
		}

		[Serializable]
		public abstract class Input2D : Input
		{
			protected abstract Sensivilidad2D ownDat { get; set; }

			internal void Init(ConfiguracionGeneralDeInputs generalConfig, Sensivilidad2D data)
			{
				Init(generalConfig);
				ownDat = data;
			}

			internal void Actualizar(ref Sensivilidad2D referenciaData)
			{
				referenciaData = ownDat;
			}
		}

		[Serializable]
		public abstract class Input1DPolarizada : Input
		{
			protected abstract Sensivilidad1DPolarizada ownDat { get; set; }

			internal void Init(ConfiguracionGeneralDeInputs generalConfig, Sensivilidad1DPolarizada data)
			{
				Init(generalConfig);
				ownDat = data;
			}

			internal void Actualizar(ref Sensivilidad1DPolarizada referenciaData)
			{
				referenciaData = ownDat;
			}
		}

		[Serializable]
		public abstract class Input
		{
			[NonSerialized]
			protected ConfiguracionGeneralDeInputs m_generalConfig;

			public bool active = true;

			public abstract bool inverted { get; set; }

			internal void Init(ConfiguracionGeneralDeInputs generalConfig)
			{
				m_generalConfig = generalConfig;
			}
		}

		[Serializable]
		public struct User_Data
		{
			public Sensivilidad2D worldMovement;

			public Sensivilidad2D viewportMovement;

			public Sensivilidad2D viewportRotation;

			public Sensivilidad2D viewMovement;

			public Sensivilidad1DPolarizada deepMovement;

			public Sensivilidad2D poseEditingMovement;

			public Sensivilidad2D poseEditingRotation;

			public bool useLegacyHandRotation;

			public static User_Data @default => new User_Data
			{
				worldMovement = Sensivilidad2D.@default,
				viewportMovement = Sensivilidad2D.@default,
				viewportRotation = Sensivilidad2D.@default,
				viewMovement = Sensivilidad2D.@default,
				deepMovement = Sensivilidad1DPolarizada.@default,
				poseEditingMovement = Sensivilidad2D.@default,
				poseEditingRotation = Sensivilidad2D.@default,
				useLegacyHandRotation = false
			};
		}

		[Serializable]
		public struct Sensivilidad1DPolarizada
		{
			public bool inverted;

			public float general;

			public float postiva;

			public float negativa;

			public static Sensivilidad1DPolarizada @default => new Sensivilidad1DPolarizada
			{
				general = 1f,
				postiva = 1f,
				negativa = 1f
			};
		}

		[Serializable]
		public struct Sensivilidad2D
		{
			public bool inverted;

			public float general;

			public float x;

			public float y;

			public static Sensivilidad2D @default => new Sensivilidad2D
			{
				general = 1f,
				x = 1f,
				y = 1f
			};
		}

		[Serializable]
		[Obsolete("", true)]
		public class Sensivilidad
		{
			[SerializeField]
			[Range(0f, 10f)]
			private float m_mod = 0.5f;

			[SerializeField]
			[Range(0f, 9999999f)]
			private float m_valor = 1000f;

			public float valor
			{
				get
				{
					return Mathf.Abs(m_valor);
				}
				set
				{
					m_valor = Mathf.Abs(value);
				}
			}

			public float mod
			{
				get
				{
					return Mathf.Clamp01(m_mod);
				}
				set
				{
					m_mod = Mathf.Clamp01(value);
				}
			}

			public float total => m_valor * m_mod;

			public Sensivilidad()
			{
			}

			public Sensivilidad(float valor)
			{
				this.valor = valor;
			}

			public Sensivilidad(float valor, float mod)
			{
				this.valor = valor;
				this.mod = mod;
			}
		}

		public bool inversedViewInputs;

		private bool m_lastInversedViewInputs;

		public bool UseDiskData = true;

		public Axis2D worldMovement;

		public Axis2D viewportMovement;

		public Axis2D viewportRotation;

		public Axis2D viewMovement;

		public Axis1D deepMovement;

		public Axis2D poseEditingMovement;

		public Axis2D poseEditingRotation;

		[Tooltip("esta data solo sirve en editor time, en runtime se carga constantemente de las configs individuales")]
		[SerializeField]
		private User_Data m_User_Data = User_Data.@default;

		[SerializeField]
		private ModificableDeBool m_cursorOverUIElement = new ModificableDeBool(DefaultValueDeModificadorAlInstanciar: false);

		[ReadOnlyUI]
		[SerializeField]
		private bool m_isCursorOverUIElement;

		[SerializeField]
		private ModificableDeBool m_activoOverallAND = new ModificableDeBool(DefaultValueDeModificadorAlInstanciar: true);

		[SerializeField]
		private bool m_OverallActivado;

		[SerializeField]
		private EventSystem m_EventSystem;

		public User_Data current
		{
			get
			{
				Update();
				return m_User_Data;
			}
		}

		public User_Data fromDisk => ArchivosEnDisco.GetOrSaveJsonZipped(m_User_Data, GameFolders.Tipo.config, "Inputs", ".sav");

		public bool useLegacyHandRotationMode
		{
			get
			{
				return m_User_Data.useLegacyHandRotation;
			}
			set
			{
				m_User_Data.useLegacyHandRotation = value;
			}
		}

		public ModificableDeBool cursorOverUIElement => m_cursorOverUIElement;

		public bool isCursorOverUIElement => m_isCursorOverUIElement;

		public ModificableDeBool activoOverallAND => m_activoOverallAND;

		public bool isActivoOverall => m_OverallActivado;

		public event Action<ConfiguracionGeneralDeInputs, bool> onInversedViewInputsChanged;

		protected override void InitData(bool esEditorTime)
		{
			if (!esEditorTime && (UseDiskData || !Application.isEditor))
			{
				m_User_Data = fromDisk;
			}
			worldMovement.Init(this, m_User_Data.worldMovement);
			viewportMovement.Init(this, m_User_Data.viewportMovement);
			viewportRotation.Init(this, m_User_Data.viewportRotation);
			viewMovement.Init(this, m_User_Data.viewMovement);
			deepMovement.Init(this, m_User_Data.deepMovement);
			poseEditingMovement.Init(this, m_User_Data.poseEditingMovement);
			poseEditingRotation.Init(this, m_User_Data.poseEditingRotation);
		}

		protected override void DoAwake()
		{
			base.DoAwake();
			if (m_EventSystem == null)
			{
				m_EventSystem = EventSystem.current;
			}
			if (m_EventSystem == null)
			{
				throw new ArgumentNullException("m_EventSystem", "m_EventSystem null reference.");
			}
		}

		public void SaveToDisk()
		{
			Update();
			string str = JsonUtility.ToJson(m_User_Data);
			string filePath = ArchivosEnDisco.ObtenerFilePath(GameFolders.Tipo.config, "Inputs", ".sav");
			byte[] byteArray = Zipiry.Zip(str);
			ArchivosEnDisco.GuardarADisco(filePath, byteArray);
		}

		private void Update()
		{
			m_OverallActivado = m_activoOverallAND.And(valor: true);
			if (m_EventSystem != null)
			{
				m_EventSystem.enabled = m_OverallActivado;
			}
			worldMovement.Actualizar(ref m_User_Data.worldMovement);
			viewportMovement.Actualizar(ref m_User_Data.viewportMovement);
			viewportRotation.Actualizar(ref m_User_Data.viewportRotation);
			viewMovement.Actualizar(ref m_User_Data.viewMovement);
			deepMovement.Actualizar(ref m_User_Data.deepMovement);
			poseEditingMovement.Actualizar(ref m_User_Data.poseEditingMovement);
			poseEditingRotation.Actualizar(ref m_User_Data.poseEditingRotation);
			if (inversedViewInputs != m_lastInversedViewInputs)
			{
				this.onInversedViewInputsChanged?.Invoke(this, inversedViewInputs);
				m_lastInversedViewInputs = inversedViewInputs;
			}
			m_isCursorOverUIElement = m_cursorOverUIElement.Or(valor: false);
		}
	}
}

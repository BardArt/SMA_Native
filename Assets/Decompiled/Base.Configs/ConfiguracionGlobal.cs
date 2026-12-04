using System;
using System.Collections.Generic;
using Assets;
using Assets._ReusableScripts.Globales.Mapas;
using UnityEngine;

[CreateAssetMenu(fileName = "ConfiguracionGlobal", menuName = "Objetos/Config/Configuracion Global")]
public class ConfiguracionGlobal : MapaSingleton<ConfiguracionGlobal>
{
	[Serializable]
	public class Layers
	{
		public int @default;

		public int transparentFX = 1;

		[Obsolete("", true)]
		public int boneGizmos = 1;

		public int ground = 11;

		public int skins = 10;

		public int convexSkins = 12;

		public int holePrimario = 14;

		public int holeSegundario = 18;

		public int holeExtras = 24;

		public int penesComplemento = 6;

		public int toSkinConvexCollider = 13;

		public int toSkinCollider = 25;

		public int toTela = 16;

		public int ragdoll = 9;

		[Obsolete("", true)]
		public int ragdollStun = 24;

		[NonSerialized]
		[Obsolete("", true)]
		public int playerRagdoll = 9;

		[NonSerialized]
		[Obsolete("", true)]
		public int npcRagdoll = 24;

		[NonSerialized]
		[Obsolete("", true)]
		public int toPhysicsObjects = 17;

		public int touchingHand = 17;

		public int penes = 15;

		public int characterController = 8;

		public int toCharacterController = 19;

		public int wall = 21;

		public int toRagdoll = 22;

		public int glassWall = 23;

		[NonSerialized]
		[Obsolete("", true)]
		public int toNpcRagdoll_Superficie = 27;

		public int superficieObstaculo = 27;

		public int skinsHairRenders = 28;

		public int skinsRenders = 30;

		public int xRaySkinsRenders = 3;

		public int toCharacterControllerAndToRagdoll = 26;

		public int ui = 5;

		public int ignoreAll = 31;

		[NonSerialized]
		private int? m_layerMaskSombra;

		[NonSerialized]
		private int? m_layerMaskWalls;

		[NonSerialized]
		private int? m_layerMaskSuperficieObstaculo;

		[NonSerialized]
		private int? m_layerMaskGround;

		[NonSerialized]
		private int? m_layerMaskPlayer;

		[NonSerialized]
		private int? m_layerMaskToRagdolls;

		[NonSerialized]
		private int? m_layerMaskAgaintsRagdolls;

		[NonSerialized]
		private int? m_layerMaskToNpcRagdolls;

		[NonSerialized]
		private int? m_layerMaskToSemenNoHoles;

		[NonSerialized]
		private int? m_layerMaskToSemenConHoles;

		[NonSerialized]
		private int? m_layerMaskTocableNoTouchingHand;

		[NonSerialized]
		private int? m_layerDeteccionDePenes;

		[NonSerialized]
		private int? m_layerToMaleInteractionAll;

		[NonSerialized]
		private int? m_layerToMaleInteraction;

		private Dictionary<int, int> m_masksByLayer;

		public int layerDeteccionDePenes
		{
			get
			{
				if (!m_layerDeteccionDePenes.HasValue)
				{
					m_layerDeteccionDePenes = penes.ToLayerMask() | penesComplemento.ToLayerMask();
				}
				return m_layerDeteccionDePenes.Value;
			}
		}

		public int layerToMaleInteractionAll
		{
			get
			{
				if (!m_layerToMaleInteractionAll.HasValue)
				{
					m_layerToMaleInteractionAll = penes.ToLayerMask() | penesComplemento.ToLayerMask() | touchingHand.ToLayerMask();
				}
				return m_layerToMaleInteractionAll.Value;
			}
		}

		public int layerToMaleInteraction
		{
			get
			{
				if (!m_layerToMaleInteraction.HasValue)
				{
					m_layerToMaleInteraction = penesComplemento.ToLayerMask() | touchingHand.ToLayerMask();
				}
				return m_layerToMaleInteraction.Value;
			}
		}

		public int layerMaskToSemenNoHoles
		{
			get
			{
				if (!m_layerMaskToSemenNoHoles.HasValue)
				{
					m_layerMaskToSemenNoHoles = wall.ToLayerMask() | glassWall.ToLayerMask() | skins.ToLayerMask() | convexSkins.ToLayerMask() | holeExtras.ToLayerMask() | superficieObstaculo.ToLayerMask() | touchingHand.ToLayerMask();
				}
				return m_layerMaskToSemenNoHoles.Value;
			}
		}

		public int layerMaskToSemenConHoles
		{
			get
			{
				if (!m_layerMaskToSemenConHoles.HasValue)
				{
					m_layerMaskToSemenConHoles = wall.ToLayerMask() | glassWall.ToLayerMask() | skins.ToLayerMask() | convexSkins.ToLayerMask() | holeExtras.ToLayerMask() | superficieObstaculo.ToLayerMask() | touchingHand.ToLayerMask() | holePrimario.ToLayerMask() | holeSegundario.ToLayerMask();
				}
				return m_layerMaskToSemenConHoles.Value;
			}
		}

		public int layerMaskTocableNoTouchingHand
		{
			get
			{
				if (!m_layerMaskTocableNoTouchingHand.HasValue)
				{
					m_layerMaskTocableNoTouchingHand = wall.ToLayerMask() | glassWall.ToLayerMask() | skins.ToLayerMask() | convexSkins.ToLayerMask() | holeExtras.ToLayerMask() | superficieObstaculo.ToLayerMask() | @default.ToLayerMask() | holePrimario.ToLayerMask() | holeSegundario.ToLayerMask();
				}
				return m_layerMaskTocableNoTouchingHand.Value;
			}
		}

		public int layerMaskSombra
		{
			get
			{
				if (!m_layerMaskSombra.HasValue)
				{
					m_layerMaskSombra = LayerMaskDeLayersQProducenSombra();
				}
				return m_layerMaskSombra.Value;
			}
		}

		public int layerMaskWalls
		{
			get
			{
				if (!m_layerMaskWalls.HasValue)
				{
					m_layerMaskWalls = wall.ToLayerMask() | glassWall.ToLayerMask();
				}
				return m_layerMaskWalls.Value;
			}
		}

		public int layerMaskSuperficieObstaculo
		{
			get
			{
				if (!m_layerMaskSuperficieObstaculo.HasValue)
				{
					m_layerMaskSuperficieObstaculo = superficieObstaculo.ToLayerMask();
				}
				return m_layerMaskSuperficieObstaculo.Value;
			}
		}

		public int layerMaskGround
		{
			get
			{
				if (!m_layerMaskGround.HasValue)
				{
					m_layerMaskGround = ground.ToLayerMask();
				}
				return m_layerMaskGround.Value;
			}
		}

		public int layerMaskCharacters
		{
			get
			{
				if (!m_layerMaskPlayer.HasValue)
				{
					m_layerMaskPlayer = characterController.ToLayerMask();
				}
				return m_layerMaskPlayer.Value;
			}
		}

		public int layerMaskRagdolls
		{
			get
			{
				if (!m_layerMaskToRagdolls.HasValue)
				{
					m_layerMaskToRagdolls = ragdoll.ToLayerMask();
				}
				return m_layerMaskToRagdolls.Value;
			}
		}

		public int layerMaskAgainstCharacters
		{
			get
			{
				if (!m_layerMaskPlayer.HasValue)
				{
					m_layerMaskPlayer = toCharacterController.ToLayerMask() | superficieObstaculo.ToLayerMask();
				}
				return m_layerMaskPlayer.Value;
			}
		}

		public int layerMaskAgainstRagdolls
		{
			get
			{
				if (!m_layerMaskAgaintsRagdolls.HasValue)
				{
					m_layerMaskAgaintsRagdolls = toRagdoll.ToLayerMask() | toCharacterControllerAndToRagdoll.ToLayerMask() | superficieObstaculo.ToLayerMask();
				}
				return m_layerMaskAgaintsRagdolls.Value;
			}
		}

		[Obsolete("", true)]
		public int layerMaskToNpcRagdolls
		{
			get
			{
				if (!m_layerMaskToNpcRagdolls.HasValue)
				{
					m_layerMaskToNpcRagdolls = toRagdoll.ToLayerMask() | toCharacterControllerAndToRagdoll.ToLayerMask() | toNpcRagdoll_Superficie.ToLayerMask();
				}
				return m_layerMaskToNpcRagdolls.Value;
			}
		}

		public void Init()
		{
			layersStatic = new Layers();
		}

		private void InitLAyersDicc()
		{
			if (m_masksByLayer != null && m_masksByLayer.Count == 32)
			{
				return;
			}
			m_masksByLayer = new Dictionary<int, int>();
			for (int i = 0; i < 32; i++)
			{
				int num = 0;
				for (int j = 0; j < 32; j++)
				{
					if (!Physics.GetIgnoreLayerCollision(i, j))
					{
						num |= 1 << j;
					}
				}
				m_masksByLayer.Add(i, num);
			}
		}

		public int MaskForLayer(int layer)
		{
			InitLAyersDicc();
			return m_masksByLayer[layer];
		}

		public int LayerMaskDeLayersQProducenSombra()
		{
			return @default.ToLayerMask() | ground.ToLayerMask() | skins.ToLayerMask() | convexSkins.ToLayerMask() | penes.ToLayerMask() | penes.ToLayerMask() | wall.ToLayerMask() | toRagdoll.ToLayerMask() | toCharacterControllerAndToRagdoll.ToLayerMask() | ragdoll.ToLayerMask();
		}
	}

	public static class Tags
	{
		public const string ignorarCollider = "IgnoreCollider";
	}

	public static Layers layersStatic = new Layers();

	[ReadOnlyUI]
	[SerializeField]
	private string m_lastSaveEditorPath = "Assets";

	public static readonly bool nerfRandomGeneratorDePersonalidad = true;

	public static readonly bool nerfRandomGeneratorDeApariencia = true;

	public string buildVersionA;

	public int buildVersionB;

	public const float maxEmocion = 120f;

	public const float duracionDeOrgasmos = 9f;

	public const int contraccionesPorOrgasmo = 24;

	public const string golpeTag = "golpe";

	public const string rootSceneName = "RootGameScene";

	public const string mainSceneName = "MainGameScene";

	public const string defaultCulture = "US";

	public const Localizacion defaultLocalizacion = Localizacion.US;

	public bool miraCuchi = true;

	[Obsolete]
	public string femaleExpresionBlendShapeSuffix = "$$";

	[Obsolete]
	public string ExpresionFixLabel = "FixExpresionNormals";

	public string SetAditivePoseFacialSourceLabel = "AnimFacialAditiveBase";

	public string SetAditivePoseFacialTargetLabel = "AnimFacialAditiveTarget";

	public string ModFemaleShapeKeysNormalsLabel = "ModFemaleShapeKeysNormals";

	public string ModUnderwearShapeKeysNormalsLabel = "ModUnderwearShapeKeysNormals";

	public string ModRopaShapeKeysNormalsLabel = "ModRopaShapeKeysNormals";

	public string FixBlenderFileBonesLabel = "FixBlenderFileBones";

	public string GuiasFeSkinnedShapedToBody = "GuiasFeSkinnedShapedToBody";

	public string AddGuiasToThisMaleLabel = "AddGuiasToThisMale";

	public string GuiasContainerToMaleLabel = "GuiasContainerToMale";

	public string AddGuiasToThisFemaleLabel = "AddGuiasToThisFemale";

	public string GuiasContainerToFemaleLabel = "GuiasContainerToFemale";

	[Obsolete]
	[Range(0f, 1f)]
	public float modDeExpresionNormals = 0.25f;

	public string lastSaveEditorPath
	{
		get
		{
			m_lastSaveEditorPath = "Assets";
			return m_lastSaveEditorPath;
		}
		set
		{
			m_lastSaveEditorPath = "Assets";
		}
	}

	public Layers layers => layersStatic;

	protected override void OnJuegoLanzado()
	{
		layersStatic.Init();
	}
}

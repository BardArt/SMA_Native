using System;
using System.Collections.Generic;
using Assets.Base.Plugins.Runtime;
using Assets._ReusableScripts.CuchiCuchi.Chars.Mapas;
using Assets._ReusableScripts.CuchiCuchi.Scriptables;
using Assets._ReusableScripts.Miscellaneous;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace Assets._ReusableScripts.CuchiCuchi.Ropa
{
	[CreateAssetMenu(fileName = "MapaDeRopa", menuName = "Objetos/Ropa/MapaDeRopa")]
	public class MapaDeRopa : AplicableScriptable
	{
		[Serializable]
		public class RopaData : GlobalUserData
		{
			public enum InstanceOptions
			{
				todoElPrefab,
				[Obsolete]
				soloSkinnedMeshRenderer,
				[Obsolete]
				soloSkinnedMeshRendererGameObject
			}

			[Serializable]
			public class SkinCollider
			{
				public enum TipoDeMontura
				{
					femaleSkeleton,
					skinSkeleton
				}

				public AssetReference rendererAddress;

				public TipoDeMontura tipoDeMontura;
			}

			[Serializable]
			public class MaterialSlotPar
			{
				public int slot;
			}

			[Serializable]
			public class ShoesConfig
			{
				public bool puedeTenerMedias = true;

				public float toeHeigth;

				public float heelHeigth;

				public float toePoseWeigth = 1f;

				public float heelPoseWeigth = 1f;
			}

			[Serializable]
			public class ProbabilidadConfig
			{
				[Range(0f, 100f)]
				public float chance = 100f;
			}

			[Serializable]
			public class SenosConfig
			{
				[Range(0.9f, 4f)]
				public float modificadorDeFirmeza = 1f;

				[Range(0.25f, 2f)]
				public float modificadorDeLargoDePunta = 1f;

				[Tooltip("menores a zero para aplanar el pezon, mayores a zero para dar forma de pezon custom")]
				[Range(-1f, 1f)]
				public float modificadorDeShapeDePezonV2 = 1f;

				[Tooltip("segun el tamaño de los senos, puede q el efecto de juntar se disminuya")]
				[Range(0f, 1f)]
				public float distanciar = 1f;
			}

			[Serializable]
			public class NalgasConfig
			{
				[Range(0.9f, 4f)]
				public float modificadorDeFirmeza = 1f;
			}

			[Serializable]
			public class VagConfig
			{
				[Tooltip("Achica verticalmente la vag")]
				[Range(0f, 1f)]
				public float estrechuraVertical;

				[Tooltip("Achica horizontalmente la vag")]
				[Range(0f, 1f)]
				public float estrechuraHorizontal;

				[Range(0f, 2f)]
				public float modificadorDeDesgaste = 1f;
			}

			[Serializable]
			public class AnusConfig
			{
				[Range(0f, 2f)]
				public float modificadorDeDesgaste = 1f;
			}

			[Serializable]
			public class CustomScript
			{
				[AssemblyQualifiedName]
				public string assemblyQualifiedName;
			}

			[Serializable]
			public class Interacciones
			{
				[Serializable]
				public class FixShapes
				{
					public AnimationCurve inOut1x1Curve;

					public string shapeName;
				}

				public Interaciones id;

				[Obsolete("", true)]
				[HideInInspector]
				[EnumID(typeof(RopaPreSetId))]
				private int m_subPrendaID;

				[ComboBox(typeof(ProveedorPiezasDeRopaIDAttribute))]
				public string subPrendaIDString;

				public string shapeName;

				public List<FixShapes> fixes = new List<FixShapes>();

				[Obsolete("", true)]
				public int subPrendaID => m_subPrendaID;
			}

			public bool nombreEsSingular;

			public bool nombreEsPlural;

			public int cantidadDeMateriales = 1;

			public InstanceOptions comoInstanciar;

			[ClassExtends(typeof(PiezaDeRopaBase))]
			public SerializableType tipo;

			public List<CustomScript> customScripts;

			[Obsolete("", true)]
			[HideInInspector]
			[EnumID(typeof(RopaPreSetId))]
			private int m_id;

			[HideInInspector]
			[EnumID(typeof(RopaPreSetId))]
			private int m_idParaMateriales;

			[ComboBox(typeof(ProveedorPiezasDeRopaIDAttribute))]
			public string idParaMaterialesString;

			public AssetReference prefabAddress;

			[SerializeField]
			private GameObject m_inGamePrefab;

			public AssetReference armatureAddress;

			public List<SkinCollider> skinsToColliders = new List<SkinCollider>();

			public RopaLayer layer = RopaLayer.ropa;

			public RopaPosicion posicion;

			public RopaCubre cubreFlag;

			public Sexo paraSexo;

			public TipoDePrenda tipoDePrenda;

			public ItemQuality itemQuality = ItemQuality.Common;

			public float semenDistanceCastAdd;

			public List<Interacciones> interacciones = new List<Interacciones>();

			[NonSerialized]
			private string m_skinName;

			public ProbabilidadConfig probabilidadConfig = new ProbabilidadConfig();

			public SkinConfig skinConfig = new SkinConfig();

			public ShoesConfig shoesConfig = new ShoesConfig();

			public SenosConfig senosConfig = new SenosConfig();

			public NalgasConfig nalgasConfig = new NalgasConfig();

			public VagConfig vagConfig = new VagConfig();

			public AnusConfig anusConfig = new AnusConfig();

			[Obsolete("", true)]
			public sealed override int id => m_id;

			public int idParaMateriales => m_idParaMateriales;

			[Obsolete("", true)]
			public RopaPreSetId enumID => (RopaPreSetId)m_id;

			public GameObject inGamePrefab
			{
				get
				{
					return m_inGamePrefab;
				}
				set
				{
					m_inGamePrefab = value;
				}
			}

			public bool usaTessellation => skinConfig.usarTessellation;

			public List<NormalRecalculadorBoneMap.Tipo> recalculadores => skinConfig.recalculadores;

			public string skinName => m_skinName;

			public bool Cubre(RopaCubre cubre)
			{
				return ((int)cubreFlag).HasFlag((int)cubre);
			}

			protected sealed override void OnInit()
			{
				if (string.IsNullOrEmpty(prefabAddress?.AssetGUID) && m_inGamePrefab == null)
				{
					throw new ArgumentNullException("prefab", "prefab null reference.");
				}
				if (!nombreEsSingular && !nombreEsPlural)
				{
					Debug.LogError("DialogoInfoParteDelCuerpo no es para plurar ni singular: " + nombreCompleto);
				}
			}

			public void SetSkinName(GameObject instance)
			{
				m_skinName = instance.name + "[" + base.stringId + "]";
			}

			protected override void OnInitiatedID()
			{
			}

			protected sealed override bool OnIsPreInitValid()
			{
				if (string.IsNullOrEmpty(prefabAddress.AssetGUID))
				{
					return m_inGamePrefab != null;
				}
				return true;
			}

			protected sealed override bool OnIsPostInitValid()
			{
				return true;
			}
		}

		public enum TipoDePrenda
		{
			None = 0,
			underwearInferior = 1,
			underwearSuperior = 2,
			underwearSuperiorAccessories = 11,
			underwearInferiorAccessories = 12,
			inferior = 3,
			superior = 4,
			shoes = 5,
			superiorExterior = 6,
			swimsuit = 7,
			accessories = 9,
			glases = 10,
			socks = 8,
			gloves = 13,
			hat = 14
		}

		public enum RopaPreSetId
		{
			None = 0,
			boxers_Old = 1,
			camisote_Old = 2,
			skirt_Old = 3,
			camisa_Old = 4,
			pantalonFlojoConCorrea_Old = 5,
			slip_ons_Old = 6,
			tennis_Old = 7,
			boyshorts = 9911,
			boyshorts_Thong = 9912,
			g_String = 9913,
			thong = 9914,
			underwearClassic = 9915,
			bra = 99011,
			braSinTiras = 99012,
			braMediaCopa = 99013,
			minFaldaAjustada = 99101,
			faldaAjustada = 99102,
			pantalones = 99103,
			pantalonesAjustados = 99104,
			shorts = 99105,
			camisa = 99201,
			camisole = 99202,
			camisoleSinTiras = 99203,
			HenleyLongsleeveCorto = 99204,
			HenleyLongsleeveLargo = 99205,
			blazer = 99301,
			cardigan = 99302,
			botas = 990001,
			flipFlops = 990002,
			loafers = 990003,
			sandals = 990004,
			slipOns = 990005,
			sneakers = 990006,
			swimsuit1 = 991001,
			socks = 992001,
			veiledStockings = 992002,
			sexyBra1 = 991003,
			sexyPanties1 = 991004,
			sexyGloves1 = 991005,
			glasesCatEye = 993001,
			glasesSquare = 993002,
			glasesRound = 993003,
			bracelet1 = 994001,
			necklace1 = 994002,
			boyshorts_ExposeAss = 991101,
			boyshorts_ExposeVagAnus = 991102,
			boyshorts_ExposeAss_ExposeVagAnus = 991103,
			boyshorts_Thong_ExposeVagAnus = 991201,
			g_String_ExposeVagAnus = 991301,
			g_String_ExposeAss_ExposeVagAnus = 991302,
			thong_ExposeVagAnus = 991401,
			thong_ExposeAss_ExposeVagAnus = 991402,
			underwearClassic_ExposeAss = 991501,
			underwearClassic_ExposeVagAnus = 991502,
			underwearClassic_ExposeAss_ExposeVagAnus = 991503,
			bra_ExposeNipples = 9901101,
			bra_ExposeNipples_ExposeShoulders = 9901102,
			braSinTiras_ExposeNipples = 9901201,
			shorts_ExposeAss = 9910501,
			shorts_PullDownHalf = 9910502,
			shorts_ExposeAss_ExposeVagAnus = 9910503,
			shorts_PullDown = 9910504,
			pantalonesAjustados_PullDownHalf = 9910401,
			pantalonesAjustados_PullDown = 9910402,
			pantalones_Open = 9910301,
			pantalones_PullDown = 9910302,
			minFaldaAjustada_PulledUpHalf = 9910101,
			minFaldaAjustada_PulledUp = 9910102,
			faldaAjustada_PulledUpHalf = 9910201,
			faldaAjustada_PulledUp = 9910202,
			camisa_OpenHalf = 9920101,
			camisa_Open = 9920102,
			camisole_PullDown = 9920201,
			camisoleSinTiras_PullDown = 9920301,
			HenleyLongsleeveCorto_PulledUpHalf = 9920401,
			HenleyLongsleeveCorto_PulledUp = 9920402,
			HenleyLongsleeveLargo_PulledUpHalf = 9920501,
			HenleyLongsleeveLargo_PulledUp = 9920502
		}

		public enum Interaciones
		{
			None,
			exposeLegL,
			exposeLegR,
			exposeAssL,
			exposeAssR,
			exposeAssSideL,
			exposeAssSideR,
			exposeVagAnusL,
			exposeVagAnusR,
			exposeNipplesL,
			exposeNipplesR,
			exposeShouldersL,
			exposeShouldersR,
			exposeAssHalf1L,
			exposeAssHalf1R,
			exposeAssHalf2L,
			exposeAssHalf2R,
			pullDownAssHalf1L,
			pullDownAssHalf1R,
			pullDownAssHalf2L,
			pullDownAssHalf2R,
			exposeCrotchF,
			pullDownAssL,
			pullDownAssR,
			exposeTorzoHalf1F,
			exposeTorzoHalf2F,
			exposeTorzoHalf1B,
			exposeTorzoHalf2B,
			exposeChestLateralHalf1L,
			exposeChestLateralHalf1R,
			exposeChestLateralHalf2L,
			exposeChestLateralHalf2R,
			exposeHipsHalf1L,
			exposeHipsHalf1R,
			exposeHipsHalf2L,
			exposeHipsHalf2R
		}

		[SerializeField]
		private List<RopaData> m_piezas = new List<RopaData>();

		public List<RopaData> piezas => m_piezas;

		private void OnValidate()
		{
			for (int i = 0; i < m_piezas.Count; i++)
			{
				m_piezas[i]?.TryInitID();
			}
		}
	}
}

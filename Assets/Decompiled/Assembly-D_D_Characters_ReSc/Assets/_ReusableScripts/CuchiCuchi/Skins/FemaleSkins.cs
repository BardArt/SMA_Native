using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Base.BeachGirl.Mapas.Materiales.Runtime;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.BeachGirl;
using Assets.TValle.BeachGirl.Runtime.PhysicsScripts;
using Assets.TValle.BeachGirl.Runtime.PhysicsScripts.Chains.CharacterScripts.Boquita;
using Assets.TValle.BeachGirl.Runtime.PhysicsScripts.Chains.CharacterScripts.Nariz;
using Assets.TValle.BeachGirl.Runtime.Skins;
using Assets._ReusableScripts.CuchiCuchi.Characters.PhysicsAndBonesScripts.Nalgas;
using Assets._ReusableScripts.CuchiCuchi.Characters.Skins;
using Assets._ReusableScripts.CuchiCuchi.Characters.Skins.Collisiones;
using Assets._ReusableScripts.CuchiCuchi.Characters.Skins.Semen;
using Assets._ReusableScripts.CuchiCuchi.Chars;
using Assets._ReusableScripts.CuchiCuchi.Chars.Mapas;
using Assets._ReusableScripts.CuchiCuchi.Chars.Materiales.Mapas;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using Assets._ReusableScripts.CuchiCuchi.Particulas;
using Assets._ReusableScripts.CuchiCuchi.Particulas.Skins;
using Assets._ReusableScripts.CuchiCuchi.PhysicsAndBonesScripts;
using Assets._ReusableScripts.CuchiCuchi.PhysicsAndBonesScripts.Anuss;
using Assets._ReusableScripts.CuchiCuchi.PhysicsAndBonesScripts.Nalgas;
using Assets._ReusableScripts.CuchiCuchi.PhysicsAndBonesScripts.Tetas;
using Assets._ReusableScripts.CuchiCuchi.PhysicsAndBonesScripts.Vags;
using Assets._ReusableScripts.CuchiCuchi.Scriptables;
using Assets._ReusableScripts.CuchiCuchi.Skins.ArmaduresSkins;
using Assets._ReusableScripts.CuchiCuchi.Skins.Holes;
using Assets._ReusableScripts.CuchiCuchi.Skins.Scriptables;
using Assets._ReusableScripts.CuchiCuchi.Skins.Semen;
using Assets._ReusableScripts.Globales.Mapas;
using Assets._ReusableScripts.Globales.Updater;
using Assets._ReusableScripts.Miscellaneous.Activables;
using Assets._ReusableScripts.Sonidos;
using TValle.BeachGirl.Runtime.Colliders;
using UnityEngine;
using UnityEngine.Rendering;

namespace Assets._ReusableScripts.CuchiCuchi.Skins
{
	public class FemaleSkins : ArmatureSkinsClasificada, IFemaleSkins, IHitSkinnedCharacter, ISkinnedCharacter, IComponentStartable, IComponentAwakeable, ICreadorDeCollidersParaManosProducer
	{
		[Serializable]
		public class HitSkins
		{
			public class ManualUpdatePartes
			{
				public ParManualDynamic brazos = new ParManualDynamic();

				public ParManualDynamic anteBrazos = new ParManualDynamic();

				public ParManualDynamic piernas = new ParManualDynamic();

				public ParManualDynamic canillas = new ParManualDynamic();

				public bool updateAll;

				private List<ParManualDynamic> pares = new List<ParManualDynamic>();

				private int lastIndex = -1;

				public void Init()
				{
					pares.Add(brazos);
					pares.Add(anteBrazos);
					pares.Add(piernas);
					pares.Add(canillas);
				}

				public void FlagToBakeNext()
				{
					if (pares.Count != 0)
					{
						int num = lastIndex + 1;
						if (num >= pares.Count)
						{
							num = 0;
						}
						FlagToBakePar(pares[num]);
						lastIndex = num;
					}
				}

				public void FlagToBakeAll()
				{
					foreach (ParManualDynamic pare in pares)
					{
						FlagToBakePar(pare);
					}
				}

				public void FlagTouchedToBake()
				{
					for (int i = 0; i < pares.Count; i++)
					{
						ParManualDynamic p = pares[i];
						if (p.l != null && p.l.enabled && p.l.gameObject.activeInHierarchy && HasActiveCollisions(p.l))
						{
							p.l.flagCanBake = true;
						}
						if (p.r != null && p.r.enabled && p.r.gameObject.activeInHierarchy && HasActiveCollisions(p.r))
						{
							p.r.flagCanBake = true;
						}
					}
				}

				private static bool HasActiveCollisions(ManualDynamicHitSkin skin)
				{
					var hist = skin.historialDeCollisionesContraColliders;
					return hist != null && (hist.lastStateCount > 0 || hist.currentState.count > 0);
				}

				private void FlagToBakePar(ParManualDynamic p)
				{
					if (p.l.enabled && p.l.gameObject.activeInHierarchy)
					{
						p.l.flagCanBake = true;
					}
					if (p.r.enabled && p.r.gameObject.activeInHierarchy)
					{
						p.r.flagCanBake = true;
					}
				}

				[Obsolete("", true)]
				public void UpdateAll()
				{
					foreach (ParManualDynamic pare in pares)
					{
						UpdatePar(pare);
					}
				}

				[Obsolete("", true)]
				private void UpdatePar(ParManualDynamic p)
				{
					if (p.l.enabled && p.l.gameObject.activeInHierarchy)
					{
						p.l.UpdateCollider();
					}
					if (p.r.enabled && p.l.gameObject.activeInHierarchy)
					{
						p.r.UpdateCollider();
					}
				}
			}

			[Serializable]
			public class Partes
			{
				[NonSerialized]
				[Obsolete("", true)]
				public DynamicHitSkin torzoCabezaPiernas;

				public DynamicHitSkin torzo;

				public DynamicHitSkin cabeza;

				public ParManualDynamic brazos = new ParManualDynamic();

				public ParManualDynamic anteBrazos = new ParManualDynamic();

				public ParVsConvex senos000VsConvex = new ParVsConvex();

				public ParVsConvex senos001VsConvex = new ParVsConvex();

				public ParBaseTetas senos000 = new ParBaseTetas();

				public ParMedioTetas senos001 = new ParMedioTetas();

				public ParPezones senos002 = new ParPezones();

				public ParNalgas nalgas = new ParNalgas();

				public ParManualDynamic piernas = new ParManualDynamic();

				public ParManualDynamic canillas = new ParManualDynamic();

				public ParHand manos = new ParHand();

				public ParPie pies = new ParPie();

				public LenguaHitSkin lengua;

				public ParLabiosVaginales labiosVaginales = new ParLabiosVaginales();

				public VagLabioSingleHitSkin labioVaginaleBack;

				public DuoClitoris clitoris;

				public NalgasApertura nalgaAperturas;

				public VagWallsHitSkin vagParedes;

				public AnusWallsHitSkin anusParedes;

				public MultipleSphereProxyHitSkin labios;

				public BocaWallsHitSkin bocaParedes;

				public SingleCapsuleProxyHitSkin nariz;

				public VagFondoHitSkin vagFondo;

				public AnusFondoHitSkin anusFondo;

				public BocaFondoHitSkin bocaFondo;

				public VagAnchoHitSkin vagAncho;

				public AnusAnchoHitSkin anusAncho;

				public BocaAnchoHitSkin bocaAncho;

				public VagEntradaHitSkin vagEntrada;

				public AnusEntradaHitSkin anusEntrada;

				public BocaEntradaHitSkin bocaEntrada;
			}

			[Serializable]
			public class Configs
			{
				public float skinsContactOffset = 0.0066f;

				public bool lenguaCollisionConLabios;

				[NonSerialized]
				[HideInInspector]
				public NalgaJoint.Configuracion nalgasConfig = new NalgaJoint.Configuracion();
			}

			public abstract class Duo<Ta, Tb> where Ta : Skin where Tb : Skin
			{
				public Ta a;

				public Tb b;
			}

			[Serializable]
			public class ParBaseTetas : ParBase<BaseDeTetaSkin>
			{
			}

			[Serializable]
			public class ParMedioTetas : ParBase<MedioDeTetaSkin>
			{
			}

			[Serializable]
			public class ParLabiosVaginales : ParBase<VagLabioMultipleHitSkin>
			{
			}

			[Serializable]
			public class NalgasApertura : ParBase<ApertureNalgasHitSkin>
			{
			}

			[Serializable]
			public class ParPezones : ParBase<PezonHitSkin>
			{
			}

			[Serializable]
			public class ParVsConvex : ParBase<SkinsConvexToConvex>
			{
			}

			public abstract class ParBase<T>
			{
				public T r;

				public T l;

				public T ObtenerParDeSide(Side side)
				{
					switch (side)
					{
					case Side.none:
					case Side.F:
					case Side.B:
						throw new InvalidOperationException();
					case Side.L:
						return l;
					case Side.R:
						return r;
					default:
						throw new ArgumentOutOfRangeException(side.ToString());
					}
				}
			}

			[Serializable]
			public class ParDynamic : ParBase<DynamicHitSkin>
			{
			}

			[Serializable]
			public class ParManualDynamic : ParBase<ManualDynamicHitSkin>
			{
			}

			[Serializable]
			public class ParNalgas : ParBase<NalgaSkin>
			{
			}

			[Serializable]
			public class ParConvexDynamic : ParBase<ConvexDynamicSkin>
			{
			}

			[Serializable]
			public class ParHand : ParBase<HandHitSkin>
			{
			}

			[Serializable]
			public class ParPie : ParBase<PieHitSkin>
			{
			}

			[Serializable]
			public class DuoClitoris : Duo<SingleSphereProxyHitSkin, SingleSphereProxyHitSkin>
			{
			}

			private GameObject m_hitsPrefab;

			[NonSerialized]
			private MapaDeHitParts m_mapa;

			[NonSerialized]
			private int m_layer = 10;

			[NonSerialized]
			private int m_convexLayer = 12;

			[SerializeField]
			private bool m_UseSkins = true;

			[SerializeField]
			private bool m_EnableSkins = true;

			[SerializeField]
			private bool m_UseSemen = true;

			private Dictionary<IHole, HoleFondoHitSkin> m_fondoSkinDeHole = new Dictionary<IHole, HoleFondoHitSkin>();

			private Dictionary<IHole, HoleAnchuraHitSkin> m_anchoSkinDeHole = new Dictionary<IHole, HoleAnchuraHitSkin>();

			private Dictionary<IHole, HoleEntradaHitSkin> m_entradaSkinDeHole = new Dictionary<IHole, HoleEntradaHitSkin>();

			public Configs configs = new Configs();

			[ReadOnlyUI]
			public Partes partes = new Partes();

			[ReadOnlyUI]
			public ManualUpdatePartes manualPartes = new ManualUpdatePartes();

			public List<HitSkinBasica> hitSkins = new List<HitSkinBasica>();

			public List<Collider> skinsColliders = new List<Collider>();

			public List<Collider> vsConvexColliders = new List<Collider>();

			public HashSet<Collider> skinsCollidersSet = new HashSet<Collider>();

			private static List<BodyPartEnum> m_facialPartsList;

			private static List<BodyPartEnum> m_boobsPartsList;

			private static List<BodyPartEnum> m_assPartsList;

			private static List<BodyPartEnum> m_handsPartsList;

			private static List<BodyPartEnum> m_headPartsList;

			private static List<BodyPartEnum> m_chestPartsList;

			private static List<BodyPartEnum> m_waistPartsList;

			private static List<BodyPartEnum> m_hipsPartsList;

			private static List<BodyPartEnum> m_upperLegsPartsList;

			private static List<BodyPartEnum> m_othersPartsList;

			public IReadOnlyDictionary<IHole, HoleFondoHitSkin> fondoSkinDeHole => m_fondoSkinDeHole;

			public IReadOnlyDictionary<IHole, HoleAnchuraHitSkin> anchoSkinDeHole => m_anchoSkinDeHole;

			public IReadOnlyDictionary<IHole, HoleEntradaHitSkin> entradaSkinDeHole => m_entradaSkinDeHole;

			public bool useSkins => m_UseSkins;

			public bool enableSkins => m_EnableSkins;

			public static List<BodyPartEnum> facialPartsList => m_facialPartsList;

			public static List<BodyPartEnum> boobsPartsList => m_boobsPartsList;

			public static List<BodyPartEnum> assPartsList => m_assPartsList;

			public static List<BodyPartEnum> handsPartsList => m_handsPartsList;

			public static List<BodyPartEnum> headPartsList => m_headPartsList;

			public static List<BodyPartEnum> chestPartsList => m_chestPartsList;

			public static List<BodyPartEnum> waistPartsList => m_waistPartsList;

			public static List<BodyPartEnum> hipsPartsList => m_hipsPartsList;

			public static List<BodyPartEnum> upperLegsPartsList => m_upperLegsPartsList;

			public static List<BodyPartEnum> othersPartsList => m_othersPartsList;

			static HitSkins()
			{
				m_facialPartsList = new List<BodyPartEnum>
				{
					BodyPartEnum.boca,
					BodyPartEnum.bocaInterno,
					BodyPartEnum.ceja_L,
					BodyPartEnum.ceja_R,
					BodyPartEnum.frente,
					BodyPartEnum.lengua,
					BodyPartEnum.mandibula,
					BodyPartEnum.mejilla_L,
					BodyPartEnum.mejilla_R,
					BodyPartEnum.nariz,
					BodyPartEnum.ojoInterno_L,
					BodyPartEnum.ojoInterno_R,
					BodyPartEnum.ojo_L,
					BodyPartEnum.ojo_R
				};
				m_boobsPartsList = new List<BodyPartEnum>
				{
					BodyPartEnum.seno_L,
					BodyPartEnum.seno_R,
					BodyPartEnum.pezon_L,
					BodyPartEnum.pezon_R
				};
				m_assPartsList = new List<BodyPartEnum>
				{
					BodyPartEnum.nalga_L,
					BodyPartEnum.nalga_R
				};
				m_handsPartsList = new List<BodyPartEnum>
				{
					BodyPartEnum.mano_L,
					BodyPartEnum.mano_R
				};
				m_headPartsList = new List<BodyPartEnum>
				{
					BodyPartEnum.cabeza,
					BodyPartEnum.cuello,
					BodyPartEnum.ciene_L,
					BodyPartEnum.ciene_R
				};
				m_chestPartsList = new List<BodyPartEnum>
				{
					BodyPartEnum.espalda,
					BodyPartEnum.pecho
				};
				m_waistPartsList = new List<BodyPartEnum>
				{
					BodyPartEnum.cintura,
					BodyPartEnum.abdomen,
					BodyPartEnum.hombligo
				};
				m_hipsPartsList = new List<BodyPartEnum>
				{
					BodyPartEnum.cadera_L,
					BodyPartEnum.cadera_R,
					BodyPartEnum.vientre,
					BodyPartEnum.coxis
				};
				m_upperLegsPartsList = new List<BodyPartEnum>
				{
					BodyPartEnum.pierna_L,
					BodyPartEnum.pierna_R
				};
				m_othersPartsList = new List<BodyPartEnum>();
				foreach (BodyPartEnum value in Enum.GetValues(typeof(BodyPartEnum)))
				{
					m_othersPartsList.Add(value);
				}
				m_othersPartsList.RemoveAll((BodyPartEnum p) => facialPartsList.Contains(p) || boobsPartsList.Contains(p) || assPartsList.Contains(p) || handsPartsList.Contains(p) || headPartsList.Contains(p) || chestPartsList.Contains(p) || waistPartsList.Contains(p) || upperLegsPartsList.Contains(p) || hipsPartsList.Contains(p));
			}

			public void IgnoreCollisions(IList<Collider> others, bool ignore = true)
			{
				ExtendedMonoBehaviour.IgnorarCollisiones(hitSkins, (HitSkinBasica s) => s.skinColliders, others, ignore);
			}

			public void IgnoreCollisions(Collider other, bool ignore = true)
			{
				ExtendedMonoBehaviour.IgnorarCollisiones(hitSkins, (HitSkinBasica s) => s.skinColliders, other, ignore);
			}

			public void Init(FemaleSkins armaSkins)
			{
				if (m_UseSkins)
				{
					m_layer = Singleton<ConfiguracionGeneral>.instance.layers.skins;
					m_convexLayer = Singleton<ConfiguracionGeneral>.instance.layers.convexSkins;
					m_mapa = Singleton<FemaleHeroBodyPartHitCalculador>.instance.hitSkins.mapa;
					m_hitsPrefab = Singleton<FemaleHeroBodyPartHitCalculador>.instance.hitSkins.prefab;
					if (m_mapa == null)
					{
						throw new ArgumentNullException("m_mapa", "m_mapa null reference.");
					}
					if (m_hitsPrefab == null)
					{
						throw new ArgumentNullException("m_hitsPrefab", "m_hitsPrefab null reference.");
					}
					Transform transform = armaSkins.animator.transform.CreateChild("HitSkinsRoot");
					List<SkinnedMeshRenderer> list = new List<SkinnedMeshRenderer>(30);
					m_hitsPrefab.transform.InstantiateChildrenOfType(list, (SkinnedMeshRenderer skinnedMeshRenderer) => m_mapa.ContainsSkinName(skinnedMeshRenderer.name), transform);
					Dictionary<string, SkinnedMeshRenderer> rendersDic = new Dictionary<string, SkinnedMeshRenderer>(list.Count);
					list.ForEach(delegate(SkinnedMeshRenderer skinnedMeshRenderer)
					{
						Transform transform2 = skinnedMeshRenderer.transform.CreateChild(skinnedMeshRenderer.name);
						transform2.parent = skinnedMeshRenderer.transform.parent;
						skinnedMeshRenderer.transform.parent = transform2;
						rendersDic.Add(skinnedMeshRenderer.name, skinnedMeshRenderer);
					});
					MapaDeHitParts.Partes partes = m_mapa.partes;
					this.partes.torzo = Skin.AddSkin<DynamicHitSkin, FemaleSkins>(rendersDic[partes.torzo.name], armaSkins, partes.torzo.skinConfig, changeTransform: false, skinEsRendererParent: true);
					this.partes.cabeza = Skin.AddSkin<DynamicHitSkin, FemaleSkins>(rendersDic[partes.cabeza.name], armaSkins, partes.cabeza.skinConfig, changeTransform: false, skinEsRendererParent: true);
					this.partes.brazos.l = Skin.AddSkin<ManualDynamicHitSkin, FemaleSkins>(rendersDic[partes.brazos.l.name], armaSkins, partes.brazos.l.skinConfig, changeTransform: false, skinEsRendererParent: true);
					this.partes.brazos.r = Skin.AddSkin<ManualDynamicHitSkin, FemaleSkins>(rendersDic[partes.brazos.r.name], armaSkins, partes.brazos.r.skinConfig, changeTransform: false, skinEsRendererParent: true);
					this.partes.anteBrazos.l = Skin.AddSkin<ManualDynamicHitSkin, FemaleSkins>(rendersDic[partes.anteBrazos.l.name], armaSkins, partes.anteBrazos.l.skinConfig, changeTransform: false, skinEsRendererParent: true);
					this.partes.anteBrazos.r = Skin.AddSkin<ManualDynamicHitSkin, FemaleSkins>(rendersDic[partes.anteBrazos.r.name], armaSkins, partes.anteBrazos.r.skinConfig, changeTransform: false, skinEsRendererParent: true);
					this.partes.senos000.l = Skin.AddSkin<BaseDeTetaSkin, FemaleSkins>(rendersDic[partes.senos000.l.name], armaSkins, partes.senos000.l.skinConfig, changeTransform: false, skinEsRendererParent: true);
					this.partes.senos000.r = Skin.AddSkin<BaseDeTetaSkin, FemaleSkins>(rendersDic[partes.senos000.r.name], armaSkins, partes.senos000.r.skinConfig, changeTransform: false, skinEsRendererParent: true);
					this.partes.senos001.l = Skin.AddSkin<MedioDeTetaSkin, FemaleSkins>(rendersDic[partes.senos001.l.name], armaSkins, partes.senos001.l.skinConfig, changeTransform: false, skinEsRendererParent: true);
					this.partes.senos001.r = Skin.AddSkin<MedioDeTetaSkin, FemaleSkins>(rendersDic[partes.senos001.r.name], armaSkins, partes.senos001.r.skinConfig, changeTransform: false, skinEsRendererParent: true);
					Transform skinTransform = transform.CreateChild("PezonHitSkin.L");
					Transform skinTransform2 = transform.CreateChild("PezonHitSkin.R");
					this.partes.senos002.l = Skin.AddSkin<PezonHitSkin, FemaleSkins>(skinTransform, armaSkins, cloneMaterials: false, changeTransform: false);
					this.partes.senos002.r = Skin.AddSkin<PezonHitSkin, FemaleSkins>(skinTransform2, armaSkins, cloneMaterials: false, changeTransform: false);
					this.partes.nalgas.l = Skin.AddSkin<NalgaSkin, FemaleSkins>(rendersDic[partes.nalgas.l.name], armaSkins, partes.nalgas.l.skinConfig, changeTransform: false, skinEsRendererParent: true);
					this.partes.nalgas.r = Skin.AddSkin<NalgaSkin, FemaleSkins>(rendersDic[partes.nalgas.r.name], armaSkins, partes.nalgas.r.skinConfig, changeTransform: false, skinEsRendererParent: true);
					this.partes.piernas.l = Skin.AddSkin<ManualDynamicHitSkin, FemaleSkins>(rendersDic[partes.piernas.l.name], armaSkins, partes.piernas.l.skinConfig, changeTransform: false, skinEsRendererParent: true);
					this.partes.piernas.r = Skin.AddSkin<ManualDynamicHitSkin, FemaleSkins>(rendersDic[partes.piernas.r.name], armaSkins, partes.piernas.r.skinConfig, changeTransform: false, skinEsRendererParent: true);
					this.partes.canillas.l = Skin.AddSkin<ManualDynamicHitSkin, FemaleSkins>(rendersDic[partes.canillas.l.name], armaSkins, partes.canillas.l.skinConfig, changeTransform: false, skinEsRendererParent: true);
					this.partes.canillas.r = Skin.AddSkin<ManualDynamicHitSkin, FemaleSkins>(rendersDic[partes.canillas.r.name], armaSkins, partes.canillas.r.skinConfig, changeTransform: false, skinEsRendererParent: true);
					Transform skinTransform3 = transform.CreateChild("HandHitSkin.L");
					Transform skinTransform4 = transform.CreateChild("HandHitSkin.R");
					this.partes.manos.l = Skin.AddSkin<HandHitSkin, FemaleSkins>(skinTransform3, armaSkins, cloneMaterials: false, changeTransform: false);
					this.partes.manos.r = Skin.AddSkin<HandHitSkin, FemaleSkins>(skinTransform4, armaSkins, cloneMaterials: false, changeTransform: false);
					Transform skinTransform5 = transform.CreateChild("FeetHitSkin.L");
					Transform skinTransform6 = transform.CreateChild("FeetHitSkin.R");
					this.partes.pies.l = Skin.AddSkin<PieHitSkin, FemaleSkins>(skinTransform5, armaSkins, cloneMaterials: false, changeTransform: false);
					this.partes.pies.r = Skin.AddSkin<PieHitSkin, FemaleSkins>(skinTransform6, armaSkins, cloneMaterials: false, changeTransform: false);
					Transform skinTransform7 = transform.CreateChild("LenguaHitSkin");
					this.partes.lengua = Skin.AddSkin<LenguaHitSkin, FemaleSkins>(skinTransform7, armaSkins, cloneMaterials: false, changeTransform: false);
					Transform skinTransform8 = transform.CreateChild("ClitorisHitSkin.Punta");
					Transform skinTransform9 = transform.CreateChild("ClitorisHitSkin.Base");
					this.partes.clitoris.a = Skin.AddSkin<SingleSphereProxyHitSkin, FemaleSkins>(skinTransform8, armaSkins, cloneMaterials: false, changeTransform: false);
					this.partes.clitoris.b = Skin.AddSkin<SingleSphereProxyHitSkin, FemaleSkins>(skinTransform9, armaSkins, cloneMaterials: false, changeTransform: false);
					Transform skinTransform10 = transform.CreateChild("Labio.Vag.R");
					Transform skinTransform11 = transform.CreateChild("Labio.Vag.L");
					this.partes.labiosVaginales.r = Skin.AddSkin<VagLabioMultipleHitSkin, FemaleSkins>(skinTransform10, armaSkins, cloneMaterials: false, changeTransform: false);
					this.partes.labiosVaginales.l = Skin.AddSkin<VagLabioMultipleHitSkin, FemaleSkins>(skinTransform11, armaSkins, cloneMaterials: false, changeTransform: false);
					Transform skinTransform12 = transform.CreateChild("Labio.Vag.Back");
					this.partes.labioVaginaleBack = Skin.AddSkin<VagLabioSingleHitSkin, FemaleSkins>(skinTransform12, armaSkins, cloneMaterials: false, changeTransform: false);
					Transform skinTransform13 = transform.CreateChild("Vag.Hole");
					this.partes.vagParedes = Skin.AddSkin<VagWallsHitSkin, FemaleSkins>(skinTransform13, armaSkins, cloneMaterials: false, changeTransform: false);
					Transform skinTransform14 = transform.CreateChild("Anus.Hole");
					this.partes.anusParedes = Skin.AddSkin<AnusWallsHitSkin, FemaleSkins>(skinTransform14, armaSkins, cloneMaterials: false, changeTransform: false);
					Transform skinTransform15 = transform.CreateChild("NalgaApertuaHitSkin.L");
					Transform skinTransform16 = transform.CreateChild("NalgaApertuaHitSkin.R");
					this.partes.nalgaAperturas.r = Skin.AddSkin<ApertureNalgasHitSkin, FemaleSkins>(skinTransform16, armaSkins, cloneMaterials: false, changeTransform: false);
					this.partes.nalgaAperturas.l = Skin.AddSkin<ApertureNalgasHitSkin, FemaleSkins>(skinTransform15, armaSkins, cloneMaterials: false, changeTransform: false);
					Transform skinTransform17 = transform.CreateChild("Nariz");
					this.partes.nariz = Skin.AddSkin<SingleCapsuleProxyHitSkin, FemaleSkins>(skinTransform17, armaSkins, cloneMaterials: false, changeTransform: false);
					Transform skinTransform18 = transform.CreateChild("Boca.Labios");
					this.partes.labios = Skin.AddSkin<MultipleSphereProxyHitSkin, FemaleSkins>(skinTransform18, armaSkins, cloneMaterials: false, changeTransform: false);
					Transform skinTransform19 = transform.CreateChild("Boca.Hole");
					this.partes.bocaParedes = Skin.AddSkin<BocaWallsHitSkin, FemaleSkins>(skinTransform19, armaSkins, cloneMaterials: false, changeTransform: false);
					Transform skinTransform20 = transform.CreateChild("Vag.Fondo");
					this.partes.vagFondo = Skin.AddSkin<VagFondoHitSkin, FemaleSkins>(skinTransform20, armaSkins, cloneMaterials: false, changeTransform: false);
					Transform skinTransform21 = transform.CreateChild("Anus.Fondo");
					this.partes.anusFondo = Skin.AddSkin<AnusFondoHitSkin, FemaleSkins>(skinTransform21, armaSkins, cloneMaterials: false, changeTransform: false);
					Transform skinTransform22 = transform.CreateChild("Boca.Fondo");
					this.partes.bocaFondo = Skin.AddSkin<BocaFondoHitSkin, FemaleSkins>(skinTransform22, armaSkins, cloneMaterials: false, changeTransform: false);
					Transform skinTransform23 = transform.CreateChild("Vag.Ancho");
					this.partes.vagAncho = Skin.AddSkin<VagAnchoHitSkin, FemaleSkins>(skinTransform23, armaSkins, cloneMaterials: false, changeTransform: false);
					Transform skinTransform24 = transform.CreateChild("Anus.Ancho");
					this.partes.anusAncho = Skin.AddSkin<AnusAnchoHitSkin, FemaleSkins>(skinTransform24, armaSkins, cloneMaterials: false, changeTransform: false);
					Transform skinTransform25 = transform.CreateChild("Boca.Ancho");
					this.partes.bocaAncho = Skin.AddSkin<BocaAnchoHitSkin, FemaleSkins>(skinTransform25, armaSkins, cloneMaterials: false, changeTransform: false);
					Transform skinTransform26 = transform.CreateChild("Vag.Entrada");
					this.partes.vagEntrada = Skin.AddSkin<VagEntradaHitSkin, FemaleSkins>(skinTransform26, armaSkins, cloneMaterials: false, changeTransform: false);
					Transform skinTransform27 = transform.CreateChild("Anus.Entrada");
					this.partes.anusEntrada = Skin.AddSkin<AnusEntradaHitSkin, FemaleSkins>(skinTransform27, armaSkins, cloneMaterials: false, changeTransform: false);
					Transform skinTransform28 = transform.CreateChild("Boca.Entrada");
					this.partes.bocaEntrada = Skin.AddSkin<BocaEntradaHitSkin, FemaleSkins>(skinTransform28, armaSkins, cloneMaterials: false, changeTransform: false);
					InitSkins(armaSkins, out var bocaComponent, out var anusComponent, out var vaginaComponent);
					if (m_UseSemen)
					{
						AddSemenParaHitSkins(armaSkins, bocaComponent.hole, anusComponent, vaginaComponent);
					}
					AddToManual();
					transform.ExecDeepChild(delegate(Transform t)
					{
						t.gameObject.layer = m_layer;
					});
					this.partes.nalgas.l.transform.ExecDeepChild(delegate(Transform t)
					{
						t.gameObject.layer = m_convexLayer;
					});
					this.partes.nalgas.r.transform.ExecDeepChild(delegate(Transform t)
					{
						t.gameObject.layer = m_convexLayer;
					});
					this.partes.senos000.l.transform.ExecDeepChild(delegate(Transform t)
					{
						t.gameObject.layer = m_convexLayer;
					});
					this.partes.senos000.r.transform.ExecDeepChild(delegate(Transform t)
					{
						t.gameObject.layer = m_convexLayer;
					});
					this.partes.senos001.l.transform.ExecDeepChild(delegate(Transform t)
					{
						t.gameObject.layer = m_convexLayer;
					});
					this.partes.senos001.r.transform.ExecDeepChild(delegate(Transform t)
					{
						t.gameObject.layer = m_convexLayer;
					});
					this.partes.senos002.l.transform.ExecDeepChild(delegate(Transform t)
					{
						t.gameObject.layer = m_convexLayer;
					});
					this.partes.senos002.r.transform.ExecDeepChild(delegate(Transform t)
					{
						t.gameObject.layer = m_convexLayer;
					});
					list.ForEach(delegate(SkinnedMeshRenderer skinnedMeshRenderer)
					{
						skinnedMeshRenderer.gameObject.layer = Singleton<ConfiguracionGeneral>.instance.layers.ignoreAll;
					});
					BaseDeTetaSkin l = this.partes.senos000.l;
					SkinsConvexToConvex skinsConvexToConvex = transform.CreateChild(l.transform.name, heredarLayer: false).gameObject.AddComponent<SkinsConvexToConvex>();
					skinsConvexToConvex.Init(Singleton<ConfiguracionGeneral>.instance.layers.toSkinConvexCollider, l);
					SonidoProductor sonidoProductor = skinsConvexToConvex.ownCollider.gameObject.AddComponent<SonidoProductor>();
					sonidoProductor.textura = TexturaDeObjetoSonoro.skin;
					sonidoProductor.forma = FormaDeObjetoSonoro.macisa;
					skinsConvexToConvex.ownCollider.gameObject.AddComponent<TocanteObjeto>();
					vsConvexColliders.Add(skinsConvexToConvex.ownCollider);
					this.partes.senos000VsConvex.l = skinsConvexToConvex;
					BaseDeTetaSkin r = this.partes.senos000.r;
					SkinsConvexToConvex skinsConvexToConvex2 = transform.CreateChild(r.transform.name, heredarLayer: false).gameObject.AddComponent<SkinsConvexToConvex>();
					skinsConvexToConvex2.Init(Singleton<ConfiguracionGeneral>.instance.layers.toSkinConvexCollider, r);
					SonidoProductor sonidoProductor2 = skinsConvexToConvex2.ownCollider.gameObject.AddComponent<SonidoProductor>();
					sonidoProductor2.textura = TexturaDeObjetoSonoro.skin;
					sonidoProductor2.forma = FormaDeObjetoSonoro.macisa;
					skinsConvexToConvex2.ownCollider.gameObject.AddComponent<TocanteObjeto>();
					vsConvexColliders.Add(skinsConvexToConvex2.ownCollider);
					this.partes.senos000VsConvex.r = skinsConvexToConvex2;
					MedioDeTetaSkin l2 = this.partes.senos001.l;
					SkinsConvexToConvex skinsConvexToConvex3 = transform.CreateChild(l2.transform.name, heredarLayer: false).gameObject.AddComponent<SkinsConvexToConvex>();
					skinsConvexToConvex3.Init(Singleton<ConfiguracionGeneral>.instance.layers.toSkinConvexCollider, l2);
					SonidoProductor sonidoProductor3 = skinsConvexToConvex3.ownCollider.gameObject.AddComponent<SonidoProductor>();
					sonidoProductor3.textura = TexturaDeObjetoSonoro.skin;
					sonidoProductor3.forma = FormaDeObjetoSonoro.macisa;
					skinsConvexToConvex3.ownCollider.gameObject.AddComponent<TocanteObjeto>();
					vsConvexColliders.Add(skinsConvexToConvex3.ownCollider);
					this.partes.senos001VsConvex.l = skinsConvexToConvex3;
					MedioDeTetaSkin r2 = this.partes.senos001.r;
					SkinsConvexToConvex skinsConvexToConvex4 = transform.CreateChild(r2.transform.name, heredarLayer: false).gameObject.AddComponent<SkinsConvexToConvex>();
					skinsConvexToConvex4.Init(Singleton<ConfiguracionGeneral>.instance.layers.toSkinConvexCollider, r2);
					SonidoProductor sonidoProductor4 = skinsConvexToConvex4.ownCollider.gameObject.AddComponent<SonidoProductor>();
					sonidoProductor4.textura = TexturaDeObjetoSonoro.skin;
					sonidoProductor4.forma = FormaDeObjetoSonoro.macisa;
					skinsConvexToConvex4.ownCollider.gameObject.AddComponent<TocanteObjeto>();
					vsConvexColliders.Add(skinsConvexToConvex4.ownCollider);
					this.partes.senos001VsConvex.r = skinsConvexToConvex4;
					armaSkins.ReIgnoreSkinSelfCollisions();
					if (!m_EnableSkins)
					{
						transform.gameObject.SetActive(value: false);
					}
				}
			}

			private void AddToManual()
			{
				manualPartes.anteBrazos = partes.anteBrazos;
				manualPartes.brazos = partes.brazos;
				manualPartes.canillas = partes.canillas;
				manualPartes.piernas = partes.piernas;
				manualPartes.Init();
			}

			private void InitSkins(FemaleSkins skins, out Boca bocaComponent, out Anus anusComponent, out Vagi vaginaComponent)
			{
				Transform skinsJointsParent = skins.animator.transform.parent.CreateChild("SKinJoints");
				MapaSingletonDeFemaleBones instance = MapaSingleton<MapaSingletonDeFemaleBones>.instance;
				partes.torzo.Init(Singleton<FemaleHeroBodyPartHitCalculador>.instance.ObtenerParteEnumDeHitPart(partes.torzo.name), skins.animator.transform.FindDeepChild(m_mapa.partes.torzo.nombreDeBone), skins.skinPartes.body, Side.none, ManualDynamicHitSkin.BakerType.Heavy);
				hitSkins.Add(partes.torzo);
				partes.cabeza.Init(Singleton<FemaleHeroBodyPartHitCalculador>.instance.ObtenerParteEnumDeHitPart(partes.cabeza.name), skins.animator.transform.FindDeepChild(m_mapa.partes.cabeza.nombreDeBone), skins.skinPartes.body, Side.none, ManualDynamicHitSkin.BakerType.Heavy);
				hitSkins.Add(partes.cabeza);
				partes.brazos.l.Init(Singleton<FemaleHeroBodyPartHitCalculador>.instance.ObtenerParteEnumDeHitPart(partes.brazos.l.name), skins.animator.transform.FindDeepChild(m_mapa.partes.brazos.l.nombreDeBone), skins.skinPartes.body, Side.L, ManualDynamicHitSkin.BakerType.Light);
				hitSkins.Add(partes.brazos.l);
				partes.brazos.r.Init(Singleton<FemaleHeroBodyPartHitCalculador>.instance.ObtenerParteEnumDeHitPart(partes.brazos.r.name), skins.animator.transform.FindDeepChild(m_mapa.partes.brazos.r.nombreDeBone), skins.skinPartes.body, Side.R, ManualDynamicHitSkin.BakerType.Light);
				hitSkins.Add(partes.brazos.r);
				partes.anteBrazos.l.Init(Singleton<FemaleHeroBodyPartHitCalculador>.instance.ObtenerParteEnumDeHitPart(partes.anteBrazos.l.name), skins.animator.transform.FindDeepChild(m_mapa.partes.anteBrazos.l.nombreDeBone), skins.skinPartes.body, Side.L, ManualDynamicHitSkin.BakerType.Light);
				hitSkins.Add(partes.anteBrazos.l);
				partes.anteBrazos.r.Init(Singleton<FemaleHeroBodyPartHitCalculador>.instance.ObtenerParteEnumDeHitPart(partes.anteBrazos.r.name), skins.animator.transform.FindDeepChild(m_mapa.partes.anteBrazos.r.nombreDeBone), skins.skinPartes.body, Side.R, ManualDynamicHitSkin.BakerType.Light);
				hitSkins.Add(partes.anteBrazos.r);
				partes.senos000.l.Init(Side.L, skinsJointsParent, skins.skinPartes.body, new BaseDeTetaJoint.Configuracion());
				hitSkins.Add(partes.senos000.l);
				partes.senos000.r.Init(Side.R, skinsJointsParent, skins.skinPartes.body, new BaseDeTetaJoint.Configuracion());
				hitSkins.Add(partes.senos000.r);
				partes.senos001.l.Init(Side.L, skinsJointsParent, skins.skinPartes.body, partes.senos000.l, new MedioDeTetaJoint.Configuracion());
				hitSkins.Add(partes.senos001.l);
				partes.senos001.r.Init(Side.R, skinsJointsParent, skins.skinPartes.body, partes.senos000.r, new MedioDeTetaJoint.Configuracion());
				hitSkins.Add(partes.senos001.r);
				partes.senos002.r.Init(Side.R, skinsJointsParent, skins.skinPartes.body, partes.senos000.r, partes.senos001.r, new PezonJoint.Configuracion());
				hitSkins.Add(partes.senos002.r);
				partes.senos002.l.Init(Side.L, skinsJointsParent, skins.skinPartes.body, partes.senos000.l, partes.senos001.l, new PezonJoint.Configuracion());
				hitSkins.Add(partes.senos002.l);
				partes.nalgas.l.Init(Side.L, skinsJointsParent, skins.skinPartes.body, configs.nalgasConfig);
				hitSkins.Add(partes.nalgas.l);
				partes.nalgas.r.Init(Side.R, skinsJointsParent, skins.skinPartes.body, configs.nalgasConfig);
				hitSkins.Add(partes.nalgas.r);
				partes.piernas.l.Init(Singleton<FemaleHeroBodyPartHitCalculador>.instance.ObtenerParteEnumDeHitPart(partes.piernas.l.name), skins.animator.transform.FindDeepChild(m_mapa.partes.piernas.l.nombreDeBone), skins.skinPartes.body, Side.L, ManualDynamicHitSkin.BakerType.Light);
				hitSkins.Add(partes.piernas.l);
				partes.piernas.r.Init(Singleton<FemaleHeroBodyPartHitCalculador>.instance.ObtenerParteEnumDeHitPart(partes.piernas.r.name), skins.animator.transform.FindDeepChild(m_mapa.partes.piernas.r.nombreDeBone), skins.skinPartes.body, Side.R, ManualDynamicHitSkin.BakerType.Light);
				hitSkins.Add(partes.piernas.r);
				partes.canillas.l.Init(Singleton<FemaleHeroBodyPartHitCalculador>.instance.ObtenerParteEnumDeHitPart(partes.canillas.l.name), skins.animator.transform.FindDeepChild(m_mapa.partes.canillas.l.nombreDeBone), skins.skinPartes.body, Side.L, ManualDynamicHitSkin.BakerType.Light);
				hitSkins.Add(partes.canillas.l);
				partes.canillas.r.Init(Singleton<FemaleHeroBodyPartHitCalculador>.instance.ObtenerParteEnumDeHitPart(partes.canillas.r.name), skins.animator.transform.FindDeepChild(m_mapa.partes.canillas.r.nombreDeBone), skins.skinPartes.body, Side.R, ManualDynamicHitSkin.BakerType.Light);
				hitSkins.Add(partes.canillas.r);
				partes.manos.l.Init(Side.L, skins.skinPartes.body, skins.m_HandBonesMap);
				hitSkins.Add(partes.manos.l);
				partes.manos.r.Init(Side.R, skins.skinPartes.body, skins.m_HandBonesMap);
				hitSkins.Add(partes.manos.r);
				partes.pies.l.Init(Side.L, skins.skinPartes.body, skins.m_FeetBonesMap);
				hitSkins.Add(partes.pies.l);
				partes.pies.r.Init(Side.R, skins.skinPartes.body, skins.m_FeetBonesMap);
				hitSkins.Add(partes.pies.r);
				partes.lengua.Init(skins.m_LenguaBoneMap, skins.skinPartes.lengua);
				hitSkins.Add(partes.lengua);
				vaginaComponent = skins.GetComponentInChildren<Vagi>();
				anusComponent = skins.GetComponentInChildren<Anus>();
				Clitoris componentInChildren = skins.GetComponentInChildren<Clitoris>();
				if (componentInChildren == null)
				{
					throw new ArgumentNullException("clit", "clit null reference.");
				}
				partes.clitoris.a.Init(componentInChildren.clitorisCollider.punta, Side.none, BodyPartEnum.clitoris, componentInChildren.clitorisPhysics.targetBodyTransform, skins.skinPartes.body, MapaSingleton<ConfiguracionGlobal>.instance.layers.layerToMaleInteraction, QueryTriggerInteraction.Ignore);
				hitSkins.Add(partes.clitoris.a);
				partes.clitoris.b.Init(componentInChildren.clitorisCollider.@base, Side.none, BodyPartEnum.clitoris, componentInChildren.clitorisPhysics.targetBodyTransform, skins.skinPartes.body, MapaSingleton<ConfiguracionGlobal>.instance.layers.layerToMaleInteraction, QueryTriggerInteraction.Ignore);
				hitSkins.Add(partes.clitoris.b);
				NalgaAperturaR componentInChildren2 = skins.GetComponentInChildren<NalgaAperturaR>();
				if (componentInChildren2 == null)
				{
					throw new ArgumentNullException("nalgaAperR", "nalgaAperR null reference.");
				}
				partes.nalgaAperturas.r.Init(vaginaComponent.hole, skins.skinPartes.body, componentInChildren2.mainCollider, Side.R, BodyPartEnum.nalga_R, componentInChildren2.bone, MapaSingleton<ConfiguracionGlobal>.instance.layers.layerToMaleInteraction, QueryTriggerInteraction.Ignore);
				hitSkins.Add(partes.nalgaAperturas.r);
				NalgaAperturaL componentInChildren3 = skins.GetComponentInChildren<NalgaAperturaL>();
				if (componentInChildren3 == null)
				{
					throw new ArgumentNullException("nalgaAperL", "nalgaAperL null reference.");
				}
				partes.nalgaAperturas.l.Init(vaginaComponent.hole, skins.skinPartes.body, componentInChildren3.mainCollider, Side.L, BodyPartEnum.nalga_L, componentInChildren3.bone, MapaSingleton<ConfiguracionGlobal>.instance.layers.layerToMaleInteraction, QueryTriggerInteraction.Ignore);
				hitSkins.Add(partes.nalgaAperturas.l);
				VagLabia componentInChildren4 = skins.GetComponentInChildren<VagLabia>();
				if (componentInChildren4 == null)
				{
					throw new ArgumentNullException("labios", "labios null reference.");
				}
				VagLabiaSide r = componentInChildren4.r;
				if (r == null)
				{
					throw new ArgumentNullException("labio_Side_R", "labio_Side_R null reference.");
				}
				VagLabiaSide l = componentInChildren4.l;
				if (l == null)
				{
					throw new ArgumentNullException("labio_Side_L", "labio_Side_L null reference.");
				}
				Transform transform = skins.animator.GetBoneTransform(HumanBodyBones.Hips).FindDeepChild(Singleton<MapasDeHuesos>.instance.mapas.vagLabiaBonesMap.vagLabiaRoot);
				if (transform == null)
				{
					throw new ArgumentNullException("labios_Root", "labios_Root null reference.");
				}
				partes.labiosVaginales.r.Init(anusComponent.hole, skins.skinPartes.body, r.ObtenerColliders(), Side.R, BodyPartEnum.labiosVaginales, transform, MapaSingleton<ConfiguracionGlobal>.instance.layers.layerToMaleInteraction, QueryTriggerInteraction.Ignore);
				hitSkins.Add(partes.labiosVaginales.r);
				partes.labiosVaginales.l.Init(anusComponent.hole, skins.skinPartes.body, l.ObtenerColliders(), Side.L, BodyPartEnum.labiosVaginales, transform, MapaSingleton<ConfiguracionGlobal>.instance.layers.layerToMaleInteraction, QueryTriggerInteraction.Ignore);
				hitSkins.Add(partes.labiosVaginales.l);
				VagLabiaPoint backPoint = componentInChildren4.backPoint;
				if (backPoint == null)
				{
					throw new ArgumentNullException("labio_Side_Back", "labio_Side_Back null reference.");
				}
				Transform transform2 = skins.animator.GetBoneTransform(HumanBodyBones.Hips).FindDeepChild(Singleton<MapasDeHuesos>.instance.mapas.vagLabiaBonesMap.vagLabiaInBack);
				if (transform2 == null)
				{
					throw new ArgumentNullException("labios_Back_Bone", "labios_Back_Bone null reference.");
				}
				partes.labioVaginaleBack.Init(anusComponent.hole, skins.skinPartes.body, backPoint.ObtenerCollidersDePunto()[0] as SphereCollider, Side.B, BodyPartEnum.labiosVaginales, transform2, MapaSingleton<ConfiguracionGlobal>.instance.layers.layerToMaleInteraction, QueryTriggerInteraction.Ignore);
				hitSkins.Add(partes.labioVaginaleBack);
				VagWallsHitSkin vagParedes = partes.vagParedes;
				vagParedes.Init<VagPointCollider>(vaginaComponent.hole, skins.skinPartes.body, FemalePenetracionTipo.vag);
				hitSkins.Add(vagParedes);
				AnusWallsHitSkin anusParedes = partes.anusParedes;
				anusParedes.Init<HoleWallPointCollider>(anusComponent.hole, skins.skinPartes.body, FemalePenetracionTipo.anus);
				hitSkins.Add(anusParedes);
				SingleCapsuleProxyHitSkin nariz = partes.nariz;
				NarizPhyscis componentInChildren5 = skins.GetComponentInChildren<NarizPhyscis>();
				if (componentInChildren5.narizCollider.colliders.Count == 0)
				{
					throw new InvalidOperationException();
				}
				if (componentInChildren5.narizCollider.colliders.Count > 1)
				{
					Debug.LogError("Skin de nariz esta desarrollado para trabajar con un solo collider");
				}
				CapsuleCollider mainCollider = componentInChildren5.narizCollider.colliders.Where((Collider c) => c is CapsuleCollider).Cast<CapsuleCollider>().First();
				nariz.Init(mainCollider, Side.none, BodyPartEnum.nariz, skins.animator.GetBoneTransform(HumanBodyBones.Head).FindDeepChild(instance.TavoNarizSkinPoint), skins.skinPartes.body, MapaSingleton<ConfiguracionGlobal>.instance.layers.layerToMaleInteraction, QueryTriggerInteraction.Ignore);
				hitSkins.Add(nariz);
				LabiosChain componentInChildren6 = skins.GetComponentInChildren<LabiosChain>();
				if (componentInChildren6 == null)
				{
					throw new ArgumentNullException("labios", "labios null reference.");
				}
				Transform transform3 = skins.animator.GetBoneTransform(HumanBodyBones.Head).FindDeepChild(instance.LabiosRoot);
				if (transform3 == null)
				{
					throw new ArgumentNullException("labios_Root", "labios_Root null reference.");
				}
				List<SphereCollider> colliderss = componentInChildren6.allColliders.Where((Collider c) => c is SphereCollider).Cast<SphereCollider>().ToList();
				partes.labios.Init(colliderss, Side.none, BodyPartEnum.boca, transform3, skins.skinPartes.body, MapaSingleton<ConfiguracionGlobal>.instance.layers.layerToMaleInteraction, QueryTriggerInteraction.Ignore);
				hitSkins.Add(partes.labios);
				bocaComponent = skins.GetComponentInChildren<Boca>();
				if (bocaComponent == null)
				{
					throw new ArgumentNullException("boca", "boca null reference.");
				}
				partes.bocaParedes.Init<HoleWallPointCollider>(bocaComponent.hole, skins.skinPartes.body, FemalePenetracionTipo.facial);
				hitSkins.Add(partes.bocaParedes);
				partes.vagFondo.Init(vaginaComponent.hole, null, FemalePenetracionTipo.vag);
				hitSkins.Add(partes.vagFondo);
				m_fondoSkinDeHole.Add(vaginaComponent.hole, partes.vagFondo);
				partes.anusFondo.Init(anusComponent.hole, null, FemalePenetracionTipo.anus);
				hitSkins.Add(partes.anusFondo);
				m_fondoSkinDeHole.Add(anusComponent.hole, partes.anusFondo);
				partes.bocaFondo.Init(bocaComponent.hole, null, FemalePenetracionTipo.facial);
				hitSkins.Add(partes.bocaFondo);
				m_fondoSkinDeHole.Add(bocaComponent.hole, partes.bocaFondo);
				partes.vagAncho.Init(vaginaComponent.hole, null, FemalePenetracionTipo.vag);
				hitSkins.Add(partes.vagAncho);
				m_anchoSkinDeHole.Add(vaginaComponent.hole, partes.vagAncho);
				partes.anusAncho.Init(anusComponent.hole, null, FemalePenetracionTipo.anus);
				hitSkins.Add(partes.anusAncho);
				m_anchoSkinDeHole.Add(anusComponent.hole, partes.anusAncho);
				partes.bocaAncho.Init(bocaComponent.hole, null, FemalePenetracionTipo.facial);
				hitSkins.Add(partes.bocaAncho);
				m_anchoSkinDeHole.Add(bocaComponent.hole, partes.bocaAncho);
				partes.vagEntrada.Init(vaginaComponent.hole, null, FemalePenetracionTipo.vag);
				hitSkins.Add(partes.vagEntrada);
				m_entradaSkinDeHole.Add(vaginaComponent.hole, partes.vagEntrada);
				partes.anusEntrada.Init(anusComponent.hole, null, FemalePenetracionTipo.anus);
				hitSkins.Add(partes.anusEntrada);
				m_entradaSkinDeHole.Add(anusComponent.hole, partes.anusEntrada);
				partes.bocaEntrada.Init(bocaComponent.hole, null, FemalePenetracionTipo.facial);
				hitSkins.Add(partes.bocaEntrada);
				m_entradaSkinDeHole.Add(bocaComponent.hole, partes.bocaEntrada);
				foreach (HitSkinBasica hitSkin in hitSkins)
				{
					List<Collider> skinColliders = hitSkin.skinColliders;
					for (int num = 0; num < skinColliders.Count; num++)
					{
						Collider item = skinColliders[num];
						if (skinsCollidersSet.Add(item))
						{
							skinsColliders.Add(item);
						}
					}
				}
				foreach (HitSkinBasica hitSkin2 in hitSkins)
				{
					if (hitSkin2 is HitSkin)
					{
						AddTo(hitSkin2.transform);
					}
				}
				AddTo(vaginaComponent.hole.transform);
				AddTo(vaginaComponent.labia.transform);
				AddTo(vaginaComponent.clitoris.transform);
				AddTo(anusComponent.hole.transform);
				AddTo(bocaComponent.transform).otherMassScaleMod.ObtenerModificadorNotNull(skins).valor.valor = 5f;
				AddTo(partes.nariz.boneTarget);
				AddTo(partes.nalgaAperturas.l.boneTarget);
				AddTo(partes.nalgaAperturas.r.boneTarget);
				foreach (Collider skinsCollider in skinsColliders)
				{
					var bodyPart = skinsCollider.GetComponentInParent<BodyPartCollider>();
					if (bodyPart == null || bodyPart.collidersSet == null || !bodyPart.collidersSet.Contains(skinsCollider))
					{
						skinsCollider.contactOffset = configs.skinsContactOffset;
					}
					skinsCollider.hasModifiableContacts = true;
				}
				foreach (HitSkinBasica hitSkin3 in hitSkins)
				{
					if (hitSkin3 is IJoinedHitSkin joinedHitSkin)
					{
						joinedHitSkin.recalculableJoint.ManualStart();
					}
				}
				static ModificadorDeMasaDeContactosUser AddTo(Transform target)
				{
					ModificadorDeMasaDeContactosUser componentNotNull = target.GetComponentNotNull<ModificadorDeMasaDeContactosUser>();
					if (!componentNotNull.isInitiated)
					{
						componentNotNull.InitializedIgnoring();
					}
					return componentNotNull;
				}
			}

			private void AddSemenParaHitSkins(FemaleSkins skins, BocaHole bocaHole, Anus anusComponent, Vagi vaginaComponent)
			{
				foreach (HitSkinBasica hitSkin in hitSkins)
				{
					hitSkin.gameObject.AddComponent<SkinSensibleASemen>();
				}
				bocaHole.GetComponentNotNull<SemenParaBoca>().SetReferences(EmisorToTongue: UnityEngine.Object.Instantiate(Singleton<ColleccionDeParticulas>.instance.emisorParaBocaPrefab, bocaHole.entrada.position, bocaHole.entrada.rotation * Quaternion.AngleAxis(180f, Vector3.up), bocaHole.entrada), Emisor: UnityEngine.Object.Instantiate(Singleton<ColleccionDeParticulas>.instance.emisorParaHolePrefab, bocaHole.entrada.position, bocaHole.entrada.rotation * Quaternion.AngleAxis(180f, Vector3.up), bocaHole.entrada), Owner: (AnimatorCharacter)skins.character, semenRegistrable: partes.bocaFondo.GetComponent<SkinSensibleASemen>());
				anusComponent.hole.GetComponentNotNull<SemenParaAnus>().SetReferences(EmisorSemen: UnityEngine.Object.Instantiate(Singleton<ColleccionDeParticulas>.instance.emisorParaHolePrefab, anusComponent.hole.entrada.position, anusComponent.hole.entrada.rotation * Quaternion.AngleAxis(180f, Vector3.up), anusComponent.hole.entrada), EmisorWater: UnityEngine.Object.Instantiate(Singleton<ColleccionDeParticulas>.instance.emisorParaHoleWaterPrefab, anusComponent.hole.entrada.position, anusComponent.hole.entrada.rotation * Quaternion.AngleAxis(180f, Vector3.up), anusComponent.hole.entrada), Owner: (AnimatorCharacter)skins.character, semenRegistrable: partes.anusFondo.GetComponent<SkinSensibleASemen>());
				vaginaComponent.hole.GetComponentNotNull<SemenParaVag>().SetReferences(EmisorSemen: UnityEngine.Object.Instantiate(Singleton<ColleccionDeParticulas>.instance.emisorParaHolePrefab, vaginaComponent.hole.entrada.position, vaginaComponent.hole.entrada.rotation * Quaternion.AngleAxis(180f, Vector3.up), vaginaComponent.hole.entrada), EmisorWater: UnityEngine.Object.Instantiate(Singleton<ColleccionDeParticulas>.instance.emisorParaHoleWaterPrefab, vaginaComponent.hole.entrada.position, vaginaComponent.hole.entrada.rotation * Quaternion.AngleAxis(180f, Vector3.up), vaginaComponent.hole.entrada), Owner: (AnimatorCharacter)skins.character, semenRegistrable: partes.vagFondo.GetComponent<SkinSensibleASemen>());
			}
		}

		[SerializeField]
		private SkinnedMeshRenderer m_pubesPrefab;

		[SerializeField]
		private SkinnedMeshRenderer m_amigdalasPrefab;

		private SkinnedMeshRenderer m_pubesInstance;

		private SkinnedMeshRenderer m_amigdalasInstance;

		[SerializeField]
		private List<SkinnedMeshRenderer> m_extraMainSkins = new List<SkinnedMeshRenderer>();

		private HandBonesMap m_HandBonesMap;

		private FeetBoneMap m_FeetBonesMap;

		private LenguaBoneMap m_LenguaBoneMap;

		[SerializeField]
		private HitSkins m_HitSkins = new HitSkins();

		public bool updateAllManualHitSkins;

		public bool ignoreCollisionBetweenBreast;

		private bool isFirstUpdate = true;

		private static Action<Collider, Collider> Physics_IgnoreCollision = Physics.IgnoreCollision;

		private new object transform { get; set; }

		public sealed override int updateEvent3Index => 66;

		public SkinnedMeshRenderer amigdalas => m_amigdalasInstance;

		public HitSkins hitSkins => m_HitSkins;

		CreadorDeCollidersParaManos ICreadorDeCollidersParaManosProducer.r => m_HitSkins.partes.manos.r.credorDeColliders;

		CreadorDeCollidersParaManos ICreadorDeCollidersParaManosProducer.l => m_HitSkins.partes.manos.l.credorDeColliders;

		public bool usesHitSkins => m_HitSkins.useSkins;

		public bool enableHitSkins => m_HitSkins.enableSkins;

		IReadOnlyList<IHitSkin> IHitSkinnedCharacter.hitSkins => m_HitSkins.hitSkins;

		protected sealed override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
		}

		protected sealed override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_HandBonesMap = Singleton<MapasDeHuesos>.instance.mapas.handBonesMap;
			m_FeetBonesMap = Singleton<MapasDeHuesos>.instance.mapas.feetBonesMap;
			m_LenguaBoneMap = Singleton<MapasDeHuesos>.instance.mapas.lenguaBoneMap;
			if (m_HandBonesMap == null)
			{
				throw new ArgumentNullException("handBonesMap", "handBonesMap null reference.");
			}
			if (m_FeetBonesMap == null)
			{
				throw new ArgumentNullException("m_FeetBonesMap", "m_FeetBonesMap null reference.");
			}
			if (m_LenguaBoneMap == null)
			{
				throw new ArgumentNullException("m_LenguaBoneMap", "m_LenguaBoneMap null reference.");
			}
			m_HitSkins.Init(this);
		}

		protected sealed override List<SkinnedMeshRenderer> ObtenerMainRenderers()
		{
			if ((bool)m_pubesPrefab)
			{
				m_pubesInstance = UnityEngine.Object.Instantiate(m_pubesPrefab, base.animator.transform.position, base.animator.transform.rotation, base.animator.transform);
				m_pubesInstance.gameObject.name = m_pubesPrefab.name;
			}
			if ((bool)m_amigdalasPrefab)
			{
				m_amigdalasInstance = UnityEngine.Object.Instantiate(m_amigdalasPrefab, base.animator.transform.position, base.animator.transform.rotation, base.animator.transform);
				m_amigdalasInstance.gameObject.name = m_amigdalasPrefab.name;
			}
			foreach (SkinnedMeshRenderer extraMainSkin in m_extraMainSkins)
			{
				UnityEngine.Object.Instantiate(extraMainSkin, base.animator.transform.position, base.animator.transform.rotation, base.animator.transform).gameObject.name = extraMainSkin.name;
			}
			List<SkinnedMeshRenderer> list = new List<SkinnedMeshRenderer>();
			foreach (MapaSingletonDeFemaleMainSkinsConfig.MainSkinConfig mainSkin in MapaSingleton<MapaSingletonDeFemaleMainSkinsConfig>.instance.mainSkins)
			{
				FindRendererAndAdd(mainSkin.ObtenerSkinName(), list);
			}
			if (m_amigdalasInstance != null)
			{
				list.Add(m_amigdalasInstance);
			}
			return list;
		}

		protected sealed override bool EsExtraMainSkin(SkinnedMeshRenderer mainSkin)
		{
			if (!(mainSkin == m_pubesInstance) && !(mainSkin == m_amigdalasInstance))
			{
				return m_extraMainSkins.FirstOrDefault((SkinnedMeshRenderer s) => s.name == mainSkin.name);
			}
			return true;
		}

		protected override void OnMainSkinCreating(Skin s, SkinnedMeshRenderer renderer)
		{
			base.OnMainSkinCreating(s, renderer);
			if (renderer == m_amigdalasInstance)
			{
				s.initConfig.cloneMaterials = false;
			}
		}

		protected override void OnMainSkinCreated(Skin s, SkinnedMeshRenderer renderer)
		{
			base.OnMainSkinCreated(s, renderer);
			if (renderer == m_pubesInstance)
			{
				if (!s.isAwaken)
				{
					s.ManualAwake();
				}
				if (!s.isStared)
				{
					if (!s.customUpdatedConfig.yieldStart)
					{
						s.ManualStart();
					}
					else
					{
						StartCoroutine(s.YieldManualStartFromCourutine());
					}
				}
				EnabableDe componentNotNull = s.GetComponentNotNull<EnabableDe>();
				if (componentNotNull.isBinded)
				{
					throw new InvalidOperationException();
				}
				componentNotNull.Bind(new List<Behaviour> { s }, defaultActiveState: true, GlobalUpdater.UpdateType.update1);
				componentNotNull.gameObject.AddComponent<HidePubesSegunConfiguracion>();
				renderer.shadowCastingMode = ShadowCastingMode.Off;
				Singleton<ConfiguradorDeSkins>.instance.AddComponentesExtras(renderer, base.animator, new SkinConfig
				{
					usarTessellation = true,
					canBeBakedIntoACollider = false,
					canTriangleSurfaceAttachment = false,
					clonarMateriales = false,
					usarVertExmotion = true,
					usarVertExmotionVB = true
				});
			}
			if (!(renderer == m_amigdalasInstance))
			{
				return;
			}
			renderer.sharedMaterial = TextureFieldMaterialLoader.GetFemaleMaterial(MapaSingleton<MapaSingletonDeMainSkins>.instance.body, MapaSingleton<MapaSingletonDeFemaleMateriales>.instance.cabeza, base.animator);
			if (!s.isAwaken)
			{
				s.ManualAwake();
			}
			if (!s.isStared)
			{
				if (!s.customUpdatedConfig.yieldStart)
				{
					s.ManualStart();
				}
				else
				{
					StartCoroutine(s.YieldManualStartFromCourutine());
				}
			}
			GenericShapeKeyCopier.Add(renderer, TextureFieldMaterialLoader.GetFemaleRenderer(MapaSingleton<MapaSingletonDeMainSkins>.instance.body, base.animator) as SkinnedMeshRenderer);
		}

		protected sealed override void PoblarPartes(SkinPartes skinPartes, List<Skin> Skins, List<SkinnedMeshRenderer> mainRenderers)
		{
			MapaSingletonDeFemaleMainSkinsConfig instance = MapaSingleton<MapaSingletonDeFemaleMainSkinsConfig>.instance;
			FindSkinAndAdd(instance.head.ObtenerSkinName(), ref skinPartes.head, Skins);
			FindSkinAndAdd(instance.body.ObtenerSkinName(), ref skinPartes.body, Skins);
			FindSkinAndAdd(instance.scalp.ObtenerSkinName(), ref skinPartes.scalp, Skins);
			FindSkinAndAdd(instance.cejas.ObtenerSkinName(), ref skinPartes.cejas, Skins);
			FindSkinAndAdd(instance.ojos.ObtenerSkinName(), ref skinPartes.ojos, Skins);
			FindSkinAndAdd(instance.lengua.ObtenerSkinName(), ref skinPartes.lengua, Skins);
			FindSkinAndAdd(instance.dientes.ObtenerSkinName(), ref skinPartes.dientes, Skins);
			FindSkinAndAdd(instance.pesones.ObtenerSkinName(), ref skinPartes.pesones, Skins);
		}

		private void FindSkinAndAdd(string name, ref Skin r, List<Skin> Skins)
		{
			Skin skin = Skins.FirstOrDefault((Skin sk) => sk.name == name);
			r = skin;
		}

		private void FindRendererAndAdd(string name, List<SkinnedMeshRenderer> r)
		{
			if (string.IsNullOrEmpty(name))
			{
				return;
			}
			Transform transform = base.animator.transform.FindDeepChild(name);
			if (transform != null)
			{
				SkinnedMeshRenderer component = transform.GetComponent<SkinnedMeshRenderer>();
				if (component != null)
				{
					r.Add(component);
				}
			}
		}

		public void GetConvexColliders(List<MeshCollider> convexCollidersResult)
		{
			if (base.isStared)
			{
				if (m_HitSkins?.partes?.senos000?.l?.dynamicCollider != null)
				{
					convexCollidersResult.Add(m_HitSkins.partes.senos000.l.dynamicCollider);
				}
				if (m_HitSkins?.partes?.senos000?.r?.dynamicCollider != null)
				{
					convexCollidersResult.Add(m_HitSkins.partes.senos000.r.dynamicCollider);
				}
				if (m_HitSkins?.partes?.senos001?.l?.dynamicCollider != null)
				{
					convexCollidersResult.Add(m_HitSkins.partes.senos001.l.dynamicCollider);
				}
				if (m_HitSkins?.partes?.senos001?.l?.dynamicCollider != null)
				{
					convexCollidersResult.Add(m_HitSkins.partes.senos001.r.dynamicCollider);
				}
				if (m_HitSkins?.partes?.nalgas?.l?.dynamicCollider != null)
				{
					convexCollidersResult.Add(m_HitSkins.partes.nalgas.l.dynamicCollider);
				}
				if (m_HitSkins?.partes?.nalgas?.l?.dynamicCollider != null)
				{
					convexCollidersResult.Add(m_HitSkins.partes.nalgas.r.dynamicCollider);
				}
			}
		}

		public static void IgnoreSkinCollisions(HitSkinBasica a, SkinsConvexToConvex b, bool ignorar)
		{
			try
			{
				ExtendedMonoBehaviour.IgnorarCollisiones(b.ownCollider, a.skinColliders, ignorar);
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		public static void IgnoreSkinCollisions(HitSkinBasica a, HitSkinBasica b, bool ignorar = true)
		{
			try
			{
				ExtendedMonoBehaviour.IgnorarCollisiones(a.skinColliders, b.skinColliders, ignorar);
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		public static void IgnoreSkinCollisions(HitSkinBasica a, bool ignorar, params HitSkinBasica[] bs)
		{
			if (!(a == null))
			{
				IgnoreSkinCollisions(a, bs, ignorar);
			}
		}

		public static void IgnoreSkinCollisions(HitSkinBasica a, IList<HitSkinBasica> bs, bool ignorar = true)
		{
			foreach (HitSkinBasica b in bs)
			{
				IgnoreSkinCollisions(a, b, ignorar);
			}
		}

		public sealed override void ReIgnoreSkinSelfCollisions()
		{
			base.ReIgnoreSkinSelfCollisions();
			m_HitSkins.skinsColliders.Colisionar(Physics_IgnoreCollision);
			m_HitSkins.skinsColliders.ColisionarContra(m_HitSkins.vsConvexColliders, Physics_IgnoreCollision);
			BaseDeTetaSkin l = m_HitSkins.partes.senos000.l;
			BaseDeTetaSkin r = m_HitSkins.partes.senos000.r;
			MedioDeTetaSkin l2 = m_HitSkins.partes.senos001.l;
			MedioDeTetaSkin r2 = m_HitSkins.partes.senos001.r;
			SkinsConvexToConvex l3 = m_HitSkins.partes.senos000VsConvex.l;
			SkinsConvexToConvex r3 = m_HitSkins.partes.senos000VsConvex.r;
			SkinsConvexToConvex l4 = m_HitSkins.partes.senos001VsConvex.l;
			SkinsConvexToConvex r4 = m_HitSkins.partes.senos001VsConvex.r;
			IgnoreSkinCollisions(l, r3, ignoreCollisionBetweenBreast);
			IgnoreSkinCollisions(l, r4, ignoreCollisionBetweenBreast);
			IgnoreSkinCollisions(r, l3, ignoreCollisionBetweenBreast);
			IgnoreSkinCollisions(r, l4, ignoreCollisionBetweenBreast);
			IgnoreSkinCollisions(l2, r3, ignoreCollisionBetweenBreast);
			IgnoreSkinCollisions(l2, r4, ignoreCollisionBetweenBreast);
			IgnoreSkinCollisions(r2, l3, ignoreCollisionBetweenBreast);
			IgnoreSkinCollisions(r2, l4, ignoreCollisionBetweenBreast);
			if (m_HitSkins.configs.lenguaCollisionConLabios)
			{
				m_HitSkins.partes.lengua.transform.ExecDeepChild(delegate(Transform transform)
				{
					transform.gameObject.layer = Singleton<ConfiguracionGeneral>.instance.layers.holeExtras;
				});
				ExtendedMonoBehaviour.IgnorarCollisionesV2(m_HitSkins.partes.lengua.skinColliders, m_HitSkins.partes.labios.skinColliders, ignorar: false);
			}
		}

		public sealed override void IgnoreSkinCollisionsVersus(Collider other, bool ignore = true)
		{
			base.IgnoreSkinCollisionsVersus(other, ignore);
			ExtendedMonoBehaviour.IgnorarCollisionesV2(other, m_HitSkins.skinsColliders, ignore);
		}

		public sealed override bool ContineCollider(Collider col)
		{
			if (!base.ContineCollider(col))
			{
				return m_HitSkins.skinsCollidersSet.Contains(col);
			}
			return true;
		}

		public sealed override void OnUpdateEvent3()
		{
			if (isFirstUpdate)
			{
				m_HitSkins.manualPartes.FlagToBakeAll();
				isFirstUpdate = false;
			}
			else
			{
				m_HitSkins.manualPartes.FlagToBakeNext();
				if (updateAllManualHitSkins)
				{
					m_HitSkins.manualPartes.FlagTouchedToBake();
				}
			}
		}

		event Action<object> IFemaleSkins.mainSkinsAdded
		{
			add => base.mainSkinsAdded += value;
			remove => base.mainSkinsAdded -= value;
		}

		event Action<ArmatureSkins, Skin> IFemaleSkins.skinAdded
		{
			add => base.skinAdded += value;
			remove => base.skinAdded -= value;
		}

		event Action<ArmatureSkins, Skin> IFemaleSkins.skinRemoved
		{
			add => base.skinRemoved += value;
			remove => base.skinRemoved -= value;
		}

		IReadOnlyList<SkinnedMeshRenderer> ISkinnedCharacter.mainSkinsRenderers => base.mainSkinsRenderers;

		TSkinAbstract ISkinnedCharacter.AddSkin<TSkinAbstract, TSkin>(SkinnedMeshRenderer render, SkinConfig config, bool changeTransform, bool skinEsRendererParent, ICharacterSkinMeshConfig charConfig, Action<TSkinAbstract> beforeAdded, object extraData)
		{
			return AddSkin<TSkinAbstract, TSkin>(render, config, changeTransform, skinEsRendererParent, charConfig, beforeAdded, extraData);
		}

		TSkinAbstract ISkinnedCharacter.AddSkin<TSkinAbstract>(Type skinType, SkinnedMeshRenderer render, SkinConfig config, bool changeTransform, bool skinEsRendererParent, ICharacterSkinMeshConfig charConfig, Action<TSkinAbstract> beforeAdded, object extraData, Transform ownArmature)
		{
			return AddSkin(skinType, render, config, changeTransform, skinEsRendererParent, charConfig, beforeAdded, extraData, ownArmature);
		}

		bool IComponentAwakeable.isAwaken => base.isAwaken;

		void IComponentAwakeable.ManualAwake()
		{
			ManualAwake();
		}
	}
}

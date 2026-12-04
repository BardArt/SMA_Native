using System;
using System.Collections.Generic;
using System.Linq;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.BeachGirl;
using Assets._ReusableScripts.CuchiCuchi.Chars.Mapas;
using Assets._ReusableScripts.CuchiCuchi.Scriptables;
using Assets._ReusableScripts.CuchiCuchi.Skins;
using Assets._ReusableScripts.CuchiCuchi.Skins.ArmaduresSkins;
using Assets._ReusableScripts.CuchiCuchi.Skins.Scriptables;
using Assets._ReusableScripts.Globales.Mapas;
using Assets._ReusableScripts.Sonidos;
using TValle.BeachGirl.Runtime.Colliders;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Characters.Skins.ArmaduresSkins
{
	public class MaleSkins : ArmatureMaleSkinsClasificada, IMaleSkins, IHitSkinnedCharacter, ISkinnedCharacter, IComponentStartable, IComponentAwakeable
	{
		[Serializable]
		public class HitSkins
		{
			public class ManualUpdatePartes
			{
				public ManualDynamicMaleHitSkin torzo;

				public ParManualDynamic brazos = new ParManualDynamic();

				public ParManualDynamic anteBrazos = new ParManualDynamic();

				public ParManualDynamic piernas = new ParManualDynamic();

				public ParManualDynamic canillas = new ParManualDynamic();

				public bool updateAll;

				private List<ManualDynamicMaleHitSkin> parts = new List<ManualDynamicMaleHitSkin>();

				private int lastIndex = -1;

				public void Init()
				{
					parts.Add(torzo);
					parts.Add(brazos.l);
					parts.Add(brazos.r);
					parts.Add(anteBrazos.l);
					parts.Add(anteBrazos.r);
					parts.Add(piernas.l);
					parts.Add(piernas.r);
					parts.Add(canillas.l);
					parts.Add(canillas.r);
				}

				public void FlagToBakeNext()
				{
					if (parts.Count != 0)
					{
						int num = lastIndex + 1;
						if (num >= parts.Count)
						{
							num = 0;
						}
						FlagToBake(parts[num]);
						lastIndex = num;
					}
				}

				public void FlagToBakeAll()
				{
					foreach (ManualDynamicMaleHitSkin part in parts)
					{
						FlagToBake(part);
					}
				}

				private void FlagToBake(ManualDynamicMaleHitSkin p)
				{
					if (p.enabled && p.gameObject.activeInHierarchy)
					{
						p.flagCanBake = true;
					}
				}
			}

			[Serializable]
			public class Partes
			{
				public ManualDynamicMaleHitSkin torzo;

				public ParManualDynamic brazos = new ParManualDynamic();

				public ParManualDynamic anteBrazos = new ParManualDynamic();

				public ParManualDynamic piernas = new ParManualDynamic();

				public ParManualDynamic canillas = new ParManualDynamic();

				public ParHand manos = new ParHand();

				public ParPie pies = new ParPie();
			}

			[Serializable]
			public class Configs
			{
				public float skinsContactOffset = 0.0066f;
			}

			public abstract class ParBase<T> where T : Skin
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
			public class ParManualDynamic : ParBase<ManualDynamicMaleHitSkin>
			{
			}

			[Serializable]
			public class ParHand : ParBase<HandMaleHitSkin>
			{
			}

			[Serializable]
			public class ParPie : ParBase<PieMaleHitSkin>
			{
			}

			[SerializeField]
			private GameObject m_hitsPrefab;

			[SerializeField]
			private MapaDeMaleHitParts m_mapa;

			[SerializeField]
			[ReadOnlyUI]
			private Transform m_rootParaHits;

			private MaleSkins m_armaSkins;

			[NonSerialized]
			private int m_layer = 10;

			[SerializeField]
			private bool m_UseSkins = true;

			public Configs configs = new Configs();

			[ReadOnlyUI]
			public Partes partes = new Partes();

			[ReadOnlyUI]
			public ManualUpdatePartes manualPartes = new ManualUpdatePartes();

			public List<MaleHitSkinBasica> hitSkins = new List<MaleHitSkinBasica>();

			public List<Collider> skinsColliders = new List<Collider>();

			public List<Collider> skinsCollidersNoHands = new List<Collider>();

			public HashSet<Collider> skinsCollidersSet = new HashSet<Collider>();

			public bool useSkins => m_UseSkins;

			public bool enableSkins => true;

			public void IgnoreCollisions(IList<Collider> others, bool ignore = true)
			{
				ExtendedMonoBehaviour.IgnorarCollisiones(hitSkins, (MaleHitSkinBasica s) => s.skinColliders, others, ignore);
			}

			public void IgnoreCollisions(Collider other, bool ignore = true)
			{
				ExtendedMonoBehaviour.IgnorarCollisiones(hitSkins, (MaleHitSkinBasica s) => s.skinColliders, other, ignore);
			}

			public bool AreEnabled()
			{
				if (!m_UseSkins)
				{
					return false;
				}
				return m_rootParaHits.gameObject.activeInHierarchy;
			}

			public void Enable(bool enabled)
			{
				if (!m_UseSkins)
				{
					Debug.LogError("no se puede activar ");
					return;
				}
				m_rootParaHits.gameObject.SetActive(enabled);
				if (enabled)
				{
					m_armaSkins.ReIgnoreSkinSelfCollisions();
				}
				m_armaSkins.ReIgnoreConvexCollisionsAll(enabled);
			}

			public void ToggleEnableState()
			{
				if (!m_UseSkins)
				{
					Debug.LogError("no se puede activar ");
					return;
				}
				bool activeSelf = m_rootParaHits.gameObject.activeSelf;
				Enable(!activeSelf);
			}

			public void Init(MaleSkins armaSkins)
			{
				m_armaSkins = armaSkins;
				if (m_UseSkins)
				{
					m_layer = Singleton<ConfiguracionGeneral>.instance.layers.skins;
					if (m_mapa == null)
					{
						throw new ArgumentNullException("m_mapa", "m_mapa null reference.");
					}
					if (m_hitsPrefab == null)
					{
						throw new ArgumentNullException("m_hitsPrefab", "m_hitsPrefab null reference.");
					}
					m_rootParaHits = armaSkins.animator.transform.CreateChild("HitSkinsRoot");
					List<SkinnedMeshRenderer> list = new List<SkinnedMeshRenderer>(30);
					m_hitsPrefab.transform.InstantiateChildrenOfType(list, (SkinnedMeshRenderer r) => m_mapa.ContainsSkinName(r.name), m_rootParaHits);
					Dictionary<string, SkinnedMeshRenderer> rendersDic = new Dictionary<string, SkinnedMeshRenderer>(list.Count);
					list.ForEach(delegate(SkinnedMeshRenderer r)
					{
						Transform transform = r.transform.CreateChild(r.name);
						transform.parent = r.transform.parent;
						r.transform.parent = transform;
						rendersDic.Add(r.name, r);
					});
					MapaDeMaleHitParts.Partes partes = m_mapa.partes;
					this.partes.torzo = Skin.AddSkin<ManualDynamicMaleHitSkin, MaleSkins>(rendersDic[partes.torzo.name], armaSkins, partes.torzo.skinConfig, changeTransform: false, skinEsRendererParent: true);
					this.partes.brazos.l = Skin.AddSkin<ManualDynamicMaleHitSkin, MaleSkins>(rendersDic[partes.brazos.l.name], armaSkins, partes.brazos.l.skinConfig, changeTransform: false, skinEsRendererParent: true);
					this.partes.brazos.r = Skin.AddSkin<ManualDynamicMaleHitSkin, MaleSkins>(rendersDic[partes.brazos.r.name], armaSkins, partes.brazos.r.skinConfig, changeTransform: false, skinEsRendererParent: true);
					this.partes.anteBrazos.l = Skin.AddSkin<ManualDynamicMaleHitSkin, MaleSkins>(rendersDic[partes.anteBrazos.l.name], armaSkins, partes.anteBrazos.l.skinConfig, changeTransform: false, skinEsRendererParent: true);
					this.partes.anteBrazos.r = Skin.AddSkin<ManualDynamicMaleHitSkin, MaleSkins>(rendersDic[partes.anteBrazos.r.name], armaSkins, partes.anteBrazos.r.skinConfig, changeTransform: false, skinEsRendererParent: true);
					this.partes.piernas.l = Skin.AddSkin<ManualDynamicMaleHitSkin, MaleSkins>(rendersDic[partes.piernas.l.name], armaSkins, partes.piernas.l.skinConfig, changeTransform: false, skinEsRendererParent: true);
					this.partes.piernas.r = Skin.AddSkin<ManualDynamicMaleHitSkin, MaleSkins>(rendersDic[partes.piernas.r.name], armaSkins, partes.piernas.r.skinConfig, changeTransform: false, skinEsRendererParent: true);
					this.partes.canillas.l = Skin.AddSkin<ManualDynamicMaleHitSkin, MaleSkins>(rendersDic[partes.canillas.l.name], armaSkins, partes.canillas.l.skinConfig, changeTransform: false, skinEsRendererParent: true);
					this.partes.canillas.r = Skin.AddSkin<ManualDynamicMaleHitSkin, MaleSkins>(rendersDic[partes.canillas.r.name], armaSkins, partes.canillas.r.skinConfig, changeTransform: false, skinEsRendererParent: true);
					Transform skinTransform = m_rootParaHits.CreateChild("FeetHitSkin.L");
					Transform skinTransform2 = m_rootParaHits.CreateChild("FeetHitSkin.R");
					this.partes.pies.l = Skin.AddSkin<PieMaleHitSkin, MaleSkins>(skinTransform, armaSkins, cloneMaterials: false, changeTransform: false);
					this.partes.pies.r = Skin.AddSkin<PieMaleHitSkin, MaleSkins>(skinTransform2, armaSkins, cloneMaterials: false, changeTransform: false);
					Transform skinTransform3 = m_rootParaHits.CreateChild("HandHitSkin.L");
					Transform skinTransform4 = m_rootParaHits.CreateChild("HandHitSkin.R");
					this.partes.manos.l = Skin.AddSkin<HandMaleHitSkin, MaleSkins>(skinTransform3, armaSkins, cloneMaterials: false, changeTransform: false);
					this.partes.manos.r = Skin.AddSkin<HandMaleHitSkin, MaleSkins>(skinTransform4, armaSkins, cloneMaterials: false, changeTransform: false);
					InitSkins(armaSkins);
					AddToManual();
					m_rootParaHits.ExecDeepChild(delegate(Transform t)
					{
						t.gameObject.layer = m_layer;
					});
					list.ForEach(delegate(SkinnedMeshRenderer r)
					{
						r.gameObject.layer = Singleton<ConfiguracionGeneral>.instance.layers.ignoreAll;
					});
					armaSkins.ReIgnoreSkinSelfCollisions();
				}
			}

			private void InitSkins(MaleSkins skins)
			{
				_ = MapaSingleton<MapaSingletonDeMaleBones>.instance;
				partes.torzo.Init(ParteQuePuedeEstimular.torzo, skins.animator.transform.FindDeepChild(m_mapa.partes.torzo.nombreDeBone), skins.skinPartes.body, Side.none, ManualDynamicHitSkin.BakerType.Light);
				hitSkins.Add(partes.torzo);
				partes.brazos.l.Init(ParteQuePuedeEstimular.torzo, skins.animator.transform.FindDeepChild(m_mapa.partes.brazos.l.nombreDeBone), skins.skinPartes.body, Side.L, ManualDynamicHitSkin.BakerType.Light);
				hitSkins.Add(partes.brazos.l);
				partes.brazos.r.Init(ParteQuePuedeEstimular.torzo, skins.animator.transform.FindDeepChild(m_mapa.partes.brazos.r.nombreDeBone), skins.skinPartes.body, Side.R, ManualDynamicHitSkin.BakerType.Light);
				hitSkins.Add(partes.brazos.r);
				partes.anteBrazos.l.Init(ParteQuePuedeEstimular.manos, skins.animator.transform.FindDeepChild(m_mapa.partes.anteBrazos.l.nombreDeBone), skins.skinPartes.body, Side.L, ManualDynamicHitSkin.BakerType.Light);
				hitSkins.Add(partes.anteBrazos.l);
				partes.anteBrazos.r.Init(ParteQuePuedeEstimular.manos, skins.animator.transform.FindDeepChild(m_mapa.partes.anteBrazos.r.nombreDeBone), skins.skinPartes.body, Side.R, ManualDynamicHitSkin.BakerType.Light);
				hitSkins.Add(partes.anteBrazos.r);
				partes.piernas.l.Init(ParteQuePuedeEstimular.piernas, skins.animator.transform.FindDeepChild(m_mapa.partes.piernas.l.nombreDeBone), skins.skinPartes.body, Side.L, ManualDynamicHitSkin.BakerType.Light);
				hitSkins.Add(partes.piernas.l);
				partes.piernas.r.Init(ParteQuePuedeEstimular.piernas, skins.animator.transform.FindDeepChild(m_mapa.partes.piernas.r.nombreDeBone), skins.skinPartes.body, Side.R, ManualDynamicHitSkin.BakerType.Light);
				hitSkins.Add(partes.piernas.r);
				partes.canillas.l.Init(ParteQuePuedeEstimular.piernas, skins.animator.transform.FindDeepChild(m_mapa.partes.canillas.l.nombreDeBone), skins.skinPartes.body, Side.L, ManualDynamicHitSkin.BakerType.Light);
				hitSkins.Add(partes.canillas.l);
				partes.canillas.r.Init(ParteQuePuedeEstimular.piernas, skins.animator.transform.FindDeepChild(m_mapa.partes.canillas.r.nombreDeBone), skins.skinPartes.body, Side.R, ManualDynamicHitSkin.BakerType.Light);
				hitSkins.Add(partes.canillas.r);
				partes.pies.l.Init(Side.L, skins.skinPartes.body, skins.m_FeetBonesMap);
				hitSkins.Add(partes.pies.l);
				partes.pies.r.Init(Side.R, skins.skinPartes.body, skins.m_FeetBonesMap);
				hitSkins.Add(partes.pies.r);
				ICreadorDeCollidersParaManosProducer componentInChildren = skins.GetComponentInChildren<ICreadorDeCollidersParaManosProducer>();
				if (componentInChildren == null)
				{
					throw new ArgumentNullException("manosCols", "manosCols null reference.");
				}
				if (!componentInChildren.isStared)
				{
					componentInChildren.ManualStart();
				}
				List<Collider> list = new List<Collider>();
				List<Collider> list2 = new List<Collider>();
				componentInChildren.r.GetColliders(list);
				componentInChildren.l.GetColliders(list2);
				CapsuleCollider[] colliderss = (from c in list
					select c as CapsuleCollider into c
					where c != null
					select c).ToArray();
				CapsuleCollider[] colliderss2 = (from c in list2
					select c as CapsuleCollider into c
					where c != null
					select c).ToArray();
				partes.manos.l.Init(colliderss, Side.L, ParteQuePuedeEstimular.manos, skins.animator.GetBoneTransform(HumanBodyBones.LeftHand), skins.skinPartes.body, componentInChildren.l.rigid);
				hitSkins.Add(partes.manos.l);
				partes.manos.r.Init(colliderss2, Side.R, ParteQuePuedeEstimular.manos, skins.animator.GetBoneTransform(HumanBodyBones.RightHand), skins.skinPartes.body, componentInChildren.r.rigid);
				hitSkins.Add(partes.manos.r);
				foreach (MaleHitSkinBasica hitSkin in hitSkins)
				{
					List<Collider> skinColliders = hitSkin.skinColliders;
					for (int num = 0; num < skinColliders.Count; num++)
					{
						Collider item = skinColliders[num];
						if (skinsCollidersSet.Add(item))
						{
							skinsColliders.Add(item);
							if (hitSkin != partes.manos.l && hitSkin != partes.manos.r)
							{
								skinsCollidersNoHands.Add(item);
							}
						}
					}
					if (hitSkin.rigid != null && !hitSkin.rigid.TryGetComponent<SonidoProductor>(out var _))
					{
						SonidoProductor sonidoProductor = hitSkin.rigid.gameObject.AddComponent<SonidoProductor>();
						sonidoProductor.textura = TexturaDeObjetoSonoro.skin;
						sonidoProductor.forma = FormaDeObjetoSonoro.macisa;
						sonidoProductor.pitchMod = 0.75f;
						sonidoProductor.volumenMod = 3f;
					}
				}
				foreach (Collider skinsCollidersNoHand in skinsCollidersNoHands)
				{
					skinsCollidersNoHand.contactOffset = configs.skinsContactOffset;
				}
				foreach (MaleHitSkinBasica hitSkin2 in hitSkins)
				{
					if (hitSkin2 is IJoinedHitSkin joinedHitSkin)
					{
						joinedHitSkin.recalculableJoint.ManualStart();
					}
				}
			}

			private void AddToManual()
			{
				manualPartes.torzo = partes.torzo;
				manualPartes.anteBrazos = partes.anteBrazos;
				manualPartes.brazos = partes.brazos;
				manualPartes.canillas = partes.canillas;
				manualPartes.piernas = partes.piernas;
				manualPartes.Init();
			}
		}

		[SerializeField]
		private HitSkins m_HitSkins = new HitSkins();

		[SerializeField]
		private ModificableDeBool m_enableHitSkinsOR = new ModificableDeBool(DefaultValueDeModificadorAlInstanciar: false);

		public bool updateAllManualHitSkins;

		private bool isFirstUpdate = true;

		private FeetBoneMap m_FeetBonesMap;

		private IMaleCharacter m_MaleCharacter;

		private IPuppetCharacter m_MalePuppetCharacter;

		private ICreadorDeCollidersParaManosProducer m_creadorDeCollidersParaManosProducer;

		private static List<IHitSkinnedCharacter> m_OtherSkinnedCharsTEMP = new List<IHitSkinnedCharacter>();

		private static List<MeshCollider> m_OtherConvexTEMP = new List<MeshCollider>();

		private static List<Collider> m_toIgnoreColliders = new List<Collider>();

		private static List<Collider> m_toNotIgnoreColliders = new List<Collider>();

		public bool usesHitSkins => m_HitSkins.useSkins;

		public bool enableHitSkins => m_HitSkins.enableSkins;

		IReadOnlyList<IHitSkin> IHitSkinnedCharacter.hitSkins => m_HitSkins.hitSkins;

		private new object transform { get; set; }

		public sealed override int updateEvent3Index => 66;

		public HitSkins hitSkins => m_HitSkins;

		public ModificableDeBool enableHitSkinsOR => m_enableHitSkinsOR;

		protected sealed override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_MaleCharacter = GetComponent<IMaleCharacter>();
			m_MalePuppetCharacter = GetComponent<IPuppetCharacter>();
			m_creadorDeCollidersParaManosProducer = GetComponent<ICreadorDeCollidersParaManosProducer>();
		}

		protected sealed override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_FeetBonesMap = Singleton<MapasDeHuesos>.instance.mapas.feetBonesMap;
			if (m_FeetBonesMap == null)
			{
				throw new ArgumentNullException("m_FeetBonesMap", "m_FeetBonesMap null reference.");
			}
			m_HitSkins.Init(this);
		}

		public void ReIgnoreConvexCollisionsAll(bool ignore)
		{
			try
			{
				Singleton<CharacteresExistentesEnScena>.instance.FindSingleCachedComponents(m_OtherSkinnedCharsTEMP, includeInactive: true);
				for (int i = 0; i < m_OtherSkinnedCharsTEMP.Count; i++)
				{
					IHitSkinnedCharacter hitSkinnedCharacter = m_OtherSkinnedCharsTEMP[i];
					if (hitSkinnedCharacter != this)
					{
						try
						{
							hitSkinnedCharacter.GetConvexColliders(m_OtherConvexTEMP);
							ExtendedMonoBehaviour.IgnorarCollisionesV2(m_OtherConvexTEMP, m_HitSkins.skinsCollidersNoHands, ignore);
						}
						finally
						{
							m_OtherConvexTEMP.Clear();
						}
					}
				}
			}
			finally
			{
				m_OtherSkinnedCharsTEMP.Clear();
			}
		}

		public void GetConvexColliders(List<MeshCollider> convexCollidersResult)
		{
		}

		public static void IgnoreSkinCollisions(MaleHitSkinBasica a, MaleHitSkinBasica b, bool ignorar = true)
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

		public static void IgnoreSkinCollisions(MaleHitSkinBasica a, bool ignorar, params MaleHitSkinBasica[] bs)
		{
			if (!(a == null))
			{
				IgnoreSkinCollisions(a, bs, ignorar);
			}
		}

		public static void IgnoreSkinCollisions(MaleHitSkinBasica a, IList<MaleHitSkinBasica> bs, bool ignorar = true)
		{
			foreach (MaleHitSkinBasica b in bs)
			{
				IgnoreSkinCollisions(a, b, ignorar);
			}
		}

		public sealed override void ReIgnoreSkinSelfCollisions()
		{
			base.ReIgnoreSkinSelfCollisions();
			m_HitSkins.skinsColliders.Colisionar(delegate(Collider a, Collider b)
			{
				Physics.IgnoreCollision(a, b);
			});
			try
			{
				m_MaleCharacter.peneDeCharacter.GetColliders(m_toIgnoreColliders, m_toNotIgnoreColliders);
				for (int num = 0; num < m_toIgnoreColliders.Count; num++)
				{
					IgnoreSkinCollisionsVersus(m_toIgnoreColliders[num]);
				}
				for (int num2 = 0; num2 < m_toNotIgnoreColliders.Count; num2++)
				{
					IgnoreSkinCollisionsVersus(m_toNotIgnoreColliders[num2], ignore: false);
				}
				ExtendedMonoBehaviour.IgnorarCollisionesV2(m_toIgnoreColliders, m_HitSkins.partes.manos.l.skinColliders, ignorar: false);
				ExtendedMonoBehaviour.IgnorarCollisionesV2(m_toIgnoreColliders, m_HitSkins.partes.manos.r.skinColliders, ignorar: false);
			}
			finally
			{
				m_toIgnoreColliders.Clear();
				m_toNotIgnoreColliders.Clear();
			}
			try
			{
				m_MaleCharacter.dedoPeneDeCharacter.GetColliders(m_toIgnoreColliders);
				for (int num3 = 0; num3 < m_toIgnoreColliders.Count; num3++)
				{
					IgnoreSkinCollisionsVersus(m_toIgnoreColliders[num3]);
				}
			}
			finally
			{
				m_toIgnoreColliders.Clear();
			}
			try
			{
				m_creadorDeCollidersParaManosProducer.r.GetColliders(m_toIgnoreColliders);
				for (int num4 = 0; num4 < m_toIgnoreColliders.Count; num4++)
				{
					IgnoreSkinCollisionsVersus(m_toIgnoreColliders[num4]);
				}
			}
			finally
			{
				m_toIgnoreColliders.Clear();
			}
			try
			{
				m_creadorDeCollidersParaManosProducer.l.GetColliders(m_toIgnoreColliders);
				for (int num5 = 0; num5 < m_toIgnoreColliders.Count; num5++)
				{
					IgnoreSkinCollisionsVersus(m_toIgnoreColliders[num5]);
				}
			}
			finally
			{
				m_toIgnoreColliders.Clear();
			}
			try
			{
				m_MalePuppetCharacter.GetCollidersAnteBrazoR(m_toIgnoreColliders);
				for (int num6 = 0; num6 < m_toIgnoreColliders.Count; num6++)
				{
					IgnoreSkinCollisionsVersus(m_toIgnoreColliders[num6]);
				}
			}
			finally
			{
				m_toIgnoreColliders.Clear();
			}
			try
			{
				m_MalePuppetCharacter.GetCollidersAnteBrazoL(m_toIgnoreColliders);
				for (int num7 = 0; num7 < m_toIgnoreColliders.Count; num7++)
				{
					IgnoreSkinCollisionsVersus(m_toIgnoreColliders[num7]);
				}
			}
			finally
			{
				m_toIgnoreColliders.Clear();
			}
			try
			{
				m_MalePuppetCharacter.GetCollidersBrazoR(m_toIgnoreColliders);
				for (int num8 = 0; num8 < m_toIgnoreColliders.Count; num8++)
				{
					IgnoreSkinCollisionsVersus(m_toIgnoreColliders[num8]);
				}
			}
			finally
			{
				m_toIgnoreColliders.Clear();
			}
			try
			{
				m_MalePuppetCharacter.GetCollidersBrazoL(m_toIgnoreColliders);
				for (int num9 = 0; num9 < m_toIgnoreColliders.Count; num9++)
				{
					IgnoreSkinCollisionsVersus(m_toIgnoreColliders[num9]);
				}
			}
			finally
			{
				m_toIgnoreColliders.Clear();
			}
		}

		public sealed override void IgnoreSkinCollisionsVersus(Collider other, bool ignore = true)
		{
			base.IgnoreSkinCollisionsVersus(other, ignore);
			ExtendedMonoBehaviour.IgnorarCollisionesV2(other, m_HitSkins.skinsCollidersNoHands, ignore);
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
			bool num = m_HitSkins.AreEnabled();
			bool flag = m_enableHitSkinsOR.Or(valor: false);
			if (num != flag)
			{
				m_HitSkins.Enable(flag);
			}
			if (num)
			{
				if (isFirstUpdate || updateAllManualHitSkins)
				{
					m_HitSkins.manualPartes.FlagToBakeAll();
					isFirstUpdate = false;
				}
				else
				{
					m_HitSkins.manualPartes.FlagToBakeNext();
				}
			}
		}

		protected sealed override void PoblarPartes(SkinPartes skinPartes, List<Skin> Skins, List<SkinnedMeshRenderer> mainRenderers)
		{
			MapaSingletonDeMaleMainSkins instance = MapaSingleton<MapaSingletonDeMaleMainSkins>.instance;
			FindSkinAndAdd(instance.ObtenerValorDeField(instance.body), ref skinPartes.body, Skins);
			FindSkinAndAdd(instance.ObtenerValorDeField(instance.ojos), ref skinPartes.ojos, Skins);
			FindSkinAndAdd(instance.ObtenerValorDeField(instance.lengua), ref skinPartes.lengua, Skins);
			FindSkinAndAdd(instance.ObtenerValorDeField(instance.dientes), ref skinPartes.dientes, Skins);
		}

		private void FindSkinAndAdd(string name, ref Skin r, List<Skin> Skins)
		{
			Skin skin = Skins.FirstOrDefault((Skin sk) => sk.name == name);
			r = skin;
		}

		protected override CustomMonobehaviourBotonConfig Boton3()
		{
			return new CustomMonobehaviourBotonConfig
			{
				editorTimeVisible = false,
				text = "Toggle Hit Skins"
			};
		}

		protected override void OnAplicar3()
		{
			base.OnAplicar3();
			hitSkins.ToggleEnableState();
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

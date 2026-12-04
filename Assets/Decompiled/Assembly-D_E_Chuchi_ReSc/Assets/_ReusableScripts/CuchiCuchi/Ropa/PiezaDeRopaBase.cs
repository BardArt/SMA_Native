using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.Adresables.Runtime.Globales;
using Assets._ReusableScripts.CuchiCuchi.Chars.Mapas;
using Assets._ReusableScripts.CuchiCuchi.Skins;
using Assets._ReusableScripts.Globales;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Ropa
{
	public abstract class PiezaDeRopaBase : Skin
	{
		[SerializeField]
		protected MapaDeRopa.RopaData m_data;

		[SerializeField]
		protected SlotDeMaterialDeRopa[] m_materiales;

		[SerializeField]
		protected UnityEngine.Object[] m_instantiatedAssets;

		[SerializeField]
		protected ICustomClothingItemScript[] m_customScripts;

		[SerializeField]
		protected Transform m_ownArmature;

		[SerializeField]
		protected List<Skin> m_subSkins = new List<Skin>();

		[SerializeField]
		protected List<GameObject> m_subSkinsInstantiatedAssets = new List<GameObject>();

		private DiccionaryEnum<MapaDeRopa.Interaciones, int> m_shapeIndexDeInteraccion = new DiccionaryEnum<MapaDeRopa.Interaciones, int>((MapaDeRopa.Interaciones x) => (int)x);

		private static List<Material> m_tempMaterials = new List<Material>();

		public RopaCubre cubreFlags => m_data.cubreFlag;

		public MapaDeRopa.RopaData dataDeRopa => m_data;

		public IReadOnlyList<SlotDeMaterialDeRopa> materialesData => m_materiales;

		public IReadOnlyList<UnityEngine.Object> instantiatedAssets => m_instantiatedAssets;

		public void InitPiezaDeRopa(MapaDeRopa.RopaData data, Transform ownArmature, IReadOnlyList<GameObject> InstantiatedGameObject, IReadOnlyList<SlotDeMaterialDeRopa> Materiales, IReadOnlyList<ICustomClothingItemScript> customScripts)
		{
			if (data == null)
			{
				throw new ArgumentNullException("data", "data null reference.");
			}
			m_data = data;
			m_ownArmature = ownArmature;
			m_customScripts = customScripts?.Where((ICustomClothingItemScript s) => s != null).ToArray();
			m_materiales = (from m in Materiales?.Where((SlotDeMaterialDeRopa m) => m != null)
				select m.Clone()).ToArray();
			UnityEngine.Object[] array = InstantiatedGameObject?.Where((GameObject a) => a != null).ToArray();
			m_instantiatedAssets = array;
			if (data.interacciones.Count > 0)
			{
				Dictionary<string, int> dictionary = new Dictionary<string, int>();
				Mesh sharedMesh = base.skinnedMeshRenderer.sharedMesh;
				int blendShapeCount = sharedMesh.blendShapeCount;
				for (int num = 0; num < blendShapeCount; num++)
				{
					string blendShapeName = sharedMesh.GetBlendShapeName(num);
					dictionary.Add(blendShapeName, num);
				}
				for (int num2 = 0; num2 < data.interacciones.Count; num2++)
				{
					MapaDeRopa.RopaData.Interacciones interacciones = data.interacciones[num2];
					if (dictionary.TryGetValue(interacciones.shapeName, out var value))
					{
						m_shapeIndexDeInteraccion.Add(interacciones.id, value);
					}
				}
			}
			for (int num3 = 0; num3 < m_customScripts.Length; num3++)
			{
				m_customScripts[num3]?.OnInit(InstantiatedGameObject[0], InstantiatedGameObject[1]);
			}
			if (m_customScripts != null)
			{
				for (int num4 = 0; num4 < m_customScripts.Length; num4++)
				{
					m_customScripts[num4]?.OnShown();
				}
			}
		}

		public void ChangeMaterial(int index, SlotDeMaterialDeRopa newData, Material instance)
		{
			if (instance == null)
			{
				Debug.LogError("No se puede actualizar material q es nullo", this);
				return;
			}
			Material[] sharedMaterials = base.skinnedMeshRenderer.sharedMaterials;
			if (!m_materiales.ContieneIndexBase(index) || !sharedMaterials.ContieneIndexBase(index))
			{
				Debug.LogError("No se puede actualizar data de index: " + index + " no existe", this);
				return;
			}
			m_materiales[index] = newData;
			sharedMaterials[index] = instance;
			base.skinnedMeshRenderer.sharedMaterials = sharedMaterials;
		}

		public void ChangeMainColor(int index, Color color)
		{
			try
			{
				base.skinnedMeshRenderer.GetSharedMaterials(m_tempMaterials);
				if (!m_tempMaterials.ContieneIndex(index) || !m_materiales.ContieneIndexBase(index))
				{
					Debug.LogError("pieza de ropa no toene material slot: " + index, this);
					return;
				}
				Material material = m_tempMaterials[index];
				SlotDeMaterialDeRopa slotDeMaterialDeRopa = m_materiales[index];
				MaterialParaRopaData materialParaRopaData = AsyncSingleton<MaterialesParaRopa>.instance.ObtenerData(slotDeMaterialDeRopa.materialIDString);
				if (materialParaRopaData == null)
				{
					Debug.LogWarning("material id: " + slotDeMaterialDeRopa.materialIDString + ". no tiene data.", this);
				}
				else
				{
					PiezasDeRopaLoader.ChangeMainColor(material, color, materialParaRopaData, slotDeMaterialDeRopa);
				}
			}
			finally
			{
				m_tempMaterials.Clear();
			}
		}

		public bool Cubre(RopaCubre cubre)
		{
			return m_data.Cubre(cubre);
		}

		protected sealed override void AfterStartUnityEvent()
		{
			base.AfterStartUnityEvent();
			StartCoroutine(LoadSkinColliders());
		}

		private IEnumerator LoadSkinColliders()
		{
			for (int i = 0; i < m_data.skinsToColliders.Count; i++)
			{
				MapaDeRopa.RopaData.SkinCollider collData = m_data.skinsToColliders[i];
				if (string.IsNullOrEmpty(collData.rendererAddress.AssetGUID) || (collData.tipoDeMontura == MapaDeRopa.RopaData.SkinCollider.TipoDeMontura.skinSkeleton && m_ownArmature == null))
				{
					Debug.LogError("Skin collider index: " + i + " de pieza de ropa: " + m_data.nombreCompleto + " no es valido", this);
					continue;
				}
				Transform instanciaHitSkinTransform = base.transform.CreateChild(base.name + "HitSkin" + i, heredarLayer: true);
				GameObject instanciaSkinsToCollidersGO = null;
				yield return Singleton<AdresablesInstanciador>.instance.Instanciate(collData.rendererAddress, instanceNameIsAssetName: false, delegate(GameObject r)
				{
					instanciaSkinsToCollidersGO = r;
				}, instanciaHitSkinTransform, false);
				if (instanciaSkinsToCollidersGO == null || !instanciaSkinsToCollidersGO.TryGetComponent<SkinnedMeshRenderer>(out var component))
				{
					Debug.LogError("No se pudo añadir skin collider de " + base.name + " " + instanciaHitSkinTransform.name + " no tiene renderer", this);
					Singleton<AdresablesInstanciador>.instance.ReleaseInstance(instanciaSkinsToCollidersGO);
					continue;
				}
				NonBodyDynamicHitSkin nonBodyDynamicHitSkin = Skin.AddSkin<NonBodyDynamicHitSkin, ArmatureSkins>(component, base.owner, SkinConfig.nothing, changeTransform: false, skinEsRendererParent: true);
				if (collData.tipoDeMontura == MapaDeRopa.RopaData.SkinCollider.TipoDeMontura.skinSkeleton)
				{
					Skin.MountToSkeleton(component.gameObject, m_ownArmature);
				}
				Transform boneTarget = ObtenerBoneTargetParaSubSkin(collData.tipoDeMontura, nonBodyDynamicHitSkin);
				nonBodyDynamicHitSkin.gameObject.layer = ConfiguracionGlobal.layersStatic.skins;
				component.gameObject.layer = ConfiguracionGlobal.layersStatic.ignoreAll;
				m_subSkins.Add(nonBodyDynamicHitSkin);
				m_subSkinsInstantiatedAssets.Add(instanciaSkinsToCollidersGO);
				nonBodyDynamicHitSkin.Init(Singleton<ColecionDePhysicsMaterials>.instance.skinClothes, boneTarget, this, ManualDynamicHitSkin.BakerType.Light);
			}
			for (int num = 0; num < m_customScripts.Length; num++)
			{
				m_customScripts[num]?.OnCollidersInit(m_subSkinsInstantiatedAssets);
			}
			yield return OnSkinCollidersLoaded();
		}

		protected virtual IEnumerator OnSkinCollidersLoaded()
		{
			yield break;
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			for (int i = 0; i < m_subSkinsInstantiatedAssets.Count; i++)
			{
				if (!Singleton<AdresablesInstanciador>.IsInScene || !Application.isPlaying || !Singleton<AdresablesInstanciador>.instance.ReleaseInstance(m_subSkinsInstantiatedAssets[i]))
				{
					UnityEngine.Object.Destroy(m_subSkinsInstantiatedAssets[i]);
				}
			}
			m_subSkinsInstantiatedAssets = null;
			for (int j = 0; j < m_subSkins.Count; j++)
			{
				Skin skin = m_subSkins[j];
				if (base.owner != null && skin != null)
				{
					base.owner.RemoveSkin(skin, destroy: false, unparent: false);
				}
				GameObject gameObject = skin?.gameObject;
				if ((bool)gameObject)
				{
					UnityEngine.Object.Destroy(gameObject);
				}
			}
			m_subSkins = null;
			if (m_customScripts == null)
			{
				return;
			}
			for (int k = 0; k < m_customScripts.Length; k++)
			{
				if (m_customScripts[k] as Component != null)
				{
					UnityEngine.Object.Destroy(m_customScripts[k] as Component);
				}
			}
		}

		protected virtual Transform ObtenerBoneTargetParaSubSkin<T>(MapaDeRopa.RopaData.SkinCollider.TipoDeMontura tipoDeMontura, T subSkin) where T : Skin
		{
			if (tipoDeMontura == MapaDeRopa.RopaData.SkinCollider.TipoDeMontura.skinSkeleton)
			{
				return m_ownArmature;
			}
			return base.owner.rootBone;
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			if (m_customScripts != null)
			{
				for (int i = 0; i < m_customScripts.Length; i++)
				{
					m_customScripts[i]?.OnShown();
				}
			}
			if (!base.skinIsAdded || !base.isStared)
			{
				return;
			}
			if (m_ownArmature != null)
			{
				m_ownArmature.gameObject.SetActive(value: true);
			}
			for (int j = 0; j < m_subSkins.Count; j++)
			{
				GameObject gameObject = m_subSkins[j]?.gameObject;
				if ((bool)gameObject)
				{
					gameObject.SetActive(value: true);
				}
			}
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			if (m_customScripts != null)
			{
				for (int i = 0; i < m_customScripts.Length; i++)
				{
					m_customScripts[i]?.OnHidden();
				}
			}
			if (!base.skinIsAdded)
			{
				return;
			}
			if (m_ownArmature != null)
			{
				m_ownArmature.gameObject.SetActive(value: false);
			}
			for (int j = 0; j < m_subSkins.Count; j++)
			{
				GameObject gameObject = m_subSkins[j]?.gameObject;
				if ((bool)gameObject)
				{
					gameObject.SetActive(value: false);
				}
			}
		}

		protected override void Added(ArmatureSkins owner)
		{
			base.Added(owner);
			if (m_customScripts != null)
			{
				for (int i = 0; i < m_customScripts.Length; i++)
				{
					m_customScripts[i]?.OnAdded();
				}
			}
		}

		protected override void Removed(ArmatureSkins owner)
		{
			base.Removed(owner);
			if (m_customScripts != null)
			{
				for (int i = 0; i < m_customScripts.Length; i++)
				{
					m_customScripts[i]?.OnRemoved();
				}
			}
			if (m_subSkins == null)
			{
				return;
			}
			for (int j = 0; j < m_subSkins.Count; j++)
			{
				Skin skin = m_subSkins[j];
				if (owner != null)
				{
					owner.RemoveSkin(skin, destroy: false, unparent: false);
				}
			}
		}
	}
}

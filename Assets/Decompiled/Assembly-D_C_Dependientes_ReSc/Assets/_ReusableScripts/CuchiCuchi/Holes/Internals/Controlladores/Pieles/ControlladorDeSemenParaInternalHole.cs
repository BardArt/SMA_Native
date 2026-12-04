using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.BeachGirl.VertExmotions.Runtime.Scripts;
using Assets.TValle.BeachGirl.VertExmotions.Runtime.Scripts.Updaters;
using Assets._ReusableScripts.CuchiCuchi.Chars;
using Assets._ReusableScripts.CuchiCuchi.Holes.Internals.Skins.Globales;
using Assets._ReusableScripts.CuchiCuchi.Skins;
using Kalagaan;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Holes.Internals.Controlladores.Pieles
{
	public abstract class ControlladorDeSemenParaInternalHole : AplicableBehaviour
	{
		[Serializable]
		public class Config
		{
			public float maxAlphaCut = 0.1f;
		}

		public enum Tipo
		{
			vag,
			anus
		}

		private int m_ShaderID;

		private HoleInternal m_Internals;

		[SerializeField]
		[ReadOnlyUI]
		private int m_skinIndex = -1;

		[SerializeField]
		[ReadOnlyUI]
		private float m_currentW;

		[SerializeField]
		[ReadOnlyUI]
		private SkinnedMeshRenderer m_instance;

		[SerializeField]
		[ReadOnlyUI]
		private Material m_semenMaterialInstance;

		public Config config = new Config();

		public abstract Tipo tipo { get; }

		public float w => m_currentW;

		public int skinIndex => m_skinIndex;

		protected override void AwakeUnityEvent()
		{
			m_ShaderID = Shader.PropertyToID("_AlphaCutoff");
			base.AwakeUnityEvent();
			m_Internals = GetComponentInParent<HoleInternal>();
			if (m_Internals == null)
			{
				throw new ArgumentNullException("m_Internals", "m_Internals null reference.");
			}
		}

		public void SetSkinIndex(int skinIndex)
		{
			Clear();
			m_skinIndex = skinIndex;
		}

		public bool TryLoad()
		{
			if (!base.isAwaken)
			{
				ManualAwake();
			}
			if (m_skinIndex < 0)
			{
				return false;
			}
			if (m_instance != null && m_semenMaterialInstance != null)
			{
				return true;
			}
			ReLoad();
			return true;
		}

		public void ReLoad()
		{
			int num = m_skinIndex;
			Clear();
			m_skinIndex = num;
			if (m_skinIndex >= 0)
			{
				SkinnedMeshRenderer skinnedMeshRenderer = tipo switch
				{
					Tipo.vag => Singleton<SemenSkinsParaHoleInternals>.instance.GetPrefabForVag(m_skinIndex), 
					Tipo.anus => Singleton<SemenSkinsParaHoleInternals>.instance.GetPrefabForAnus(m_skinIndex), 
					_ => throw new ArgumentOutOfRangeException(tipo.ToString()), 
				};
				m_instance = UnityEngine.Object.Instantiate(skinnedMeshRenderer, m_Internals.transform.position, m_Internals.transform.rotation, m_Internals.transform);
				m_instance.gameObject.layer = m_Internals.skinnedMeshRenderer.gameObject.layer;
				m_semenMaterialInstance = UnityEngine.Object.Instantiate(skinnedMeshRenderer.sharedMaterial);
				m_instance.sharedMaterial = m_semenMaterialInstance;
				Skin.MountToSkeleton(m_instance.gameObject, m_Internals.skeleton.transform);
				UpdateWeight(0f);
				VertExmotion componentNotNull = m_instance.GetComponentNotNull<VertExmotion>();
				componentNotNull.m_params.usePaintDataFromMeshColors = true;
				componentNotNull.m_normalCorrection = 0f;
				componentNotNull.m_normalSmooth = 0f;
				componentNotNull.m_useVertexBufferMode = false;
				m_instance.GetComponentNotNull<VertExmotionUpdater>();
				LoadSensoresDeMainCharacter componentNotNull2 = m_instance.GetComponentNotNull<LoadSensoresDeMainCharacter>();
				componentNotNull2.layer = SensorConLayers.Layer.skin;
				componentNotNull2.loadFromMainCharacter = true;
				componentNotNull2.loadFromSelfCharacter = false;
				GenericShapeKeyCopier.Add(m_instance, m_Internals.skinnedMeshRenderer);
				m_instance.gameObject.SetActive(value: true);
			}
		}

		public void UpdateWeight(float w)
		{
			m_currentW = w;
			float t = w.InInOutOutPowInverted(24f, 1f, 0.666f);
			float value = Mathf.Lerp(config.maxAlphaCut, 0f, t);
			m_semenMaterialInstance.SetFloat(m_ShaderID, value);
		}

		public void Clear()
		{
			if (m_instance != null)
			{
				UnityEngine.Object.Destroy(m_instance.gameObject);
			}
			m_instance = null;
			if (m_semenMaterialInstance != null)
			{
				UnityEngine.Object.Destroy(m_semenMaterialInstance);
			}
			m_semenMaterialInstance = null;
			m_skinIndex = -1;
		}
	}
}

using System;
using Assets.Productos.Juegos.Reception.Scripts.Entrevistas.Globales;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets.Productos.Juegos.Reception.Scripts.Entrevistas
{
	[RequireComponent(typeof(LuzIntensidadModificable))]
	public sealed class WindowLightDeEntrevista : CustomUpdatedMonobehaviourBase
	{
		private ModificadorDeFloat m_intensidadMod;

		[SerializeField]
		private MeshRenderer m_ventanaRender;

		private Material m_original;

		private Material m_clone;

		private MaterialPropertyBlock m_propBlock;

		private float m_defaultEmissiveIntensity;

		private int m_EmissiveIntensity;

		private int m_EmissiveColor;

		private float m_lastMod = -1f;

		public override GlobalUpdater.UpdateType? updateEvent1 => GlobalUpdater.UpdateType.beforeAnimationConstraints;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			if (m_ventanaRender == null)
			{
				throw new ArgumentNullException("m_ventanaRender", "m_ventanaRender null reference.");
			}
			m_original = m_ventanaRender.sharedMaterial;
			m_clone = UnityEngine.Object.Instantiate(m_original);
			m_ventanaRender.sharedMaterial = m_clone;
			m_propBlock = new MaterialPropertyBlock();
			m_EmissiveIntensity = Shader.PropertyToID("_EmissiveIntensity");
			m_EmissiveColor = Shader.PropertyToID("_EmissiveColor");
			m_defaultEmissiveIntensity = m_clone.GetFloat(m_EmissiveIntensity);
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			LuzIntensidadModificable component = GetComponent<LuzIntensidadModificable>();
			m_intensidadMod = component.modificable.ObtenerModificadorNotNull(this);
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			m_intensidadMod?.TryRemoverDeOwner();
			m_lastMod = -1f;
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			if (m_ventanaRender != null)
			{
				m_ventanaRender.sharedMaterial = m_original;
			}
			UnityEngine.Object.Destroy(m_clone);
			m_clone = null;
		}

		public override void OnUpdateEvent1()
		{
			ConfiguracionDeLucesDeScena.User_Data current = Singleton<ConfiguracionDeLucesDeScena>.instance.current;
			if (current.sunIntensity != m_lastMod)
			{
				m_lastMod = current.sunIntensity;
				m_intensidadMod.valor.valor = current.sunIntensity;
				m_clone.SetFloat(m_EmissiveIntensity, m_defaultEmissiveIntensity * current.sunIntensity);
				UpdateEmissiveColorFromIntensityAndEmissiveColorLDR(m_clone);
			}
		}

		public static void UpdateEmissiveColorFromIntensityAndEmissiveColorLDR(Material material)
		{
			if (material.HasProperty("_EmissiveColorLDR") && material.HasProperty("_EmissiveIntensity") && material.HasProperty("_EmissiveColor"))
			{
				Color color = material.GetColor("_EmissiveColorLDR");
				Color color2 = new Color(Mathf.GammaToLinearSpace(color.r), Mathf.GammaToLinearSpace(color.g), Mathf.GammaToLinearSpace(color.b));
				material.SetColor("_EmissiveColor", color2 * material.GetFloat("_EmissiveIntensity"));
			}
		}
	}
}

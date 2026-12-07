using System;
using Assets.Base.BeachGirl.Mapas.Materiales.Runtime;
using Assets.Base.BeachGirl.Mapas.Materiales.Runtime.Globales;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.CuchiCuchi.Chars.Controladores;
using Assets._ReusableScripts.CuchiCuchi.Chars.Mapas;
using Assets._ReusableScripts.CuchiCuchi.Skins;
using Assets._ReusableScripts.CuchiCuchi.Skins.ArmaduresSkins;
using GPUTools.Hair.Scripts;
using GPUTools.Hair.Scripts.Settings;
using UnityEngine;
using UnityEngine.Rendering;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Hair
{
	public sealed class ControlladorDeCabelloGpu : AplicableBehaviour
	{
		[Serializable]
		public class EndCurvePowerConfig
		{
			public bool enabled = true;

			public float maxPower = 12f;

			public float cerdasLargoParaMaxPower = 0.35f;

			public float powerInPower = 2f;
		}

		public static int EndCurvePowerField = Shader.PropertyToID("_TavoEndCurvePower");

		public static int RootColorField = Shader.PropertyToID("_RootColor");

		public static int OmbreLengthField = Shader.PropertyToID("_OmbreLength");

		public static int StrandMixColorField = Shader.PropertyToID("_StrandMixColor");

		public static int StrandColorVariationField = Shader.PropertyToID("_StrandColorVariation");

		public static int StrandMixOpacityField = Shader.PropertyToID("_StrandMixOpacity");

		public static int MetallicField = Shader.PropertyToID("_Metallic");

		public static int MetallicRemapMinField = Shader.PropertyToID("_MetallicRemapMin");

		public static int MetallicRemapMaxField = Shader.PropertyToID("_MetallicRemapMax");

		private const float DefaultOmbreFromDyeValueMul = 0.55f;

		private const float DefaultOmbreLength = 0.313f;

		private const float DefaultStrandMixFromDyeLift = 0.14f;

		private const float DefaultStrandColorVariation = 0.35f;

		private const float DefaultStrandMixOpacity = 0.7f;

		public EstiloDeCabelloGpu estiloPrefab;

		private ArmatureSkinsClasificada m_ArmatureSkins;

		private ICharacter m_char;

		private EstiloDeCabelloGpu m_lastEstiloPrefab;

		[ReadOnlyUI]
		[SerializeField]
		private EstiloDeCabelloGpu m_currentStilo;

		private HairDatosV2 m_datos;

		public SkinConfig config;

		private Skin m_scapl;

		[ReadOnlyUI]
		[SerializeField]
		private Material m_ScalpMaterial;

		[ReadOnlyUI]
		[SerializeField]
		private MaterialFieldsDeLayerIDs m_fileds = new MaterialFieldsDeLayerIDs();

		[ReadOnlyUI]
		[SerializeField]
		private bool m_obtenerDefaultsDesdeMaterialFlag;

		public EndCurvePowerConfig endCurvePowerConfig = new EndCurvePowerConfig();

		[Header("Defaults")]
		[ReadOnlyUI]
		[SerializeField]
		private float m_defaultRadioDeCerdas;

		[ReadOnlyUI]
		[SerializeField]
		private float m_defaultEndCurvePower;

		[Header("Indices")]
		public int flagCambiarStyloAIndex = -1;

		[Header("Cambios/Colores")]
		public ControlladorDeFemalePiel.ValorDeColorHSV colorDeGpuHair = new ControlladorDeFemalePiel.ValorDeColorHSV();

		[SerializeField]
		public ModificableDeFloat modificableDeScalpColorValue = new ModificableDeFloat(1f);

		[NonSerialized]
		[Range(0f, 1f)]
		[Obsolete("", true)]
		public float radioDeCerdasMod = 0.5f;

		[NonSerialized]
		[Range(0f, 1f)]
		[Obsolete("", true)]
		public float largoMod = 1f;

		[NonSerialized]
		[Range(0f, 1f)]
		[Obsolete("", true)]
		public float risosAxisMod = 1f;

		[NonSerialized]
		[Range(0f, 1f)]
		[Obsolete("", true)]
		public float risosScaleMod;

		[NonSerialized]
		[Range(0f, 1f)]
		[Obsolete("", true)]
		public float risosFrequencyMod;

		[Header("Cambios/Mesh")]
		public ValorFlotanteBaseLibre radioDeCerdas = new ValorFlotanteBaseLibre(0.5f);

		public WeightFlotanteBaseLibre largo = new WeightFlotanteBaseLibre(1f);

		public WeightFlotanteBaseLibre risosAxis = new WeightFlotanteBaseLibre(1f);

		public WeightFlotanteBaseLibre risosScale = new WeightFlotanteBaseLibre(0f);

		public WeightFlotanteBaseLibre risosFrequency = new WeightFlotanteBaseLibre(0f);

		public WeightFlotanteBaseLibre tipInterpolation = new WeightFlotanteBaseLibre(0f);

		public ValorFlotante brillo = new ValorFlotante();

		private static readonly Vector3 axis1 = new Vector3(1f, 0f, 0f).SetMagnitud(1.5f);

		private static readonly Vector3 axis3 = new Vector3(0f, 1f, 0f).SetMagnitud(1.5f);

		private static readonly Vector3 axis2 = new Vector3(0f, 0f, 1f).SetMagnitud(1.5f);

		public override int updateEvent1Index => 0;

		public EstiloDeCabelloGpu currentStilo => m_currentStilo;

		public int cantidadDeStylosDeCabello => Singleton<CollecionDeStylosDeCabello>.instance.Count;

		public static int cantidadDeStylosDeCabelloStatic => Singleton<CollecionDeStylosDeCabello>.instance.Count;

		protected override void AwakeUnityEvent()
		{
			config.forceNoNormalRecalculation = true;
			base.AwakeUnityEvent();
			m_char = GetComponentInParent<ICharacter>();
			if (m_char == null)
			{
				throw new ArgumentNullException("m_char", "m_char null reference.");
			}
			m_datos = this.GetComponentEnRoot<HairDatosV2>();
			if (m_datos == null)
			{
				throw new ArgumentNullException("m_datos", "m_datos null reference.");
			}
			m_ArmatureSkins = this.GetComponentEnRoot<ArmatureSkinsClasificada>();
			if (m_ArmatureSkins == null)
			{
				throw new ArgumentNullException("m_ArmatureSkins", "m_ArmatureSkins null reference.");
			}
			m_char.loadingApareienciaFisica += M_char_loadingApareienciaFisica;
			modificableDeScalpColorValue.ObtenerModificadorNotNull(this).valor = new ModificadorDeFloatBase.Data
			{
				valor = 0.9f
			};
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			Singleton<CharacteresActivos>.instance.changed += Instance_changed;
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			if (Singleton<CharacteresActivos>.IsInScene)
			{
				Singleton<CharacteresActivos>.instance.changed -= Instance_changed;
			}
			if (m_char.apareienciaFisicaLoaded)
			{
				EstiloDeCabelloGpu estiloDeCabelloGpu = estiloPrefab;
				estiloPrefab = null;
				CheckStyloInstance();
				estiloPrefab = estiloDeCabelloGpu;
			}
		}

		private void M_char_loadingApareienciaFisica(ICharacter obj)
		{
			ConfigCCScalp();
			m_ScalpMaterial = m_scapl.skinnedMeshRenderer.sharedMaterial;
			MapaDeMaterialFields mapaDeMaterialFields = Singleton<MaterialesFieldsNombres>.instance.Obtener();
			m_fileds.Load(mapaDeMaterialFields.noLayered);
			LoadDefaults();
			ActualizarCabello();
		}

		public int IndexDeCurrentStyloDeCabello()
		{
			if (estiloPrefab == null)
			{
				return -1;
			}
			return Singleton<CollecionDeStylosDeCabello>.instance.IndexOf(estiloPrefab);
		}

		private void ConfigCCScalp()
		{
			m_scapl = m_ArmatureSkins.skinPartes.scalp;
			if (m_scapl == null)
			{
				throw new ArgumentNullException("scalp", "scalp null reference.");
			}
			m_scapl.skinnedMeshRenderer.shadowCastingMode = ShadowCastingMode.Off;
		}

		private void LoadDefaults()
		{
			ValoresFlotantesMateriales.LoadDefaultColor(m_ScalpMaterial, m_fileds.textureColor, colorDeGpuHair, this);
		}

		public override void OnUpdateEvent1()
		{
			if (m_char.apareienciaFisicaLoaded)
			{
				ActualizarStylo();
				CheckStyloInstance();
			}
		}

		private void CheckStyloInstance()
		{
			if (!(estiloPrefab != m_lastEstiloPrefab))
			{
				return;
			}
			m_obtenerDefaultsDesdeMaterialFlag = false;
			if (m_currentStilo != null)
			{
				m_currentStilo.hairSettings.reStared -= HairSettings_reStared;
				m_ArmatureSkins.RemoveSkin(m_currentStilo, destroy: true, unparent: false);
				m_currentStilo = null;
			}
			if (estiloPrefab == null)
			{
				m_lastEstiloPrefab = null;
				return;
			}
			if (estiloPrefab.isAwaken)
			{
				Debug.LogWarning("Solo se puede instanciar estilos de cabello no despertados");
				estiloPrefab = null;
				return;
			}
			m_currentStilo = UnityEngine.Object.Instantiate(estiloPrefab);
			if (!m_currentStilo.gameObject.activeSelf)
			{
				m_currentStilo.gameObject.SetActive(value: true);
			}
			m_currentStilo.overrideLayer = Singleton<ConfiguracionGeneral>.instance.layers.skinsHairRenders;
			if (m_currentStilo.hairSettings == null)
			{
				UnityEngine.Object.Destroy(m_currentStilo);
				m_currentStilo = null;
				throw new ArgumentNullException("settings", "settings null reference.");
			}
			m_ArmatureSkins.AddSkin<EstiloDeCabelloGpu, EstiloDeCabelloGpu>(m_currentStilo.gpuScalp, config, changeTransform: true, skinEsRendererParent: false);
			m_datos.LoadTo(m_currentStilo.hairSettings, m_currentStilo);
			m_lastEstiloPrefab = estiloPrefab;
			m_obtenerDefaultsDesdeMaterialFlag = true;
			OnHairChanged_LoadDefaults();
			m_currentStilo.hairSettings.reStared += HairSettings_reStared;
			OnHairChanged();
		}

		private void Instance_changed(CharacteresActivos obj)
		{
			if (m_datos != null && m_currentStilo?.hairSettings != null)
			{
				m_datos.UpdateColliderProviders(m_currentStilo.hairSettings);
				m_currentStilo.hairSettings.ReStart();
			}
		}

		private void OnHairChanged_LoadDefaults()
		{
			m_defaultRadioDeCerdas = m_currentStilo.hairSettings.PhysicsSettings.StandRadius;
		}

		private void OnHairChanged_LoadDefaultsDesdeMaterial()
		{
			Material material = m_currentStilo?.hairSettings?.HairBuidCommand?.hairRender.meshRenderer.sharedMaterial;
			if (Singleton<MaterialesFieldsNombres>.instance.tipo == MaterialesFieldsNombres.Tipo.hdrp)
			{
				if (material != null)
				{
					m_defaultEndCurvePower = ValoresFlotantesMateriales.GetFloat(material, EndCurvePowerField, this);
				}
				else
				{
					Debug.LogError("Material de hair fue null, no se pudo leer default de material", this);
				}
				if (!brillo.initiated)
				{
					ValoresFlotantesMateriales.LoadDefaultFloat(material, m_fileds.smoothMax, brillo, this);
				}
				return;
			}
			throw new NotImplementedException();
		}

		private void OnHairChanged()
		{
			actualizarCabello();
		}

		private void HairSettings_reStared(HairSettings obj)
		{
			if (m_obtenerDefaultsDesdeMaterialFlag)
			{
				m_obtenerDefaultsDesdeMaterialFlag = false;
				OnHairChanged_LoadDefaultsDesdeMaterial();
			}
			HairRenderSettings renderSettings = m_currentStilo.hairSettings.RenderSettings;
			float value = Mathf.Pow(renderSettings.Length3 * renderSettings.Length2 * renderSettings.Length1, 1f / 3f);
			value = Mathf.Clamp(value, Mathf.Lerp(estiloPrefab?.minLargoReal ?? 0.333f, 1f, (estiloPrefab?.minLargoMod).GetValueOrDefault()), 1f);
			if (endCurvePowerConfig.enabled)
			{
				float x = Mathf.InverseLerp(1f, endCurvePowerConfig.cerdasLargoParaMaxPower, value);
				x = x.InPow(endCurvePowerConfig.powerInPower);
				x = Mathf.Lerp(m_defaultEndCurvePower, endCurvePowerConfig.maxPower, x);
				Material material = m_currentStilo?.hairSettings?.HairBuidCommand?.hairRender.meshRenderer.sharedMaterial;
				if (material != null)
				{
					ValoresFlotantesMateriales.Set(material, EndCurvePowerField, x, this);
				}
				else
				{
					Debug.LogError("Material de hair fue null, no se pudo establecer end power", this);
				}
			}
			ActualizarColorDeCabello();
			ActualizarBrilloDeCabello();
		}

		public void ReDibujar()
		{
			if (m_currentStilo != null)
			{
				m_currentStilo.hairSettings.ReStart();
			}
		}

		private void actualizarCabello()
		{
			ActualizarRadioDeCerdas();
			ActualizarColorDeCabello();
			ActualizarBrilloDeCabello();
			ActualizarLargoDeCabello();
			ActualizarRisos();
			ActualizarInterpalacion();
		}

		public void ActualizarCabello()
		{
			actualizarCabello();
			ReDibujar();
		}

		public void ActualizarInterpalacion()
		{
			if (m_currentStilo != null)
			{
				float valorCalculado = tipInterpolation.valorCalculado;
				AnimationCurve interpolationCurve = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(0.2f, 0f), new Keyframe(0.7f, valorCalculado), new Keyframe(1f, valorCalculado));
				m_currentStilo.hairSettings.RenderSettings.InterpolationCurve = interpolationCurve;
			}
		}

		public void ActualizarStylo()
		{
			if (flagCambiarStyloAIndex < 0)
			{
				return;
			}
			try
			{
				EstiloDeCabelloGpu estiloDeCabelloGpu = Singleton<CollecionDeStylosDeCabello>.instance[flagCambiarStyloAIndex];
				estiloPrefab = estiloDeCabelloGpu;
			}
			finally
			{
				flagCambiarStyloAIndex = -1;
			}
		}

		public void ActualizarRisos()
		{
			if (m_currentStilo != null)
			{
				float valorCalculado = risosAxis.valorCalculado;
				float t = Mathf.Clamp(risosScale.valorCalculado, 0f, estiloPrefab?.maxRisosScaleMod ?? 1f);
				float valorCalculado2 = risosFrequency.valorCalculado;
				HairRenderSettings renderSettings = m_currentStilo.hairSettings.RenderSettings;
				renderSettings.WavinessAxis = MathfExtension.SlerpConMedio(axis1, axis2, axis3, valorCalculado);
				renderSettings.WavinessScale = Mathf.Lerp(0f, 0.025f, t);
				renderSettings.WavinessFrequency = Mathf.Lerp(0f, 20f, valorCalculado2);
			}
		}

		public void ActualizarRadioDeCerdas()
		{
			if (m_currentStilo != null)
			{
				float valorCalculado = radioDeCerdas.valorCalculado;
				m_currentStilo.hairSettings.PhysicsSettings.StandRadius = MathfExtension.LerpConMedio(m_defaultRadioDeCerdas * radioDeCerdas.range.minValue, m_defaultRadioDeCerdas, m_defaultRadioDeCerdas * radioDeCerdas.range.maxValue, valorCalculado);
			}
		}

		public void ActualizarLargoDeCabello()
		{
			if (m_currentStilo != null)
			{
				float valorCalculado = largo.valorCalculado;
				valorCalculado = Mathf.Clamp01(valorCalculado);
				if (valorCalculado < 0.7f)
				{
					valorCalculado = Convert.ToSingle(Math.Round(valorCalculado * 20f, MidpointRounding.AwayFromZero) / 20.0);
				}
				HairRenderSettings renderSettings = m_currentStilo.hairSettings.RenderSettings;
				renderSettings.Length3 = valorCalculado * 0.99f;
				renderSettings.Length2 = valorCalculado;
				renderSettings.Length1 = valorCalculado;
			}
		}

		public void ActualizarColorDeCabello()
		{
			Color colorCalculado = colorDeGpuHair.colorCalculado;
			Color color = colorDeGpuHair.ColorCalculado(1f, 1f, modificableDeScalpColorValue.ModificarValor(1f), 1f);
			ValoresFlotantesMateriales.Set(m_ScalpMaterial, m_fileds.textureColor, color, this);
			Material material = m_currentStilo?.hairSettings?.HairBuidCommand?.hairRender.meshRenderer.sharedMaterial;
			if (material != null)
			{
				ValoresFlotantesMateriales.Set(material, m_fileds.textureColor, colorCalculado, this);
				ApplyDerivedHairColorFeatures(material, colorCalculado);
			}
		}

		private static Color DeriveOmbreRootFromDye(Color dye, float valueMul)
		{
			Color.RGBToHSV(dye, out float h, out float s, out float v);
			s = Mathf.Clamp01(s * 1.1f);
			v = Mathf.Clamp01(v * Mathf.Clamp(valueMul, 0.2f, 1f));
			return Color.HSVToRGB(h, s, v, hdr: true);
		}

		private static Color DeriveStrandMixFromDye(Color dye, float lift)
		{
			return Color.Lerp(dye, Color.white, Mathf.Clamp(lift, 0f, 0.25f));
		}

		private static void ApplyDerivedHairColorFeatures(Material material, Color dye)
		{
			Color rootColor = DeriveOmbreRootFromDye(dye, DefaultOmbreFromDyeValueMul);
			Color strandMixColor = DeriveStrandMixFromDye(dye, DefaultStrandMixFromDyeLift);

			if (material.HasProperty(RootColorField))
			{
				material.SetColor(RootColorField, rootColor);
			}
			if (material.HasProperty(OmbreLengthField))
			{
				material.SetFloat(OmbreLengthField, DefaultOmbreLength);
			}
			if (material.HasProperty(StrandMixColorField))
			{
				material.SetColor(StrandMixColorField, strandMixColor);
			}
			if (material.HasProperty(StrandColorVariationField))
			{
				material.SetFloat(StrandColorVariationField, DefaultStrandColorVariation);
			}
			if (material.HasProperty(StrandMixOpacityField))
			{
				material.SetFloat(StrandMixOpacityField, DefaultStrandMixOpacity);
			}
			if (material.HasProperty(MetallicField))
			{
				material.SetFloat(MetallicField, 0f);
			}
			if (material.HasProperty(MetallicRemapMinField))
			{
				material.SetFloat(MetallicRemapMinField, 0f);
			}
			if (material.HasProperty(MetallicRemapMaxField))
			{
				material.SetFloat(MetallicRemapMaxField, 0f);
			}
		}

		public void ActualizarBrilloDeCabello()
		{
			float valorCalculado = brillo.valorCalculado;
			Material material = m_currentStilo?.hairSettings?.HairBuidCommand?.hairRender.meshRenderer.sharedMaterial;
			if (material != null)
			{
				ValoresFlotantesMateriales.Set(material, m_fileds.smoothMax, valorCalculado, this);
			}
		}

		protected sealed override CustomMonobehaviourBotonConfig Boton2()
		{
			return new CustomMonobehaviourBotonConfig
			{
				editorTimeVisible = false,
				text = "Actualizar"
			};
		}

		protected sealed override void OnAplicar2()
		{
			base.OnAplicar2();
			ActualizarCabello();
		}
	}
}

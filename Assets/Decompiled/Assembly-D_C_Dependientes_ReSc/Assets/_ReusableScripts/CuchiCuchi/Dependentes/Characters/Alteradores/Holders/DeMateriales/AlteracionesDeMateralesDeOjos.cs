using System;
using System.Collections.Generic;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Materiales;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Characters.Controlladores.Apariencia;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Characters.EyeAdvance.Mapas;
using Assets._ReusableScripts.Globales.Mapas;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Characters.Alteradores.Holders.DeMateriales
{
	[LabelLocalizado("<i>Materials:</i> Eyes", "US")]
	public sealed class AlteracionesDeMateralesDeOjos : HolderDualDeAlteradores<AlteradorDeTexturaAddressable, AlteradorGenericoDirectoTripleConInicial>
	{
		[Serializable]
		public class Rangos
		{
			[Serializable]
			public class RangosDecolor
			{
				[Range(-360f, 360f)]
				public float minHue;

				[Range(-360f, 360f)]
				public float maxHue = 360f;

				[Range(0f, 100f)]
				public float minSaturation;

				[Range(0f, 100f)]
				public float maxSaturation = 100f;

				[Range(0f, 100f)]
				public float minBrightness;

				[Range(0f, 100f)]
				public float maxBrightness = 100f;

				[Range(0f, 100f)]
				public float minAlpha;

				[Range(0f, 100f)]
				public float maxAlpha = 100f;
			}

			public RangosDecolor scleraColor = new RangosDecolor
			{
				minHue = -10f,
				maxHue = 40f,
				minSaturation = 0f,
				maxSaturation = 10f,
				minBrightness = 90f,
				maxBrightness = 100f
			};

			public RangosDecolor ojoColor = new RangosDecolor
			{
				minBrightness = 33f,
				maxBrightness = 100f,
				minSaturation = 15f
			};
		}

		public bool usarColoreadorDeIris = true;

		private bool m_tieneEyeAdvance;

		private Transform m_eyeL;

		private Transform m_eyeR;

		private Renderer m_eyeLRenderer;

		private Renderer m_eyeRRenderer;

		private Animator m_anim;

		public Rangos rangos = new Rangos();

		private ControlladorDeEyeAdvanceColores m_Controllador;

		[NonSerialized]
		private AlteradorGenericoDirectoTripleConInicial m_alteradorDeColorDeOjosL;

		[NonSerialized]
		private AlteradorGenericoDirectoTripleConInicial m_alteradorDeColorDeOjosR;

		protected override GlobalUpdater.UpdateType updateType => GlobalUpdater.UpdateType.lateUpdate1;

		protected override GlobalUpdater.UpdateType? updateTypeB => null;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_anim = this.GetComponentEnCharacter<Animator>();
			if (m_anim == null)
			{
				throw new ArgumentNullException("m_anim", "m_anim null reference.");
			}
			m_eyeL = m_anim.GetBoneTransform(HumanBodyBones.LeftEye);
			m_eyeR = m_anim.GetBoneTransform(HumanBodyBones.RightEye);
			if (m_eyeL == null || m_eyeR == null)
			{
				m_tieneEyeAdvance = false;
				return;
			}
			m_eyeLRenderer = m_eyeL.GetComponentInChildren<Renderer>();
			m_eyeRRenderer = m_eyeR.GetComponentInChildren<Renderer>();
			if (m_eyeLRenderer == null || m_eyeRRenderer == null)
			{
				m_tieneEyeAdvance = false;
				return;
			}
			m_tieneEyeAdvance = true;
			m_Controllador = this.GetComponentEnCharacter<ControlladorDeEyeAdvanceColores>();
			if (!(m_Controllador == null))
			{
				return;
			}
			throw new ArgumentNullException("m_Controllador", "m_Controllador null reference.");
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			Singleton<ConfiguracionGeneralDeGamePlay>.instance.changed += Instance_changed;
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			if (Singleton<ConfiguracionGeneralDeGamePlay>.IsInScene)
			{
				Singleton<ConfiguracionGeneralDeGamePlay>.instance.changed -= Instance_changed;
			}
		}

		private void Instance_changed(ConfiguracionGeneralDeGamePlay obj)
		{
			if (m_alteradorDeColorDeOjosL != null)
			{
				m_alteradorDeColorDeOjosL.flagForceUpdate = true;
			}
			if (m_alteradorDeColorDeOjosR != null)
			{
				m_alteradorDeColorDeOjosR.flagForceUpdate = true;
			}
		}

		private IReadOnlyList<AssetReference> TextureIrisGetter()
		{
			return MapaSingleton<MapaSingletonDeTexturasDeIris_EyeAdvance>.instance.addresses;
		}

		protected override void InstanciarAlteradores(List<AlteradorDeTexturaAddressable> resultado)
		{
			if (m_tieneEyeAdvance)
			{
				Func<IReadOnlyList<AssetReference>> addresGetter = TextureIrisGetter;
				AlteradorDeTexturaAddressable item = new AlteradorDeTexturaAddressable(m_eyeRRenderer, "_IrisColorTex", 0, addresGetter, DiccionarioDeNombresDeAlteradoresFemeninos.Textureador_Iris_R, this);
				AlteradorDeTexturaAddressable item2 = new AlteradorDeTexturaAddressable(m_eyeLRenderer, "_IrisColorTex", 0, addresGetter, DiccionarioDeNombresDeAlteradoresFemeninos.Textureador_Iris_L, this);
				resultado.Add(item);
				resultado.Add(item2);
			}
		}

		protected override void InstanciarAlteradoresB(List<AlteradorGenericoDirectoTripleConInicial> resultado)
		{
			if (!m_tieneEyeAdvance)
			{
				return;
			}
			AlteradorGenericoDirectoTripleConInicial item = new AlteradorGenericoDirectoTripleConInicial(DiccionarioDeNombresDeAlteradoresFemeninos.Coloreador_Sclera_R, this, delegate(float a, float b, float c)
			{
				m_Controllador.colorDeScleraR.hue.baseSetter = a;
				m_Controllador.colorDeScleraR.saturation.baseSetter = b;
				m_Controllador.colorDeScleraR.value.baseSetter = c;
				m_Controllador.ActualizarOjoR();
			}, GetterColorScleraR, rangos.scleraColor.minHue / 360f, rangos.scleraColor.maxHue / 360f, rangos.scleraColor.minSaturation / 100f, rangos.scleraColor.maxSaturation / 100f, rangos.scleraColor.minBrightness / 100f, rangos.scleraColor.maxBrightness / 100f);
			resultado.Add(item);
			AlteradorGenericoDirectoTripleConInicial item2 = new AlteradorGenericoDirectoTripleConInicial(DiccionarioDeNombresDeAlteradoresFemeninos.Coloreador_Sclera_L, this, delegate(float a, float b, float c)
			{
				m_Controllador.colorDeScleraL.hue.baseSetter = a;
				m_Controllador.colorDeScleraL.saturation.baseSetter = b;
				m_Controllador.colorDeScleraL.value.baseSetter = c;
				m_Controllador.ActualizarOjoL();
			}, GetterColorScleraL, rangos.scleraColor.minHue / 360f, rangos.scleraColor.maxHue / 360f, rangos.scleraColor.minSaturation / 100f, rangos.scleraColor.maxSaturation / 100f, rangos.scleraColor.minBrightness / 100f, rangos.scleraColor.maxBrightness / 100f);
			resultado.Add(item2);
			if (usarColoreadorDeIris)
			{
				m_alteradorDeColorDeOjosR = new AlteradorGenericoDirectoTripleConInicial(DiccionarioDeNombresDeAlteradoresFemeninos.Coloreador_Iris_R, this, delegate(float a, float b, float c)
				{
					Color input = Color.HSVToRGB(a, b, c);
					input = Singleton<ConfiguracionGeneralDeGamePlay>.instance.current.eyeHueConstraint.Apply(input);
					Color.RGBToHSV(input, out a, out b, out c);
					m_Controllador.colorDeOjoR.hue.baseSetter = a;
					m_Controllador.colorDeOjoR.saturation.baseSetter = b;
					m_Controllador.colorDeOjoR.value.baseSetter = c;
					m_Controllador.ActualizarOjoR();
				}, GetterColorOjoR, rangos.ojoColor.minHue / 360f, rangos.ojoColor.maxHue / 360f, rangos.ojoColor.minSaturation / 100f, rangos.ojoColor.maxSaturation / 100f, rangos.ojoColor.minBrightness / 100f, rangos.ojoColor.maxBrightness / 100f);
				resultado.Add(m_alteradorDeColorDeOjosR);
				m_alteradorDeColorDeOjosL = new AlteradorGenericoDirectoTripleConInicial(DiccionarioDeNombresDeAlteradoresFemeninos.Coloreador_Iris_L, this, delegate(float a, float b, float c)
				{
					Color input = Color.HSVToRGB(a, b, c);
					input = Singleton<ConfiguracionGeneralDeGamePlay>.instance.current.eyeHueConstraint.Apply(input);
					Color.RGBToHSV(input, out a, out b, out c);
					m_Controllador.colorDeOjoL.hue.baseSetter = a;
					m_Controllador.colorDeOjoL.saturation.baseSetter = b;
					m_Controllador.colorDeOjoL.value.baseSetter = c;
					m_Controllador.ActualizarOjoL();
				}, GetterColorOjoL, rangos.ojoColor.minHue / 360f, rangos.ojoColor.maxHue / 360f, rangos.ojoColor.minSaturation / 100f, rangos.ojoColor.maxSaturation / 100f, rangos.ojoColor.minBrightness / 100f, rangos.ojoColor.maxBrightness / 100f);
				resultado.Add(m_alteradorDeColorDeOjosL);
			}
		}

		private void GetterColorScleraR(out float a, out float b, out float c)
		{
			a = m_Controllador.colorDeScleraR.hue.@base;
			b = m_Controllador.colorDeScleraR.saturation.@base;
			c = m_Controllador.colorDeScleraR.value.@base;
		}

		private void GetterColorScleraL(out float a, out float b, out float c)
		{
			a = m_Controllador.colorDeScleraL.hue.@base;
			b = m_Controllador.colorDeScleraL.saturation.@base;
			c = m_Controllador.colorDeScleraL.value.@base;
		}

		private void GetterColorOjoR(out float a, out float b, out float c)
		{
			a = m_Controllador.colorDeOjoR.hue.@base;
			b = m_Controllador.colorDeOjoR.saturation.@base;
			c = m_Controllador.colorDeOjoR.value.@base;
		}

		private void GetterColorOjoL(out float a, out float b, out float c)
		{
			a = m_Controllador.colorDeOjoL.hue.@base;
			b = m_Controllador.colorDeOjoL.saturation.@base;
			c = m_Controllador.colorDeOjoL.value.@base;
		}
	}
}

using System;
using System.Collections.Generic;
using Assets.Base.BeachGirl.Controladores.Materiales.Runtime;
using Assets.TValle.BeachGirl.Alteradores;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Clases.Genericos;
using Assets._ReusableScripts.CuchiCuchi.Chars.Controladores;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Holders.DeMateriales
{
	[LabelLocalizado("<i>Materials:</i> Body", "US")]
	public sealed class AlteracionesDeMateralesGeneral : HolderTrialDeAlteradores<AlteradorGenericoDeIndex, AlteradorGenericoDirectoTripleConInicial, AlteradorGenericoDirectoSingleConInicial>
	{
		[Serializable]
		public class Rangos
		{
			[Serializable]
			public class Rango
			{
				[Range(0f, 1f)]
				public float min;

				[Range(0f, 2f)]
				public float max = 1f;
			}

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

			public RangosDecolor piel = new RangosDecolor
			{
				minHue = -15f,
				maxHue = 35f,
				minSaturation = 0f,
				maxSaturation = 15f,
				minBrightness = 33f,
				maxBrightness = 100f
			};

			public Rango pielNormal = new Rango
			{
				min = 0.1f,
				max = 2f
			};

			public Rango pielOcclusion = new Rango
			{
				min = 0.9f,
				max = 1f
			};

			public Rango pielNormalSegundaria = new Rango
			{
				min = 0.5f,
				max = 2f
			};

			public Rango pielBrillo = new Rango
			{
				min = 0.9f,
				max = 1.2f
			};

			public Rango pielBrilloParticleSize = new Rango
			{
				min = 0.75f,
				max = 1.5f
			};

			public Rango pielBrilloParticleIntensity = new Rango
			{
				min = 0.8f,
				max = 1.2f
			};

			public Rango pielBrilloParticleDensity = new Rango
			{
				min = 0.75f,
				max = 1.5f
			};
		}

		public Rangos rangos = new Rangos();

		private ControlladorDeFemalePielBrillo m_ControlladorDeFemalePielBrillo;

		private ControlladorDeFemalePielNormal m_ControlladorDeFemalePielNormal;

		private ControlladorDeFemalePiel m_PielController;

		private ModificadorDeFloat m_normalSegundariaHeadMod;

		private ModificadorDeFloat m_normalSegundariaBodyMod;

		private ModificadorDeFloat m_normalSegundariaPezonesMod;

		private ModificadorDeFloat m_brilloParticleSizeMod;

		private ModificadorDeFloat m_brilloParticleIntensityMod;

		private ModificadorDeFloat m_brilloParticleDensityMod;

		private ModificadorDeFloat m_normalPiel;

		private ModificadorDeFloat m_oclusionPiel;

		private ModificadorDeFloat m_brilloPiel;

		protected override GlobalUpdater.UpdateType updateType => GlobalUpdater.UpdateType.lateUpdate1;

		protected override GlobalUpdater.UpdateType? updateTypeC => null;

		protected override GlobalUpdater.UpdateType? updateTypeB => null;

		protected sealed override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_PielController = this.GetComponentEnCharacter<ControlladorDeFemalePiel>();
			if (m_PielController == null)
			{
				throw new ArgumentNullException("m_PielController", "m_PielController null reference.");
			}
			m_ControlladorDeFemalePielBrillo = this.GetComponentEnCharacter<ControlladorDeFemalePielBrillo>();
			if (m_ControlladorDeFemalePielBrillo == null)
			{
				throw new ArgumentNullException("m_ControlladorDeFemalePielBrillo", "m_ControlladorDeFemalePielBrillo null reference.");
			}
			m_ControlladorDeFemalePielNormal = this.GetComponentEnCharacter<ControlladorDeFemalePielNormal>();
			if (m_ControlladorDeFemalePielNormal == null)
			{
				throw new ArgumentNullException("m_ControlladorDeFemalePielNormal", "m_ControlladorDeFemalePielNormal null reference.");
			}
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			m_normalSegundariaHeadMod?.TryRemoverDeOwner();
			m_normalSegundariaBodyMod?.TryRemoverDeOwner();
			m_normalSegundariaPezonesMod?.TryRemoverDeOwner();
			m_brilloPiel?.TryRemoverDeOwner();
			m_brilloParticleSizeMod?.TryRemoverDeOwner();
			m_brilloParticleIntensityMod?.TryRemoverDeOwner();
			m_brilloParticleDensityMod?.TryRemoverDeOwner();
			m_normalPiel?.TryRemoverDeOwner();
			m_oclusionPiel?.TryRemoverDeOwner();
		}

		protected override void InstanciarAlteradores(List<AlteradorGenericoDeIndex> resultado)
		{
			AlteradorGenericoDeIndex item = new AlteradorGenericoDeIndex(DiccionarioDeNombresDeAlteradoresFemeninos.Textureador_MainPiel, this, () => m_PielController.indexDeMainTexture, () => m_PielController.cantidadDeMainTexture, delegate(int v)
			{
				m_PielController.ChangeDiffuseTo(v);
			});
			resultado.Add(item);
		}

		protected override void InstanciarAlteradoresB(List<AlteradorGenericoDirectoTripleConInicial> resultado)
		{
			AlteradorGenericoDirectoTripleConInicial item = new AlteradorGenericoDirectoTripleConInicial(DiccionarioDeNombresDeAlteradoresFemeninos.Coloreador_MainPiel, this, delegate(float a, float b, float c)
			{
				m_PielController.colorDePiel.hue.SetBase(a);
				m_PielController.colorDePiel.saturation.SetBase(b);
				m_PielController.colorDePiel.value.SetBase(c);
				m_PielController.ActualizarColorPrincipal();
			}, GetterColorPiel, rangos.piel.minHue / 360f, rangos.piel.maxHue / 360f, rangos.piel.minSaturation / 100f, rangos.piel.maxSaturation / 100f, rangos.piel.minBrightness / 100f, rangos.piel.maxBrightness / 100f);
			resultado.Add(item);
		}

		protected override void InstanciarAlteradoresC(List<AlteradorGenericoDirectoSingleConInicial> resultado)
		{
			m_normalSegundariaHeadMod = m_ControlladorDeFemalePielNormal.headDetail.ObtenerModificadorNotNull(this);
			m_normalSegundariaBodyMod = m_ControlladorDeFemalePielNormal.bodyDetail.ObtenerModificadorNotNull(this);
			m_normalSegundariaPezonesMod = m_ControlladorDeFemalePielNormal.pezonesDetail.ObtenerModificadorNotNull(this);
			m_normalPiel = m_ControlladorDeFemalePielNormal.main.ObtenerModificadorNotNull(this);
			m_oclusionPiel = m_PielController.oclusion.ObtenerModificadorNotNull(this);
			m_brilloPiel = m_ControlladorDeFemalePielBrillo.main.ObtenerModificadorNotNull(this);
			AlteradorGenericoDirectoSingleConInicial item = new AlteradorGenericoDirectoSingleConInicial(DiccionarioDeNombresDeAlteradoresFemeninos.Coloreador_NormalMainPiel, this, delegate(float a)
			{
				m_normalPiel.valor.valor = a;
				m_ControlladorDeFemalePielNormal.ActualizarMain();
			}, () => m_normalPiel.valor.valor, rangos.pielNormal.min, rangos.pielNormal.max);
			AlteradorGenericoDirectoSingleConInicial item2 = new AlteradorGenericoDirectoSingleConInicial(DiccionarioDeNombresDeAlteradoresFemeninos.Coloreador_OclusionMainPiel, this, delegate(float a)
			{
				m_oclusionPiel.valor.valor = a;
				m_PielController.ActualizarOclusion();
			}, () => m_oclusionPiel.valor.valor, rangos.pielOcclusion.min, rangos.pielOcclusion.max);
			AlteradorGenericoDirectoSingleConInicial item3 = new AlteradorGenericoDirectoSingleConInicial(DiccionarioDeNombresDeAlteradoresFemeninos.Coloreador_NormalSecondaryMainPiel, this, delegate(float a)
			{
				m_normalSegundariaPezonesMod.valor.valor = (m_normalSegundariaHeadMod.valor.valor = (m_normalSegundariaBodyMod.valor.valor = a));
				m_ControlladorDeFemalePielNormal.ActualizarBodyDetail();
				m_ControlladorDeFemalePielNormal.ActualizarHeadDetail();
				m_ControlladorDeFemalePielNormal.ActualizarPezonesDetail();
			}, () => (m_normalSegundariaHeadMod.valor.valor + m_normalSegundariaBodyMod.valor.valor + m_normalSegundariaPezonesMod.valor.valor) / 3f, rangos.pielNormalSegundaria.min, rangos.pielNormalSegundaria.max);
			AlteradorGenericoDirectoSingleConInicial item4 = new AlteradorGenericoDirectoSingleConInicial(DiccionarioDeNombresDeAlteradoresFemeninos.Coloreador_BrilloMainPiel, this, delegate(float a)
			{
				m_brilloPiel.valor.valor = a;
				m_ControlladorDeFemalePielBrillo.ActualizarMainBrillo();
			}, () => m_brilloPiel.valor.valor, rangos.pielBrillo.min, rangos.pielBrillo.max);
			resultado.Add(item);
			resultado.Add(item2);
			resultado.Add(item3);
			resultado.Add(item4);
		}

		private void GetterColorPiel(out float a, out float b, out float c)
		{
			a = m_PielController.colorDePiel.hue.@base;
			b = m_PielController.colorDePiel.saturation.@base;
			c = m_PielController.colorDePiel.value.@base;
		}
	}
}

using System;
using System.Collections.Generic;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.BeachGirl.Characters.Male.AI.Runtime.Calculadores;
using Assets._ReusableScripts.CuchiCuchi.Characters;
using Assets._ReusableScripts.CuchiCuchi.Characters.Alteradores.Masculinos;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Clases.Genericos;
using Assets._ReusableScripts.CuchiCuchi.Skins.Semen;
using Assets._ReusableScripts.Globales.Mapas;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores
{
	public sealed class AlteradoresDeCharacterMasculino : HolderTrialDeAlteradores<AlteradorGenericoDeIndex, AlteradorGenericoDirectoSingle, AlteradorGenericoSingle>
	{
		[Serializable]
		public class ValorFlotante
		{
			[SerializeField]
			private float m_base;

			public ModificableDeFloat modificable = new ModificableDeFloat(1f);

			public ModificableDeFloat addicionable = new ModificableDeFloat(0f);

			public float valorMidifcado => modificable.ModificarValor(addicionable.AdicinarValorIncluyendo(@base));

			public float @base
			{
				get
				{
					return m_base;
				}
				set
				{
					m_base = value;
				}
			}

			public void LoadBase(float val)
			{
				@base = val;
			}
		}

		public bool canBeTransparent = true;

		[Range(0f, 1f)]
		public float skinHue;

		[Range(0f, 1f)]
		public float skinSaturation;

		[Range(0f, 1f)]
		public float skinValue;

		private Character m_character;

		[SerializeField]
		private ModificadorDeFloat m_skinSaturationMod;

		[SerializeField]
		private ModificadorDeFloat m_skinValueMod;

		[SerializeField]
		private ModificadorDeFloat m_skinHueMod;

		private float m_skinSaturationModLast;

		private float m_skinValueModLast;

		private float m_skinHueModLast;

		private ControlladorDeMalePiel m_ControlladorDeMalePiel;

		private ControlladorDeMaleShapes m_ControlladorDeMaleShapes;

		private ControlladorDeMalePenisSize m_ControlladorDeMalePenisSize;

		private AlteradorGenericoDirectoSingle m_fat;

		private AlteradorGenericoDirectoSingle m_thin;

		private AlteradorGenericoDirectoSingle m_muscle;

		private AlteradorGenericoDirectoSingle m_old;

		private AlteradorGenericoDirectoSingle m_package;

		private AlteradorGenericoSingle m_penisSize;

		private AlteradorGenericoSingle m_penisGirthMod;

		private AlteradorGenericoSingle m_penisStiffness;

		private AlteradorGenericoSingle m_pleasureGain;

		private AlteradorGenericoSingle m_pleasureIntervalExpand;

		private AlteradorGenericoSingle m_pleasureIntervalIncrease;

		private AlteradorGenericoSingle m_pleasureMaxValue;

		private AlteradorGenericoSingle m_EyaculacionContraciones;

		private AlteradorGenericoSingle m_EyaculacionCantidad;

		private PlacerMalePorToques m_PlacerMalePorToques;

		private PlacerMalePorPenetraciones m_PlacerMalePorPenetraciones;

		private ModificadorDeFloat m_placerToqueGenerationMod;

		private ModificadorDeFloat m_placerToqueIntervalodExpandMod;

		private ModificadorDeFloat m_placerToqueIntervalodIncreaseMod;

		private ModificadorDeFloat m_placerToqueMaxValueMod;

		private ModificadorDeFloat m_placerPenetraGenerationMod;

		private ModificadorDeFloat m_placerPenetraIntervalodExpandMod;

		private ModificadorDeFloat m_placerPenetraIntervalodIncreaseMod;

		private ModificadorDeFloat m_placerPenetraMaxValueMod;

		private SemenParaPene m_SemenParaPene;

		private ModificadorDeFloat m_ContraccionesMod;

		private ModificadorDeFloat m_SemenParticlesMod;

		protected override GlobalUpdater.UpdateType updateType => GlobalUpdater.UpdateType.update2;

		protected override GlobalUpdater.UpdateType? updateTypeB => null;

		protected override GlobalUpdater.UpdateType? updateTypeC => null;

		public float skinSaturationMod
		{
			get
			{
				return m_skinSaturationMod.valor.valor;
			}
			set
			{
				m_skinSaturationMod.valor.valor = value;
			}
		}

		public float skinValueMod
		{
			get
			{
				return m_skinValueMod.valor.valor;
			}
			set
			{
				m_skinValueMod.valor.valor = value;
			}
		}

		public float skinHueMod
		{
			get
			{
				return m_skinHueMod.valor.valor;
			}
			set
			{
				m_skinHueMod.valor.valor = value;
			}
		}

		public bool isControlladorDeMalePielStared => m_ControlladorDeMalePiel.isStared;

		public float alteradorDeFatValor
		{
			get
			{
				return m_fat.valor;
			}
			set
			{
				m_fat.valor = value;
			}
		}

		public float alteradorDeThinValor
		{
			get
			{
				return m_thin.valor;
			}
			set
			{
				m_thin.valor = value;
			}
		}

		public float alteradorDeMuscleValor
		{
			get
			{
				return m_muscle.valor;
			}
			set
			{
				m_muscle.valor = value;
			}
		}

		public float alteradorDeOldValor
		{
			get
			{
				return m_old.valor;
			}
			set
			{
				m_old.valor = value;
			}
		}

		public float alteradorDePackageValor
		{
			get
			{
				return m_package.valor;
			}
			set
			{
				m_package.valor = value;
			}
		}

		public float alteradorDePenisSizeValor
		{
			get
			{
				return m_penisSize.valor;
			}
			set
			{
				m_penisSize.valor = value;
			}
		}

		public float alteradorDePenisGirthValor
		{
			get
			{
				return m_penisGirthMod.valor;
			}
			set
			{
				m_penisGirthMod.valor = value;
			}
		}

		public float alteradorDePenisStiffnessValor
		{
			get
			{
				return m_penisStiffness.valor;
			}
			set
			{
				m_penisStiffness.valor = value;
			}
		}

		public float alteradorDePleasureGainValor
		{
			get
			{
				return m_pleasureGain.valor;
			}
			set
			{
				m_pleasureGain.valor = value;
			}
		}

		public float alteradorDePleasureIntervalExpandValor
		{
			get
			{
				return m_pleasureIntervalExpand.valor;
			}
			set
			{
				m_pleasureIntervalExpand.valor = value;
			}
		}

		public float alteradorDePleasureIntervalIncreaseValor
		{
			get
			{
				return m_pleasureIntervalIncrease.valor;
			}
			set
			{
				m_pleasureIntervalIncrease.valor = value;
			}
		}

		public float alteradorDePleasureMaxValueValor
		{
			get
			{
				return m_pleasureMaxValue.valor;
			}
			set
			{
				m_pleasureMaxValue.valor = value;
			}
		}

		public float alteradorDeEyaculacionContracionesValor
		{
			get
			{
				return m_EyaculacionContraciones.valor;
			}
			set
			{
				m_EyaculacionContraciones.valor = value;
			}
		}

		public float alteradorDeEyaculacionCantidadValor
		{
			get
			{
				return m_EyaculacionCantidad.valor;
			}
			set
			{
				m_EyaculacionCantidad.valor = value;
			}
		}

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_character = this.GetComponentEnRoot<Character>();
			if (m_character == null)
			{
				throw new ArgumentNullException("m_character", "m_character null reference.");
			}
			m_PlacerMalePorToques = this.GetComponentEnRoot<PlacerMalePorToques>();
			m_PlacerMalePorPenetraciones = this.GetComponentEnRoot<PlacerMalePorPenetraciones>();
			m_SemenParaPene = this.GetComponentEnRoot<SemenParaPene>();
			m_ControlladorDeMalePiel = this.GetComponentEnRoot<ControlladorDeMalePiel>();
			if (m_ControlladorDeMalePiel == null)
			{
				throw new ArgumentNullException("m_ControlladorDeMalePiel", "m_ControlladorDeMalePiel null reference.");
			}
			m_ControlladorDeMaleShapes = this.GetComponentEnRoot<ControlladorDeMaleShapes>();
			if (m_ControlladorDeMaleShapes == null)
			{
				throw new ArgumentNullException("m_ControlladorDeMaleShapes", "m_ControlladorDeMaleShapes null reference.");
			}
			m_ControlladorDeMalePenisSize = this.GetComponentEnRoot<ControlladorDeMalePenisSize>();
			if (m_ControlladorDeMalePenisSize == null)
			{
				throw new ArgumentNullException("m_ControlladorDeMalePenisSize", "m_ControlladorDeMalePenisSize null reference.");
			}
			m_skinSaturationMod = m_ControlladorDeMalePiel.colorDePiel.saturation.modificable.ObtenerModificadorNotNull(this);
			m_skinValueMod = m_ControlladorDeMalePiel.colorDePiel.value.modificable.ObtenerModificadorNotNull(this);
			m_skinHueMod = m_ControlladorDeMalePiel.colorDePiel.hue.modificable.ObtenerModificadorNotNull(this);
			m_ControlladorDeMalePiel.stared += M_ControlladorDeMalePiel_stared;
			if ((bool)m_PlacerMalePorToques)
			{
				m_placerToqueGenerationMod = m_PlacerMalePorToques.generacionModificable.ObtenerModificadorNotNull(this);
				m_placerToqueIntervalodExpandMod = m_PlacerMalePorToques.intervaloExpancionModificable.ObtenerModificadorNotNull(this);
				m_placerToqueIntervalodIncreaseMod = m_PlacerMalePorToques.intervaloIncrementoModificable.ObtenerModificadorNotNull(this);
				m_placerToqueMaxValueMod = m_PlacerMalePorToques.maxPlacerDePartesModificable.ObtenerModificadorNotNull(this);
			}
			if ((bool)m_PlacerMalePorPenetraciones)
			{
				m_placerPenetraGenerationMod = m_PlacerMalePorPenetraciones.generacionModificable.ObtenerModificadorNotNull(this);
				m_placerPenetraIntervalodExpandMod = m_PlacerMalePorPenetraciones.intervaloExpancionModificable.ObtenerModificadorNotNull(this);
				m_placerPenetraIntervalodIncreaseMod = m_PlacerMalePorPenetraciones.intervaloIncrementoModificable.ObtenerModificadorNotNull(this);
				m_placerPenetraMaxValueMod = m_PlacerMalePorPenetraciones.maxPlacerDePartesModificable.ObtenerModificadorNotNull(this);
			}
			if ((bool)m_SemenParaPene)
			{
				m_ContraccionesMod = m_SemenParaPene.contraccionesModificable.ObtenerModificadorNotNull(this);
				m_SemenParticlesMod = m_SemenParaPene.cantidadModificable.ObtenerModificadorNotNull(this);
			}
		}

		private void M_ControlladorDeMalePiel_stared(object sender)
		{
			ValorDeColorHSV colorDePiel = m_ControlladorDeMalePiel.colorDePiel;
			skinHue = colorDePiel.hue.@base;
			skinSaturation = colorDePiel.saturation.@base;
			skinValue = colorDePiel.value.@base;
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			m_skinSaturationMod?.TryRemoverDeOwner();
			m_skinValueMod?.TryRemoverDeOwner();
			m_skinHueMod?.TryRemoverDeOwner();
			m_placerToqueGenerationMod?.TryRemoverDeOwner();
			m_placerToqueIntervalodExpandMod?.TryRemoverDeOwner();
			m_placerToqueIntervalodIncreaseMod?.TryRemoverDeOwner();
			m_placerToqueMaxValueMod?.TryRemoverDeOwner();
			m_placerPenetraGenerationMod?.TryRemoverDeOwner();
			m_placerPenetraIntervalodExpandMod?.TryRemoverDeOwner();
			m_placerPenetraIntervalodIncreaseMod?.TryRemoverDeOwner();
			m_placerPenetraMaxValueMod?.TryRemoverDeOwner();
			m_ContraccionesMod?.TryRemoverDeOwner();
			m_SemenParticlesMod?.TryRemoverDeOwner();
		}

		protected override void InstanciarAlteradores(List<AlteradorGenericoDeIndex> resultado)
		{
			AlteradorGenericoDeIndex item = new AlteradorGenericoDeIndex("Textureador_MainPiel", this, () => m_ControlladorDeMalePiel.indexDeMainTexture, () => m_ControlladorDeMalePiel.cantidadDeMainTexture, delegate(int v)
			{
				m_ControlladorDeMalePiel.ChangeSkinTexTo(v);
			});
			resultado.Add(item);
		}

		protected override void InstanciarAlteradoresB(List<AlteradorGenericoDirectoSingle> resultado)
		{
			MapaDeMaleBlendShapes mapa = MapaSingleton<MapaDeMaleBlendShapes>.instance;
			m_fat = new AlteradorGenericoDirectoSingle(mapa.fat, this, delegate(float v)
			{
				m_ControlladorDeMaleShapes.GetModificablesDeShape(mapa.fat).ForceNewValue(v, normalizar: false);
			}, 0f, 100f);
			m_thin = new AlteradorGenericoDirectoSingle(mapa.thin, this, delegate(float v)
			{
				m_ControlladorDeMaleShapes.GetModificablesDeShape(mapa.thin).ForceNewValue(v, normalizar: false);
			}, 0f, 100f);
			m_muscle = new AlteradorGenericoDirectoSingle(mapa.muscle, this, delegate(float v)
			{
				m_ControlladorDeMaleShapes.GetModificablesDeShape(mapa.muscle).ForceNewValue(v, normalizar: false);
			}, 0f, 100f);
			m_old = new AlteradorGenericoDirectoSingle(mapa.old, this, delegate(float v)
			{
				m_ControlladorDeMaleShapes.GetModificablesDeShape(mapa.old).ForceNewValue(v, normalizar: false);
			}, 0f, 100f);
			m_package = new AlteradorGenericoDirectoSingle(mapa.package, this, delegate(float v)
			{
				m_ControlladorDeMaleShapes.GetModificablesDeShape(mapa.package).ForceNewValue(v, normalizar: false);
			}, 0f, 100f);
			resultado.Add(m_fat);
			resultado.Add(m_thin);
			resultado.Add(m_muscle);
			resultado.Add(m_old);
			resultado.Add(m_package);
		}

		protected override void InstanciarAlteradoresC(List<AlteradorGenericoSingle> resultado)
		{
			if (m_PlacerMalePorToques != null && m_PlacerMalePorPenetraciones != null)
			{
				m_pleasureGain = new AlteradorGenericoSingle("PleasureGain", this, delegate(float v)
				{
					m_placerToqueGenerationMod.valor.valor = (m_placerPenetraGenerationMod.valor.valor = v);
				}, () => 1f, 0.5f, 5f);
				m_pleasureIntervalExpand = new AlteradorGenericoSingle("PleasureIntervalExpand", this, delegate(float v)
				{
					m_placerToqueIntervalodExpandMod.valor.valor = (m_placerPenetraIntervalodExpandMod.valor.valor = v);
				}, () => 1f, 0.6666f, 1.5f);
				m_pleasureIntervalIncrease = new AlteradorGenericoSingle("PleasureIntervalIncrease", this, delegate(float v)
				{
					m_placerToqueIntervalodIncreaseMod.valor.valor = (m_placerPenetraIntervalodIncreaseMod.valor.valor = v);
				}, () => 1f, 0.5f, 2f);
				m_pleasureMaxValue = new AlteradorGenericoSingle("PleasureMaxValue", this, delegate(float v)
				{
					m_placerToqueMaxValueMod.valor.valor = (m_placerPenetraMaxValueMod.valor.valor = v);
				}, () => 1f, 0.5f, 5f);
				resultado.Add(m_pleasureGain);
				resultado.Add(m_pleasureIntervalExpand);
				resultado.Add(m_pleasureIntervalIncrease);
				resultado.Add(m_pleasureMaxValue);
			}
			if (m_SemenParaPene != null)
			{
				m_EyaculacionContraciones = new AlteradorGenericoSingle("EyaculacionContraciones", this, delegate(float v)
				{
					m_ContraccionesMod.valor.valor = v;
				}, () => 1f, 0.2f, 5f);
				m_EyaculacionCantidad = new AlteradorGenericoSingle("EyaculacionCantidad", this, delegate(float v)
				{
					m_SemenParticlesMod.valor.valor = v;
				}, () => 1f, 0.2f, 5f);
				resultado.Add(m_EyaculacionContraciones);
				resultado.Add(m_EyaculacionCantidad);
			}
			m_penisSize = new AlteradorGenericoSingle("DickSize", this, delegate(float v)
			{
				m_ControlladorDeMalePenisSize.largoValue = v;
			}, () => 0.75f, 0.4444444f, 4f);
			m_penisGirthMod = new AlteradorGenericoSingle("DickGirthMod", this, delegate(float v)
			{
				m_ControlladorDeMalePenisSize.anchoModValue = v;
			}, () => 1f, 0.666f, 2f);
			m_penisStiffness = new AlteradorGenericoSingle("DickStiffness", this, delegate(float v)
			{
				m_ControlladorDeMalePenisSize.rigidezValue = v;
			}, () => 1f, 0.3333f, 3f);
			resultado.Add(m_penisSize);
			resultado.Add(m_penisGirthMod);
			resultado.Add(m_penisStiffness);
		}

		public override void OnUpdateEvent1()
		{
			bool flag = false;
			ValorDeColorHSV colorDePiel = m_ControlladorDeMalePiel.colorDePiel;
			if (colorDePiel.hue.@base != skinHue)
			{
				colorDePiel.hue.SetBase(skinHue);
				flag = true;
			}
			if (colorDePiel.saturation.@base != skinSaturation)
			{
				colorDePiel.saturation.SetBase(skinSaturation);
				flag = true;
			}
			if (colorDePiel.value.@base != skinValue)
			{
				colorDePiel.value.SetBase(skinValue);
				flag = true;
			}
			if (m_skinSaturationModLast != skinSaturationMod || m_skinValueModLast != skinValueMod || m_skinHueModLast != skinHueMod)
			{
				m_skinSaturationModLast = skinSaturationMod;
				m_skinValueModLast = skinValueMod;
				m_skinHueModLast = skinHueMod;
				flag = true;
			}
			if (flag)
			{
				m_ControlladorDeMalePiel.ActualizarColor();
			}
			bool flag2 = false;
			ValorDeColorHSV colorDePiel2 = m_ControlladorDeMalePiel.colorDePiel;
			float num = ((canBeTransparent && Singleton<ConfiguracionGeneralDeGamePlay>.instance.current.heroSkinIsTransparent) ? Singleton<ConfiguracionGeneralDeGamePlay>.instance.current.heroSkinAlpha : 1f);
			if (colorDePiel2.alpha.@base != num)
			{
				colorDePiel2.alpha.SetBase(num);
				flag2 = true;
			}
			if (flag2)
			{
				m_ControlladorDeMalePiel.ActualizarTransparencia();
			}
			base.OnUpdateEvent1();
		}
	}
}

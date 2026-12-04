using System;
using System.Collections.Generic;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.BeachGirl.Alteradores;
using Assets._ReusableScripts.CuchiCuchi.Characters.Alteradores;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Hair;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Characters.Alteradores.Holders.DeMateriales
{
	[LabelLocalizado("<i>Materials:</i> Hair", "US")]
	public sealed class AlteracionesDeMateralesDeCabelloGeneral : HolderDualDeAlteradores<AlteradorGenericoDirectoTripleConInicial, AlteradorGenericoDirectoSingleConInicial>, IHolderDeAlteradoresDeColorDeCabello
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
				public float maxBrightness = 80f;

				[Range(0f, 100f)]
				public float minAlpha;

				[Range(0f, 100f)]
				public float maxAlpha = 100f;
			}

			[Range(0f, 1f)]
			public float minLargoDeCerdas = 0.333f;

			public float minBrillo = 0.333f;

			public float maxBrillo = 1.5f;

			public RangosDecolor color = new RangosDecolor();
		}

		public bool usarColoreadorDeCabello = true;

		public Rangos rangos = new Rangos();

		private ControlladorDeCabelloGpu m_ControlladorDeCabelloGpu;

		private ModificadorDeFloat m_modificadorBrilloDeCabello;

		[NonSerialized]
		private AlteradorGenericoDirectoTripleConInicial alteradorDeColorDeCabello;

		protected override GlobalUpdater.UpdateType updateType => GlobalUpdater.UpdateType.lateUpdate1;

		protected override GlobalUpdater.UpdateType? updateTypeB => null;

		event Action IHolderDeAlteradoresDeColorDeCabello.onAlteradorDeColorChanged
		{
			add
			{
				m_onAlteradorDeColorChanged += value;
			}
			remove
			{
				m_onAlteradorDeColorChanged -= value;
			}
		}

		private event Action m_onAlteradorDeColorChanged;

		protected sealed override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_ControlladorDeCabelloGpu = this.GetComponentEnCharacter<ControlladorDeCabelloGpu>();
			if (m_ControlladorDeCabelloGpu == null)
			{
				throw new ArgumentNullException("m_ControlladorDeCabelloGpu", "m_ControlladorDeCabelloGpu null reference.");
			}
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			Singleton<ConfiguracionGeneralDeGamePlay>.instance.changed += Instance_changed;
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			m_modificadorBrilloDeCabello?.TryRemoverDeOwner();
			if (Singleton<ConfiguracionGeneralDeGamePlay>.IsInScene)
			{
				Singleton<ConfiguracionGeneralDeGamePlay>.instance.changed -= Instance_changed;
			}
		}

		private void Instance_changed(ConfiguracionGeneralDeGamePlay obj)
		{
			if (alteradorDeColorDeCabello != null)
			{
				alteradorDeColorDeCabello.flagForceUpdate = true;
			}
		}

		protected override void InstanciarAlteradores(List<AlteradorGenericoDirectoTripleConInicial> resultado)
		{
			if (usarColoreadorDeCabello)
			{
				alteradorDeColorDeCabello = new AlteradorGenericoDirectoTripleConInicial(DiccionarioDeNombresDeAlteradoresFemeninos.Coloreador_StyloDeCabello, this, delegate(float a, float b, float c)
				{
					Color input = Color.HSVToRGB(a, b, c);
					input = Singleton<ConfiguracionGeneralDeGamePlay>.instance.current.hairHueConstraint.Apply(input);
					Color.RGBToHSV(input, out a, out b, out c);
					m_ControlladorDeCabelloGpu.colorDeGpuHair.hue.baseSetter = a;
					m_ControlladorDeCabelloGpu.colorDeGpuHair.saturation.baseSetter = b;
					m_ControlladorDeCabelloGpu.colorDeGpuHair.value.baseSetter = c;
					m_ControlladorDeCabelloGpu.ActualizarColorDeCabello();
					m_ControlladorDeCabelloGpu.ReDibujar();
					this.m_onAlteradorDeColorChanged?.Invoke();
				}, GetterColor, rangos.color.minHue / 360f, rangos.color.maxHue / 360f, rangos.color.minSaturation / 100f, rangos.color.maxSaturation / 100f, rangos.color.minBrightness / 100f, rangos.color.maxBrightness / 100f);
				resultado.Add(alteradorDeColorDeCabello);
			}
		}

		protected override void InstanciarAlteradoresB(List<AlteradorGenericoDirectoSingleConInicial> resultado)
		{
			m_modificadorBrilloDeCabello = m_ControlladorDeCabelloGpu.brillo.ObtenerModificadorNotNull(this);
			AlteradorGenericoDirectoSingleConInicial alteradorGenericoDirectoSingleConInicial = new AlteradorGenericoDirectoSingleConInicial(DiccionarioDeNombresDeAlteradoresFemeninos.Encojedor_CerdasDeCabello, this, delegate(float a)
			{
				m_ControlladorDeCabelloGpu.largo.SetBase(a);
				m_ControlladorDeCabelloGpu.ActualizarLargoDeCabello();
				m_ControlladorDeCabelloGpu.ReDibujar();
			}, () => m_ControlladorDeCabelloGpu.largo.@base, rangos.minLargoDeCerdas, 1f);
			alteradorGenericoDirectoSingleConInicial.esSensible = true;
			resultado.Add(alteradorGenericoDirectoSingleConInicial);
			AlteradorGenericoDirectoSingleConInicial alteradorGenericoDirectoSingleConInicial2 = new AlteradorGenericoDirectoSingleConInicial(DiccionarioDeNombresDeAlteradoresFemeninos.Coloreador_BrilloDeCabello, this, delegate(float a)
			{
				m_modificadorBrilloDeCabello.valor.valor = a;
				m_ControlladorDeCabelloGpu.ActualizarBrilloDeCabello();
				m_ControlladorDeCabelloGpu.ReDibujar();
			}, () => m_modificadorBrilloDeCabello.valor.valor, rangos.minBrillo, rangos.maxBrillo);
			alteradorGenericoDirectoSingleConInicial2.esVolatil = true;
			resultado.Add(alteradorGenericoDirectoSingleConInicial2);
		}

		private void GetterColor(out float a, out float b, out float c)
		{
			a = m_ControlladorDeCabelloGpu.colorDeGpuHair.hue.@base;
			b = m_ControlladorDeCabelloGpu.colorDeGpuHair.saturation.@base;
			c = m_ControlladorDeCabelloGpu.colorDeGpuHair.value.@base;
		}

		void IHolderDeAlteradoresDeColorDeCabello.GetValoresDeAlteradorDeColorDeCabello(out float a, out float b, out float c)
		{
			if (alteradorDeColorDeCabello == null)
			{
				a = 0f;
				b = 0f;
				c = 0f;
			}
			else
			{
				a = alteradorDeColorDeCabello.a;
				b = alteradorDeColorDeCabello.b;
				c = alteradorDeColorDeCabello.c;
			}
		}
	}
}

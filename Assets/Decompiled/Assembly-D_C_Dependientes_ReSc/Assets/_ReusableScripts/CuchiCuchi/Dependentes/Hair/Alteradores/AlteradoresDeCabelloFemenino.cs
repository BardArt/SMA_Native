using System;
using System.Collections.Generic;
using Assets.TValle.BeachGirl.Alteradores;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Clases.Genericos;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Hair.Alteradores
{
	public class AlteradoresDeCabelloFemenino : HolderTrialDeAlteradores<AlteradorGenericoDeIndex, AlteradorGenericoDirectoSingleConInicial, AlteradorGenericoDirectoTripleConInicial>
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

			[Range(0f, 1f)]
			public float minLargoDeCerdas = 0.5f;

			public RangosDecolor color = new RangosDecolor();
		}

		public Rangos rangos = new Rangos();

		private ControlladorDeCabelloGpu m_ControlladorDeCabelloGpu;

		protected override GlobalUpdater.UpdateType updateType => GlobalUpdater.UpdateType.lateUpdate1;

		protected override GlobalUpdater.UpdateType? updateTypeC
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		protected override GlobalUpdater.UpdateType? updateTypeB
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		protected sealed override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_ControlladorDeCabelloGpu = this.GetComponentEnCharacter<ControlladorDeCabelloGpu>();
			if (m_ControlladorDeCabelloGpu == null)
			{
				throw new ArgumentNullException("m_ControlladorDeCabelloGpu", "m_ControlladorDeCabelloGpu null reference.");
			}
		}

		protected override void InstanciarAlteradores(List<AlteradorGenericoDeIndex> resultado)
		{
		}

		protected override void InstanciarAlteradoresB(List<AlteradorGenericoDirectoSingleConInicial> resultado)
		{
		}

		protected override void InstanciarAlteradoresC(List<AlteradorGenericoDirectoTripleConInicial> resultado)
		{
		}

		private void GetterColor(out float a, out float b, out float c)
		{
			a = m_ControlladorDeCabelloGpu.colorDeGpuHair.hue.@base;
			b = m_ControlladorDeCabelloGpu.colorDeGpuHair.saturation.@base;
			c = m_ControlladorDeCabelloGpu.colorDeGpuHair.value.@base;
		}
	}
}

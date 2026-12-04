using System;
using System.Collections.Generic;
using Assets.TValle.BeachGirl.Runtime.Semens;
using Assets.TValle.BeachGirl.Sexual;
using Assets._ReusableScripts.CuchiCuchi.Characters.Controladores.Holes;
using Assets._ReusableScripts.CuchiCuchi.Characters.Holes.Sonidos;
using Assets._ReusableScripts.CuchiCuchi.Characters.Skins.Semen.Abstracts;
using Assets._ReusableScripts.CuchiCuchi.Controllers;
using Assets._ReusableScripts.Sonidos;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Characters.Skins.Semen
{
	public sealed class SemenParaVag : SemenParaHole
	{
		private SonidosDeFemaleHoles m_SonidosDeFemaleHoles;

		private VagController m_holeController;

		private IHole m_hole;

		private IHole m_anushole;

		protected override int holeLayer => ConfiguracionGlobal.layersStatic.holePrimario;

		protected override int holeExtraLayer => ConfiguracionGlobal.layersStatic.holeExtras;

		protected override OrganHoleController holeController => m_holeController;

		protected override IHole hole => m_hole;

		protected override ParteDelCuerpoHumano parte => ParteDelCuerpoHumano.vag;

		protected override float velocityModPerStringEmition => 1f;

		protected override float maxParticlesMod => 0.2219778f;

		protected override ISonidosSegunInput sonidos => m_SonidosDeFemaleHoles.vagSemenOut;

		protected override void AwakeUnityEvent()
		{
			m_holeController = this.GetComponentEnRoot<VagController>();
			if (m_holeController == null)
			{
				throw new ArgumentNullException("m_holeController", "m_holeController null reference.");
			}
			m_hole = this.GetComponentEnRoot<IVagHole>();
			if (m_hole == null)
			{
				throw new ArgumentNullException("m_hole", "m_hole null reference.");
			}
			m_anushole = this.GetComponentEnRoot<IAnusHole>();
			if (m_anushole == null)
			{
				throw new ArgumentNullException("m_anushole", "m_hole null reference.");
			}
			m_SonidosDeFemaleHoles = this.GetComponentEnRoot<SonidosDeFemaleHoles>();
			if (m_SonidosDeFemaleHoles == null)
			{
				throw new ArgumentNullException("m_SonidosDeFemaleHoles", "m_vaghole null reference.");
			}
			config = new Config
			{
				frequenciaDeExpulsionSemen = 3f,
				frequenciaDeExpulsionWater = 1.5f,
				minfreqMod = 0.8f,
				maxStringCountMod = 1.25f,
				minVelMod = 1f,
				maxProbabilidadDeExpulsarPorSegundo = 0.1f,
				minProbabilidadDeExpulsarPorSegundo = 0.01f,
				reproducirSonidoCadaCantidadDeParticulasEmitidas = 10
			};
			base.AwakeUnityEvent();
		}

		protected override EmisorDeSemenChain.NextEmisionConfig GetSemenEmisionConfig()
		{
			EmisorDeSemenChain.NextEmisionConfig nextEmisionConfig = EmisorDeSemenChain.NextEmisionConfig.@default;
			nextEmisionConfig = EmisorDeSemenChain.NextEmisionConfig.@default;
			nextEmisionConfig.scale = 1.1f;
			nextEmisionConfig.minScale = 1f;
			nextEmisionConfig.maxScale = 0.5f;
			nextEmisionConfig.scaleOutPower = 3f;
			nextEmisionConfig.maxVelocity /= 50f;
			nextEmisionConfig.minVelocity /= 50f;
			nextEmisionConfig.maxWaitToBind = 0.05f;
			nextEmisionConfig.minWaitToBind = 0.5f;
			nextEmisionConfig.waitToBindOutPower = 0.3333f;
			nextEmisionConfig.scaleRandomization = 1f;
			nextEmisionConfig.velocityRandomization = 1f;
			nextEmisionConfig.velocityDirectionRandomization = 1f;
			nextEmisionConfig.waitToBindRandomization = 1f;
			nextEmisionConfig.velocityDirectionRandomizationMaxAngle = 5f;
			nextEmisionConfig.velocityDirectionRandomizationMinAngle = 0f;
			nextEmisionConfig.distanceToBreakMod = 0.9f;
			nextEmisionConfig.count = 30;
			nextEmisionConfig.corregiendTrayectoriaDragAdd = 10f;
			return nextEmisionConfig;
		}

		protected override EmisorDeSemenChain.NextEmisionConfig GetWaterEmisionConfig()
		{
			EmisorDeSemenChain.NextEmisionConfig nextEmisionConfig = EmisorDeSemenChain.NextEmisionConfig.@default;
			nextEmisionConfig = EmisorDeSemenChain.NextEmisionConfig.@default;
			nextEmisionConfig.scale = 1.5f;
			nextEmisionConfig.minScale = 0.75f;
			nextEmisionConfig.maxScale = 1f;
			nextEmisionConfig.scaleOutPower = 3f;
			nextEmisionConfig.maxVelocity /= 50f;
			nextEmisionConfig.minVelocity /= 50f;
			nextEmisionConfig.maxWaitToBind = 0.05f;
			nextEmisionConfig.minWaitToBind = 0.5f;
			nextEmisionConfig.waitToBindOutPower = 0.3333f;
			nextEmisionConfig.scaleRandomization = 0.1f;
			nextEmisionConfig.velocityRandomization = 0.1f;
			nextEmisionConfig.velocityDirectionRandomization = 0.1f;
			nextEmisionConfig.waitToBindRandomization = 1f;
			nextEmisionConfig.velocityDirectionRandomizationMaxAngle = 1f;
			nextEmisionConfig.velocityDirectionRandomizationMinAngle = 0f;
			nextEmisionConfig.distanceToBreakMod = 0.9f;
			nextEmisionConfig.count = 60;
			nextEmisionConfig.corregiendTrayectoriaDragAdd = 10f;
			return nextEmisionConfig;
		}

		protected override void LoadExtraCollidersToIgnore(List<Collider> extraColliders)
		{
			m_anushole.GetWallColliders(extraColliders);
		}

		protected override void GetInfluenciasDeEmicionParaTipo(TipoDeSemen tipo, out float llenadoInfluencia, out float desgasteInfluencia)
		{
			llenadoInfluencia = 1f;
			desgasteInfluencia = 1f;
		}

		protected override float AlterarSonidoInputParaTipo(TipoDeSemen tipo, float sonidoInput)
		{
			return sonidoInput;
		}
	}
}

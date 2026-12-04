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
	public sealed class SemenParaAnus : SemenParaHole
	{
		private SonidosDeFemaleHoles m_SonidosDeFemaleHoles;

		private AnusController m_holeController;

		private IHole m_hole;

		private IHole m_vaghole;

		protected override int holeLayer => ConfiguracionGlobal.layersStatic.holeSegundario;

		protected override int holeExtraLayer => ConfiguracionGlobal.layersStatic.holeExtras;

		protected override OrganHoleController holeController => m_holeController;

		protected override IHole hole => m_hole;

		protected override float velocityModPerStringEmition => 0.95f;

		protected override float maxParticlesMod => 1.998f;

		protected override ISonidosSegunInput sonidos => m_SonidosDeFemaleHoles.anusSemenOut;

		protected override ParteDelCuerpoHumano parte => ParteDelCuerpoHumano.ano;

		protected override void AwakeUnityEvent()
		{
			m_holeController = this.GetComponentEnRoot<AnusController>();
			if (m_holeController == null)
			{
				throw new ArgumentNullException("m_holeController", "m_holeController null reference.");
			}
			m_hole = this.GetComponentEnRoot<IAnusHole>();
			if (m_hole == null)
			{
				throw new ArgumentNullException("m_hole", "m_hole null reference.");
			}
			m_vaghole = this.GetComponentEnRoot<IVagHole>();
			if (m_vaghole == null)
			{
				throw new ArgumentNullException("m_vaghole", "m_vaghole null reference.");
			}
			m_SonidosDeFemaleHoles = this.GetComponentEnRoot<SonidosDeFemaleHoles>();
			if (m_SonidosDeFemaleHoles == null)
			{
				throw new ArgumentNullException("m_SonidosDeFemaleHoles", "m_vaghole null reference.");
			}
			config = new Config
			{
				frequenciaDeExpulsionSemen = 40f,
				frequenciaDeExpulsionWater = 5f,
				minfreqMod = 0.2f,
				maxStringCountMod = 1.25f,
				minVelMod = 0.2f,
				reproducirSonidoCadaCantidadDeParticulasEmitidas = 10,
				maxProbabilidadDeExpulsarPorSegundo = 0.05f,
				minProbabilidadDeExpulsarPorSegundo = 0.005f
			};
			base.AwakeUnityEvent();
		}

		protected override EmisorDeSemenChain.NextEmisionConfig GetSemenEmisionConfig()
		{
			EmisorDeSemenChain.NextEmisionConfig nextEmisionConfig = EmisorDeSemenChain.NextEmisionConfig.@default;
			nextEmisionConfig = EmisorDeSemenChain.NextEmisionConfig.@default;
			nextEmisionConfig.scale = 1.5f;
			nextEmisionConfig.scaleOutPower = 0.333f;
			nextEmisionConfig.maxVelocity *= 2f;
			nextEmisionConfig.minVelocity /= 2f;
			nextEmisionConfig.maxWaitToBind = 0.15f;
			nextEmisionConfig.minWaitToBind = 0.005f;
			nextEmisionConfig.waitToBindOutPower = 0.333f;
			nextEmisionConfig.scaleRandomization = 1f;
			nextEmisionConfig.velocityRandomization = 1f;
			nextEmisionConfig.velocityDirectionRandomization = 1f;
			nextEmisionConfig.waitToBindRandomization = 1f;
			nextEmisionConfig.velocityDirectionRandomizationMaxAngle = 60f;
			nextEmisionConfig.velocityDirectionRandomizationMinAngle = 0f;
			nextEmisionConfig.distanceToBreakMod = 0.666f;
			nextEmisionConfig.count = 60;
			nextEmisionConfig.corregiendTrayectoriaDragAdd = 10f;
			return nextEmisionConfig;
		}

		protected override EmisorDeSemenChain.NextEmisionConfig GetWaterEmisionConfig()
		{
			_ = EmisorDeSemenChain.NextEmisionConfig.@default;
			return m_emisorWater.next;
		}

		protected override void LoadExtraCollidersToIgnore(List<Collider> extraColliders)
		{
			m_vaghole.GetWallColliders(extraColliders);
		}

		protected override void GetInfluenciasDeEmicionParaTipo(TipoDeSemen tipo, out float llenadoInfluencia, out float desgasteInfluencia)
		{
			switch (tipo)
			{
			case TipoDeSemen.semen:
				llenadoInfluencia = 0.5f;
				desgasteInfluencia = 0.5f;
				break;
			case TipoDeSemen.water:
				llenadoInfluencia = 0.1f;
				desgasteInfluencia = 0.1f;
				break;
			default:
				throw new ArgumentOutOfRangeException(tipo.ToString());
			}
		}

		protected override float AlterarSonidoInputParaTipo(TipoDeSemen tipo, float sonidoInput)
		{
			sonidoInput = tipo switch
			{
				TipoDeSemen.semen => Mathf.Lerp(0f, 0.6666f, sonidoInput), 
				TipoDeSemen.water => Mathf.Lerp(0.66666f, 1f, sonidoInput), 
				_ => throw new ArgumentOutOfRangeException(tipo.ToString()), 
			};
			return sonidoInput;
		}
	}
}

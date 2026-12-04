using System;
using System.Collections;
using System.Collections.Generic;
using Assets.TValle.BeachGirl.Runtime.PhysicsScripts.Chains.CharacterScripts.Boquita;
using Assets._ReusableScripts.CuchiCuchi.Holes;
using Assets._ReusableScripts.CuchiCuchi.Holes.Controlladores;
using Assets._ReusableScripts.CuchiCuchi.PhysicsAndBonesScripts;
using Assets._ReusableScripts.CuchiCuchi.Skins.Holes;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Characters.Holes.Controllers
{
	public sealed class BocaHoleController : HoleController
	{
		private HolePointsDataCollector m_collector;

		private BoneStretchedChain m_hole;

		private Boca m_boca;

		private BocaFondoHitSkin m_fondo;

		private List<IBocaBlocker> m_blockers = new List<IBocaBlocker>();

		protected override MapaDeDesgasteDeHole mapaDeDesgasteSmall => null;

		protected override MapaDeDesgasteDeHole mapaDeDesgasteBig => null;

		protected override float anchuraNormalMinima => 0f;

		protected override float anchuraNormalMaxima => 0f;

		public override HolePointsDataCollector collector => m_collector;

		public override BoneStretchedChain hole => m_hole;

		public sealed override bool blockeado
		{
			get
			{
				if (m_blockers == null || m_blockers.Count == 0)
				{
					return false;
				}
				for (int i = 0; i < m_blockers.Count; i++)
				{
					if (m_blockers[i].blocked)
					{
						return true;
					}
				}
				return false;
			}
		}

		protected override void ResetUnityEvent()
		{
			base.ResetUnityEvent();
			config.defaultApertureMod = 1f;
			config.maxApertureMod = 1f;
			config.timeTryingToOpenHole = 0f;
			config.maxDamperModPorDesgaste = 10f;
			config.defaultDamperMod = 0.25f;
			config.minDamperModPorDesgaste = 0.1f;
		}

		protected override void AwakeUnityEvent()
		{
			FemaleChar componentInParent = GetComponentInParent<FemaleChar>();
			if (componentInParent == null)
			{
				throw new ArgumentNullException("femaleChar ", "femaleChar  null reference.");
			}
			m_boca = componentInParent.GetComponentInChildren<Boca>();
			if (m_boca == null)
			{
				throw new ArgumentNullException("m_boca", "m_boca null reference.");
			}
			m_collector = m_boca.hole.GetComponentNotNull<HolePointsDataCollector>();
			m_hole = m_boca.hole.GetComponent<BoneStretchedChain>();
			if (m_hole.isStared)
			{
				Debug.LogWarning("es mejor añadir los hard points de holes, antes q este este Start");
			}
			base.AwakeUnityEvent();
			SetYieldStart();
		}

		protected override IEnumerator YieldStartUnityEvent()
		{
			do
			{
				m_fondo = this.GetComponentEnRoot<BocaFondoHitSkin>();
				if (m_fondo == null)
				{
					yield return null;
				}
			}
			while (m_fondo == null);
			UpdateHoleBlocker();
		}

		public void UpdateHoleBlocker()
		{
			this.GetComponentsEnCharacter(ref m_blockers);
		}

		protected override void UpdateHarPoints()
		{
			GetDamperOnOnWeigthValues(out var minDamperOnWeigth, out var medDamperOnWeigth, out var maxDamperOnWeigth);
			float desgastePorSegundoMod = m_modificableDeHardPointsDesgastePorSegundo.ModificarValor(1f);
			HoleController.UpdateHardPoint("GARGANTA", m_hole, m_fondo, 2f, profundidadDesgaste.desgasteAI.total, desgastePorSegundoMod, minDamperOnWeigth, medDamperOnWeigth, maxDamperOnWeigth);
		}
	}
}

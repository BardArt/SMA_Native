using System;
using System.Collections;
using System.Collections.Generic;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.CuchiCuchi.PhysicsAndBonesScripts;
using Assets._ReusableScripts.CuchiCuchi.PhysicsAndBonesScripts.Anuss;
using Assets._ReusableScripts.CuchiCuchi.Skins.Holes;

namespace Assets._ReusableScripts.CuchiCuchi.Holes.Controlladores
{
	public sealed class AnusHoleController : HoleController
	{
		private HolePointsDataCollector m_collector;

		private BoneStretchedChain m_hole;

		private Anus m_Anus;

		private AnusFondoHitSkin m_fondo;

		private List<IAnusBlocker> m_blockers = new List<IAnusBlocker>();

		public override HolePointsDataCollector collector => m_collector;

		public override BoneStretchedChain hole => m_hole;

		protected override MapaDeDesgasteDeHole mapaDeDesgasteSmall => Singleton<MapasDeHuesos>.instance.otros.mapaDeDesgasteDeAnusHoleSmall;

		protected override MapaDeDesgasteDeHole mapaDeDesgasteBig => Singleton<MapasDeHuesos>.instance.otros.mapaDeDesgasteDeAnusHoleBig;

		protected override float anchuraNormalMinima => 0.035f;

		protected override float anchuraNormalMaxima => 0.045f;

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
			config.defaultApertureMod = 1.03f;
			config.maxApertureMod = 0.65f;
			config.timeTryingToOpenHole = 8f;
			config.maxDamperModPorDesgaste = 20f;
			config.defaultDamperMod = 4f;
			config.minDamperModPorDesgaste = 0.2f;
		}

		protected override void AwakeUnityEvent()
		{
			FemaleChar componentInParent = GetComponentInParent<FemaleChar>();
			if (componentInParent == null)
			{
				throw new ArgumentNullException("femaleChar ", "femaleChar  null reference.");
			}
			m_Anus = componentInParent.GetComponentInChildren<Anus>();
			if (m_Anus == null)
			{
				throw new ArgumentNullException("m_Anus", "m_Anus null reference.");
			}
			m_collector = m_Anus.hole.GetComponentNotNull<HolePointsDataCollector>();
			m_hole = m_Anus.hole.GetComponent<BoneStretchedChain>();
			base.AwakeUnityEvent();
			SetYieldStart();
		}

		protected override IEnumerator YieldStartUnityEvent()
		{
			do
			{
				m_fondo = this.GetComponentEnRoot<AnusFondoHitSkin>();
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
			HoleController.UpdateHardPoint("RECTUS", m_hole, m_fondo, 2f, profundidadDesgaste.desgasteAI.total, desgastePorSegundoMod, minDamperOnWeigth, medDamperOnWeigth, maxDamperOnWeigth);
			HoleController.UpdateHardPoint("INTESTINES", m_hole, m_fondo, 4f, profundidadDesgaste.desgasteAI.total, desgastePorSegundoMod, minDamperOnWeigth, medDamperOnWeigth, maxDamperOnWeigth);
		}
	}
}

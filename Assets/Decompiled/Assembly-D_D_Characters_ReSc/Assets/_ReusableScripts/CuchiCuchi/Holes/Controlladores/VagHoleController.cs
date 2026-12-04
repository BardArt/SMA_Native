using System;
using System.Collections;
using System.Collections.Generic;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.CuchiCuchi.PhysicsAndBonesScripts;
using Assets._ReusableScripts.CuchiCuchi.PhysicsAndBonesScripts.Vags;
using Assets._ReusableScripts.CuchiCuchi.Skins.Holes;

namespace Assets._ReusableScripts.CuchiCuchi.Holes.Controlladores
{
	public sealed class VagHoleController : HoleController
	{
		private HolePointsDataCollector m_collector;

		private BoneStretchedChain m_hole;

		private Vagi m_Vagi;

		private VagFondoHitSkin m_fondo;

		private List<IVagBlocker> m_blockers = new List<IVagBlocker>();

		public override HolePointsDataCollector collector => m_collector;

		public override BoneStretchedChain hole => m_hole;

		protected override MapaDeDesgasteDeHole mapaDeDesgasteSmall => Singleton<MapasDeHuesos>.instance.otros.mapaDeDesgasteDeVagHoleSmall;

		protected override MapaDeDesgasteDeHole mapaDeDesgasteBig => Singleton<MapasDeHuesos>.instance.otros.mapaDeDesgasteDeVagHoleBig;

		protected override float anchuraNormalMinima => 0.045f;

		protected override float anchuraNormalMaxima => 0.055f;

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
			config.defaultApertureMod = 1.04f;
			config.maxApertureMod = 0.15f;
			config.timeTryingToOpenHole = 3f;
		}

		protected override void AwakeUnityEvent()
		{
			FemaleChar componentInParent = GetComponentInParent<FemaleChar>();
			if (componentInParent == null)
			{
				throw new ArgumentNullException("femaleChar ", "femaleChar  null reference.");
			}
			m_Vagi = componentInParent.GetComponentInChildren<Vagi>();
			if (m_Vagi == null)
			{
				throw new ArgumentNullException("m_Vagi", "m_Vagi null reference.");
			}
			m_collector = m_Vagi.hole.GetComponentNotNull<HolePointsDataCollector>();
			m_hole = m_Vagi.hole.GetComponent<BoneStretchedChain>();
			base.AwakeUnityEvent();
			SetYieldStart();
		}

		protected override IEnumerator YieldStartUnityEvent()
		{
			do
			{
				m_fondo = this.GetComponentEnRoot<VagFondoHitSkin>();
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
			HoleController.UpdateHardPoint("CERVIX", m_hole, m_fondo, 25f, profundidadDesgaste.desgasteAI.total, desgastePorSegundoMod, minDamperOnWeigth, medDamperOnWeigth, maxDamperOnWeigth);
		}
	}
}

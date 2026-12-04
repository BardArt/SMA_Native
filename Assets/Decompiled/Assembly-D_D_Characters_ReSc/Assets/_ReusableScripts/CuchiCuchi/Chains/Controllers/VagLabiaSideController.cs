using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.CuchiCuchi.Holes;
using Assets._ReusableScripts.CuchiCuchi.PhysicsAndBonesScripts;
using Assets._ReusableScripts.CuchiCuchi.PhysicsAndBonesScripts.Vags;

namespace Assets._ReusableScripts.CuchiCuchi.Chains.Controllers
{
	public abstract class VagLabiaSideController : Linear7BoneChainController
	{
		private HolePointsDataCollector m_holeCollector;

		private ChainPointsDataCollector m_collector;

		private Linear7BoneChainBase m_chain;

		private Vagi m_Vagi;

		public override HolePointsDataCollector holeCollector => m_holeCollector;

		protected override MapaDeDesgasteDeLinear7Chain mapaDeDesgasteSmall => Singleton<MapasDeHuesos>.instance.otros.mapaDeDesgasteLabiaSmall;

		protected override MapaDeDesgasteDeLinear7Chain mapaDeDesgasteBig => Singleton<MapasDeHuesos>.instance.otros.mapaDeDesgasteLabiaBig;

		protected override float anchuraNormalMinima => 0.045f;

		protected override float anchuraNormalMaxima => 0.055f;

		public sealed override Linear7BoneChainBase chain => m_chain;

		public override ChainPointsDataCollector collector => m_collector;

		protected override float defaultApertureMod => 1.3f;

		protected override float maxApertureMod => 0.05f;

		public abstract Side side { get; }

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
			m_Vagi.stared += M_Vagi_stared;
			base.AwakeUnityEvent();
		}

		private void M_Vagi_stared(object obj)
		{
			m_chain = m_Vagi.labia.GetSide(side);
			if (m_chain == null)
			{
				throw new ArgumentNullException("m_chain", "m_chain null reference.");
			}
			m_holeCollector = m_Vagi.hole.GetComponentNotNull<HolePointsDataCollector>();
			m_collector = m_chain.gameObject.AddComponent<ChainPointsDataCollector>();
			m_collector.Init(m_chain, side);
		}
	}
}

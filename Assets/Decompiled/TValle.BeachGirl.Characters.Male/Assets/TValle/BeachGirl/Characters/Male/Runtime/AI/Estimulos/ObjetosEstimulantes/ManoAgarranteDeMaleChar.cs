using System;
using Assets._ReusableScripts.CuchiCuchi.AI.Estimulos.ObjetosEstimulantes;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Characters.Controlladores.Hands;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Characters.Male.Runtime.AI.Estimulos.ObjetosEstimulantes
{
	public class ManoAgarranteDeMaleChar : AgarranteObjeto, ISidedAgarranteObjeto
	{
		private HandPickController m_HandPickController;

		[SerializeField]
		[ReadOnlyUI]
		private Side m_side;

		public override bool agarrando => m_HandPickController.r.tomando;

		public override bool agarrandoPhysicsAndAgarrandoUserControl
		{
			get
			{
				if (m_HandPickController.r.w > 0.95f)
				{
					return agarrando;
				}
				return false;
			}
		}

		public override Vector3 currentAgarrandoPosicionCentral => m_HandPickController.r.currentWorldPresionPointCentral;

		public override Vector3 startAgarrandoPosicion => m_HandPickController.r.startWorldPresionPoint;

		public override Vector3 currentAgarrandoPosicionA => m_HandPickController.r.currentWorldPresionPointA;

		public override Vector3 currentAgarrandoPosicionB => m_HandPickController.r.currentWorldPresionPointB;

		public override Vector3 currentAgarrandoPosicionC => m_HandPickController.r.currentWorldPresionPointC;

		public override Vector3 currentAgarrandoPosicionD => m_HandPickController.r.currentWorldPresionPointD;

		public override ModificableDeBool puedeAgarrandoPhysicsAND => m_HandPickController.r.puedeTomarObjetoPhysicoAnd;

		public Side side => m_side;

		public override bool EstaAgarrando(bool incluirObjectoPhysico, bool incluirSosteniendo, float? userInputToForze)
		{
			if (incluirObjectoPhysico && m_HandPickController.r.tomandoObjetoPhysico)
			{
				return true;
			}
			if (incluirSosteniendo && base.sosteniendo)
			{
				return true;
			}
			if (userInputToForze.HasValue && m_HandPickController.r.w >= userInputToForze.Value)
			{
				return true;
			}
			return false;
		}

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_HandPickController = this.GetComponentEnRoot<HandPickController>();
			if (m_HandPickController == null)
			{
				throw new ArgumentNullException("m_HandPickController", "m_HandPickController null reference.");
			}
		}

		internal void SetSide(Side side)
		{
			m_side = side;
		}
	}
}

using System;
using System.Collections;
using Assets.TValle.BeachGirl;
using Assets._ReusableScripts.CuchiCuchi.Skins;
using Assets._ReusableScripts.Globales.Updater;
using Assets._ReusableScripts.PhysicsScripts;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers
{
	[Obsolete("re hacer despues")]
	public sealed class PelvisMovementLimitSegunHoleFondoDUMMY : CustomUpdatedMonobehaviourBase
	{
		public MovementLimitSegunHoleFondoBase.Config config = new MovementLimitSegunHoleFondoBase.Config();

		public MovementLimitSegunHoleFondoBase.ConfigInverted configInver = new MovementLimitSegunHoleFondoBase.ConfigInverted();

		public PelvisMovementLimitSegunHoleFondo.ConfigPelvis configPelvis = new PelvisMovementLimitSegunHoleFondo.ConfigPelvis();

		public bool flagAsMoving = true;

		public bool debugDraw;

		private Penis m_pene;

		private IHole m_hole;

		[ReadOnlyUI]
		[SerializeField]
		private HoleFondoHitSkin m_fondo;

		[ReadOnlyUI]
		[SerializeField]
		private HoleAnchuraHitSkin m_ancho;

		[ReadOnlyUI]
		[SerializeField]
		private HoleEntradaHitSkin m_entrada;

		[ReadOnlyUI]
		[SerializeField]
		private bool m_peneAdentro;

		[ReadOnlyUI]
		[SerializeField]
		private Vector3 m_forceAcumulada;

		[ReadOnlyUI]
		[SerializeField]
		private Vector3 m_deudaAcumulada;

		public override GlobalUpdater.UpdateType? updateEvent1 => GlobalUpdater.UpdateType.update3;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			SetYieldStart();
		}

		protected override IEnumerator YieldStartUnityEvent()
		{
			while (m_pene == null)
			{
				m_pene = this.GetComponentEnRoot<Penis>(includeInactive: true);
				yield return null;
			}
			m_pene.peneEnteredInHole += M_pene_peneEnteredInHole;
			m_pene.peneExitedInHole += M_pene_peneExitedInHole;
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			if ((bool)m_pene)
			{
				m_pene.peneEnteredInHole -= M_pene_peneEnteredInHole;
				m_pene.peneExitedInHole -= M_pene_peneExitedInHole;
			}
		}

		private void M_pene_peneEnteredInHole(IHole target, IPene sender)
		{
			if (m_peneAdentro)
			{
				Debug.LogError("Pene entro a dos holes o no se registro salida de hole, " + typeof(PelvisMovementLimitSegunHoleFondo).Name + " no es compatible.", this);
				M_pene_peneExitedInHole(m_hole, m_pene);
			}
			FemaleSkins femaleSkins = (target.owner as FemaleChar)?.femaleSkins;
			if (femaleSkins != null)
			{
				if (femaleSkins.hitSkins.fondoSkinDeHole.TryGetValue(target, out m_fondo))
				{
					m_peneAdentro = true;
					m_hole = target;
					((IColisionableContraColliders)m_fondo).collisionEnterBase += PelvisMovementLimitSegunHoleFondo_collision;
					((IColisionableContraColliders)m_fondo).collisionStayBase += PelvisMovementLimitSegunHoleFondo_collision;
				}
				if (femaleSkins.hitSkins.anchoSkinDeHole.TryGetValue(target, out m_ancho))
				{
					m_peneAdentro = true;
					m_hole = target;
					((IColisionableContraColliders)m_ancho).collisionEnterBase += PelvisMovementLimitSegunHoleAncho_collision;
					((IColisionableContraColliders)m_ancho).collisionStayBase += PelvisMovementLimitSegunHoleAncho_collision;
				}
				if (femaleSkins.hitSkins.entradaSkinDeHole.TryGetValue(target, out m_entrada))
				{
					m_peneAdentro = true;
					m_hole = target;
					((IColisionableContraColliders)m_entrada).collisionEnterBase += PelvisMovementLimitSegunHoleEntrada_collision;
					((IColisionableContraColliders)m_entrada).collisionStayBase += PelvisMovementLimitSegunHoleEntrada_collision;
				}
			}
		}

		private void M_pene_peneExitedInHole(IHole target, IPene sender)
		{
			if (m_fondo != null)
			{
				((IColisionableContraColliders)m_fondo).collisionEnterBase -= PelvisMovementLimitSegunHoleFondo_collision;
				((IColisionableContraColliders)m_fondo).collisionStayBase -= PelvisMovementLimitSegunHoleFondo_collision;
			}
			if (m_ancho != null)
			{
				((IColisionableContraColliders)m_ancho).collisionEnterBase -= PelvisMovementLimitSegunHoleAncho_collision;
				((IColisionableContraColliders)m_ancho).collisionStayBase -= PelvisMovementLimitSegunHoleAncho_collision;
			}
			if (m_entrada != null)
			{
				((IColisionableContraColliders)m_entrada).collisionEnterBase -= PelvisMovementLimitSegunHoleEntrada_collision;
				((IColisionableContraColliders)m_entrada).collisionStayBase -= PelvisMovementLimitSegunHoleEntrada_collision;
			}
			m_ancho = null;
			m_fondo = null;
			m_peneAdentro = false;
			m_hole = null;
		}

		private void PelvisMovementLimitSegunHoleFondo_collision(ColisionBasicaV2 obj)
		{
			if (base.enabled)
			{
				MovementLimitSegunHoleFondoBase.AcumularForce(ref m_forceAcumulada, obj, config.forceMod, config.onStillMod, flagAsMoving, 1f, ref m_deudaAcumulada, 1f);
			}
		}

		private void PelvisMovementLimitSegunHoleAncho_collision(ColisionBasicaV2 obj)
		{
			if (base.enabled)
			{
				MovementLimitSegunHoleFondoBase.AcumularForce(ref m_forceAcumulada, obj, config.forceMod, config.onStillMod, flagAsMoving, 0.333f, ref m_deudaAcumulada, 1f);
			}
		}

		private void PelvisMovementLimitSegunHoleEntrada_collision(ColisionBasicaV2 obj)
		{
			if (base.enabled)
			{
				MovementLimitSegunHoleFondoBase.AcumularForce(ref m_forceAcumulada, obj, configInver.forceModV2, config.onStillMod, flagAsMoving, 1f, ref m_deudaAcumulada, 1f);
			}
		}

		public override void OnUpdateEvent1()
		{
		}
	}
}

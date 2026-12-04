using System;
using System.Collections;
using Assets.TValle.BeachGirl;
using Assets.TValle.BeachGirl.Runtime.PhysicsScripts.Chains.CharacterScripts.Boquita;
using Assets._ReusableScripts.CuchiCuchi.PhysicsAndBonesScripts;
using Assets._ReusableScripts.CuchiCuchi.Skins;
using Assets._ReusableScripts.CuchiCuchi.Skins.Holes;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers.FrameCalculos.Modificadores
{
	public sealed class GeneradorDeIntervalosDePenetracionSegunPhyscis : CustomUpdatedMonobehaviourBase, IPhyscisIntervalosDeProfundidadMiddle, IPhyscisIntervalosDeProfundidadAbove
	{
		[SerializeField]
		private RangeValueV2 m_vagIntervalPlacer;

		[SerializeField]
		private RangeValueV2 m_anusIntervalPlacer;

		[SerializeField]
		private RangeValueV2 m_bocaIntervalPlacer;

		[SerializeField]
		private RangeValueV2 m_vagIntervalDolor;

		[SerializeField]
		private RangeValueV2 m_anusIntervalDolor;

		[SerializeField]
		private RangeValueV2 m_bocaIntervalDolor;

		[SerializeField]
		private RangeValueV2 m_vagInterval;

		[SerializeField]
		private RangeValueV2 m_anusInterval;

		[SerializeField]
		private RangeValueV2 m_bocaInterval;

		[SerializeField]
		private float m_vagPenetration;

		[SerializeField]
		private float m_anusPenetration;

		[SerializeField]
		private float m_bocaPenetration;

		private VagHole m_vag;

		private AnusHole m_anus;

		private BocaHole m_boca;

		private VagFondoHitSkin m_vagFondo;

		private AnusFondoHitSkin m_anusFondo;

		private BocaFondoHitSkin m_bocaFondo;

		private IFemaleSkins m_skins;

		public override GlobalUpdater.UpdateType? updateEvent1 => GlobalUpdater.UpdateType.update3;

		RangeValueV2 IPhyscisIntervalosDeProfundidadMiddle.vagUnLimited => m_vagInterval;

		RangeValueV2 IPhyscisIntervalosDeProfundidadMiddle.anusUnLimited => m_anusInterval;

		RangeValueV2 IPhyscisIntervalosDeProfundidadMiddle.facialUnLimited => m_bocaInterval;

		RangeValueV2 IPhyscisIntervalosDeProfundidadAbove.vagUnLimited => m_vagInterval;

		RangeValueV2 IPhyscisIntervalosDeProfundidadAbove.anusUnLimited => m_anusInterval;

		RangeValueV2 IPhyscisIntervalosDeProfundidadAbove.facialUnLimited => m_bocaInterval;

		RangeValueV2 IPhyscisIntervalosDeProfundidadMiddle.vag => m_vagIntervalPlacer;

		RangeValueV2 IPhyscisIntervalosDeProfundidadMiddle.anus => m_anusIntervalPlacer;

		RangeValueV2 IPhyscisIntervalosDeProfundidadMiddle.facial => m_bocaIntervalPlacer;

		RangeValueV2 IPhyscisIntervalosDeProfundidadAbove.vag => m_vagIntervalDolor;

		RangeValueV2 IPhyscisIntervalosDeProfundidadAbove.anus => m_anusIntervalDolor;

		RangeValueV2 IPhyscisIntervalosDeProfundidadAbove.facial => m_bocaIntervalDolor;

		float IPhyscisIntervalosDeProfundidadAbove.vagWeight => m_vagPenetration;

		float IPhyscisIntervalosDeProfundidadAbove.anusWeight => m_anusPenetration;

		float IPhyscisIntervalosDeProfundidadAbove.facialWeight => m_bocaPenetration;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_skins = this.GetComponentEnRoot<IFemaleSkins>();
			m_vag = this.GetComponentEnRoot<VagHole>();
			m_anus = this.GetComponentEnRoot<AnusHole>();
			m_boca = this.GetComponentEnRoot<BocaHole>();
			if (m_skins == null)
			{
				throw new ArgumentNullException("m_skins", "m_skins null reference.");
			}
			if (m_boca == null)
			{
				throw new ArgumentNullException("m_boca", "m_boca null reference.");
			}
			if (m_anus == null)
			{
				throw new ArgumentNullException("m_anus", "m_anus null reference.");
			}
			if (m_vag == null)
			{
				throw new ArgumentNullException("m_vag", "m_vag null reference.");
			}
			SetYieldStart();
		}

		protected override IEnumerator YieldStartUnityEvent()
		{
			if (!m_skins.usesHitSkins || !m_skins.enableHitSkins)
			{
				yield break;
			}
			do
			{
				m_vagFondo = this.GetComponentEnRoot<VagFondoHitSkin>();
				if (m_vagFondo == null)
				{
					yield return null;
				}
			}
			while (m_vagFondo == null);
			do
			{
				m_anusFondo = this.GetComponentEnRoot<AnusFondoHitSkin>();
				if (m_anusFondo == null)
				{
					yield return null;
				}
			}
			while (m_anusFondo == null);
			do
			{
				m_bocaFondo = this.GetComponentEnRoot<BocaFondoHitSkin>();
				if (m_bocaFondo == null)
				{
					yield return null;
				}
			}
			while (m_bocaFondo == null);
		}

		public override void OnUpdateEvent1()
		{
			m_vagInterval = Update(m_vag);
			m_anusInterval = Update(m_anus);
			m_bocaInterval = Update(m_boca);
			m_vagIntervalPlacer = UpdateMiddle(m_vag, FemalePenetracionTipo.vag);
			m_anusIntervalPlacer = UpdateMiddle(m_anus, FemalePenetracionTipo.anus);
			m_bocaIntervalPlacer = UpdateMiddle(m_boca, FemalePenetracionTipo.facial);
			m_vagIntervalDolor = UpdateAbove(m_vag, m_vagIntervalPlacer);
			m_anusIntervalDolor = UpdateAbove(m_anus, m_anusIntervalPlacer);
			m_bocaIntervalDolor = UpdateAbove(m_boca, m_bocaIntervalPlacer);
			m_vagPenetration = ((!m_skins.usesHitSkins || !m_skins.enableHitSkins) ? 1f : UpdateWeight(m_vagFondo));
			m_anusPenetration = ((!m_skins.usesHitSkins || !m_skins.enableHitSkins) ? 1f : UpdateWeight(m_anusFondo));
			m_bocaPenetration = ((!m_skins.usesHitSkins || !m_skins.enableHitSkins) ? 1f : UpdateWeight(m_bocaFondo));
		}

		private static RangeValueV2 Update(BoneStretchedChain hole)
		{
			return new RangeValueV2(0f, hole.maxProfundidadPhysicsLocal);
		}

		private static RangeValueV2 UpdateMiddle(BoneStretchedChain hole, FemalePenetracionTipo tipoHole)
		{
			float maxProfundidadPhysicsLocal = hole.maxProfundidadPhysicsLocal;
			maxProfundidadPhysicsLocal *= 0.8f;
			float num = maxProfundidadPhysicsLocal;
			for (int num2 = hole.hardPointsList.Count - 1; num2 >= 0; num2--)
			{
				HoleVirtualHardPoint holeVirtualHardPoint = hole.hardPointsList[num2];
				num = Mathf.Lerp(holeVirtualHardPoint.GetProfundidadLocalFromInternals() - holeVirtualHardPoint.GetLocalRadiusFromInternals(), num, holeVirtualHardPoint.desgaste.InPow(2f));
			}
			float value = num * GetMinMod(tipoHole);
			return new RangeValueV2(max: Mathf.Clamp(num, 0f, maxProfundidadPhysicsLocal), min: Mathf.Clamp(value, 0f, maxProfundidadPhysicsLocal));
		}

		private static float GetMinMod(FemalePenetracionTipo tipoHole)
		{
			return tipoHole switch
			{
				FemalePenetracionTipo.anus => 0.3f, 
				FemalePenetracionTipo.vag => 0.2f, 
				FemalePenetracionTipo.facial => 0.1f, 
				_ => throw new ArgumentOutOfRangeException(tipoHole.ToString()), 
			};
		}

		private static RangeValueV2 UpdateAbove(BoneStretchedChain hole, RangeValueV2 Middle)
		{
			float maxProfundidadPhysicsLocal = hole.maxProfundidadPhysicsLocal;
			return new RangeValueV2(Middle.max * 0.99f, maxProfundidadPhysicsLocal);
		}

		private static float UpdateWeight(HoleFondoHitSkin fondo)
		{
			float num = 1f;
			float num2 = 1f;
			for (int i = 0; i < fondo.checksDeCollisiones.Count; i++)
			{
				if (num2 <= 0f)
				{
					break;
				}
				HoleFondoHitSkin.Check check = fondo.checksDeCollisiones[i];
				float lastPenetrationWeightSpacial = check.lastPenetrationWeightSpacial;
				if (!(lastPenetrationWeightSpacial < 0.6666f))
				{
					float num3 = 1f - Mathf.InverseLerp(0.6666f, 1f, lastPenetrationWeightSpacial);
					if (check.id == "MainFondo")
					{
						num2 *= num3;
						continue;
					}
					HoleVirtualHardPoint holeVirtualHardPoint = fondo.hole.hardPoints[check.id];
					float t = holeVirtualHardPoint.desgaste.OutPow(2f);
					num3 = Mathf.Lerp(num3, 1f, t);
					num2 *= num3;
					num *= Mathf.Lerp(holeVirtualHardPoint.aiWeight, 1f, t);
				}
			}
			return (1f - Mathf.Clamp01(num2)) * num;
		}

		private void OnDrawGizmosSelected()
		{
			if (Application.isPlaying && base.isStared)
			{
				Gizmos.color = Color.gray;
				Gizmos.DrawRay(m_vag.centroDePuntos.position, -m_vag.worldOutHoleDirection * m_vagIntervalPlacer.min * m_vag.worldScaleReal);
				Gizmos.DrawRay(m_anus.centroDePuntos.position, -m_anus.worldOutHoleDirection * m_anusIntervalPlacer.min * m_vag.worldScaleReal);
				Gizmos.DrawRay(m_boca.centroDePuntos.position, -m_boca.worldOutHoleDirection * m_bocaIntervalPlacer.min * m_vag.worldScaleReal);
				Gizmos.color = Color.green;
				Gizmos.DrawRay(m_vag.centroDePuntos.position + -m_vag.worldOutHoleDirection * m_vagIntervalPlacer.min * m_vag.worldScaleReal, -m_vag.worldOutHoleDirection * m_vagIntervalPlacer.max * m_vag.worldScaleReal);
				Gizmos.DrawRay(m_anus.centroDePuntos.position + -m_anus.worldOutHoleDirection * m_anusIntervalPlacer.min * m_vag.worldScaleReal, -m_anus.worldOutHoleDirection * m_anusIntervalPlacer.max * m_vag.worldScaleReal);
				Gizmos.DrawRay(m_boca.centroDePuntos.position + -m_boca.worldOutHoleDirection * m_bocaIntervalPlacer.min * m_vag.worldScaleReal, -m_boca.worldOutHoleDirection * m_bocaIntervalPlacer.max * m_vag.worldScaleReal);
				Gizmos.color = Color.red;
				Gizmos.DrawRay(m_vag.centroDePuntos.position + -m_vag.worldOutHoleDirection * m_vagIntervalDolor.min * m_vag.worldScaleReal, -m_vag.worldOutHoleDirection * m_vagIntervalDolor.max * m_vag.worldScaleReal);
				Gizmos.DrawRay(m_anus.centroDePuntos.position + -m_anus.worldOutHoleDirection * m_anusIntervalDolor.min * m_vag.worldScaleReal, -m_anus.worldOutHoleDirection * m_anusIntervalDolor.max * m_vag.worldScaleReal);
				Gizmos.DrawRay(m_boca.centroDePuntos.position + -m_boca.worldOutHoleDirection * m_bocaIntervalDolor.min * m_vag.worldScaleReal, -m_boca.worldOutHoleDirection * m_bocaIntervalDolor.max * m_vag.worldScaleReal);
			}
		}
	}
}

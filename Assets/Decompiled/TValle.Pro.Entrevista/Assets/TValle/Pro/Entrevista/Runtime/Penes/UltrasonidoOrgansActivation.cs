using System;
using System.Collections;
using Assets.TValle.BeachGirl.Runtime.Characteres;
using Assets._ReusableScripts;
using Assets._ReusableScripts.CuchiCuchi;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones;
using Assets._ReusableScripts.CuchiCuchi.Chars;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Props;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Skins;
using Assets._ReusableScripts.CuchiCuchi.Skins;
using Assets._ReusableScripts.Globales.Updater;
using TValleCustomClases;
using UnityEngine;

namespace Assets.TValle.Pro.Entrevista.Runtime.Penes
{
	public class UltrasonidoOrgansActivation : AplicableBehaviour
	{
		private GrabbableProp m_self;

		[SerializeField]
		private SkinnedMeshRenderer m_organsSkin;

		private GenericShapeKeyCopier m_shapeCopier;

		private ShapeKey m_hearthBeat;

		private ICharacterRespirador m_respirador;

		private PlacerBase m_placer;

		private ArmatureSkins m_targetSkins;

		private InternalOrgansSkin m_skin;

		private float m_currentHearRate = 1f;

		private float m_currentHearVal;

		private float m_currentHearValTarget = float.MaxValue;

		private float m_currentSpeedMod = 1f;

		private CoolDown m_heartRest = new CoolDown();

		public override GlobalUpdater.UpdateType? updateEvent1 => GlobalUpdater.UpdateType.update1;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_self = GetComponent<GrabbableProp>();
			if (m_self == null)
			{
				throw new ArgumentNullException("m_self", "m_self null reference.");
			}
			if (m_organsSkin == null)
			{
				throw new ArgumentNullException("m_organsSkin", "m_organsSkin null reference.");
			}
			m_hearthBeat = new ShapeKey("BODY_HearthBitA");
			SetYieldStart();
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			m_self.onStadoChanged += M_self_onStadoChanged;
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			if (m_self != null)
			{
				m_self.onStadoChanged -= M_self_onStadoChanged;
			}
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			if (m_targetSkins != null)
			{
				m_targetSkins.RemoveSkin(m_skin, m_skin?.skinnedMeshRenderer != null, unparent: false);
			}
		}

		protected override IEnumerator YieldStartUnityEvent()
		{
			Character target;
			do
			{
				target = CurrentMainCharacter<CurrentTargetChar, TargetChar>.current.character;
				if (target == null)
				{
					yield return null;
				}
			}
			while (target == null);
			m_targetSkins = null;
			do
			{
				if (m_targetSkins == null)
				{
					m_targetSkins = target.GetComponentEnRoot<ArmatureSkins>();
				}
				if (m_targetSkins == null || !m_targetSkins.isStared)
				{
					yield return null;
				}
			}
			while (m_targetSkins == null);
			m_respirador = m_targetSkins.GetComponentEnRoot<ICharacterRespirador>(includeInactive: true);
			m_placer = m_targetSkins.GetComponentEnRoot<PlacerBase>(includeInactive: true);
			if (m_respirador == null)
			{
				Debug.LogError("no se encontro respirador");
			}
			if (m_placer == null)
			{
				Debug.LogError("no se encontro placer");
			}
			int layer = m_organsSkin.gameObject.layer;
			m_skin = m_targetSkins.AddSkin<InternalOrgansSkin, InternalOrgansSkin>(m_organsSkin.transform, cloneMaterials: false, changeTransform: false);
			m_organsSkin.gameObject.layer = layer;
			m_shapeCopier = GenericShapeKeyCopier.Add(m_organsSkin, m_targetSkins.mainSkin.skinnedMeshRenderer);
			m_shapeCopier.enabled = false;
			m_organsSkin.enabled = false;
		}

		private void M_self_onStadoChanged(GrabbablePropEstado current, GrabbablePropEstado last, GrabbableProp sender)
		{
			if (base.isStared)
			{
				switch (current)
				{
				case GrabbablePropEstado.None:
				case GrabbablePropEstado.NotGrabbed:
					m_shapeCopier.enabled = false;
					m_organsSkin.enabled = false;
					break;
				case GrabbablePropEstado.Grabbed:
				case GrabbablePropEstado.NotGrabbedButActivated:
					m_shapeCopier.enabled = true;
					m_organsSkin.enabled = true;
					break;
				default:
					throw new ArgumentOutOfRangeException(current.ToString());
				}
			}
		}

		public override void OnUpdateEvent1()
		{
			GrabbablePropEstado estado = m_self.estado;
			if ((uint)(estado - 2) <= 1u)
			{
				float a = Mathf.Lerp(200f, 60f, m_respirador.saturacionDeOxigenoWeigth);
				float b = Mathf.Lerp(60f, 160f, m_placer.value.mod.InPow(3f));
				float num = Mathf.Max(a, b);
				float num2 = 30f;
				if (num > m_currentHearRate)
				{
					num2 = 60f;
				}
				else if (num < m_currentHearRate)
				{
					num2 = 5f;
				}
				m_currentHearRate = Mathf.MoveTowards(m_currentHearRate, num, Time.deltaTime * num2);
				float num3 = m_currentHearRate / 60f;
				float t = Mathf.InverseLerp(200f, 60f, m_currentHearRate).InPow(3f);
				float num4 = Mathf.Lerp(1f, 5f, t);
				num4 *= Mathf.Lerp(1f, 1.25f, t);
				if (m_currentHearVal > 66f)
				{
					m_currentSpeedMod = num4 * 0.9f;
					m_currentHearValTarget = float.MinValue;
					m_currentHearVal = 66f;
				}
				if (m_currentHearVal < -66f)
				{
					m_heartRest.ApplyNext(1f / num3 * (1f - 1f / num4));
					m_currentSpeedMod = num4 * 1.1f;
					m_currentHearValTarget = float.MaxValue;
					m_currentHearVal = -66f;
				}
				if (!m_heartRest.isOn)
				{
					m_currentHearVal = Mathf.MoveTowards(m_currentHearVal, m_currentHearValTarget, num3 * Time.deltaTime * 66f * 4f * m_currentSpeedMod);
					if (m_organsSkin != null)
					{
						m_hearthBeat.SetValor(m_organsSkin, m_currentHearVal);
					}
				}
			}
			else
			{
				m_currentSpeedMod = 1f;
				m_currentHearRate = 60f;
				m_currentHearValTarget = float.MaxValue;
				m_currentHearVal = 0f;
				m_heartRest.Reset();
			}
		}
	}
}

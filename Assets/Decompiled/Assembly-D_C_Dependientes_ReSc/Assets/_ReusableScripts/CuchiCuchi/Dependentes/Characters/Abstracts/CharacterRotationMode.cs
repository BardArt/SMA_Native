using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using RootMotion.FinalIK;
using TValleCustomClases;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Characters.Abstracts
{
	[RequireComponent(typeof(Character))]
	public abstract class CharacterRotationMode : CustomUpdatedMonobehaviourBase
	{
		public enum Modo
		{
			bodyRotation,
			headRotation
		}

		public bool flagUpdateModo;

		public Modo modo;

		private Modo? m_lastModo;

		private LookAtIK m_LookAtIk;

		protected Character m_Character;

		private CoolDown m_forzarBodyRotCoolDown = new CoolDown();

		public Character character => m_Character;

		public sealed override int updateEvent1Index => 0;

		public sealed override int updateEvent2Index => 75;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_LookAtIk = base.transform.CreateChild("RotationModeLookAtIK").gameObject.AddComponent<LookAtIK>();
			m_Character = GetComponent<Character>();
			Animator bodyAnimator = m_Character.bodyAnimator;
			Transform boneTransform = bodyAnimator.GetBoneTransform(HumanBodyBones.Head);
			Transform boneTransform2 = bodyAnimator.GetBoneTransform(HumanBodyBones.Neck);
			m_LookAtIk.solver.SetChain(new Transform[1] { boneTransform2 }, boneTransform, null, bodyAnimator.transform);
			m_LookAtIk.enabled = false;
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			m_Character.teleported += M_Character_positionChanged;
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			if ((bool)m_Character)
			{
				m_Character.teleported -= M_Character_positionChanged;
			}
		}

		private void M_Character_positionChanged(Vector3 position, Quaternion rotation)
		{
			OnCharacterPositionChanged(position, rotation);
		}

		protected abstract void OnCharacterPositionChanged(Vector3 position, Quaternion rotation);

		public void ForzarBodyRotationPor(float time)
		{
			m_forzarBodyRotCoolDown.ApplyNext(time);
		}

		public sealed override void OnUpdateEvent1()
		{
			if (m_forzarBodyRotCoolDown.isOn)
			{
				modo = Modo.bodyRotation;
			}
			m_LookAtIk.enabled = false;
			m_LookAtIk.solver.FixTransforms();
			CheckingMode();
			if (m_lastModo != modo || flagUpdateModo)
			{
				flagUpdateModo = false;
				OnModoChanged();
				m_lastModo = modo;
			}
		}

		public sealed override void OnUpdateEvent2()
		{
			CurrentMainChar.ICamera camara = Singleton<CurrentMainChar>.instance.camara;
			float target = ((camara != null) ? 1f : 0f);
			m_LookAtIk.solver.IKPositionWeight = Mathf.MoveTowards(m_LookAtIk.solver.IKPositionWeight, target, Time.deltaTime * 3f);
			if (camara != null)
			{
				try
				{
					m_LookAtIk.solver.IKPosition = camara.cameraTransform.position + camara.cameraTransform.forward;
				}
				catch (Exception ex)
				{
					throw ex;
				}
			}
			m_LookAtIk.solver.Update();
		}

		protected abstract void CheckingMode();

		protected abstract void OnModoChanged();
	}
}

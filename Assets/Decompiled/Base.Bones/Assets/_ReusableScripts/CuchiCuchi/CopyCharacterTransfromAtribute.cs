using System;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi
{
	public sealed class CopyCharacterTransfromAtribute : CustomUpdatedMonobehaviourBase
	{
		public enum ToCopyFrom
		{
			character,
			humanBodyBones,
			transform
		}

		[Serializable]
		public class AutoInitConfig
		{
			public ToCopyFrom autoInitToCopyFrom;

			[Header("si se selecciona: humanBodyBones")]
			public HumanBodyBones targetHumanBodyBone;

			[Header("si se selecciona: transform")]
			public Transform targetTransform;
		}

		public GlobalUpdater.UpdateType updateEvent;

		public bool copyPosition;

		public bool copyRotation;

		public bool copyScale;

		public bool copyOnEnable;

		public bool autoInit;

		public AutoInitConfig autoInitConfig;

		[NonSerialized]
		private ToCopyFrom m_ToCopyFrom;

		private ICharacter m_Character;

		private Transform m_target;

		public override int updateEvent1Index => (int)updateEvent;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			SetInicializable();
			SetManualStart();
			if (autoInit)
			{
				switch (autoInitConfig.autoInitToCopyFrom)
				{
				case ToCopyFrom.character:
					Init();
					break;
				case ToCopyFrom.humanBodyBones:
					Init(autoInitConfig.targetHumanBodyBone);
					break;
				case ToCopyFrom.transform:
					Init(autoInitConfig.targetTransform);
					break;
				default:
					throw new ArgumentOutOfRangeException(autoInitConfig.autoInitToCopyFrom.ToString());
				}
			}
		}

		public void Init(HumanBodyBones animatorBone)
		{
			m_Character = GetComponentInParent<ICharacter>();
			if (m_Character == null)
			{
				throw new ArgumentNullException("m_Character", "m_Character null reference.");
			}
			Transform boneTransform = m_Character.bodyAnimator.GetBoneTransform(animatorBone);
			Init(boneTransform);
		}

		public void Init(Transform target)
		{
			if (target == null)
			{
				throw new ArgumentNullException("target", "target null reference.");
			}
			m_ToCopyFrom = ToCopyFrom.transform;
			m_target = target;
			Initialize();
			ManualStart();
		}

		public void Init()
		{
			m_Character = GetComponentInParent<ICharacter>();
			if (m_Character == null)
			{
				throw new ArgumentNullException("m_Character", "m_Character null reference.");
			}
			m_ToCopyFrom = ToCopyFrom.character;
			Initialize();
			ManualStart();
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			if (copyOnEnable && base.isStared)
			{
				OnUpdateEvent1();
			}
		}

		public override void OnUpdateEvent1()
		{
			if (!copyPosition && !copyRotation && !copyScale)
			{
				if (Debug.isDebugBuild || Application.isEditor)
				{
					Debug.LogWarning("CopyCharacterTransfromAtribute no esta haciendo nada: " + base.name, this);
				}
				return;
			}
			float num = base.transform.parent.lossyScale.Escala();
			switch (m_ToCopyFrom)
			{
			case ToCopyFrom.character:
				if (copyPosition && copyRotation)
				{
					base.transform.SetPositionAndRotation(m_Character.posicion, m_Character.rotacion);
				}
				else
				{
					if (copyPosition)
					{
						base.transform.position = m_Character.posicion;
					}
					if (copyRotation)
					{
						base.transform.rotation = m_Character.rotacion;
					}
				}
				if (copyScale)
				{
					float num3 = m_Character.escala / num;
					float v2 = base.transform.localScale.Escala();
					if (!ExtendedMonoBehaviour.AlmostEqual(num3, v2))
					{
						base.transform.localScale = Vector3.one * num3;
					}
				}
				break;
			case ToCopyFrom.transform:
				if (copyPosition && copyRotation)
				{
					base.transform.SetPositionAndRotation(m_target.position, m_target.rotation);
				}
				else
				{
					if (copyPosition)
					{
						base.transform.position = m_target.position;
					}
					if (copyRotation)
					{
						base.transform.rotation = m_target.rotation;
					}
				}
				if (copyScale)
				{
					float num2 = m_target.lossyScale.Escala() / num;
					float v = base.transform.localScale.Escala();
					if (!ExtendedMonoBehaviour.AlmostEqual(num2, v))
					{
						base.transform.localScale = Vector3.one * num2;
					}
				}
				break;
			default:
				throw new ArgumentOutOfRangeException(m_ToCopyFrom.ToString());
			}
		}
	}
}

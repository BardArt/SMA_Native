using System;
using UnityEngine;

namespace Assets._ReusableScripts.Miscellaneous
{
	public abstract class BaseTrasnFormCopiador : AplicableBehaviour
	{
		public bool autoInit;

		public bool debugDrawDisplacement;

		public bool DontFollowIfEquals;

		[SerializeField]
		private Transform m_self;

		[SerializeField]
		private Transform m_target;

		[SerializeField]
		private bool m_usaRotationOffset;

		[SerializeField]
		private Vector3 m_rotationOffset;

		[SerializeField]
		private bool m_usaPositionOffset;

		[SerializeField]
		private Vector3 m_positionOffset;

		[SerializeField]
		private bool m_usaScaleMod;

		[SerializeField]
		private Vector3 m_scaleMod = Vector3.one;

		public bool forceZeroScale;

		[SerializeField]
		protected bool m_followScale;

		[SerializeField]
		protected bool m_followLossyScale;

		private Vector3 m_defLocalPosition;

		private Quaternion m_defLocalRotation;

		private Vector3 m_defLocalScale;

		public Transform target => m_target;

		public bool usaRotationOffset => m_usaRotationOffset;

		public bool usaPositionOffset => m_usaPositionOffset;

		public bool usaScaleMod => m_usaScaleMod;

		public Vector3 scaleMod
		{
			get
			{
				return m_scaleMod;
			}
			set
			{
				m_scaleMod = value;
			}
		}

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			if (!autoInit)
			{
				SetManualStart();
				if (!base.initPendiente)
				{
					SetInicializable();
				}
			}
		}

		protected void Init(Transform self, Transform target)
		{
			if (target == null)
			{
				throw new ArgumentNullException("target", "target null reference.");
			}
			if (self == null)
			{
				throw new ArgumentNullException("self", "self null reference.");
			}
			m_target = target;
			m_self = self;
			m_defLocalPosition = self.localPosition;
			m_defLocalRotation = self.localRotation;
			m_defLocalScale = self.localScale;
			Initialize();
			ManualStart();
		}

		public void ResetPose()
		{
			m_self.localPosition = m_defLocalPosition;
			m_self.localRotation = m_defLocalRotation;
			m_self.localScale = m_defLocalScale;
		}

		public void InverseFollow()
		{
			m_target.position = m_self.position;
			m_target.rotation = m_self.rotation;
		}

		public void Init(bool copyScale, Transform self, Transform target, Vector3? rotationOffset = null, Vector3? positionOffset = null, Vector3? scaleMod = null)
		{
			m_followScale = copyScale;
			m_usaRotationOffset = rotationOffset.HasValue;
			if (m_usaRotationOffset)
			{
				m_rotationOffset = rotationOffset.Value;
			}
			m_usaPositionOffset = positionOffset.HasValue;
			if (m_usaPositionOffset)
			{
				m_positionOffset = positionOffset.Value;
			}
			m_usaScaleMod = scaleMod.HasValue;
			if (m_usaScaleMod)
			{
				if (scaleMod.Value == Vector3.zero)
				{
					Debug.LogException(new InvalidOperationException());
					m_scaleMod = Vector3.one;
				}
				else
				{
					m_scaleMod = scaleMod.Value;
				}
			}
			Init(self, target);
		}

		protected sealed override CustomMonobehaviourBotonConfig Boton2()
		{
			if (base.initPendiente)
			{
				return new CustomMonobehaviourBotonConfig
				{
					activado = true,
					editorTimeVisible = !soloEnRunTime,
					text = "Init"
				};
			}
			return null;
		}

		protected sealed override void OnAplicar2()
		{
			base.OnAplicar2();
			Init(base.transform, m_target);
		}

		public void Follow()
		{
			if (m_target == null || m_self == null)
			{
				return;
			}
			_ = debugDrawDisplacement;
			if (DontFollowIfEquals)
			{
				if (!m_usaPositionOffset)
				{
					if (m_self.position != m_target.position)
					{
						m_self.position = m_target.position;
					}
				}
				else
				{
					Vector3 vector = m_target.TransformPoint(m_positionOffset);
					if (m_self.position != vector)
					{
						m_self.position = vector;
					}
				}
				if (!m_usaRotationOffset)
				{
					if (m_self.rotation != m_target.rotation)
					{
						m_self.rotation = m_target.rotation;
					}
				}
				else
				{
					Quaternion quaternion = m_target.rotation * Quaternion.Euler(m_rotationOffset);
					if (m_self.rotation != quaternion)
					{
						m_self.rotation = quaternion;
					}
				}
				if (m_followScale && m_self.localScale != m_target.localScale)
				{
					m_self.localScale = m_target.localScale;
				}
				if (m_followLossyScale)
				{
					Vector3 lossyScale = m_self.lossyScale;
					Vector3 lossyScale2 = m_target.lossyScale;
					if (lossyScale != lossyScale2)
					{
						Transform parent = m_self.parent;
						if (parent != null)
						{
							float num = parent.lossyScale.Escala();
							float num2 = lossyScale2.Escala() / num;
							m_self.localScale = Vector3.one * num2;
						}
						else
						{
							m_self.localScale = lossyScale2;
						}
					}
				}
			}
			else
			{
				if (!m_usaRotationOffset && !m_usaPositionOffset)
				{
					m_self.SetPositionAndRotation(m_target.position, m_target.rotation);
				}
				else if (m_usaRotationOffset && m_usaPositionOffset)
				{
					m_self.SetPositionAndRotation(m_target.TransformPoint(m_positionOffset), m_target.rotation * Quaternion.Euler(m_rotationOffset));
				}
				else if (m_usaRotationOffset)
				{
					m_self.SetPositionAndRotation(m_target.position, m_target.rotation * Quaternion.Euler(m_rotationOffset));
				}
				else if (m_usaPositionOffset)
				{
					m_self.SetPositionAndRotation(m_target.TransformPoint(m_positionOffset), m_target.rotation);
				}
				if (m_followScale)
				{
					m_self.localScale = m_target.localScale;
				}
				if (m_followLossyScale)
				{
					_ = m_self.lossyScale;
					Vector3 lossyScale3 = m_target.lossyScale;
					Transform parent2 = m_self.parent;
					if (parent2 != null)
					{
						float num3 = parent2.lossyScale.Escala();
						float num4 = lossyScale3.Escala() / num3;
						m_self.localScale = Vector3.one * num4;
					}
					else
					{
						m_self.localScale = lossyScale3;
					}
				}
			}
			if (m_usaScaleMod)
			{
				if (m_followScale)
				{
					m_self.localScale = Vector3.Scale(m_target.localScale, m_scaleMod);
				}
				else
				{
					m_self.localScale = m_scaleMod;
				}
			}
			if (forceZeroScale)
			{
				m_self.localScale = Vector3.zero;
			}
		}
	}
}

using System;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets._ReusableScripts.PhysicsScripts
{
	[Obsolete("No esta haciendo nada")]
	public class MaxMovementLimiter : CustomUpdatedMonobehaviourBase
	{
		[Serializable]
		public class Configuracion
		{
			[NonSerialized]
			public bool use = true;

			public float maxRelativeVelocity = 0.01f;

			public Configuracion()
			{
			}

			public Configuracion(float maxRelativeVelocity)
			{
				this.maxRelativeVelocity = maxRelativeVelocity;
			}
		}

		public Transform reference;

		public Configuracion configuracion = new Configuracion();

		private Vector3? m_LastRelativePosition;

		private ForcedUpdateId m_currentId;

		private int m_ExtraLimitCurrentFrames;

		private int m_ExtraLimitCurrentFramesDecay;

		public override GlobalUpdater.UpdateType? updateEvent2 => GlobalUpdater.UpdateType.update3;

		public override GlobalUpdater.UpdateType? updateEvent1 => GlobalUpdater.UpdateType.lateUpdate1;

		public Func<bool> evaluador { get; set; }

		public void ExtraLimitador(int frames)
		{
			if (frames < 1)
			{
				frames = 2;
			}
			m_ExtraLimitCurrentFramesDecay = (m_ExtraLimitCurrentFrames = frames);
		}

		public override void OnUpdateEvent2()
		{
			if (configuracion.use && !(reference == null) && (evaluador == null || evaluador()))
			{
				m_LastRelativePosition = reference.InverseTransformPoint(base.transform.position);
				m_currentId = ForcedUpdateId.current;
			}
		}

		public override void OnUpdateEvent1()
		{
			try
			{
				if (!(ForcedUpdateId.current != m_currentId) && m_LastRelativePosition.HasValue && !(reference == null))
				{
					Vector3 vector = reference.InverseTransformPoint(base.transform.position) - m_LastRelativePosition.Value;
					float maxRelativeVelocity = configuracion.maxRelativeVelocity;
					maxRelativeVelocity = GetMaxRelVel(maxRelativeVelocity);
					float num = maxRelativeVelocity * maxRelativeVelocity;
					if (!(vector.sqrMagnitude <= num))
					{
						base.transform.position = reference.TransformPoint(m_LastRelativePosition.Value + vector.normalized * maxRelativeVelocity);
					}
				}
			}
			finally
			{
				if (m_ExtraLimitCurrentFrames > 0)
				{
					m_ExtraLimitCurrentFrames--;
				}
			}
		}

		private float GetMaxRelVel(float maxRelVel)
		{
			if (m_ExtraLimitCurrentFrames <= 0)
			{
				return maxRelVel;
			}
			float t = (float)m_ExtraLimitCurrentFrames / (float)m_ExtraLimitCurrentFramesDecay;
			return Mathf.Lerp(maxRelVel, maxRelVel * 0.08f, t);
		}
	}
}

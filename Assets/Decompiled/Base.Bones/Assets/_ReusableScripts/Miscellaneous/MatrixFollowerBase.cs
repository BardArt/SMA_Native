using System;
using UnityEngine;

namespace Assets._ReusableScripts.Miscellaneous
{
	public abstract class MatrixFollowerBase : AplicableBehaviour, ITransformScaleModificable
	{
		[Serializable]
		public class AtributeConfig
		{
			[Range(0f, 1f)]
			public float w = 1f;

			public bool follow = true;

			public bool smoothTraslation;

			public float velocity;

			public bool buffer;

			public int bufferSize;
		}

		public enum InitType
		{
			awake,
			start,
			custom
		}

		[Serializable]
		public class VectorModificable
		{
			public ModificableDeFloat x = new ModificableDeFloat(1f);

			public ModificableDeFloat y = new ModificableDeFloat(1f);

			public ModificableDeFloat z = new ModificableDeFloat(1f);
		}

		public bool flagNextFollowNotSmooth = true;

		public AtributeConfig positionConfig = new AtributeConfig
		{
			velocity = 3f
		};

		public AtributeConfig rotationConfig = new AtributeConfig
		{
			velocity = 200f
		};

		public AtributeConfig scaleConfig = new AtributeConfig
		{
			velocity = 1f
		};

		public VectorModificable modificableDeScala = new VectorModificable();

		public bool followOnEnable;

		[SerializeField]
		protected InitType m_InitType = InitType.start;

		public Vector3 localOffset;

		public Quaternion localRotOffset = Quaternion.identity;

		private SmoothVectors m_positionBuffer;

		private SmoothQuaternions m_rotationBuffer;

		private SmoothVectors m_scaleBuffer;

		[SerializeField]
		private Vector3 m_defaultLocalOffset;

		[SerializeField]
		private Quaternion m_defaultLocalRotOffset;

		[SerializeField]
		private Vector3 m_defaultLocalPos;

		[SerializeField]
		private Quaternion m_defaultLocalRot;

		[SerializeField]
		private float m_defaultLocalScale;

		public bool followScale = true;

		public bool debugDraw;

		private bool m_initiated;

		public InitType initType
		{
			get
			{
				return m_InitType;
			}
			set
			{
				if (m_initiated || value == InitType.awake)
				{
					throw new InvalidOperationException();
				}
				m_InitType = value;
			}
		}

		ModificableDeFloat ITransformScaleModificable.x => modificableDeScala.x;

		ModificableDeFloat ITransformScaleModificable.y => modificableDeScala.y;

		ModificableDeFloat ITransformScaleModificable.z => modificableDeScala.z;

		public Vector3 defaultLocalOffset => m_defaultLocalOffset;

		public Quaternion defaultLocalRotOffset => m_defaultLocalRotOffset;

		public event Action<MatrixFollowerBase> following;

		public event Action<MatrixFollowerBase> followed;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			if (m_InitType == InitType.awake)
			{
				InitTransformTarget();
			}
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			if (m_InitType == InitType.start)
			{
				InitTransformTarget();
			}
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			if (followOnEnable && base.isStared && m_initiated)
			{
				flagNextFollowNotSmooth = true;
				Follow();
			}
		}

		public void ResetDefaultOffsets()
		{
			m_defaultLocalOffset = default(Vector3);
			m_defaultLocalRotOffset = Quaternion.identity;
			m_defaultLocalScale = 1f;
		}

		protected virtual void InitTransformTarget()
		{
			if (!m_initiated)
			{
				m_initiated = true;
				scaleConfig.follow = followScale;
				if (!Following())
				{
					throw new NotSupportedException("no se pudo obtener matrix al init");
				}
				Matrix4x4 localToWorldMatrix = GetLocalToWorldMatrix();
				m_defaultLocalOffset = localToWorldMatrix.inverse.MultiplyPoint3x4(base.transform.position);
				m_defaultLocalRotOffset = Quaternion.Inverse(localToWorldMatrix.rotation) * base.transform.rotation;
				m_defaultLocalPos = base.transform.localPosition;
				m_defaultLocalRot = base.transform.localRotation;
				m_defaultLocalScale = base.transform.localScale.Escala();
				Vector3 lossyScale = base.transform.lossyScale;
				if (!ExtendedMonoBehaviour.AlmostEqual(lossyScale.x, lossyScale.y) || !ExtendedMonoBehaviour.AlmostEqual(lossyScale.x, lossyScale.x))
				{
					throw new NotSupportedException("escala del follower tiene q ser pareja.");
				}
			}
		}

		protected abstract Matrix4x4 GetLocalToWorldMatrix();

		protected abstract bool Following();

		protected abstract void FollowingValidarMatrix(ref Matrix4x4 matrix);

		protected abstract void Followed();

		private void StartBuffers()
		{
			if (positionConfig.buffer)
			{
				positionConfig.bufferSize = Mathf.Clamp(positionConfig.bufferSize, 1, 1000);
				if (m_positionBuffer == null)
				{
					m_positionBuffer = new SmoothVectors(positionConfig.bufferSize);
				}
				else if (m_positionBuffer.capacity != positionConfig.bufferSize)
				{
					m_positionBuffer = new SmoothVectors(positionConfig.bufferSize);
				}
			}
			else if (m_positionBuffer != null)
			{
				m_positionBuffer = null;
			}
			if (rotationConfig.buffer)
			{
				rotationConfig.bufferSize = Mathf.Clamp(rotationConfig.bufferSize, 1, 1000);
				if (m_rotationBuffer == null)
				{
					m_rotationBuffer = new SmoothQuaternions(rotationConfig.bufferSize);
				}
				else if (m_rotationBuffer.capacity != rotationConfig.bufferSize)
				{
					m_rotationBuffer = new SmoothQuaternions(rotationConfig.bufferSize);
				}
			}
			else if (m_rotationBuffer != null)
			{
				m_rotationBuffer = null;
			}
			if (scaleConfig.buffer)
			{
				scaleConfig.bufferSize = Mathf.Clamp(scaleConfig.bufferSize, 1, 1000);
				if (m_scaleBuffer == null)
				{
					m_scaleBuffer = new SmoothVectors(scaleConfig.bufferSize);
				}
				else if (m_rotationBuffer.capacity != scaleConfig.bufferSize)
				{
					m_scaleBuffer = new SmoothVectors(scaleConfig.bufferSize);
				}
			}
			else if (m_scaleBuffer != null)
			{
				m_scaleBuffer = null;
			}
		}

		protected virtual bool CanFollow()
		{
			return true;
		}

		public void Follow()
		{
			try
			{
				StartBuffers();
				if (CanFollow() && Following())
				{
					this.following?.Invoke(this);
					Matrix4x4 matrix = GetLocalToWorldMatrix();
					FollowingValidarMatrix(ref matrix);
					FollowPosition(ref matrix, 1f);
					FollowRotation(ref matrix, 1f);
					FollowScale(ref matrix, 1f);
					Followed();
					this.followed?.Invoke(this);
					_ = debugDraw;
				}
			}
			finally
			{
				flagNextFollowNotSmooth = false;
			}
		}

		public void FollowLimited(float step)
		{
			StartBuffers();
			step = Mathf.Clamp01(step);
			if (!(step <= 0f) && Following())
			{
				this.following?.Invoke(this);
				Matrix4x4 matrix = GetLocalToWorldMatrix();
				FollowingValidarMatrix(ref matrix);
				FollowPosition(ref matrix, step);
				FollowRotation(ref matrix, step);
				FollowScale(ref matrix, step);
				Followed();
				this.followed?.Invoke(this);
				_ = debugDraw;
			}
		}

		private void FollowPosition(ref Matrix4x4 matrix, float step)
		{
			if (positionConfig.follow)
			{
				Vector3 vector = matrix.MultiplyPoint3x4(m_defaultLocalOffset + localOffset);
				if (step < 1f)
				{
					vector = Vector3.Lerp(base.transform.position, vector, step);
				}
				if (positionConfig.w < 1f)
				{
					vector = Vector3.Lerp(base.transform.parent.TransformPoint(m_defaultLocalPos), vector, positionConfig.w);
				}
				if (positionConfig.buffer)
				{
					m_positionBuffer.Add(vector);
					vector = m_positionBuffer.suavizado;
				}
				if (positionConfig.smoothTraslation && !flagNextFollowNotSmooth)
				{
					base.transform.position = Vector3.MoveTowards(base.transform.position, vector, Time.deltaTime * positionConfig.velocity);
				}
				else
				{
					base.transform.position = vector;
				}
			}
		}

		private void FollowRotation(ref Matrix4x4 matrix, float step)
		{
			if (rotationConfig.follow)
			{
				Quaternion quaternion = ((!ExtendedMonoBehaviour.AlmostEqual(localRotOffset, Quaternion.identity)) ? (matrix.rotation * (m_defaultLocalRotOffset * localRotOffset.normalized)) : (matrix.rotation * m_defaultLocalRotOffset));
				if (step < 1f)
				{
					quaternion = Quaternion.Slerp(base.transform.rotation, quaternion, step);
				}
				if (rotationConfig.w < 1f)
				{
					quaternion = Quaternion.Slerp(base.transform.parent.rotation * m_defaultLocalRot, quaternion, rotationConfig.w);
				}
				if (rotationConfig.buffer)
				{
					m_rotationBuffer.Add(quaternion);
					quaternion = m_rotationBuffer.suavizado;
				}
				if (rotationConfig.smoothTraslation && !flagNextFollowNotSmooth)
				{
					base.transform.rotation = Quaternion.RotateTowards(base.transform.rotation, quaternion, Time.deltaTime * rotationConfig.velocity);
				}
				else
				{
					base.transform.rotation = quaternion;
				}
			}
		}

		private void FollowScale(ref Matrix4x4 matrix, float step)
		{
			if (followScale && scaleConfig.follow)
			{
				Vector3 vector = matrix.lossyScale * m_defaultLocalScale;
				if (step < 1f)
				{
					vector = Vector3.Lerp(base.transform.localScale, vector, step);
				}
				if (scaleConfig.w < 1f)
				{
					vector = Vector3.Lerp(Vector3.one * m_defaultLocalScale, vector, scaleConfig.w);
				}
				if (scaleConfig.buffer)
				{
					m_scaleBuffer.Add(vector);
					vector = m_scaleBuffer.suavizado;
				}
				vector.x = modificableDeScala.x.ModificarValor(vector.x);
				vector.y = modificableDeScala.y.ModificarValor(vector.y);
				vector.z = modificableDeScala.z.ModificarValor(vector.z);
				if (scaleConfig.smoothTraslation && !flagNextFollowNotSmooth)
				{
					base.transform.localScale = Vector3.MoveTowards(base.transform.localScale, vector, Time.deltaTime * scaleConfig.velocity);
				}
				else
				{
					base.transform.localScale = vector;
				}
			}
		}
	}
}

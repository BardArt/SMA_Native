using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using UnityEngine;

namespace Assets.SystemasConstraints._Abstract
{
	public abstract class BaseConstraint : MonoBehaviour
	{
		public static Transform ObtenerBone(ConstrainedSkeleton skeleton, string bone)
		{
			if (!skeleton.TryObtenerBone(bone, out var bone2))
			{
				Debug.LogWarning("No se encontro bone: " + bone + " en skeleton.", skeleton);
				return skeleton.transform.FindDeep(bone);
			}
			return bone2;
		}

		public static Matrix4x4 ObtenerBindPose(ConstrainedSkeleton skeleton, Transform bone)
		{
			if (!skeleton.TryObtenerBindPose(bone, out var bindPose))
			{
				Debug.LogWarning("No se encontro bind pose de bone: " + bone.name + " en skeleton.", skeleton);
				return bone.worldToLocalMatrix;
			}
			return bindPose;
		}

		public static Matrix4x4 ObtenerBindPose(ConstrainedSkeleton skeleton, string boneName)
		{
			if (!skeleton.TryObtenerBone(boneName, out var bone) || !skeleton.TryObtenerBindPose(bone, out var bindPose))
			{
				Debug.LogWarning("No se encontro bind pose de bone: " + bone.name + " en skeleton.", skeleton);
				return bone.worldToLocalMatrix;
			}
			return bindPose;
		}
	}
	public abstract class BaseConstraint<TConstraint, TUser, TSystema> : BaseConstraint, IUserDeSystema<TSystema>, IUserDeSystema where TConstraint : BaseConstraint<TConstraint, TUser, TSystema>, TUser where TUser : IUserDeSystema<TSystema> where TSystema : SystemaConUsuarios<TSystema, TUser>
	{
		[NonSerialized]
		private bool m_initiated;

		public EntityId instanceID => GetEntityId();

		public bool initiated => m_initiated;

		private void Start()
		{
			if (!m_initiated && PuedeAutoInit())
			{
				Init();
			}
		}

		protected abstract bool PuedeAutoInit();

		public void Init()
		{
			if (m_initiated)
			{
				throw new InvalidOperationException();
			}
			Initiating();
			m_initiated = true;
			AddToSystem();
			Initiated();
		}

		protected abstract void Initiating();

		protected abstract void Initiated();

		private void AddToSystem()
		{
			if (m_initiated && Singleton<TSystema>.existeEnScena)
			{
				TConstraint val;
				try
				{
					val = (TConstraint)this;
				}
				catch (Exception)
				{
					Debug.LogError("Error casteando " + GetType().Name + " a " + typeof(TConstraint).Name + ", asegurarse q los genericos esten bien escritos", this);
					throw;
				}
				Singleton<TSystema>.instance.AddUser((TUser)val);
			}
		}

		private void OnEnable()
		{
			AddToSystem();
		}

		private void OnDisable()
		{
			if (Singleton<TSystema>.existeEnScena)
			{
				Singleton<TSystema>.instance.RemoveUser((TUser)(TConstraint)this);
			}
		}

		void IUserDeSystema<TSystema>.Scheduling(TSystema system, bool firstSchedulingForUser)
		{
			Scheduling(system, firstSchedulingForUser);
		}

		void IUserDeSystema<TSystema>.Completed(TSystema system)
		{
			Completed(system);
		}

		protected abstract void Scheduling(TSystema system, bool firstSchedulingForUser);

		protected abstract void Completed(TSystema system);

		bool IUserDeSystema.enabled
		{
			get
			{
				return base.enabled;
			}

			set
			{
				base.enabled = value;
			}
		}

	}
}

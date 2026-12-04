using System;
using UnityEngine;

namespace Assets._ReusableScripts.PhysicsScripts
{
	public abstract class BaseJointAdmin<Tconfig> : BaseJointAdmin where Tconfig : BaseJointAdmin<Tconfig>.BaseConfig, new()
	{
		public abstract class BaseConfig : ICloneable
		{
			public virtual object Clone()
			{
				return MemberwiseClone();
			}
		}

		[SerializeField]
		private Tconfig m_configuracion = new Tconfig();

		public Tconfig configuracion
		{
			get
			{
				return m_configuracion;
			}
			set
			{
				m_configuracion = value;
			}
		}

		public sealed override void SetConfg(object config)
		{
			if (config == null)
			{
				config = new Tconfig();
			}
			if (!(config is Tconfig))
			{
				throw new InvalidOperationException("no se puede establecer configuracion. objeto n oes de tipo " + typeof(Tconfig).FullName);
			}
			m_configuracion = config as Tconfig;
		}
	}
	public abstract class BaseJointAdmin : AplicableBehaviourForCustomUpdatedMono
	{
		private Rigidbody m_thisRigidbody;

		private ConfigurableJoint m_joint;

		private Transform m_ownTransform;

		public new object transform => null;

		public Transform ownTransform
		{
			get
			{
				if (m_ownTransform == null)
				{
					return base.transform;
				}
				return m_ownTransform;
			}
		}

		public Rigidbody thisRigidbody => m_thisRigidbody;

		public Rigidbody connectedBody => m_joint.connectedBody;

		public ConfigurableJoint joint => m_joint;

		public event Action<BaseJointAdmin> fixing;

		public event Action<BaseJointAdmin> @fixed;

		public abstract void SetConfg(object config);

		public void Fix()
		{
			if (base.isActiveAndEnabled)
			{
				this.fixing?.Invoke(this);
				OnFix();
				this.@fixed?.Invoke(this);
			}
		}

		protected abstract void OnFix();

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_joint = GetComponentInParent<ConfigurableJoint>();
			m_thisRigidbody = GetComponentInParent<Rigidbody>();
		}

		public void SetConfigurableJoint(ConfigurableJoint jointAUsar)
		{
			if (base.isStared)
			{
				throw new NotSupportedException();
			}
			if (jointAUsar == null)
			{
				throw new ArgumentNullException("jointAUsar", "jointAUsar null reference.");
			}
			m_joint = jointAUsar;
		}

		public void SetOwnTransform(Transform trans)
		{
			m_ownTransform = trans;
		}

		protected override CustomMonobehaviourBotonConfig Boton2()
		{
			return new CustomMonobehaviourBotonConfig
			{
				text = "Fix",
				editorTimeVisible = false
			};
		}

		protected override void OnAplicar2()
		{
			base.OnAplicar2();
			Fix();
		}
	}
}

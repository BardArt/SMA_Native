using System;
using System.Collections.Generic;
using Assets._ReusableScripts.Globales.Updater;
using Assets._ReusableScripts.PhysicsScripts;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.PhysicsAndBonesScripts
{
	public abstract class RecalculableJointBase : AplicableBehaviour, IJointAdminsHolder
	{
		[Serializable]
		public abstract class JointConfiguracion : ICloneable
		{
			public GlobalUpdater.UpdateType broadcasterUpdateEvent = GlobalUpdater.UpdateType.fixedUpdate1;

			public bool usarEmulatedConstraintsAdmin;

			public virtual LimitacionDeMotionConfig limitacionDeMotionConfig { get; set; }

			public virtual LimitacionDeMotionCustomConfig limitacionDeMotionCustomConfig { get; set; }

			public abstract JointDrivesAdminV2.Configuracion jointDrivesAdminV2 { get; set; }

			public abstract JointDistancesAdmin.Configuracion jointDistancesAdmin { get; set; }

			public abstract JointAxisAdmin.Configuracion jointAxisAdmin { get; set; }

			public abstract JointBodyAdmin.Configuracion jointBodyAdmin { get; set; }

			public abstract JointMotionsAdmin.Configuracion jointMotionsAdmin { get; set; }

			public abstract JointAnglesAdmin.Configuracion jointAnglesAdmin { get; set; }

			public virtual JointEmulatedContraintsV2.Configuracion jointEmulatedConstraints { get; set; }

			public virtual object Clone()
			{
				return MemberwiseClone();
			}
		}

		[Serializable]
		public class LimitacionDeMotionConfig : ICloneable
		{
			public bool usar;

			public GlobalUpdater.UpdateType updateEvent = GlobalUpdater.UpdateType.yieldFixedUpdate1;

			public List<LimitarPolaridadDeAxis.Configuracion> limitaciones = new List<LimitarPolaridadDeAxis.Configuracion>();

			public object Clone()
			{
				return Copia();
			}

			public LimitacionDeMotionConfig Copia()
			{
				LimitacionDeMotionConfig limitacionDeMotionConfig = (LimitacionDeMotionConfig)MemberwiseClone();
				limitacionDeMotionConfig.limitaciones = new List<LimitarPolaridadDeAxis.Configuracion>(limitaciones.Count);
				for (int i = 0; i < limitaciones.Count; i++)
				{
					limitacionDeMotionConfig.limitaciones.Add(limitaciones[i].Copia());
				}
				return limitacionDeMotionConfig;
			}
		}

		[Serializable]
		public class LimitacionDeMotionCustomConfig : ICloneable
		{
			public bool usar;

			public GlobalUpdater.UpdateType updateEvent = GlobalUpdater.UpdateType.yieldFixedUpdate1;

			public List<LimitarPolaridadDeCustomAxis.Configuracion> limitaciones = new List<LimitarPolaridadDeCustomAxis.Configuracion>();

			public object Clone()
			{
				return Copia();
			}

			public LimitacionDeMotionCustomConfig Copia()
			{
				LimitacionDeMotionCustomConfig limitacionDeMotionCustomConfig = (LimitacionDeMotionCustomConfig)MemberwiseClone();
				limitacionDeMotionCustomConfig.limitaciones = new List<LimitarPolaridadDeCustomAxis.Configuracion>(limitaciones.Count);
				for (int i = 0; i < limitaciones.Count; i++)
				{
					limitacionDeMotionCustomConfig.limitaciones.Add(limitaciones[i].Copia());
				}
				return limitacionDeMotionCustomConfig;
			}
		}

		[Serializable]
		public class SuavizacionesPorDefecto
		{
			[SerializeField]
			private float m_x = 1f;

			[SerializeField]
			private float m_y = 1f;

			[SerializeField]
			private float m_z = 1f;

			[SerializeField]
			private float m_xAngular = 1f;

			[SerializeField]
			private float m_YZAngular = 1f;

			public float x
			{
				get
				{
					return m_x;
				}
				set
				{
					m_x = value;
					OnUpdateSuavidad();
				}
			}

			public float y
			{
				get
				{
					return m_y;
				}
				set
				{
					m_y = value;
					OnUpdateSuavidad();
				}
			}

			public float z
			{
				get
				{
					return m_z;
				}
				set
				{
					m_z = value;
					OnUpdateSuavidad();
				}
			}

			public float xAngular
			{
				get
				{
					return m_xAngular;
				}
				set
				{
					m_xAngular = value;
					OnUpdateSuavidad();
				}
			}

			public float YZAngular
			{
				get
				{
					return m_YZAngular;
				}
				set
				{
					m_YZAngular = value;
					OnUpdateSuavidad();
				}
			}

			public RecalculableJointBase owner { get; private set; }

			[SerializeField]
			public void Init(RecalculableJointBase owner)
			{
				if (owner == null)
				{
					throw new ArgumentNullException("owner", "owner null reference.");
				}
				this.owner = owner;
			}

			public void SetAllTo(float value, bool silence = false)
			{
				owner.defaultSuavizador.SetAllTo(value, silence);
			}

			private void OnUpdate()
			{
				ModificadorDeDriversDeJoint defaultSuavizador = owner.defaultSuavizador;
				defaultSuavizador.both.x = m_x;
				defaultSuavizador.both.y = m_y;
				defaultSuavizador.both.z = m_z;
				defaultSuavizador.both.xAngular = m_xAngular;
				defaultSuavizador.both.YZAngular = m_YZAngular;
			}

			public void OnUpdateSuavidad()
			{
				if (Application.isPlaying && !(owner == null) && owner.m_JointDrivesAdmin.isStared)
				{
					OnUpdate();
				}
			}

			public void OnValidate()
			{
				if (Application.isPlaying && !(owner == null) && owner.m_JointDrivesAdmin.isStared)
				{
					OnUpdate();
				}
			}
		}

		protected ConfigurableJoint m_joint;

		protected Rigidbody m_jointRigidbody;

		protected Rigidbody m_jointTargetRigidbody;

		protected ScaleChangedBroadcaster m_ScaleChangedBroadcaster;

		protected JointDrivesAdminV2 m_JointDrivesAdmin;

		protected JointDistancesAdmin m_JointDistancesAdmin;

		protected JointAxisAdmin m_JointAxisAdmin;

		protected JointBodyAdmin m_JointBodyAdmin;

		protected JointMotionsAdmin m_JointMotionsAdmin;

		protected JointAnglesAdmin m_JointAnglesAdmin;

		protected JointEmulatedContraintsV2 m_JointEmulatedContraintsV2;

		protected List<BaseJointAdmin> m_jointAdmin = new List<BaseJointAdmin>();

		[SerializeField]
		protected SuavizacionesPorDefecto m_SuavizacionesPorDefecto = new SuavizacionesPorDefecto();

		[SerializeField]
		protected ModificadorDeDriversDeJoint m_defaultSuavizador;

		public abstract JointConfiguracion configuracionBase { get; }

		public IJointSuavisableV2 suavizaciones => m_JointDrivesAdmin;

		public IJointEstirable estiraciones => m_JointDistancesAdmin;

		public Vector3 jointLocalForward => Vector3.Cross(m_joint.axis, m_joint.secondaryAxis).normalized;

		public Vector3 jointLocalUp => m_joint.secondaryAxis;

		public Vector3 jointLocalRight => m_joint.axis;

		public abstract Transform jointTransform { get; set; }

		public abstract Transform targetBodyTransform { get; set; }

		[Obsolete("", true)]
		public virtual Transform targetCharBoneTransform { get; set; }

		public abstract Transform scalerBone { get; set; }

		public virtual Transform scaleProxy { get; }

		public virtual Func<Rigidbody, float> volumeGetter => null;

		protected abstract bool fixOnEnable { get; }

		public abstract bool useScaleChangedBroadcaster { get; }

		public abstract bool jointIsInverted { get; }

		public virtual bool usaBodyAdmin { get; } = true;

		public virtual bool forzarInstanciarPropiosAdmins { get; }

		public virtual bool alertarSiYaExistianAdmins { get; }

		public virtual bool destruirJointOnDestroy { get; }

		public Rigidbody principal
		{
			get
			{
				if (jointIsInverted)
				{
					return m_jointTargetRigidbody;
				}
				return m_jointRigidbody;
			}
		}

		public virtual float projectionDistance => 0.03333f;

		public virtual float projectionAngle => 180f;

		public ConfigurableJoint joint => m_joint;

		[Obsolete("usar principal u otro", true)]
		public Rigidbody rigid => m_jointRigidbody;

		public Rigidbody jointRigidbody => m_jointRigidbody;

		public JointBodyAdmin bodyAdmin => m_JointBodyAdmin;

		public JointDistancesAdmin distancesAdmin => m_JointDistancesAdmin;

		public JointMotionsAdmin motionsAdmin => m_JointMotionsAdmin;

		public SuavizacionesPorDefecto suavizacionesPorDefecto => m_SuavizacionesPorDefecto;

		public ModificadorDeDriversDeJoint defaultSuavizador => m_defaultSuavizador;

		JointDrivesAdminV2 IJointAdminsHolder.jointDrivesAdmin => m_JointDrivesAdmin;

		JointDistancesAdmin IJointAdminsHolder.jointDistancesAdmin => m_JointDistancesAdmin;

		JointAxisAdmin IJointAdminsHolder.jointAxisAdmin => m_JointAxisAdmin;

		JointBodyAdmin IJointAdminsHolder.jointBodyAdmin => m_JointBodyAdmin;

		JointMotionsAdmin IJointAdminsHolder.jointMotionsAdmin => m_JointMotionsAdmin;

		JointAnglesAdmin IJointAdminsHolder.jointAnglesAdmin => m_JointAnglesAdmin;

		public event Action<RecalculableJointBase> afterFixAction;

		public event Action<RecalculableJointBase> beforeFixAction;

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			if (base.isStared && fixOnEnable)
			{
				FixAdmins();
			}
		}

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
		}

		public void KillForces()
		{
			m_JointBodyAdmin?.KillForces();
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			if (forzarInstanciarPropiosAdmins)
			{
				m_joint = jointTransform.gameObject.AddComponent<ConfigurableJoint>();
			}
			else
			{
				m_joint = jointTransform.GetComponentNotNull<ConfigurableJoint>(out var added);
				if (alertarSiYaExistianAdmins && !added)
				{
					Debug.LogError("OJO: ya existia un ConfigurableJoint en " + base.name, this);
				}
			}
			m_jointRigidbody = jointTransform.GetComponentNotNull<Rigidbody>();
			m_jointTargetRigidbody = targetBodyTransform.GetComponentNotNull<Rigidbody>();
			LoadDefaultJointConfig();
			List<LimitarPolaridadDeAxis> list = null;
			if (configuracionBase.limitacionDeMotionConfig != null && configuracionBase.limitacionDeMotionConfig.usar)
			{
				list = InstantiateLimitadoresDeMotion();
			}
			List<LimitarPolaridadDeCustomAxis> list2 = null;
			if (configuracionBase.limitacionDeMotionCustomConfig != null && configuracionBase.limitacionDeMotionCustomConfig.usar)
			{
				list2 = InstantiateLimitadoresDeMotionCustom();
			}
			if (usaBodyAdmin)
			{
				InstantiateAdmin(ref m_JointBodyAdmin);
			}
			InstantiateAdmin(ref m_JointDrivesAdmin);
			InstantiateAdmin(ref m_JointAxisAdmin);
			InstantiateAdmin(ref m_JointMotionsAdmin);
			InstantiateAdmin(ref m_JointDistancesAdmin);
			InstantiateAdmin(ref m_JointAnglesAdmin);
			if (configuracionBase.usarEmulatedConstraintsAdmin)
			{
				InstantiateAdmin(ref m_JointEmulatedContraintsV2);
			}
			if (jointIsInverted != configuracionBase.jointDrivesAdminV2.isInverted || (configuracionBase.jointBodyAdmin != null && jointIsInverted != configuracionBase.jointBodyAdmin.isInverted) || jointIsInverted != configuracionBase.jointDistancesAdmin.isInverted || (configuracionBase.usarEmulatedConstraintsAdmin && configuracionBase.jointEmulatedConstraints != null && jointIsInverted != configuracionBase.jointEmulatedConstraints.isInverted))
			{
				throw new InvalidOperationException("el recalculable joint es maarcado como invertido, pero no la configuracion de los joint admins");
			}
			if (usaBodyAdmin)
			{
				if (scaleProxy == null)
				{
					m_JointBodyAdmin.scaleProxy = scalerBone;
				}
				else
				{
					m_JointBodyAdmin.scaleProxy = scaleProxy;
				}
				m_JointBodyAdmin.volumenGetter = volumeGetter;
			}
			if (usaBodyAdmin)
			{
				StartAdmin(m_JointBodyAdmin, configuracionBase.jointBodyAdmin);
			}
			StartAdmin(m_JointDrivesAdmin, configuracionBase.jointDrivesAdminV2);
			StartAdmin(m_JointAxisAdmin, configuracionBase.jointAxisAdmin);
			StartAdmin(m_JointMotionsAdmin, configuracionBase.jointMotionsAdmin);
			StartAdmin(m_JointDistancesAdmin, configuracionBase.jointDistancesAdmin);
			StartAdmin(m_JointAnglesAdmin, configuracionBase.jointAnglesAdmin);
			if (configuracionBase.usarEmulatedConstraintsAdmin)
			{
				StartAdmin(m_JointEmulatedContraintsV2, configuracionBase.jointEmulatedConstraints);
			}
			m_defaultSuavizador = m_JointDrivesAdmin.suavisable.AddModificador("Mod_Def_De_RecalculableJoint__");
			FixAdmins();
			list?.ForEach(delegate(LimitarPolaridadDeAxis l)
			{
				l.ManualStart();
			});
			list2?.ForEach(delegate(LimitarPolaridadDeCustomAxis l)
			{
				l.ManualStart();
			});
			if (useScaleChangedBroadcaster)
			{
				LoadBroadcasters();
			}
			m_SuavizacionesPorDefecto.Init(this);
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			m_JointDrivesAdmin.suavisable.TryRemoverModificadorAndSetNull(ref m_defaultSuavizador);
			DestroyAdmin(ref m_JointBodyAdmin);
			DestroyAdmin(ref m_JointDrivesAdmin);
			DestroyAdmin(ref m_JointAxisAdmin);
			DestroyAdmin(ref m_JointMotionsAdmin);
			DestroyAdmin(ref m_JointDistancesAdmin);
			DestroyAdmin(ref m_JointAnglesAdmin);
			DestroyAdmin(ref m_JointEmulatedContraintsV2);
			if (m_ScaleChangedBroadcaster != null)
			{
				UnityEngine.Object.Destroy(m_ScaleChangedBroadcaster);
			}
			m_ScaleChangedBroadcaster = null;
			if (destruirJointOnDestroy && m_joint != null)
			{
				UnityEngine.Object.Destroy(m_joint);
			}
		}

		public void DestroyJoint()
		{
			OnJointBreak(float.PositiveInfinity);
		}

		public void OnJointBreak(float breakForce)
		{
			UnityEngine.Object.Destroy(this);
		}

		protected override void OnValidateUnityEvent()
		{
			base.OnValidateUnityEvent();
			m_SuavizacionesPorDefecto.OnValidate();
		}

		private List<LimitarPolaridadDeAxis> InstantiateLimitadoresDeMotion()
		{
			List<LimitarPolaridadDeAxis> list = new List<LimitarPolaridadDeAxis>();
			for (int i = 0; i < configuracionBase.limitacionDeMotionConfig.limitaciones.Count; i++)
			{
				LimitarPolaridadDeAxis.Configuracion configuracion = configuracionBase.limitacionDeMotionConfig.limitaciones[i];
				LimitarPolaridadDeAxis limitarPolaridadDeAxis = m_joint.gameObject.AddComponent<LimitarPolaridadDeAxis>();
				limitarPolaridadDeAxis.configuracion = configuracion;
				limitarPolaridadDeAxis.updateEvent = configuracionBase.limitacionDeMotionConfig.updateEvent;
				list.Add(limitarPolaridadDeAxis);
			}
			return list;
		}

		private List<LimitarPolaridadDeCustomAxis> InstantiateLimitadoresDeMotionCustom()
		{
			List<LimitarPolaridadDeCustomAxis> list = new List<LimitarPolaridadDeCustomAxis>();
			for (int i = 0; i < configuracionBase.limitacionDeMotionCustomConfig.limitaciones.Count; i++)
			{
				LimitarPolaridadDeCustomAxis.Configuracion configuracion = configuracionBase.limitacionDeMotionCustomConfig.limitaciones[i];
				LimitarPolaridadDeCustomAxis limitarPolaridadDeCustomAxis = m_joint.gameObject.AddComponent<LimitarPolaridadDeCustomAxis>();
				limitarPolaridadDeCustomAxis.configuracion = configuracion;
				limitarPolaridadDeCustomAxis.updateEvent = configuracionBase.limitacionDeMotionCustomConfig.updateEvent;
				list.Add(limitarPolaridadDeCustomAxis);
			}
			return list;
		}

		private void DestroyAdmin<T>(ref T reference) where T : BaseJointAdmin
		{
			if (reference != null)
			{
				UnityEngine.Object.Destroy(reference);
			}
			reference = null;
			m_jointAdmin.Remove(reference);
		}

		private void InstantiateAdmin<T>(ref T reference) where T : BaseJointAdmin
		{
			if (forzarInstanciarPropiosAdmins)
			{
				reference = jointTransform.gameObject.AddComponent<T>();
				ConfigurableJoint configurableJoint = m_joint;
				reference.SetConfigurableJoint(configurableJoint);
			}
			else
			{
				reference = jointTransform.GetComponentNotNull<T>(out var added);
				if (alertarSiYaExistianAdmins && !added)
				{
					Debug.LogError("OJO: ya esistia un administrador de tipo: " + typeof(T).Name, this);
				}
			}
			reference.customUpdatedConfig.manualStart = true;
			m_jointAdmin.Add(reference);
		}

		private void StartAdmin<T>(T reference, object config) where T : BaseJointAdmin
		{
			reference.SetConfg(config);
			if (reference is IInitializableJointAdmin initializableJointAdmin)
			{
				initializableJointAdmin.Init(this);
			}
			else
			{
				reference.ManualStart();
			}
		}

		protected void LoadDefaultJointConfig()
		{
			m_joint.projectionMode = JointProjectionMode.PositionAndRotation;
			m_joint.projectionDistance = projectionDistance;
			m_joint.projectionAngle = projectionAngle;
			m_joint.breakForce = float.PositiveInfinity;
			m_joint.breakTorque = float.PositiveInfinity;
			m_joint.connectedBody = m_jointTargetRigidbody;
		}

		protected void LoadBroadcasters()
		{
			m_ScaleChangedBroadcaster = this.GetComponentNotNull<ScaleChangedBroadcaster>();
			AddTargetsToScaleChangedBroadcaster();
			m_ScaleChangedBroadcaster.updateEvent = configuracionBase.broadcasterUpdateEvent;
			m_ScaleChangedBroadcaster.ScaleChanged += M_ScaleChangedBroadcaster_ScaleChanged;
		}

		protected virtual void AddTargetsToScaleChangedBroadcaster()
		{
			if (scalerBone == null)
			{
				m_ScaleChangedBroadcaster.AddTarget(principal.transform);
			}
			else
			{
				m_ScaleChangedBroadcaster.AddTarget(scalerBone);
			}
		}

		private void M_ScaleChangedBroadcaster_ScaleChanged(object target)
		{
			OnScaleChanged(target);
		}

		protected virtual void OnScaleChanged(object target)
		{
			FixAdmins();
		}

		protected override CustomMonobehaviourBotonConfig Boton2()
		{
			return new CustomMonobehaviourBotonConfig
			{
				text = "FixAdmins",
				editorTimeVisible = false
			};
		}

		protected override void OnAplicar2()
		{
			base.OnAplicar2();
			FixAdmins();
		}

		public virtual void FixAdmins()
		{
			this.beforeFixAction?.Invoke(this);
			for (int i = 0; i < m_jointAdmin.Count; i++)
			{
				BaseJointAdmin baseJointAdmin = m_jointAdmin[i];
				if (!(baseJointAdmin is JointAxisAdmin))
				{
					baseJointAdmin.Fix();
				}
			}
			this.afterFixAction?.Invoke(this);
		}

		public void RecalculeAxis()
		{
			m_JointAxisAdmin.RecalculeAxis();
		}

		public void SetTarget(Vector3 customPoint)
		{
			if (!jointIsInverted)
			{
				throw new NotSupportedException();
			}
			m_JointAxisAdmin.RecalculeAxisTo(customPoint);
			m_JointDistancesAdmin.SetJointTargetPosition(customPoint);
		}

		public void SetTarget(Quaternion customWorldRotation, Vector3? localJointRotationOffset = null)
		{
			if (!jointIsInverted)
			{
				m_JointAnglesAdmin.ClearTargetRotation();
				Transform obj = m_JointAnglesAdmin.joint.transform;
				Quaternion rotation = obj.rotation;
				Vector3 position = obj.position;
				m_JointDistancesAdmin.ResetJointTransformPosition();
				m_JointAnglesAdmin.ResetJointTransformRotation();
				m_JointAxisAdmin.RecalculeAxis();
				m_JointAnglesAdmin.UpdateInitialJointRotationsFormPoses(customWorldRotation, m_JointAnglesAdmin.joint.connectedBody.transform.rotation, localJointRotationOffset);
				m_JointAnglesAdmin.SetTargetRotation(customWorldRotation, localJointRotationOffset);
				obj.SetPositionAndRotation(position, rotation);
				return;
			}
			throw new NotSupportedException("Dede ser igaul q e lde abajo, NodeEditorFramework lo he hecho");
		}

		public void SetTarget(Vector3 customWorldPoint, Quaternion customWorldRotation, Vector3? localJointRotationOffset = null)
		{
			if (!jointIsInverted)
			{
				throw new NotSupportedException();
			}
			m_JointAnglesAdmin.ClearTargetRotation();
			Transform obj = m_JointAnglesAdmin.joint.connectedBody.transform;
			Quaternion rotation = obj.rotation;
			Vector3 position = obj.position;
			m_JointDistancesAdmin.ResetConnectedPosition();
			m_JointAnglesAdmin.ResetConnectedTransformRotation();
			m_JointAxisAdmin.RecalculeAxisTo(customWorldPoint);
			m_JointDistancesAdmin.SetJointTargetPosition(customWorldPoint);
			m_JointAnglesAdmin.UpdateInitialJointRotationsFormPoses(m_JointAnglesAdmin.joint.transform.rotation, customWorldRotation, localJointRotationOffset);
			m_JointAnglesAdmin.SetTargetRotation(customWorldRotation, localJointRotationOffset);
			obj.SetPositionAndRotation(position, rotation);
		}
	}
}

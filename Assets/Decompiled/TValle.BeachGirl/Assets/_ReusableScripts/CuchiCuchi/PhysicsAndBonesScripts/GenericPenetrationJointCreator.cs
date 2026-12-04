using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.PhysicsAndBonesScripts.Penises;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.PhysicsAndBonesScripts
{
	public class GenericPenetrationJointCreator : AplicableBehaviour
	{
		[Serializable]
		public class Configuracion
		{
			[Range(0f, 1f)]
			public float xDriveMassMod = 1f;

			[Range(0f, 1f)]
			public float yDriveMassMod = 1f;

			[Range(0f, 1f)]
			public float zDriveMassMod = 1f;

			[Range(0f, 1f)]
			public float xAngularDriveMassMod = 1f;

			[Range(0f, 1f)]
			public float yzAngularDriveMassMod = 1f;

			[NonSerialized]
			[Obsolete("", true)]
			public float maxSpringToDamper = 0.1f;

			[NonSerialized]
			[Obsolete("", true)]
			public float maxAngularSpringToDamper = 2f;

			public float xDriveSpring = 20000000f;

			public float xSpringToDamper = 0.0005f;

			public float yDriveSpring = 20000000f;

			public float ySpringToDamper = 0.0005f;

			public float zDriveDamperToSpring = 3f;

			public float zDriveDamperV2 = 1500f;

			public float xAngularDriveSpring = 1500f;

			public float xAngularSpringToDamper = 0.15f;

			public float yzAngularDriveSpring = 1500f;

			public float yzAngularSpringToDamper = 0.15f;

			public bool lockAngularSiMaxAlcanzado = true;

			[Header("suavizado del joint")]
			public bool suavizarAlEntrarHole = true;

			public Suavizacion suavizacion = new Suavizacion
			{
				penetracionDeParteWParaMaxValores = 0.99f,
				inPower = 3f,
				mod = 1f
			};

			[Header("suavizado del joint")]
			public bool suavizarAlEntrarHoleAngular = true;

			public Suavizacion suavizacionAngular = new Suavizacion
			{
				penetracionDeParteWParaMaxValores = 0.99f,
				inPower = 3f,
				mod = 1f
			};
		}

		public Configuracion configuracionV2 = new Configuracion();

		public bool calcularTargetRotation = true;

		public float zDamperMod = 1f;

		public float zDriveDamperToSpringWeigth = 1f;

		private Dictionary<PenisPart, ConfigurableJoint> m_historial = new Dictionary<PenisPart, ConfigurableJoint>();

		private bool m_initiated;

		[SerializeField]
		[ReadOnlyUI]
		private Penetrador m_dick;

		[SerializeField]
		[ReadOnlyUI]
		private Transform m_hole;

		[SerializeField]
		[ReadOnlyUI]
		private Vector3 m_localHoleOutDirection;

		[SerializeField]
		[ReadOnlyUI]
		private bool m_partsPenetratesInversed;

		public override GlobalUpdater.UpdateType? updateEvent1 => GlobalUpdater.UpdateType.yieldFixedUpdate1;

		public Penetrador dick => m_dick;

		public Transform hole => m_hole;

		public Vector3 holeWorldOutHoleDirection => m_hole.TransformDirection(m_localHoleOutDirection);

		public void Init(Penetrador Dick, Transform Hole, Vector3 localHoleOutDirection, bool PartsPenetratesInversed)
		{
			if (m_initiated)
			{
				throw new InvalidOperationException();
			}
			m_partsPenetratesInversed = PartsPenetratesInversed;
			m_hole = Hole;
			m_dick = Dick;
			m_localHoleOutDirection = localHoleOutDirection;
			m_initiated = true;
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			LimpiarJoints();
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			LimpiarJoints();
		}

		public override void OnUpdateEvent1()
		{
			float worldScale = m_dick.worldScale;
			for (int i = 0; i < m_dick.partesEnOrden.Count; i++)
			{
				PenisPart penisPart = m_dick.partesEnOrden[i];
				penisPart.CalculeDeep(worldScale, 1f, m_hole.position, holeWorldOutHoleDirection, m_partsPenetratesInversed, out var _, out var _, out var _, out var deepMod);
				OnPenetration(penisPart, deepMod);
			}
		}

		public void LimpiarJoints()
		{
			foreach (KeyValuePair<PenisPart, ConfigurableJoint> item in m_historial)
			{
				DestroyJoint(item.Value);
			}
			m_historial.Clear();
		}

		private void DestroyJoint(ConfigurableJoint joint)
		{
			if (joint != null)
			{
				UnityEngine.Object.Destroy(joint);
			}
		}

		private float GetDeepMod(PenisPart parte)
		{
			parte.CalculeDeep(parte.pene.worldScale, 1f, m_hole.position, holeWorldOutHoleDirection, m_partsPenetratesInversed, out var _, out var _, out var _, out var deepMod);
			return deepMod;
		}

		public void OnPenetration(PenisPart parte, float deepMod)
		{
			bool flag = m_historial.ContainsKey(parte);
			if (deepMod <= 0f)
			{
				if (flag)
				{
					OnPenetrationExit(parte, deepMod);
				}
			}
			else if (!flag)
			{
				OnPenetrationEnter(parte, deepMod);
			}
			else
			{
				OnPenetrationStay(parte, deepMod);
			}
		}

		public void OnPenetrationEnter(PenisPart parte)
		{
			OnPenetrationEnter(parte, GetDeepMod(parte));
		}

		public void OnPenetrationEnter(PenisPart parte, float deepMod)
		{
			ConfigurableJoint configurableJoint = null;
			try
			{
				configurableJoint = GetJoint(parte);
				ConfigurarJoint(configurableJoint, parte, deepMod);
			}
			finally
			{
				if (configurableJoint == null)
				{
					throw new ArgumentNullException("created", "created null reference.");
				}
				m_historial.Add(parte, configurableJoint);
			}
		}

		public void OnPenetrationStay(PenisPart parte)
		{
			OnPenetrationStay(parte, GetDeepMod(parte));
		}

		public void OnPenetrationStay(PenisPart parte, float deepMod)
		{
			try
			{
				if (!m_historial.TryGetValue(parte, out var value))
				{
					Debug.LogError("parte " + parte.name + " Stay. Pero no estaba registrada como estando adentro", this);
				}
				else
				{
					ActualizarJoint(parte, deepMod, value);
				}
			}
			catch (Exception ex)
			{
				Debug.LogWarning("exepcion en Penetraciones_onPenetrationStay: " + ex.Message, base.gameObject);
				throw ex;
			}
		}

		public void OnPenetrationExit(PenisPart parte)
		{
			OnPenetrationExit(parte, GetDeepMod(parte));
		}

		public void OnPenetrationExit(PenisPart parte, float deepMod)
		{
			try
			{
				if (m_historial.TryGetValue(parte, out var value))
				{
					m_historial.Remove(parte);
					DestroyJoint(value);
				}
			}
			catch (Exception ex)
			{
				Debug.LogWarning("exepcion en Penetraciones_onPenetrationOut: " + ex.Message, base.gameObject);
				throw ex;
			}
		}

		public void OnPenetrationOut()
		{
			LimpiarJoints();
		}

		private void ActualizarJoint(PenisPart parte, float deepMod, ConfigurableJoint joint)
		{
			SetJointDrivers(joint, parte, deepMod);
		}

		private ConfigurableJoint GetJoint(PenisPart parte)
		{
			return m_hole.gameObject.AddComponent<ConfigurableJoint>();
		}

		private void ConfigurarJoint(ConfigurableJoint joint, PenisPart parte, float deepMod)
		{
			Rigidbody physicBone = parte.physicBone;
			joint.swapBodies = true;
			PenisPoint.Configuracion configuracion = parte.puntoConnectadoAEstaParte.configuracion;
			joint.axis = configuracion.jointAxisAdmin.localRightAxis;
			joint.secondaryAxis = configuracion.jointAxisAdmin.localUpAxis;
			joint.xMotion = ConfigurableJointMotion.Free;
			joint.yMotion = ConfigurableJointMotion.Free;
			joint.zMotion = ConfigurableJointMotion.Free;
			joint.angularXMotion = ConfigurableJointMotion.Free;
			joint.angularYMotion = ConfigurableJointMotion.Free;
			joint.angularZMotion = ConfigurableJointMotion.Free;
			joint.connectedBody = physicBone;
			joint.autoConfigureConnectedAnchor = false;
			joint.connectedAnchor = Vector3.zero;
			SetJointDrivers(joint, parte, deepMod);
			if (calcularTargetRotation)
			{
				Vector3 direction = ((!m_partsPenetratesInversed) ? parte.worldForward : (-parte.worldForward));
				Vector3 direction2 = -m_hole.TransformDirection(m_localHoleOutDirection);
				Vector3 worldUp = parte.worldUp;
				Vector3 forward = joint.transform.InverseTransformDirection(direction);
				Vector3 forward2 = joint.transform.InverseTransformDirection(direction2);
				Vector3 upwards = joint.transform.InverseTransformDirection(worldUp);
				Vector3 upwards2 = joint.transform.InverseTransformDirection(worldUp);
				Quaternion rotation = Quaternion.LookRotation(forward, upwards);
				Quaternion quaternion = Quaternion.LookRotation(forward2, upwards2);
				joint.targetRotation = quaternion * Quaternion.Inverse(rotation);
			}
		}

		private void SetJointDrivers(ConfigurableJoint joint, PenisPart parte, float deepMod)
		{
			Rigidbody physicBone = parte.physicBone;
			float mod = 1f;
			bool alMaximo = true;
			if (configuracionV2.suavizarAlEntrarHole)
			{
				mod = GetCurrentModDeEntrada(parte, deepMod, configuracionV2.suavizacion, out alMaximo);
			}
			float mod2 = 1f;
			bool alMaximo2 = true;
			if (configuracionV2.suavizarAlEntrarHoleAngular)
			{
				mod2 = GetCurrentModDeEntrada(parte, deepMod, configuracionV2.suavizacionAngular, out alMaximo2);
			}
			float num = zDamperMod;
			float toSpring = MathfExtension.LerpConMedio(0f, configuracionV2.zDriveDamperToSpring * 0.1f, configuracionV2.zDriveDamperToSpring, zDriveDamperToSpringWeigth);
			joint.xDrive = PenetrationJointCreator.GetDrive(configuracionV2.xDriveMassMod, configuracionV2.xDriveSpring, configuracionV2.xSpringToDamper, physicBone.mass, mod);
			joint.yDrive = PenetrationJointCreator.GetDrive(configuracionV2.yDriveMassMod, configuracionV2.yDriveSpring, configuracionV2.ySpringToDamper, physicBone.mass, mod);
			joint.zDrive = PenetrationJointCreator.GetZDrive(configuracionV2.zDriveMassMod, configuracionV2.zDriveDamperV2 * num, physicBone.mass, mod, toSpring);
			joint.angularXDrive = PenetrationJointCreator.GetDrive(configuracionV2.xAngularDriveMassMod, configuracionV2.xAngularDriveSpring, configuracionV2.xAngularSpringToDamper, physicBone.mass, mod2);
			joint.angularYZDrive = PenetrationJointCreator.GetDrive(configuracionV2.yzAngularDriveMassMod, configuracionV2.yzAngularDriveSpring, configuracionV2.yzAngularSpringToDamper, physicBone.mass, mod2);
			if (configuracionV2.lockAngularSiMaxAlcanzado && alMaximo2)
			{
				JointDrive angularYZDrive = (joint.angularXDrive = new JointDrive
				{
					maximumForce = 3.402823E+38f,
					positionSpring = 1E+21f
				});
				joint.angularYZDrive = angularYZDrive;
			}
		}

		private float GetCurrentModDeEntrada(PenisPart parte, float deepMod, Suavizacion suavizacion, out bool alMaximo)
		{
			alMaximo = true;
			float num = ((!(deepMod >= suavizacion.penetracionDeParteWParaMaxValores)) ? Mathf.InverseLerp(0f, suavizacion.penetracionDeParteWParaMaxValores, deepMod).InPow(suavizacion.inPower) : 1f);
			alMaximo = num >= 1f;
			return num;
		}

		protected override CustomMonobehaviourBotonConfig Boton2()
		{
			return new CustomMonobehaviourBotonConfig
			{
				text = "Limpiar joints",
				editorTimeVisible = false
			};
		}

		protected override void OnAplicar2()
		{
			base.OnAplicar2();
			LimpiarJoints();
		}
	}
}

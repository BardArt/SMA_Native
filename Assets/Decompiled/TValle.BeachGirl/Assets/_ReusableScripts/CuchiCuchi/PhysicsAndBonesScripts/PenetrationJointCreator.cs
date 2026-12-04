using System;
using System.Collections.Generic;
using Assets.TValle.BeachGirl;
using Assets._ReusableScripts.CuchiCuchi.PhysicsAndBonesScripts.Penises;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.PhysicsAndBonesScripts
{
	public class PenetrationJointCreator : CustomMonobehaviour
	{
		public delegate void GetConeTrayecotiaDataForDriverConfigHandler(Vector3 worldPoint, out Vector3 worldPointProyectedToEndStart, out float worldConeRadiusAtPoint, out Vector3 worldStartPoint, out Vector3 worldEndPoint, out Vector3 worldNormal, out Vector3 worldConePoint, out float coneAngle, out float worldConeMaxRadius);

		[Serializable]
		public class ConfiguracionConeTrayectorias
		{
			public bool useToUpdateDrivers;

			public float driveMultiplier = 5f;

			public float angularDriveMultiplier = 5f;

			public float minWeigth = 0.01f;

			public float maxLocalDistanceFromCone = 0.01f;
		}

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

			public float xAngularDriveSpring = 150f;

			public float xAngularSpringToDamper = 0.15f;

			public float yzAngularDriveSpring = 150f;

			public float yzAngularSpringToDamper = 0.15f;

			public bool lockAngularSiMaxAlcanzado = true;

			[Header("suavizado del joint")]
			public bool suavizarAlEntrarHole = true;

			public Suavizacion suavizacion = new Suavizacion
			{
				penetracionDeParteWParaMaxValores = 0.99f,
				inPower = 2f,
				mod = 1f
			};

			[Header("suavizado del joint")]
			public bool suavizarAlEntrarHoleAngular = true;

			public Suavizacion suavizacionAngular = new Suavizacion
			{
				penetracionDeParteWParaMaxValores = 0.99f,
				inPower = 2f,
				mod = 1f
			};

			[Header("endurecido del joint")]
			public bool endurecerAlPasarMaxProfundidadVirtual = true;

			public bool devolverAlPasarMaxProfundidadVirtual = true;

			public bool endurecerAlPasarMaxAperturaVirtual = true;

			[Header("hard points")]
			[Range(0f, 1f)]
			public float hardPointsMiddle = 0.75f;

			public float hardPointsSpring = 5f;

			public float hardPointsDamper = 25f;

			public float hardPointsInInPower = 3f;

			public float hardPointsOutOutPower = 3f;
		}

		public const float fondoHardPointRadiusMod = 0.2f;

		public float zDamperMod = 1f;

		public bool debug;

		public bool calcularTargetRotation = true;

		private bool m_initiated;

		private Penetraciones m_penetraciones;

		public Configuracion configuracion = new Configuracion();

		public ConfiguracionConeTrayectorias configuracionConeTrayectorias = new ConfiguracionConeTrayectorias();

		private Dictionary<PenisPart, ConfigurableJoint> m_historial = new Dictionary<PenisPart, ConfigurableJoint>();

		private Dictionary<PenisPart, ConfigurableJoint> m_historialAdentroDesactivados = new Dictionary<PenisPart, ConfigurableJoint>();

		private GetConeTrayecotiaDataForDriverConfigHandler m_GetTrayectoriaData;

		private static List<PenisPart> m_TEMP_toClean = new List<PenisPart>();

		public void FlagUpdateDriversConConeTrayectorias(GetConeTrayecotiaDataForDriverConfigHandler getTrayectoriaData)
		{
			m_GetTrayectoriaData = getTrayectoriaData;
		}

		public void Init(Penetraciones penetraciones)
		{
			if (m_initiated)
			{
				throw new InvalidOperationException();
			}
			m_initiated = true;
			m_penetraciones = penetraciones;
			m_penetraciones.isDebug = debug;
			penetraciones.onPenetrationEnter += Penetraciones_onPenetrationEnter;
			penetraciones.onPenetrationStay += Penetraciones_onPenetrationStay;
			penetraciones.onPenetrationOut += Penetraciones_onPenetrationOut;
			penetraciones.peneOut += Penetraciones_peneOut;
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			LimpiarJointsAll();
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			if (!quitting)
			{
				m_penetraciones.onPenetrationEnter -= Penetraciones_onPenetrationEnter;
				m_penetraciones.onPenetrationStay -= Penetraciones_onPenetrationStay;
				m_penetraciones.onPenetrationOut -= Penetraciones_onPenetrationOut;
				m_penetraciones.peneOut -= Penetraciones_peneOut;
			}
		}

		private void Penetraciones_peneOut(IPeneConPartes pene, Penetraciones penetracionesChecker)
		{
			LimpiarJointsDe(pene);
		}

		public void LimpiarJointsDe(IPeneConPartes pene)
		{
			try
			{
				foreach (KeyValuePair<PenisPart, ConfigurableJoint> historialAdentroDesactivado in m_historialAdentroDesactivados)
				{
					if (historialAdentroDesactivado.Key.pene == pene)
					{
						m_TEMP_toClean.Add(historialAdentroDesactivado.Key);
						DestroyJoint(historialAdentroDesactivado.Value);
					}
				}
				for (int i = 0; i < m_TEMP_toClean.Count; i++)
				{
					m_historialAdentroDesactivados.Remove(m_TEMP_toClean[i]);
				}
				m_TEMP_toClean.Clear();
				foreach (KeyValuePair<PenisPart, ConfigurableJoint> item in m_historial)
				{
					if (item.Key.pene == pene)
					{
						m_TEMP_toClean.Add(item.Key);
						DestroyJoint(item.Value);
					}
				}
				for (int j = 0; j < m_TEMP_toClean.Count; j++)
				{
					m_historial.Remove(m_TEMP_toClean[j]);
				}
			}
			finally
			{
				m_TEMP_toClean.Clear();
			}
		}

		public void LimpiarJointsAll()
		{
			foreach (KeyValuePair<PenisPart, ConfigurableJoint> historialAdentroDesactivado in m_historialAdentroDesactivados)
			{
				DestroyJoint(historialAdentroDesactivado.Value);
			}
			m_historialAdentroDesactivados.Clear();
			foreach (KeyValuePair<PenisPart, ConfigurableJoint> item in m_historial)
			{
				DestroyJoint(item.Value);
			}
			m_historial.Clear();
		}

		private void Penetraciones_onPenetrationEnter(PenisPart parte, PenisPartHit hit, Penetraciones penetracionesChecker)
		{
			try
			{
				onPenetrationEnter(parte, hit, penetracionesChecker);
			}
			catch (Exception ex)
			{
				Debug.LogWarning("exepcion en Penetraciones_onPenetrationEnter: " + ex.Message, base.gameObject);
				throw ex;
			}
		}

		private void onPenetrationEnter(PenisPart parte, PenisPartHit hit, Penetraciones penetracionesChecker)
		{
			ConfigurableJoint configurableJoint = null;
			try
			{
				if (m_historialAdentroDesactivados.ContainsKey(parte))
				{
					if (debug)
					{
						MonoBehaviour.print("parte " + parte.name + " entro. Pero NO se creara joint por q esta parte ya estaba adentro");
					}
					configurableJoint = m_historialAdentroDesactivados[parte];
					m_historialAdentroDesactivados.Remove(parte);
					ActualizarJoint(parte, hit, configurableJoint);
				}
				else
				{
					if (debug)
					{
						MonoBehaviour.print("parte " + parte.name + " entro.");
					}
					configurableJoint = GetJoint(parte, penetracionesChecker.hole);
					ConfigurarJoint(configurableJoint, parte, penetracionesChecker.hole, hit);
				}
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

		private void Penetraciones_onPenetrationStay(PenisPart parte, PenisPartHit hit, Penetraciones penetracionesChecker)
		{
			try
			{
				if (!m_historial.TryGetValue(parte, out var value))
				{
					Debug.LogError("parte " + parte.name + " Stay. Pero no estaba registrada como estando adentro", this);
				}
				else
				{
					ActualizarJoint(parte, hit, value);
				}
			}
			catch (Exception ex)
			{
				Debug.LogWarning("exepcion en Penetraciones_onPenetrationStay: " + ex.Message, base.gameObject);
				throw ex;
			}
		}

		private void Penetraciones_onPenetrationOut(PenisPart parte, PenisPartHit hit, Penetraciones penetracionesChecker)
		{
			try
			{
				if (debug)
				{
					MonoBehaviour.print("parte " + parte.name + " salio.");
				}
				if (!m_historial.TryGetValue(parte, out var value))
				{
					return;
				}
				bool flag = true;
				if (parte.GetCurrentState() == PenisPart.PenetrationState.adentroDesactivado && parte.currentPenetratingHole == m_penetraciones.hole)
				{
					if (debug)
					{
						MonoBehaviour.print("parte " + parte.name + " salio. Pero su joint No sera destruido, por q aun esta adentro");
					}
					flag = false;
					if (!m_historialAdentroDesactivados.ContainsKey(parte))
					{
						m_historialAdentroDesactivados.Add(parte, value);
					}
					ActualizarJoint(parte, hit, value);
				}
				m_historial.Remove(parte);
				if (flag)
				{
					m_historialAdentroDesactivados.Remove(parte);
					DestroyJoint(value);
				}
			}
			catch (Exception ex)
			{
				Debug.LogWarning("exepcion en Penetraciones_onPenetrationOut: " + ex.Message, base.gameObject);
				throw ex;
			}
		}

		private void DestroyJoint(ConfigurableJoint joint)
		{
			if ((bool)joint)
			{
				UnityEngine.Object.Destroy(joint);
			}
		}

		private ConfigurableJoint GetJoint(PenisPart parte, BoneStretchedChain hole)
		{
			return hole.centroDePuntos.gameObject.AddComponent<ConfigurableJoint>();
		}

		private float GetCurrentModDeEntrada(PenisPartHit hit, PenisPart parte, Suavizacion suavizacion, out bool alMaximo)
		{
			alMaximo = true;
			if (hit == null)
			{
				return 1f;
			}
			float num = ((!(parte.deepMod >= suavizacion.penetracionDeParteWParaMaxValores)) ? Mathf.InverseLerp(0f, suavizacion.penetracionDeParteWParaMaxValores, parte.deepMod).InPow(suavizacion.inPower) : 1f);
			alMaximo = num >= 1f;
			return num;
		}

		private float GetCurrentModDeProfundidad()
		{
			float penetratedDepthLocalInternals = m_penetraciones.hole.estadoDePuntos.actualLocal.penetratedDepthLocalInternals;
			float maxProfundidadPhysicsLocal = m_penetraciones.hole.maxProfundidadPhysicsLocal;
			float num = GetCurrentModDeProfundidad(penetratedDepthLocalInternals, maxProfundidadPhysicsLocal, maxProfundidadPhysicsLocal * 0.2f, 0.5f, 1f, 1f);
			for (int i = 0; i < m_penetraciones.hole.hardPointsList.Count; i++)
			{
				HoleVirtualHardPoint holeVirtualHardPoint = m_penetraciones.hole.hardPointsList[i];
				float currentModDeProfundidad = GetCurrentModDeProfundidad(penetratedDepthLocalInternals, holeVirtualHardPoint.GetProfundidadLocalFromInternals(), holeVirtualHardPoint.GetLocalRadiusFromInternals(), configuracion.hardPointsMiddle, configuracion.hardPointsInInPower, configuracion.hardPointsOutOutPower, configuracion.hardPointsDamper * holeVirtualHardPoint.resistenciaMod, configuracion.hardPointsDamper * holeVirtualHardPoint.passResistenciaMod);
				num = Mathf.Max(num, currentModDeProfundidad);
			}
			return num;
		}

		private float GetCurrentModDeProfundidadSpring()
		{
			float penetratedDepthLocalInternals = m_penetraciones.hole.estadoDePuntos.actualLocal.penetratedDepthLocalInternals;
			float maxProfundidadPhysicsLocal = m_penetraciones.hole.maxProfundidadPhysicsLocal;
			float num = GetCurrentModDeProfundidadSpring(penetratedDepthLocalInternals, maxProfundidadPhysicsLocal, maxProfundidadPhysicsLocal * 0.2f, 0.5f, 1f, 1f, configuracion.zDriveDamperToSpring * 0.1f, configuracion.zDriveDamperToSpring);
			for (int i = 0; i < m_penetraciones.hole.hardPointsList.Count; i++)
			{
				HoleVirtualHardPoint holeVirtualHardPoint = m_penetraciones.hole.hardPointsList[i];
				num = Mathf.Max(num, GetCurrentModDeProfundidadSpring(penetratedDepthLocalInternals, holeVirtualHardPoint.GetProfundidadLocalFromInternals(), holeVirtualHardPoint.GetLocalRadiusFromInternals(), configuracion.hardPointsMiddle, configuracion.hardPointsInInPower, configuracion.hardPointsOutOutPower, configuracion.hardPointsSpring * holeVirtualHardPoint.resistenciaMod, 0f));
			}
			return num;
		}

		private static float GetCurrentModDeProfundidad(float currentPenetractionDistance, float hardPointDistance, float hardPointRange, float centerPointMod, float inInPwr, float outOutPwr, float onSpotHardness = 10f, float onPassedHardness = 2000f)
		{
			float num = hardPointDistance - hardPointRange;
			float num2 = hardPointDistance + hardPointRange;
			float middle = num + (num2 - num) * centerPointMod;
			float x = MathfExtension.InverseLerpConMedio(num, middle, num2, currentPenetractionDistance);
			x = x.InInOutOutPow(inInPwr, outOutPwr, 0.5f);
			return MathfExtension.LerpConMedio(1f, onSpotHardness, onPassedHardness, x);
		}

		private static float GetCurrentModDeProfundidadSpring(float currentPenetractionDistance, float hardPointDistance, float hardPointRange, float centerPointMod, float inInPwr, float outOutPwr, float onSpotSpring, float onPassedSpring)
		{
			float num = hardPointDistance - hardPointRange;
			float num2 = hardPointDistance + hardPointRange;
			float middle = num + (num2 - num) * centerPointMod;
			float x = MathfExtension.InverseLerpConMedio(num, middle, num2, currentPenetractionDistance);
			x = x.InInOutOutPow(inInPwr, outOutPwr, 0.5f);
			return MathfExtension.LerpConMedio(0f, onSpotSpring, onPassedSpring, x);
		}

		private float GetCurrentModDeAnchuraVirtual()
		{
			float maxAnchuraVirtualLocal = m_penetraciones.hole.maxAnchuraVirtualLocal;
			float maxLimpiaLocalInternals = m_penetraciones.hole.estadoDePuntos.actualLocal.maxLimpiaLocalInternals;
			float num = MathfExtension.InverseLerpConMedio(maxAnchuraVirtualLocal * 0.333f, maxAnchuraVirtualLocal, maxAnchuraVirtualLocal * 1.5f, maxLimpiaLocalInternals);
			if (num == 0.5f)
			{
				return 1f;
			}
			if (num > 0.5f)
			{
				num = Mathf.InverseLerp(0.5f, 1f, num);
				num = num.InPow(2f);
				return Mathf.Lerp(1f, 6f, num);
			}
			if (num < 0.5f)
			{
				num = Mathf.InverseLerp(0f, 0.5f, num);
				num = num.OutPow(2f);
				return Mathf.Lerp(0.333f, 1f, num);
			}
			return 1f;
		}

		private void ActualizarJoint(PenisPart parte, PenisPartHit hit, ConfigurableJoint joint)
		{
			SetJointDrivers(joint, parte, hit);
		}

		private void SetJointDrivers(ConfigurableJoint joint, PenisPart parte, PenisPartHit hit)
		{
			if (configuracionConeTrayectorias.useToUpdateDrivers && m_GetTrayectoriaData != null)
			{
				SetJointDriversConTrayectorias(joint, parte, hit);
			}
			else
			{
				SetJointDriversV1(joint, parte, hit);
			}
		}

		private void SetJointDriversConTrayectorias(ConfigurableJoint joint, PenisPart parte, PenisPartHit hit)
		{
			Rigidbody physicBone = parte.physicBone;
			float num = 1f;
			bool alMaximo = true;
			if (configuracion.suavizarAlEntrarHole)
			{
				num = GetCurrentModDeEntrada(hit, parte, configuracion.suavizacion, out alMaximo);
			}
			float num2 = 1f;
			bool alMaximo2 = true;
			if (configuracion.suavizarAlEntrarHoleAngular)
			{
				num2 = GetCurrentModDeEntrada(hit, parte, configuracion.suavizacionAngular, out alMaximo2);
			}
			float num3 = zDamperMod;
			if (configuracion.endurecerAlPasarMaxProfundidadVirtual)
			{
				num3 = Mathf.Max(num3, GetCurrentModDeProfundidad());
			}
			if (configuracion.endurecerAlPasarMaxAperturaVirtual)
			{
				num3 *= GetCurrentModDeAnchuraVirtual();
			}
			float toSpring = 0f;
			if (configuracion.devolverAlPasarMaxProfundidadVirtual)
			{
				toSpring = GetCurrentModDeProfundidadSpring();
			}
			Vector3 lastColliderTipWorldPosition = parte.complementoCollider.GetLastColliderTipWorldPosition();
			m_GetTrayectoriaData(lastColliderTipWorldPosition, out var worldPointProyectedToEndStart, out var worldConeRadiusAtPoint, out var _, out var _, out var worldNormal, out var worldConePoint, out var coneAngle, out var _);
			float num4 = Mathf.Min(worldConeRadiusAtPoint, parte.maxWorldRadius) * 0.99f;
			Vector3 vector = lastColliderTipWorldPosition - worldPointProyectedToEndStart;
			vector = ((vector == Vector3.zero) ? m_penetraciones.hole.worldUpHoleDirection : vector.normalized);
			Vector3 vector2 = lastColliderTipWorldPosition + vector * num4;
			float value = Vector3.Distance(Math3d.ProjectPointOnConeSurfaceOrInside(worldNormal, worldConePoint, coneAngle, vector2, debugDraw: false), vector2) / m_penetraciones.hole.worldScaleReal;
			float t = Mathf.InverseLerp(0f, configuracionConeTrayectorias.maxLocalDistanceFromCone, value);
			t = Mathf.Lerp(configuracionConeTrayectorias.minWeigth, 1f, t);
			float mod = t * num;
			float mod2 = t * num2;
			joint.xDrive = GetDrive(configuracion.xDriveMassMod, configuracion.xDriveSpring * configuracionConeTrayectorias.driveMultiplier, configuracion.xSpringToDamper, physicBone.mass, mod);
			joint.yDrive = GetDrive(configuracion.yDriveMassMod, configuracion.yDriveSpring * configuracionConeTrayectorias.driveMultiplier, configuracion.ySpringToDamper, physicBone.mass, mod);
			joint.zDrive = GetZDrive(configuracion.zDriveMassMod, configuracion.zDriveDamperV2 * num3, physicBone.mass, mod, toSpring);
			joint.angularXDrive = GetDrive(configuracion.xAngularDriveMassMod, configuracion.xAngularDriveSpring * configuracionConeTrayectorias.angularDriveMultiplier, configuracion.xAngularSpringToDamper, physicBone.mass, mod2);
			joint.angularYZDrive = GetDrive(configuracion.yzAngularDriveMassMod, configuracion.yzAngularDriveSpring * configuracionConeTrayectorias.angularDriveMultiplier, configuracion.yzAngularSpringToDamper, physicBone.mass, mod2);
		}

		private void SetJointDriversV1(ConfigurableJoint joint, PenisPart parte, PenisPartHit hit)
		{
			Rigidbody physicBone = parte.physicBone;
			float mod = 1f;
			bool alMaximo = true;
			if (configuracion.suavizarAlEntrarHole)
			{
				mod = GetCurrentModDeEntrada(hit, parte, configuracion.suavizacion, out alMaximo);
			}
			float mod2 = 1f;
			bool alMaximo2 = true;
			if (configuracion.suavizarAlEntrarHoleAngular)
			{
				mod2 = GetCurrentModDeEntrada(hit, parte, configuracion.suavizacionAngular, out alMaximo2);
			}
			float num = zDamperMod;
			if (configuracion.endurecerAlPasarMaxProfundidadVirtual)
			{
				num = Mathf.Max(num, GetCurrentModDeProfundidad());
			}
			if (configuracion.endurecerAlPasarMaxAperturaVirtual)
			{
				num *= GetCurrentModDeAnchuraVirtual();
			}
			float toSpring = 0f;
			if (configuracion.devolverAlPasarMaxProfundidadVirtual)
			{
				toSpring = GetCurrentModDeProfundidadSpring();
			}
			joint.xDrive = GetDrive(configuracion.xDriveMassMod, configuracion.xDriveSpring, configuracion.xSpringToDamper, physicBone.mass, mod);
			joint.yDrive = GetDrive(configuracion.yDriveMassMod, configuracion.yDriveSpring, configuracion.ySpringToDamper, physicBone.mass, mod);
			joint.zDrive = GetZDrive(configuracion.zDriveMassMod, configuracion.zDriveDamperV2 * num, physicBone.mass, mod, toSpring);
			joint.angularXDrive = GetDrive(configuracion.xAngularDriveMassMod, configuracion.xAngularDriveSpring, configuracion.xAngularSpringToDamper, physicBone.mass, mod2);
			joint.angularYZDrive = GetDrive(configuracion.yzAngularDriveMassMod, configuracion.yzAngularDriveSpring, configuracion.yzAngularSpringToDamper, physicBone.mass, mod2);
			if (configuracion.lockAngularSiMaxAlcanzado && alMaximo2)
			{
				JointDrive angularYZDrive = (joint.angularXDrive = new JointDrive
				{
					maximumForce = 3.402823E+38f,
					positionSpring = 1E+21f
				});
				joint.angularYZDrive = angularYZDrive;
			}
		}

		private void ConfigurarJoint(ConfigurableJoint joint, PenisPart parte, BoneStretchedChain hole, PenisPartHit hit)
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
			SetJointDrivers(joint, parte, hit);
			if (calcularTargetRotation)
			{
				Vector3 worldForward = parte.worldForward;
				Vector3 direction = -hole.worldOutHoleDirection;
				Vector3 worldUp = parte.worldUp;
				Vector3 forward = joint.transform.InverseTransformDirection(worldForward);
				Vector3 forward2 = joint.transform.InverseTransformDirection(direction);
				Vector3 upwards = joint.transform.InverseTransformDirection(worldUp);
				Vector3 upwards2 = joint.transform.InverseTransformDirection(worldUp);
				Quaternion rotation = Quaternion.LookRotation(forward, upwards);
				Quaternion quaternion = Quaternion.LookRotation(forward2, upwards2);
				joint.targetRotation = quaternion * Quaternion.Inverse(rotation);
			}
		}

		public static JointDrive GetZDrive(float massMod, float damper, float mass, float mod, float toSpring)
		{
			JointDrive drive = new JointDrive
			{
				positionSpring = 0f
			};
			if (float.IsPositiveInfinity(damper))
			{
				drive.positionDamper = float.MaxValue;
				if (toSpring > 0f && toSpring < 1f)
				{
					drive.positionSpring = float.MaxValue * toSpring;
				}
				else
				{
					drive.positionSpring = float.MaxValue;
				}
			}
			else
			{
				drive.positionDamper = Mathf.Lerp(damper, mass * damper, massMod) * mod;
				drive.positionSpring = drive.positionDamper * toSpring;
			}
			drive.maximumForce = 3.402823E+38f;
			FixJointDrive(ref drive);
			return drive;
		}

		public static JointDrive GetDrive(float massMod, float spring, float springToDamperMod, float mass, float mod)
		{
			JointDrive drive = default(JointDrive);
			float num = Mathf.Lerp(spring, mass * spring, massMod);
			drive.positionSpring = num * mod;
			drive.positionDamper = num * springToDamperMod * mod;
			drive.maximumForce = 3.402823E+38f;
			FixJointDrive(ref drive);
			return drive;
		}

		private static JointDrive GetDriveV2(float massMod, float spring, float springToDamperMod, float mass, float springMod, float damperMod)
		{
			JointDrive drive = default(JointDrive);
			float num = Mathf.Lerp(spring, mass * spring, massMod);
			drive.positionSpring = num * springMod;
			drive.positionDamper = num * springToDamperMod * damperMod;
			drive.maximumForce = 3.402823E+38f;
			FixJointDrive(ref drive);
			return drive;
		}

		private static void FixJointDrive(ref JointDrive drive)
		{
			drive.maximumForce = Mathf.Clamp(drive.maximumForce, float.MinValue, float.MaxValue);
			drive.positionSpring = Mathf.Clamp(drive.positionSpring, float.MinValue, float.MaxValue);
			drive.positionDamper = Mathf.Clamp(drive.positionDamper, float.MinValue, float.MaxValue);
		}
	}
}

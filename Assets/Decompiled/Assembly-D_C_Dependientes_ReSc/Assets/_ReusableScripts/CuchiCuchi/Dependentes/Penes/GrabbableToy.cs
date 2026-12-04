using System;
using System.Collections;
using Assets.SystemasConstraints._Abstract;
using Assets.TValle.BeachGirl.Runtime.Characteres;
using Assets.TValle.BeachGirl.Runtime.Males;
using Assets.TValle.BeachGirl.Runtime.Penes;
using Assets.TValle.BeachGirl.Runtime.PhysicsScripts;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Props;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Skins;
using Assets._ReusableScripts.CuchiCuchi.PhysicsAndBonesScripts;
using Assets._ReusableScripts.Globales.Updater;
using Assets._ReusableScripts.Miscellaneous;
using Assets._ReusableScripts.PhysicsScripts;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Penes
{
	public class GrabbableToy : GrabbableDefinedProp, IGrabableToy, IGrabableProp, IDefinedProp
	{
		[Header("Toy")]
		private Func<float> m_basePartMassGetter;

		[SerializeField]
		[ReadOnlyUI]
		private Toy m_toyPenis;

		[SerializeField]
		[ReadOnlyUI]
		private BaseTrasnFormCopiador[] m_followers;

		private GlobalUpdater.Corrutina m_followPenetratedHoleCorutina;

		[Header("Penetrating")]
		[SerializeField]
		private float m_depenetrationForceModV3 = 0.01f;

		[SerializeField]
		private float m_depenetrationDamperV3 = 12f;

		[SerializeField]
		private float m_depenetrationMaxSpeedV3 = 0.1f;

		[SerializeField]
		[ReadOnlyUI]
		private BoneStretchedChain m_currentHole;

		[SerializeField]
		[ReadOnlyUI]
		private SkinCollisionForceTransfer m_currentHoleOwnerForces;

		[SerializeField]
		[ReadOnlyUI]
		private float m_depenetrationVelocidadAcumulada;

		[Header("Sensor")]
		[SerializeField]
		private Transform m_sensorBase;

		protected EmulatedSphereTrigger m_baseSensorSphere;

		public override Transform physcisRoot
		{
			get
			{
				if (!base.isStared)
				{
					return base.physcisRoot;
				}
				return m_toyPenis.penisLinearChain.transform;
			}
		}

		public override Transform skeletonRoot
		{
			get
			{
				if (!base.isStared)
				{
					return base.skeletonRoot;
				}
				return m_toyPenis.penisLinearChain.puntoBaseTransform;
			}
		}

		public override float worldLength
		{
			get
			{
				if (!base.isStared)
				{
					return base.worldLength;
				}
				return m_toyPenis.worldLength;
			}
		}

		public Toy toy => m_toyPenis;

		public Transform sensorBase => m_sensorBase;

		public float sensorBaseWorldRadius => m_toyPenis.worldScaleIgnorandoEreccion * m_baseSensorSphere.radius;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_armatureRoot.GetComponentNotNull<ConstrainedSkeleton>().Reset();
			CharacterToyAdder component = GetComponent<CharacterToyAdder>();
			if (component == null)
			{
				throw new ArgumentNullException("adder", "adder null reference.");
			}
			if (component.wasAdded)
			{
				throw new InvalidOperationException("racing problem in toy");
			}
			component.afterAdded += OnToyPenisCreated;
			AwakeSensorsLogic();
			SetManualStart();
		}

		private void AwakeSensorsLogic()
		{
			if (m_sensorBase == null)
			{
				throw new ArgumentNullException("m_sensorBase", "m_sensorBase null reference.");
			}
			m_baseSensorSphere = m_sensorBase.GetComponent<EmulatedSphereTrigger>();
			if (m_baseSensorSphere == null)
			{
				throw new ArgumentNullException("m_baseSensorSphere", "m_baseSensorSphere null reference.");
			}
		}

		private void OnToyPenisCreated(BehaviourAdder obj)
		{
			m_basePartMassGetter = (obj as CharacterToyAdder).PelvisMassGetter();
			m_toyPenis = (Toy)obj.addedResult;
			m_toyPenis.tipoDeProp = m_tipoDeProrp;
			m_followers = m_armatureRoot.GetComponentsInChildren<BaseTrasnFormCopiador>();
			ManualStart();
		}

		protected override void OnGrabedR(Interaccion obj)
		{
			if (!m_toyPenis.isPenetrating)
			{
				SetGrabbedHierarchy(Side.R, obj, m_poserRtoationOffset, smoothHandRotOffset: true, 0f, 1f);
			}
			else
			{
				SetGrabbedHierarchyDelayed(Side.R, obj);
			}
		}

		protected override void OnDropedR(Interaccion obj)
		{
			if (!m_toyPenis.IsPenetratingHole(out var hole))
			{
				SetNotGrabbedHierarchy();
			}
			else
			{
				SetNotGrabbedButActivatedHierarchy(obj, hole);
			}
		}

		protected override void Pre_SetNotGrabbedHierarchy()
		{
			base.Pre_SetNotGrabbedHierarchy();
			StopSavingHoleForces();
			m_followPenetratedHoleCorutina?.Stop();
			m_followPenetratedHoleCorutina = null;
			ForcedFixedJoint component = m_toyPenis.penisLinearChain.rootPunto.jointRigidbody.GetComponent<ForcedFixedJoint>();
			if (component != null)
			{
				UnityEngine.Object.Destroy(component);
			}
			m_followers.ForEach(delegate(BaseTrasnFormCopiador f)
			{
				f.ResetPose();
				f.enabled = false;
			});
		}

		protected override void On_SetNotGrabbedHierarchy(Vector3 pos, Quaternion rot, Vector3 scale)
		{
			base.On_SetNotGrabbedHierarchy(pos, rot, scale);
			m_toyPenis.transform.parent = m_root;
			m_toyPenis.penisLinearChain.rootPointEsKinematico = true;
			m_toyPenis.gameObject.SetActive(value: false);
			m_toyPenis.transform.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
			m_toyPenis.transform.localScale = Vector3.one;
		}

		protected override void Post_SetNotGrabbedHierarchy()
		{
			base.Post_SetNotGrabbedHierarchy();
			m_toyPenis.penisLinearChain.FixPointsEnOrdenAsc();
		}

		protected override void Pre_SetGrabbedHierarchyDelayed(Side side, Interaccion obj)
		{
			base.Pre_SetGrabbedHierarchyDelayed(side, obj);
		}

		protected override void On_SetGrabbedHierarchyDelayed(Side side, Interaccion obj)
		{
			base.On_SetGrabbedHierarchyDelayed(side, obj);
			m_toyPenis.penisLinearChain.rootPointEsKinematico = true;
			m_toyPenis.penisLinearChain.rootPunto.jointRigidbody.isKinematic = true;
		}

		protected override void Post_SetGrabbedHierarchyDelayed(Side side, Interaccion obj)
		{
			base.Post_SetGrabbedHierarchyDelayed(side, obj);
		}

		protected override void Pre_SetGrabbedHierarchy(Side side, Interaccion obj, Quaternion handRotOffset, bool smoothHandRotOffset, float poseInSmothTime, float resetHandUserPosesSmoothTime)
		{
			base.Pre_SetGrabbedHierarchy(side, obj, handRotOffset, smoothHandRotOffset, poseInSmothTime, resetHandUserPosesSmoothTime);
			StopSavingHoleForces();
			m_followPenetratedHoleCorutina?.Stop();
			m_followPenetratedHoleCorutina = null;
		}

		protected override void On_SetGrabbedHierarchy(Rigidbody muscleRigid, Vector3 pos, Quaternion rot, Vector3 scale, Side side, Interaccion obj, Quaternion handRotOffset, bool smoothHandRotOffset, float poseInSmothTime, float resetHandUserPosesSmoothTime)
		{
			base.On_SetGrabbedHierarchy(muscleRigid, pos, rot, scale, side, obj, handRotOffset, smoothHandRotOffset, poseInSmothTime, resetHandUserPosesSmoothTime);
			m_toyPenis.transform.parent = muscleRigid.transform;
			m_toyPenis.penisLinearChain.rootPointEsKinematico = false;
			m_toyPenis.penisLinearChain.rootPunto.jointRigidbody.isKinematic = false;
			m_toyPenis.penisLinearChain.rootPunto.jointRigidbody.useGravity = false;
			m_toyPenis.transform.SetPositionAndRotation(pos, rot);
			m_toyPenis.transform.localScale = scale;
			m_followers.ForEach(delegate(BaseTrasnFormCopiador f)
			{
				f.InverseFollow();
			});
			m_toyPenis.gameObject.SetActive(value: true);
			m_toyPenis.penisLinearChain.rootPunto.jointRigidbody.mass = m_basePartMassGetter();
			m_followers.ForEach(delegate(BaseTrasnFormCopiador f)
			{
				f.enabled = true;
			});
		}

		protected override void Post_SetGrabbedHierarchy(Rigidbody muscleRigid, Side side, Interaccion obj, Quaternion handRotOffset, bool smoothHandRotOffset, float poseInSmothTime, float resetHandUserPosesSmoothTime)
		{
			base.Post_SetGrabbedHierarchy(muscleRigid, side, obj, handRotOffset, smoothHandRotOffset, poseInSmothTime, resetHandUserPosesSmoothTime);
			ForcedFixedJoint forcedFixedJoint = m_toyPenis.penisLinearChain.rootPunto.jointRigidbody.gameObject.AddComponent<ForcedFixedJoint>();
			forcedFixedJoint.connectedBody = muscleRigid;
			forcedFixedJoint.ManualStart();
			forcedFixedJoint.connectedMassScale = 5f;
			forcedFixedJoint.enabled = false;
			forcedFixedJoint.enabled = true;
		}

		protected override void Pre_SetNotGrabbedButActivatedHierarchy(Interaccion obj, object attachedTo)
		{
			base.Pre_SetNotGrabbedButActivatedHierarchy(obj, attachedTo);
			StartSavingHoleForces();
			m_followPenetratedHoleCorutina?.Stop();
			m_followPenetratedHoleCorutina = null;
			ForcedFixedJoint component = m_toyPenis.penisLinearChain.rootPunto.jointRigidbody.GetComponent<ForcedFixedJoint>();
			if (component != null)
			{
				UnityEngine.Object.Destroy(component);
			}
			BoneStretchedChain hole = attachedTo as BoneStretchedChain;
			m_followPenetratedHoleCorutina = GlobalUpdater.instancia.StartCorrutinaOnEvent(GlobalUpdater.UpdateType.lateUpdateAfterCameraController, this, FollorPenetratedHoleRutine(m_root, hole));
		}

		protected override void On_SetNotGrabbedButActivatedHierarchy(Vector3 pos, Quaternion rot, Vector3 scale, Interaccion obj, object attachedTo)
		{
			base.On_SetNotGrabbedButActivatedHierarchy(pos, rot, scale, obj, attachedTo);
			m_toyPenis.transform.parent = base.transform;
			m_toyPenis.penisLinearChain.rootPointEsKinematico = true;
			m_toyPenis.penisLinearChain.rootPunto.jointRigidbody.useGravity = false;
			m_toyPenis.penisLinearChain.rootPunto.jointRigidbody.isKinematic = true;
		}

		protected override void Post_SetNotGrabbedButActivatedHierarchy(Interaccion obj, object attachedTo)
		{
			base.Post_SetNotGrabbedButActivatedHierarchy(obj, attachedTo);
			m_followers.ForEach(delegate(BaseTrasnFormCopiador f)
			{
				f.ResetPose();
				f.enabled = true;
			});
		}

		private IEnumerator FollorPenetratedHoleRutine(Transform toy, IHole hole)
		{
			Transform entrada = hole.entrada;
			Vector3 localPosition = entrada.InverseTransformPoint(toy.position);
			Vector3 currentLocalPosition = localPosition;
			Vector3 localUpDir = entrada.InverseTransformDirection(toy.up);
			entrada.InverseTransformDirection(toy.forward);
			Vector3 localDepenetrationDir = entrada.InverseTransformDirection(hole.worldOutHoleDirection);
			Vector3 currentLocalDepenetrationDisplacement = Vector3.zero;
			Quaternion localRotation = Quaternion.Inverse(entrada.rotation) * toy.rotation;
			Quaternion currentLocalRotation = localRotation;
			float startWorldDistanceToyToHole = Vector3.Distance(toy.position, entrada.position);
			bool atRestPose = false;
			float? startDist = null;
			Vector3 SmoothDampVelocity = Vector3.zero;
			while (m_toyPenis.isPenetrating)
			{
				Vector3 worldOutHoleDirection = hole.worldOutHoleDirection;
				if (!atRestPose)
				{
					Vector3 position = entrada.position + worldOutHoleDirection * startWorldDistanceToyToHole;
					Vector3 vector = entrada.InverseTransformPoint(position);
					Quaternion quaternion = Quaternion.LookRotation(entrada.InverseTransformDirection(-worldOutHoleDirection), localUpDir);
					if (!startDist.HasValue)
					{
						startDist = Vector3.Distance(localPosition, vector);
					}
					currentLocalPosition = Vector3.SmoothDamp(currentLocalPosition, vector, ref SmoothDampVelocity, 0.075f);
					float t;
					if (startDist.Value > 0.0001f)
					{
						float num = Vector3.Distance(currentLocalPosition, vector);
						t = 1f - Mathf.Clamp01(num / startDist.Value);
					}
					else
					{
						t = 1f;
					}
					currentLocalRotation = Quaternion.Slerp(localRotation, quaternion, t);
					atRestPose = ExtendedMonoBehaviour.AlmostEqual(vector, currentLocalPosition) && ExtendedMonoBehaviour.AlmostEqual(quaternion, currentLocalRotation);
				}
				m_depenetrationVelocidadAcumulada *= Mathf.Exp((0f - m_depenetrationDamperV3) * Time.deltaTime);
				m_depenetrationVelocidadAcumulada = Mathf.Clamp(m_depenetrationVelocidadAcumulada, 0f, m_depenetrationMaxSpeedV3);
				float num2 = m_depenetrationVelocidadAcumulada * Time.deltaTime;
				currentLocalDepenetrationDisplacement += localDepenetrationDir * num2;
				m_depenetrationVelocidadAcumulada -= num2;
				Vector3 position2 = entrada.TransformPoint(currentLocalPosition + currentLocalDepenetrationDisplacement);
				Quaternion rotation = entrada.rotation * currentLocalRotation;
				toy.SetPositionAndRotation(position2, rotation);
				yield return null;
			}
			SetNotGrabbedHierarchy();
		}

		protected override bool FollowHandBone()
		{
			return !m_toyPenis.isPenetrating;
		}

		private void StartSavingHoleForces()
		{
			if (!m_toyPenis.IsPenetratingHole(out m_currentHole))
			{
				throw new InvalidOperationException();
			}
			if (m_currentHole != null)
			{
				m_currentHoleOwnerForces = m_currentHole.GetComponentInParent<SkinCollisionForceTransfer>();
				if (m_currentHoleOwnerForces != null)
				{
					m_currentHoleOwnerForces.onFuerzasPorPenetracion -= M_currentHoleOwnerForces_onFuerzasPorPenetracion;
					m_currentHoleOwnerForces.onFuerzasPorPenetracion += M_currentHoleOwnerForces_onFuerzasPorPenetracion;
				}
			}
		}

		private void StopSavingHoleForces()
		{
			if (m_currentHoleOwnerForces != null)
			{
				m_currentHoleOwnerForces.onFuerzasPorPenetracion -= M_currentHoleOwnerForces_onFuerzasPorPenetracion;
			}
			m_currentHole = null;
			m_currentHoleOwnerForces = null;
			m_depenetrationVelocidadAcumulada = 0f;
		}

		private void M_currentHoleOwnerForces_onFuerzasPorPenetracion(Vector3 point, Vector3 realForce, Vector3 usedForce, ColisionBasicaV2 collision, SkinCollisionForceTransfer sender)
		{
			if (m_currentHole == null)
			{
				sender.onFuerzasPorPenetracion -= M_currentHoleOwnerForces_onFuerzasPorPenetracion;
				StopSavingHoleForces();
			}
			else if (collision.colliderChocandonos.transform.IsChildOf(m_toyPenis.penisLinearChain.transform) && !(realForce.sqrMagnitude <= 0f))
			{
				Vector3 worldOutHoleDirection = m_currentHole.worldOutHoleDirection;
				realForce *= m_depenetrationForceModV3;
				Vector3 vector = realForce * -1f;
				vector /= m_toyPenis.totalMass + m_basePartMassGetter();
				m_depenetrationVelocidadAcumulada += Math3d.ProjectIfFacing(vector, worldOutHoleDirection).magnitude;
			}
		}
	}
}

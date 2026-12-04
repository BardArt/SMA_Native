using System;
using System.Collections.Generic;
using TValleCustomClases;
using UnityEngine;

namespace Assets.Base.Behaviours.Runtime
{
	public abstract class DeteccionDePuntosDeApoyoBase : CustomMonobehaviour
	{
		public interface IRagdoll
		{
			IReadOnlyList<Collider> GetCollidersDeMuscle(Transform bone);
		}

		[Serializable]
		public class PuntoMedio : PuntoBase
		{
			[Tooltip("Util para las manos q se pueden apoyar en todas las direcciones del bone")]
			public bool gravedadEsDireccionDeApoyoDelBone;

			public bool ambasDireccionesCheck;

			public float radiusMod = 2f;

			public float radiusModLargo = 1.75f;

			public float maxAngleContraGravedad = 75f;

			[Obsolete("", true)]
			private static RaycastHit[] m_hitsTemp = new RaycastHit[10];

			private static Collider[] m_collidersTemp = new Collider[50];

			private static RaycastHit[] m_hitsTemp2 = new RaycastHit[10];

			[NonSerialized]
			public Vector3 direccionDeApoyoDelBoneLocal;

			public Vector3 tocandoNormal;

			[NonSerialized]
			public bool ignorarDireccionDeApoyo;

			public Vector3 direccionDeApoyoDelBone => bone.TransformDirection(direccionDeApoyoDelBoneLocal);

			public override Vector3 normalDeApoyo => tocandoNormal;

			public PuntoMedio(Cadena owner, IReadOnlyList<Collider> Colliders, Animator anim, Transform bone, int layerMask)
				: base(owner, Colliders, anim, bone, layerMask)
			{
				direccionDeApoyoDelBoneLocal = base.initialLocalF;
			}

			protected sealed override void CheckCollider(Collider collider, Vector3 start, float ColliderRadius, ColliderTipo tipo, out bool apoyandoCollider, out bool overlapingCollider, out Collider apoyandoContra, out bool contraPropioCuerpo)
			{
				if (base.apoyado)
				{
					throw new NotSupportedException();
				}
				Transform transform = collider.transform;
				bool selfTieneRigid = collider.attachedRigidbody != null;
				apoyandoCollider = false;
				overlapingCollider = false;
				apoyandoContra = null;
				tocandoNormal = Vector3.zero;
				float num = transform.lossyScale.Escala();
				float radius = ColliderRadius * num * radiusMod;
				int num2 = 0;
				Vector3 to = direccionDeApoyoDelBone;
				try
				{
					num2 = Physics.OverlapSphereNonAlloc(start, radius, m_collidersTemp, m_layerMask, QueryTriggerInteraction.Ignore);
					_ = debugDraw;
					if (num2 == 0)
					{
						contraPropioCuerpo = false;
						overlapingCollider = false;
						apoyandoCollider = false;
						return;
					}
					for (int i = 0; i < num2; i++)
					{
						Collider collider2 = m_collidersTemp[i];
						if (ColliderEsHitValido(collider, collider2, selfTieneRigid, out var esHitContraPropioCuerpo))
						{
							Vector3 direction;
							float distance;
							bool flag = Physics.ComputePenetration(collider, transform.position, transform.rotation, collider2, collider2.transform.position, collider2.transform.rotation, out direction, out distance);
							overlapingCollider |= flag;
							if (flag)
							{
								tocandoNormal += direction;
							}
							if (flag && !ignorarDireccionDeApoyo && distance > 0f && Vector3.Angle(-direction, to) < maxAngleContraGravedad)
							{
								_ = debugDraw;
								apoyandoCollider = true;
								apoyandoContra = collider2;
								contraPropioCuerpo = esHitContraPropioCuerpo;
								return;
							}
						}
					}
					switch (tipo)
					{
					case ColliderTipo.capsule:
					case ColliderTipo.sphere:
						apoyandoCollider = CheckSphere(collider, selfTieneRigid, start, ColliderRadius * num * 0.95f, ColliderRadius * num * radiusModLargo, ambasDireccionesCheck, ref tocandoNormal, out apoyandoContra, out contraPropioCuerpo);
						break;
					case ColliderTipo.cube:
						apoyandoCollider = CheckBox((BoxCollider)collider, selfTieneRigid, start, ColliderRadius * num * radiusModLargo, ref tocandoNormal, out apoyandoContra, out contraPropioCuerpo);
						break;
					default:
						throw new ArgumentOutOfRangeException(tipo.ToString());
					}
				}
				finally
				{
					overlapingCollider |= apoyandoCollider;
					if (overlapingCollider)
					{
						tocandoNormal = tocandoNormal.normalized;
					}
					_ = debugDraw;
					Array.Clear(m_collidersTemp, 0, num2);
				}
			}

			private bool CheckSphere(Collider self, bool selfTieneRigid, Vector3 start, float radius, float distance, bool dobleCheck, ref Vector3 normal, out Collider masCercanoValido, out bool contraPropioCuerpo)
			{
				contraPropioCuerpo = false;
				masCercanoValido = null;
				int num = 0;
				Vector3 to = direccionDeApoyoDelBone;
				try
				{
					Vector3 vector = (gravedadEsDireccionDeApoyoDelBone ? Vector3.Slerp(direccionDeApoyoDelBone.normalized, Physics.gravity.normalized, 0.9f).normalized : Physics.gravity.normalized);
					if (!ignorarDireccionDeApoyo && Vector3.Angle(vector, to) > maxAngleContraGravedad)
					{
						_ = debugDraw;
						return false;
					}
					num = Physics.SphereCastNonAlloc(start, radius, vector, m_hitsTemp2, distance, m_layerMask, QueryTriggerInteraction.Ignore);
					bool flag = num > 0;
					if (!flag && dobleCheck)
					{
						num = Physics.SphereCastNonAlloc(start, radius, -vector, m_hitsTemp2, distance, m_layerMask, QueryTriggerInteraction.Ignore);
						flag = num > 0;
					}
					if (flag)
					{
						flag = false;
						float num2 = float.MaxValue;
						for (int i = 0; i < num; i++)
						{
							RaycastHit raycastHit = m_hitsTemp2[i];
							Collider collider = raycastHit.collider;
							if (ColliderEsHitValido(self, collider, selfTieneRigid, out var esHitContraPropioCuerpo))
							{
								flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
								normal += raycastHit.normal;
								float distance2 = raycastHit.distance;
								if (distance2 < num2)
								{
									contraPropioCuerpo = esHitContraPropioCuerpo;
									masCercanoValido = collider;
									num2 = distance2;
								}
							}
						}
					}
					_ = debugDraw;
					return flag;
				}
				finally
				{
					Array.Clear(m_hitsTemp2, 0, num);
				}
			}

			private bool CheckBox(BoxCollider self, bool selfTieneRigid, Vector3 start, float distance, ref Vector3 normal, out Collider masCercanoValido, out bool contraPropioCuerpo)
			{
				contraPropioCuerpo = false;
				masCercanoValido = null;
				int num = 0;
				Vector3 to = direccionDeApoyoDelBone;
				try
				{
					Transform transform = self.transform;
					Vector3 vector = (gravedadEsDireccionDeApoyoDelBone ? Vector3.Slerp(direccionDeApoyoDelBone.normalized, Physics.gravity.normalized, 0.9f).normalized : Physics.gravity.normalized);
					if (!ignorarDireccionDeApoyo && Vector3.Angle(vector, to) > maxAngleContraGravedad)
					{
						_ = debugDraw;
						return false;
					}
					Vector3 halfExtents = Vector3.Scale(transform.lossyScale, self.size) * 0.5f;
					num = Physics.BoxCastNonAlloc(start, halfExtents, vector, m_hitsTemp2, transform.rotation, distance, m_layerMask, QueryTriggerInteraction.Ignore);
					bool flag = num > 0;
					if (flag)
					{
						flag = false;
						float num2 = float.MaxValue;
						for (int i = 0; i < num; i++)
						{
							RaycastHit raycastHit = m_hitsTemp2[i];
							Collider collider = raycastHit.collider;
							if (ColliderEsHitValido(self, collider, selfTieneRigid, out var esHitContraPropioCuerpo))
							{
								flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
								normal += raycastHit.normal;
								float distance2 = raycastHit.distance;
								if (distance2 < num2)
								{
									contraPropioCuerpo = esHitContraPropioCuerpo;
									masCercanoValido = collider;
									num2 = distance2;
								}
							}
						}
					}
					_ = debugDraw;
					return flag;
				}
				finally
				{
					Array.Clear(m_hitsTemp2, 0, num);
				}
			}
		}

		[Serializable]
		public abstract class PuntoBase
		{
			public enum ColliderTipo
			{
				capsule,
				sphere,
				cube
			}

			private Cadena m_owner;

			public bool debugDraw;

			public bool active = true;

			[ReadOnlyUI]
			[SerializeField]
			private Collider m_Contra;

			[ReadOnlyUI]
			[SerializeField]
			protected int m_layerMask;

			[ReadOnlyUI]
			[SerializeField]
			private bool m_overlaping;

			[ReadOnlyUI]
			[SerializeField]
			private bool m_apoyado;

			[ReadOnlyUI]
			[SerializeField]
			private bool m_apoyadoContraPropioCuerpo;

			public Transform bone;

			public readonly IReadOnlyList<Collider> colliders;

			private Vector3 m_initialLocalF;

			private Vector3 m_initialLocalU;

			private Vector3 m_initialLocalR;

			public bool apoyado => m_apoyado;

			public bool apoyadoPeroNoEsPropioCuerpo
			{
				get
				{
					if (m_apoyado)
					{
						return !m_apoyadoContraPropioCuerpo;
					}
					return false;
				}
			}

			public bool tocandoAlgo => m_overlaping;

			public Collider contra => m_Contra;

			public abstract Vector3 normalDeApoyo { get; }

			[Obsolete("", true)]
			public Collider mainCollider
			{
				get
				{
					throw new NotSupportedException();
				}
			}

			public Vector3 initialLocalF => m_initialLocalF;

			public Vector3 initialLocalU => m_initialLocalU;

			public Vector3 forward => bone.TransformDirection(m_initialLocalF);

			public Vector3 up => bone.TransformDirection(m_initialLocalU);

			public Vector3 right => bone.TransformDirection(m_initialLocalR);

			public PuntoBase(Cadena owner, IReadOnlyList<Collider> Colliders, Animator anim, Transform bone, int layerMask)
			{
				if (Colliders == null || Colliders.Count == 0)
				{
					throw new ArgumentNullException("colliders", "colliders null reference.");
				}
				if (anim == null)
				{
					throw new ArgumentNullException("anim", "anim null reference.");
				}
				if (bone == null)
				{
					throw new ArgumentNullException("bone", "bone null reference.");
				}
				m_layerMask = layerMask;
				colliders = new List<Collider>(Colliders);
				this.bone = bone;
				m_initialLocalF = bone.InverseTransformDirection(anim.transform.forward);
				m_initialLocalU = bone.InverseTransformDirection(anim.transform.up);
				m_initialLocalR = bone.InverseTransformDirection(anim.transform.right);
				m_owner = owner;
			}

			public void Update()
			{
				m_Contra = null;
				m_apoyado = false;
				m_overlaping = false;
				if (!active)
				{
					return;
				}
				for (int i = 0; i < colliders.Count; i++)
				{
					Collider collider = colliders[i];
					Transform transform = collider.transform;
					ColliderTipo colliderTipo = CalculeTipoCollider(collider);
					if (collider == null)
					{
						break;
					}
					Vector3 start;
					float colliderRadius;
					switch (colliderTipo)
					{
					case ColliderTipo.capsule:
					{
						CapsuleCollider capsuleCollider = (CapsuleCollider)collider;
						start = GetCenter(capsuleCollider, transform);
						colliderRadius = capsuleCollider.radius;
						break;
					}
					case ColliderTipo.sphere:
					{
						SphereCollider sphereCollider = (SphereCollider)collider;
						start = transform.TransformPoint(sphereCollider.center);
						colliderRadius = sphereCollider.radius;
						break;
					}
					case ColliderTipo.cube:
					{
						BoxCollider boxCollider = (BoxCollider)collider;
						start = transform.TransformPoint(boxCollider.center);
						colliderRadius = boxCollider.size.Middle();
						break;
					}
					default:
						throw new ArgumentOutOfRangeException(colliderTipo.ToString());
					}
					CheckCollider(collider, start, colliderRadius, colliderTipo, out var apoyandoCollider, out var overlapingCollider, out var apoyandoContra, out var contraPropioCuerpo);
					if (apoyandoCollider)
					{
						m_Contra = apoyandoContra;
						m_apoyado = true;
						m_apoyadoContraPropioCuerpo = contraPropioCuerpo;
					}
					if (overlapingCollider)
					{
						m_Contra = apoyandoContra;
						m_overlaping = true;
					}
					if (m_apoyado && m_overlaping)
					{
						break;
					}
				}
			}

			private Vector3 GetCenter(CapsuleCollider collider, Transform colliderTransform)
			{
				if (collider.direction != 2)
				{
					throw new NotSupportedException();
				}
				Vector3 center = collider.center;
				return colliderTransform.TransformPoint(new Vector3(center.x, center.y, 0f));
			}

			protected abstract void CheckCollider(Collider collider, Vector3 start, float ColliderRadius, ColliderTipo tipo, out bool apoyandoCollider, out bool overlapingCollider, out Collider apoyandoContra, out bool contraPropioCuerpo);

			private static ColliderTipo CalculeTipoCollider(Collider col)
			{
				if (col is CapsuleCollider)
				{
					return ColliderTipo.capsule;
				}
				if (col is BoxCollider)
				{
					return ColliderTipo.cube;
				}
				if (col is SphereCollider)
				{
					return ColliderTipo.sphere;
				}
				throw new ArgumentOutOfRangeException("Collider es " + col.GetType().Name);
			}

			protected virtual bool ColliderEsHitValido(Collider self, Collider other, bool selfTieneRigid, out bool esHitContraPropioCuerpo)
			{
				esHitContraPropioCuerpo = false;
				if (other == self)
				{
					return false;
				}
				if (selfTieneRigid && self.attachedRigidbody == other.attachedRigidbody)
				{
					return false;
				}
				return m_owner.owner.ColliderEsHitValido(self, other, out esHitContraPropioCuerpo);
			}
		}

		[Serializable]
		public abstract class Cadena
		{
			private DeteccionDePuntosDeApoyoBase m_owner;

			private Dictionary<Transform, PuntoBase> m_BoneAPuntoDicc;

			public DeteccionDePuntosDeApoyoBase owner => m_owner;

			public Dictionary<Transform, PuntoBase> boneAPuntoDicc => m_BoneAPuntoDicc;

			public abstract PuntoBase zero { get; }

			public abstract PuntoBase uno { get; }

			public abstract PuntoBase dos { get; }

			public Cadena(DeteccionDePuntosDeApoyoBase Owner, Animator anim, IRagdoll puppet, HumanBodyBones boneZero, HumanBodyBones boneUno, HumanBodyBones boneDos, int layerMask)
			{
				Transform boneTransform = anim.GetBoneTransform(boneZero);
				Transform boneTransform2 = anim.GetBoneTransform(boneUno);
				Transform boneTransform3 = anim.GetBoneTransform(boneDos);
				InstanciatePuntosDos(puppet.GetCollidersDeMuscle(boneTransform3), anim, boneTransform3, layerMask);
				InstanciatePuntosUno(puppet.GetCollidersDeMuscle(boneTransform2), anim, boneTransform2, layerMask);
				InstanciatePuntosZero(puppet.GetCollidersDeMuscle(boneTransform), anim, boneTransform, layerMask);
				m_BoneAPuntoDicc = new Dictionary<Transform, PuntoBase>
				{
					{ boneTransform, zero },
					{ boneTransform2, uno },
					{ boneTransform3, dos }
				};
				m_owner = Owner;
			}

			protected abstract void InstanciatePuntosZero(IReadOnlyList<Collider> colliders, Animator anim, Transform bone, int layerMask);

			protected abstract void InstanciatePuntosUno(IReadOnlyList<Collider> colliders, Animator anim, Transform bone, int layerMask);

			protected abstract void InstanciatePuntosDos(IReadOnlyList<Collider> colliders, Animator anim, Transform bone, int layerMask);

			public void Update()
			{
				if (zero != null)
				{
					zero.Update();
				}
				if (uno != null)
				{
					uno.Update();
				}
				if (dos != null)
				{
					dos.Update();
				}
			}
		}

		[Serializable]
		public class Brazo : Cadena
		{
			[SerializeField]
			private PuntoMedio m_brazo_Hombro;

			[SerializeField]
			private PuntoMedio m_codo;

			[SerializeField]
			private PuntoMedio m_manos;

			public sealed override PuntoBase dos => m_manos;

			public sealed override PuntoBase uno => m_codo;

			public sealed override PuntoBase zero => m_brazo_Hombro;

			public Brazo(DeteccionDePuntosDeApoyoBase Owner, Animator anim, IRagdoll puppet, HumanBodyBones boneZero, HumanBodyBones boneUno, HumanBodyBones boneDos, int layerMask)
				: base(Owner, anim, puppet, boneZero, boneUno, boneDos, layerMask)
			{
			}

			protected sealed override void InstanciatePuntosZero(IReadOnlyList<Collider> colliders, Animator anim, Transform bone, int layerMask)
			{
				m_brazo_Hombro = new PuntoMedio(this, colliders, anim, bone, layerMask);
				m_brazo_Hombro.ignorarDireccionDeApoyo = true;
				m_brazo_Hombro.ambasDireccionesCheck = true;
			}

			protected sealed override void InstanciatePuntosUno(IReadOnlyList<Collider> colliders, Animator anim, Transform bone, int layerMask)
			{
				m_codo = new PuntoMedio(this, colliders, anim, bone, layerMask);
				m_codo.direccionDeApoyoDelBoneLocal = -m_codo.initialLocalF;
			}

			protected sealed override void InstanciatePuntosDos(IReadOnlyList<Collider> colliders, Animator anim, Transform bone, int layerMask)
			{
				m_manos = new PuntoMedio(this, colliders, anim, bone, layerMask);
				m_manos.direccionDeApoyoDelBoneLocal = -m_manos.initialLocalU;
				m_manos.maxAngleContraGravedad = 999f;
				m_manos.gravedadEsDireccionDeApoyoDelBone = true;
			}
		}

		[Serializable]
		public class Pierna : Cadena
		{
			[SerializeField]
			private PuntoMedio m_pierna_Cadera;

			[SerializeField]
			private PuntoMedio m_rodilla;

			[SerializeField]
			private PuntoMedio m_pies;

			public sealed override PuntoBase dos => m_pies;

			public sealed override PuntoBase uno => m_rodilla;

			public sealed override PuntoBase zero => m_pierna_Cadera;

			public Pierna(DeteccionDePuntosDeApoyoBase Owner, Animator anim, IRagdoll puppet, HumanBodyBones boneZero, HumanBodyBones boneUno, HumanBodyBones boneDos, int layerMask)
				: base(Owner, anim, puppet, boneZero, boneUno, boneDos, layerMask)
			{
			}

			protected sealed override void InstanciatePuntosZero(IReadOnlyList<Collider> colliders, Animator anim, Transform bone, int layerMask)
			{
				m_pierna_Cadera = new PuntoMedio(this, colliders, anim, bone, layerMask);
				m_pierna_Cadera.ignorarDireccionDeApoyo = true;
				m_pierna_Cadera.ambasDireccionesCheck = true;
			}

			protected sealed override void InstanciatePuntosUno(IReadOnlyList<Collider> colliders, Animator anim, Transform bone, int layerMask)
			{
				m_rodilla = new PuntoMedio(this, colliders, anim, bone, layerMask);
				m_rodilla.direccionDeApoyoDelBoneLocal = m_rodilla.initialLocalF;
			}

			protected sealed override void InstanciatePuntosDos(IReadOnlyList<Collider> colliders, Animator anim, Transform bone, int layerMask)
			{
				m_pies = new PuntoMedio(this, colliders, anim, bone, layerMask);
				m_pies.direccionDeApoyoDelBoneLocal = -m_pies.initialLocalU;
			}
		}

		[SerializeField]
		private LayerMask m_groundLayerMask;

		protected CoolDown m_updateCoolDown = new CoolDown();

		public Brazo brazoL;

		public Brazo brazoR;

		public Pierna piernaL;

		public Pierna piernaR;

		protected IRagdoll m_wraper;

		protected Animator m_Animator;

		public event Action<DeteccionDePuntosDeApoyoBase> updated;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_Animator = GetComponentInChildren<Animator>();
			if (m_Animator == null)
			{
				throw new ArgumentNullException("m_Animator", "m_Animator null reference.");
			}
		}

		protected abstract bool ColliderEsHitValido(Collider self, Collider other, out bool esHitContraPropioCuerpo);

		protected abstract IRagdoll InstanciarWraper();

		protected void InstanciarCadenas()
		{
			m_wraper = InstanciarWraper();
			brazoL = new Brazo(this, m_Animator, m_wraper, HumanBodyBones.LeftUpperArm, HumanBodyBones.LeftLowerArm, HumanBodyBones.LeftHand, m_groundLayerMask);
			brazoR = new Brazo(this, m_Animator, m_wraper, HumanBodyBones.RightUpperArm, HumanBodyBones.RightLowerArm, HumanBodyBones.RightHand, m_groundLayerMask);
			piernaL = new Pierna(this, m_Animator, m_wraper, HumanBodyBones.LeftUpperLeg, HumanBodyBones.LeftLowerLeg, HumanBodyBones.LeftFoot, m_groundLayerMask);
			piernaR = new Pierna(this, m_Animator, m_wraper, HumanBodyBones.RightUpperLeg, HumanBodyBones.RightLowerLeg, HumanBodyBones.RightFoot, m_groundLayerMask);
		}

		public void UpdateCadenas(bool ignoreCoolDown)
		{
			if (ignoreCoolDown || !m_updateCoolDown.isOn)
			{
				m_updateCoolDown.ApplyNextRandomMod(0.25f, 0.25f);
				brazoL.Update();
				brazoR.Update();
				piernaL.Update();
				piernaR.Update();
				this.updated?.Invoke(this);
			}
		}

		public PuntoMedio BoneAPunto(Transform bone)
		{
			if (brazoL.boneAPuntoDicc.ContainsKey(bone))
			{
				return (PuntoMedio)brazoL.boneAPuntoDicc[bone];
			}
			if (brazoR.boneAPuntoDicc.ContainsKey(bone))
			{
				return (PuntoMedio)brazoR.boneAPuntoDicc[bone];
			}
			if (piernaL.boneAPuntoDicc.ContainsKey(bone))
			{
				return (PuntoMedio)piernaL.boneAPuntoDicc[bone];
			}
			if (piernaR.boneAPuntoDicc.ContainsKey(bone))
			{
				return (PuntoMedio)piernaR.boneAPuntoDicc[bone];
			}
			return null;
		}
	}
}

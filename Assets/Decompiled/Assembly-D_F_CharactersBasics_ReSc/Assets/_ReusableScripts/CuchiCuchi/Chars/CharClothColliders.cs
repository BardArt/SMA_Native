using System;
using System.Collections.Generic;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Chars
{
	public class CharClothColliders : AplicableBehaviour
	{
		[Serializable]
		public class Colliders
		{
			public ParColBone cabeza;

			public ParColBone cuello;

			public Par hombros;

			public Par codos;

			public Par muñecas;

			public Par manos;

			public ParColBone pecho;

			public ParColBone cadera;

			public Par piernas;

			public Par rodillas;

			public Par tobillos;

			public Par pies;

			public void ObetnerPares(List<ClothSphereColliderPair> result)
			{
				result.Add(ObetnerPar(cabeza, cuello));
				result.Add(ObetnerPar(cuello, pecho));
				result.Add(ObetnerPar(cuello, cadera));
				result.Add(ObetnerPar(cuello, hombros.r));
				result.Add(ObetnerPar(hombros.r, pecho));
				result.Add(ObetnerPar(hombros.r, codos.r));
				result.Add(ObetnerPar(codos.r, muñecas.r));
				result.Add(ObetnerPar(muñecas.r, manos.r));
				result.Add(ObetnerPar(cadera, piernas.r));
				result.Add(ObetnerPar(piernas.r, rodillas.r));
				result.Add(ObetnerPar(rodillas.r, tobillos.r));
				result.Add(ObetnerPar(tobillos.r, pies.r));
				result.Add(ObetnerPar(cuello, hombros.l));
				result.Add(ObetnerPar(hombros.l, pecho));
				result.Add(ObetnerPar(hombros.l, codos.l));
				result.Add(ObetnerPar(codos.l, muñecas.l));
				result.Add(ObetnerPar(muñecas.l, manos.l));
				result.Add(ObetnerPar(cadera, piernas.l));
				result.Add(ObetnerPar(piernas.l, rodillas.l));
				result.Add(ObetnerPar(rodillas.l, tobillos.l));
				result.Add(ObetnerPar(tobillos.l, pies.l));
			}

			private ClothSphereColliderPair ObetnerPar(ParColBone a, ParColBone b)
			{
				return new ClothSphereColliderPair(a.collider, b.collider);
			}

			public void Update(Medidas r)
			{
				cabeza.Update(r.cabeza);
				cuello.Update(r.cuello);
				hombros.Update(r.hombros);
				codos.Update(r.codos);
				muñecas.Update(r.muñecas);
				manos.Update(r.manos);
				pecho.Update(r.pecho);
				cadera.Update(r.cadera);
				piernas.Update(r.piernas);
				rodillas.Update(r.rodillas);
				pies.Update(r.pies);
				tobillos.Update(r.tobillos);
			}
		}

		[Serializable]
		public class Par
		{
			public ParColBone r;

			public ParColBone l;

			public void Update(ColliderMedida medida)
			{
				r.Update(medida);
				l.Update(medida);
			}
		}

		[Serializable]
		public class ParColBone
		{
			public SphereCollider collider;

			public Transform bone;

			public Vector3 localOffset;

			private Vector3 m_boneForward;

			private Vector3 m_boneUp;

			private float m_z_offset;

			private float m_y_offset;

			public ParColBone(SphereCollider collider, Transform bone, Vector3 boneForward, Vector3 boneUp, ColliderMedida medida)
			{
				this.collider = collider;
				this.bone = bone;
				m_boneUp = boneUp.normalized;
				m_boneForward = boneForward.normalized;
				m_z_offset = medida.z_offset;
				m_y_offset = medida.y_offset;
				localOffset = boneForward.normalized * m_z_offset + m_boneUp.normalized * m_y_offset;
			}

			public void SetRadius(float radius)
			{
				if (collider.radius != radius)
				{
					collider.radius = radius;
				}
			}

			public void Update(ColliderMedida medida)
			{
				SetRadius(medida.radius);
				if (!ExtendedMonoBehaviour.AlmostEqual(medida.z_offset, m_z_offset) || !ExtendedMonoBehaviour.AlmostEqual(medida.y_offset, m_y_offset))
				{
					m_z_offset = medida.z_offset;
					m_y_offset = medida.y_offset;
					localOffset = m_boneForward.normalized * m_z_offset + m_boneUp.normalized * m_y_offset;
				}
				Vector3 lossyScale = bone.transform.lossyScale;
				if (!ExtendedMonoBehaviour.AlmostEqual(collider.transform.localScale, lossyScale))
				{
					collider.transform.localScale = lossyScale;
				}
				if (localOffset == Vector3.zero)
				{
					collider.transform.position = bone.position;
				}
				else
				{
					collider.transform.position = bone.TransformPoint(localOffset);
				}
			}
		}

		[Serializable]
		public class Medidas
		{
			public ColliderMedida cabeza = new ColliderMedida
			{
				radius = 0.125f,
				z_offset = 0.07f
			};

			public ColliderMedida cuello = new ColliderMedida
			{
				radius = 0.085f
			};

			public ColliderMedida hombros = new ColliderMedida
			{
				radius = 0.06f
			};

			public ColliderMedida codos = new ColliderMedida
			{
				radius = 0.04f
			};

			public ColliderMedida muñecas = new ColliderMedida
			{
				radius = 0.04f
			};

			public ColliderMedida manos = new ColliderMedida
			{
				radius = 0.08f,
				z_offset = 0.1f
			};

			public ColliderMedida pecho = new ColliderMedida
			{
				radius = 0.15f
			};

			public ColliderMedida cadera = new ColliderMedida
			{
				radius = 0.16f
			};

			public ColliderMedida piernas = new ColliderMedida
			{
				radius = 0.125f,
				z_offset = -0.04f
			};

			public ColliderMedida rodillas = new ColliderMedida
			{
				radius = 0.08f
			};

			public ColliderMedida tobillos = new ColliderMedida
			{
				radius = 0.05f
			};

			public ColliderMedida pies = new ColliderMedida
			{
				radius = 0.11f,
				z_offset = 0.03f,
				y_offset = -0.07f
			};
		}

		[Serializable]
		public struct ColliderMedida
		{
			public float radius;

			public float z_offset;

			public float y_offset;

			public static ColliderMedida @default => new ColliderMedida
			{
				radius = 0.01f
			};
		}

		[SerializeField]
		private Colliders m_colliders = new Colliders();

		private Character m_Character;

		private bool collidersContruidos;

		private Transform m_collidersRoot;

		private Animator m_animator;

		public Medidas medidas = new Medidas();

		public Vector3 boneForward = Vector3.forward;

		public Vector3 boneUp = Vector3.up;

		private ClothSphereColliderPair[] m_pares;

		public override GlobalUpdater.UpdateType? updateEvent1
		{
			get
			{
				switch (GlobalUpdater.instancia.tipoDeFixedUpdate)
				{
				case GlobalUpdater.TipoDeFixedUpdate.normal:
				case GlobalUpdater.TipoDeFixedUpdate.alFinal:
					return GlobalUpdater.UpdateType.afterAnimationConstraints;
				case GlobalUpdater.TipoDeFixedUpdate.despuesDeIKs:
					return GlobalUpdater.UpdateType.afterPhyscisConstraints;
				default:
					throw new ArgumentOutOfRangeException(GlobalUpdater.instancia.tipoDeFixedUpdate.ToString());
				}
			}
		}

		public ClothSphereColliderPair[] pares => m_pares;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			if (boneForward == Vector3.zero)
			{
				throw new InvalidOperationException();
			}
			boneForward = boneForward.normalized;
			if (boneUp == Vector3.zero)
			{
				throw new InvalidOperationException();
			}
			boneUp = boneUp.normalized;
			m_collidersRoot = base.transform;
			m_Character = GetComponentInParent<Character>();
			m_animator = m_Character.GetComponentInChildren<Animator>();
			FollowTargets();
			List<ClothSphereColliderPair> list = new List<ClothSphereColliderPair>();
			m_colliders.ObetnerPares(list);
			m_pares = list.ToArray();
		}

		public override void OnUpdateEvent1()
		{
			FollowTargets();
		}

		public void FollowTargets()
		{
			if (!collidersContruidos)
			{
				CrearColliders();
			}
			m_colliders.Update(medidas);
		}

		private void CrearColliders()
		{
			if (collidersContruidos)
			{
				throw new InvalidOperationException();
			}
			m_colliders.cabeza = CrearCollider(HumanBodyBones.Head, medidas.cabeza);
			m_colliders.cuello = CrearCollider(HumanBodyBones.Neck, medidas.cuello);
			m_colliders.hombros.r = CrearCollider(HumanBodyBones.RightUpperArm, medidas.hombros);
			m_colliders.hombros.l = CrearCollider(HumanBodyBones.LeftUpperArm, medidas.hombros);
			m_colliders.codos.r = CrearCollider(HumanBodyBones.RightLowerArm, medidas.codos);
			m_colliders.codos.l = CrearCollider(HumanBodyBones.LeftLowerArm, medidas.codos);
			m_colliders.muñecas.r = CrearCollider(HumanBodyBones.RightHand, medidas.muñecas);
			m_colliders.muñecas.l = CrearCollider(HumanBodyBones.LeftHand, medidas.muñecas);
			m_colliders.manos.r = CrearCollider(HumanBodyBones.RightHand, medidas.manos);
			m_colliders.manos.l = CrearCollider(HumanBodyBones.LeftHand, medidas.manos);
			m_colliders.pecho = CrearCollider(HumanBodyBones.Chest, medidas.pecho);
			m_colliders.cadera = CrearCollider(HumanBodyBones.Hips, medidas.cadera);
			m_colliders.piernas.r = CrearCollider(HumanBodyBones.RightUpperLeg, medidas.piernas);
			m_colliders.piernas.l = CrearCollider(HumanBodyBones.LeftUpperLeg, medidas.piernas);
			m_colliders.rodillas.r = CrearCollider(HumanBodyBones.RightLowerLeg, medidas.rodillas);
			m_colliders.rodillas.l = CrearCollider(HumanBodyBones.LeftLowerLeg, medidas.rodillas);
			m_colliders.tobillos.r = CrearCollider(HumanBodyBones.RightFoot, medidas.tobillos);
			m_colliders.tobillos.l = CrearCollider(HumanBodyBones.LeftFoot, medidas.tobillos);
			m_colliders.pies.r = CrearCollider(HumanBodyBones.RightFoot, medidas.pies);
			m_colliders.pies.l = CrearCollider(HumanBodyBones.LeftFoot, medidas.pies);
			m_collidersRoot.ExecDeepChild(delegate(Transform t)
			{
				t.gameObject.layer = Singleton<ConfiguracionGeneral>.instance.layers.toTela;
			});
			collidersContruidos = true;
		}

		private ParColBone CrearCollider(HumanBodyBones boneEnum, ColliderMedida medida)
		{
			SphereCollider collider = m_collidersRoot.CreateChild(boneEnum.ToString()).gameObject.AddComponent<SphereCollider>();
			return new ParColBone(collider, m_animator.GetBoneTransform(boneEnum), boneForward, boneUp, medida)
			{
				collider = collider
			};
		}

		protected override void OnAplicar()
		{
			base.OnAplicar();
		}
	}
}

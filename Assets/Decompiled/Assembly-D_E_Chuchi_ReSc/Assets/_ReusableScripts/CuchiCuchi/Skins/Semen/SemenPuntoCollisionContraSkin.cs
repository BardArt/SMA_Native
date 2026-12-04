using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.BeachGirl.Runtime.Semens;
using Assets.TValle.BeachGirl.Runtime.Skins.Physics;
using Assets.TValle.MeshCalcules.ShapingSkinningPoints.Runtime.Triangles.SkinningShaping;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.Particulas.Skins;
using Assets._ReusableScripts.CuchiCuchi.Ropa;
using Assets._ReusableScripts.Globales.Updater;
using Assets._ReusableScripts.Sonidos;
using Assets._ReusableScripts.Sonidos.Singletones;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Assets._ReusableScripts.CuchiCuchi.Skins.Semen
{
	[RequireComponent(typeof(SemenPunto))]
	public class SemenPuntoCollisionContraSkin : CustomMonobehaviour, PedidoDePhyscisBakeDeSkin.IUser
	{
		[Serializable]
		public struct SkinHitResult
		{
			public struct Data
			{
				public bool usable;

				public float semenColliderOffset;

				public int prioridad;

				public int triangleIndex;

				public Vector3 barycentricCoordinate;

				public Quaternion initialLocalRotationFromMesh;

				public Vector3 wPoint;

				public Vector3 wNormal;

				public Quaternion deltaRotation;

				public float wTrianglePerimeter;

				public TriangleData hitBakedTriangleData;
			}

			public struct TriangleData
			{
				public int vertexIndex0;

				public int vertexIndex1;

				public int vertexIndex2;
			}

			private static SkinHitResult m_empty;

			public Skin skin;

			public Data data;

			public static SkinHitResult GetResult(Quaternion semenWorldRotation, PedidoDePhyscisBakeDeSkin pedido, MeshCollider collider, Vector3 velocity, Vector3 point, int prioridad, float semenColliderOffset, float distanceMod, float distanceAdd)
			{
				if (!ExtendedMonoBehaviour.TryGetHitFormCollider(collider, point, velocity.normalized, castBothDirections: false, out var hit, semenColliderOffset + distanceAdd, distanceMod, debug: false, 0.25f))
				{
					return m_empty;
				}
				if (!pedido.TriangleIndexIsValid(hit.triangleIndex))
				{
					return m_empty;
				}
				pedido.GetWorldVerticesOfTriangle(hit.triangleIndex, out var vertexIndex, out var vertexIndex2, out var vertexIndex3, out var _, out var _, out var _, out var _, out var _, out var _, out var _, out var _, out var _, out var wVertex, out var wVertex2, out var wVertex3, out var wNormal, out var wNormal2, out var wNormal3, out var wTangent, out var wTangent2, out var wTangent3);
				Quaternion quaternion = Quaternion.Inverse(pedido.owner.skinnedMeshRenderer.transform.rotation) * semenWorldRotation;
				Vector3 barycentricCoordinate = hit.barycentricCoordinate;
				Vector3 forward = wNormal * barycentricCoordinate.x + wNormal2 * barycentricCoordinate.y + wNormal3 * barycentricCoordinate.z;
				Vector3 upwards = wTangent * barycentricCoordinate.x + wTangent2 * barycentricCoordinate.y + wTangent3 * barycentricCoordinate.z;
				Quaternion rotation = Quaternion.LookRotation(forward, upwards);
				float wTrianglePerimeter = (wVertex2 - wVertex).magnitude + (wVertex3 - wVertex2).magnitude + (wVertex - wVertex3).magnitude;
				return new SkinHitResult
				{
					skin = pedido.owner,
					data = new Data
					{
						usable = true,
						prioridad = prioridad,
						semenColliderOffset = semenColliderOffset,
						triangleIndex = hit.triangleIndex,
						barycentricCoordinate = barycentricCoordinate,
						initialLocalRotationFromMesh = quaternion,
						wPoint = hit.point,
						wNormal = hit.normal,
						deltaRotation = Quaternion.Inverse(rotation) * quaternion,
						wTrianglePerimeter = wTrianglePerimeter,
						hitBakedTriangleData = new TriangleData
						{
							vertexIndex0 = vertexIndex,
							vertexIndex1 = vertexIndex2,
							vertexIndex2 = vertexIndex3
						}
					}
				};
			}
		}

		public SkinHitResult currentTriangle;

		private SemenPunto m_SemenPunto;

		[ReadOnlyUI]
		[SerializeField]
		private HitSkinBasica m_bindedTo;

		[ReadOnlyUI]
		[SerializeField]
		private Vector3 m_bindedToVelocity;

		[ReadOnlyUI]
		[SerializeField]
		private List<BodyPartEnum> m_impactadas = new List<BodyPartEnum>();

		[Obsolete("", true)]
		private RopaCubre m_cubriendo;

		[ReadOnlyUI]
		[SerializeField]
		private List<Skin> m_VisualSkins = new List<Skin>();

		[ReadOnlyUI]
		[SerializeField]
		private Vector3 m_HitDirection;

		[ReadOnlyUI]
		[SerializeField]
		private Vector3 m_HitPoint;

		[Obsolete("", true)]
		private int m_fails;

		[ReadOnlyUI]
		[SerializeField]
		private float m_failingTime;

		private Coroutine m_checkHitsCoroutine;

		[ReadOnlyUI]
		[SerializeField]
		private List<SkinHitResult> m_results = new List<SkinHitResult>();

		[ReadOnlyUI]
		[SerializeField]
		private HashSet<int> m_cooked = new HashSet<int>();

		[ReadOnlyUI]
		[SerializeField]
		private SkinAndShapeTransformToTriangleSurfaceUser m_TriangleAttachmentUser;

		[SerializeReference]
		private ModificadorDeFloat m_duracionModificador;

		private SonidoProductor m_SonidoProductor;

		private ReproductorDeSonidosUnaVezGenerico m_ReproductorDeSonidos;

		[Range(0f, 1f)]
		public float bindProc = 0.5f;

		private static List<string> m_piezasCubriendoTEMP = new List<string>();

		public bool isAttachedToSkin => m_TriangleAttachmentUser != null;

		public bool isBindedToSkin => m_bindedTo != null;

		public SemenPunto semenPunto => m_SemenPunto;

		public Skin attachedTo => currentTriangle.skin;

		public HitSkinBasica bindedTo => m_bindedTo;

		public SkinAndShapeTransformToTriangleSurfaceUser triangleAttachmentUser => m_TriangleAttachmentUser;

		public IReadOnlyList<BodyPartEnum> impactadas => m_impactadas;

		public event Action<SemenPuntoCollisionContraSkin> onAttached;

		public event Action<SemenPuntoCollisionContraSkin> onNextAttached;

		public event Action<SemenPuntoCollisionContraSkin> onNextBrokenAfterAttached;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_SemenPunto = GetComponent<SemenPunto>();
			if (!m_SemenPunto.isAwaken)
			{
				m_SemenPunto.ManualAwake();
			}
			m_SonidoProductor = GetComponent<SonidoProductor>();
			m_SemenPunto.onBinding += M_SemenPunto_onBinding;
			m_SemenPunto.onUnBinded += M_SemenPunto_onUnBinded;
			m_SemenPunto.onBreakRested += M_SemenPunto_onBreakRested;
			m_SemenPunto.collisionBroadCaster.onCollisionEnter += CollisionBroadCaster_onCollisionEnter;
			m_ReproductorDeSonidos = Singleton<ReproductorDeSonidosDeWaterDrops>.instance.reproductor;
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			RegistrarSemen(registrar: true);
			m_duracionModificador = m_SemenPunto.duracionModificador.ObtenerModificadorNotNull(this);
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			RegistrarSemen(registrar: false);
			m_duracionModificador?.TryRemoverDeOwner();
			m_duracionModificador = null;
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			m_SemenPunto.onBinding -= M_SemenPunto_onBinding;
			m_SemenPunto.onUnBinded -= M_SemenPunto_onUnBinded;
			m_SemenPunto.onBreakRested -= M_SemenPunto_onBreakRested;
			m_SemenPunto.collisionBroadCaster.onCollisionEnter -= CollisionBroadCaster_onCollisionEnter;
		}

		public bool IsNextNullOrAttachedToSameSkin()
		{
			if (m_SemenPunto.next == null)
			{
				return true;
			}
			if (!m_SemenPunto.next.TryGetComponent<SemenPuntoCollisionContraSkin>(out var component))
			{
				return true;
			}
			if (component.isAttachedToSkin)
			{
				return component.attachedTo == attachedTo;
			}
			return false;
		}

		private void CollisionBroadCaster_onCollisionEnter(Collision arg1, Rigidbody arg2, Collider arg3)
		{
			if (!m_SemenPunto.isBinded && !m_SemenPunto.isManualMode)
			{
				float magnitude = arg1.relativeVelocity.magnitude;
				if (m_ReproductorDeSonidos.EnRangoMinimo(magnitude) && arg1.contactCount > 0)
				{
					m_ReproductorDeSonidos.RegistrarPedido(m_SonidoProductor, arg1.GetContact(0).point, magnitude);
				}
			}
		}

		private void M_SemenPunto_onBinding(Collision collision, Collider arg1, SemenPunto.OnBindingEventArgs arg2, SemenPunto arg3)
		{
			if (isAttachedToSkin)
			{
				Debug.LogError("no deberia intentar hacer bind, si este semen ya esta atado a triangle skin", this);
				return;
			}
			if (isBindedToSkin)
			{
				Debug.LogError("no deberia intentar hacer bind, si este semen ya esta atado a skin", this);
				return;
			}
			if (MaleHitSkinBasica.ObtenerSkinDeCollider(arg1) != null)
			{
				arg2.AbortV2(IgnorarColliderPhysics: false, IgnorarColliderScript: true, 0.05f);
				return;
			}
			if (m_failingTime > 1f)
			{
				m_failingTime = 0f;
				arg2.AbortV2(IgnorarColliderPhysics: false, IgnorarColliderScript: true);
				return;
			}
			if (UnityEngine.Random.value > bindProc)
			{
				arg2.AbortV2(IgnorarColliderPhysics: false, IgnorarColliderScript: false);
				return;
			}
			HitSkinBasica hitSkinBasica = HitSkinBasica.ObtenerSkinDeCollider(arg1);
			if (hitSkinBasica == null)
			{
				return;
			}
			m_impactadas.Clear();
			m_VisualSkins.Clear();
			Vector3? impactDirection = m_SemenPunto.stepVelocity.metrosPorSegundo;
			Vector3? impactPoint = m_SemenPunto.body.transform.position;
			if (impactDirection.Value.sqrMagnitude < 0.0001f)
			{
				impactDirection = null;
				impactPoint = null;
			}
			if (!hitSkinBasica.TryCalcularPartesImpactadasDeCollision(collision, arg1, out var hit, m_impactadas, impactDirection, impactPoint))
			{
				arg2.AbortV2(IgnorarColliderPhysics: false, IgnorarColliderScript: false);
				return;
			}
			if (m_impactadas.Contains(BodyPartEnum.ojoInterno_L) || m_impactadas.Contains(BodyPartEnum.ojoInterno_R))
			{
				arg2.AbortV2(IgnorarColliderPhysics: false, IgnorarColliderScript: true);
				return;
			}
			if (UnityEngine.Random.value > 0.1f && m_impactadas.ContieneOrganHole())
			{
				arg2.AbortV2(IgnorarColliderPhysics: false, IgnorarColliderScript: true);
				return;
			}
			if (UnityEngine.Random.value > 0.333f && m_impactadas.ContieneCloseOrganHole())
			{
				arg2.AbortV2(IgnorarColliderPhysics: false, IgnorarColliderScript: true);
				return;
			}
			IRopaManager componentEnRoot = hitSkinBasica.GetComponentEnRoot<IRopaManager>();
			if (componentEnRoot != null)
			{
				try
				{
					componentEnRoot.ObtenerPiezasIDs(m_piezasCubriendoTEMP, ignorarOcultas: true);
					for (int i = 0; i < m_piezasCubriendoTEMP.Count; i++)
					{
						if (componentEnRoot.piezasPuestasPorId.TryGetValue(m_piezasCubriendoTEMP[i], out var value) && value.isCookable && value.CheckIfIsTriangleAttachable())
						{
							m_VisualSkins.Add(value);
						}
					}
				}
				finally
				{
					m_piezasCubriendoTEMP.Clear();
				}
			}
			if (hitSkinBasica.visualSkin != null && hitSkinBasica.visualSkin.isActiveAndEnabled && hitSkinBasica.visualSkin.isCookable && hitSkinBasica.visualSkin.CheckIfIsTriangleAttachable() && !m_VisualSkins.Contains(hitSkinBasica.visualSkin))
			{
				m_VisualSkins.Add(hitSkinBasica.visualSkin);
			}
			if (m_VisualSkins.Count == 0)
			{
				arg2.AbortV2(IgnorarColliderPhysics: false, IgnorarColliderScript: true);
				return;
			}
			if (arg1 is MeshCollider && !((MeshCollider)arg1).convex)
			{
				m_HitDirection = -hit.normal;
				m_HitPoint = hit.point;
			}
			else
			{
				m_HitDirection = (impactDirection.HasValue ? impactDirection.Value : (-hit.normal));
				m_HitPoint = (impactPoint.HasValue ? impactPoint.Value : hit.point);
			}
			arg2.ForceBind();
			m_bindedTo = hitSkinBasica;
			m_bindedToVelocity = m_SemenPunto.stepVelocity.metrosPorSegundo;
			for (int j = 0; j < m_VisualSkins.Count; j++)
			{
				m_VisualSkins[j].Cook(this, gpu: false, j);
			}
		}

		void PedidoDePhyscisBakeDeSkin.IUser.OnCooked(Mesh mesh, MeshCollider collider, object extraData, Skin cooked, PedidoDePhyscisBakeDeSkin sender)
		{
			if (!m_SemenPunto.isManualMode && !(this == null) && !(m_SemenPunto?.bodyTransform == null))
			{
				int num = Convert.ToInt32(extraData, CultureInfo.InvariantCulture);
				float distanceAdd = (cooked as PiezaDeRopaBase)?.dataDeRopa.semenDistanceCastAdd ?? 0f;
				m_cooked.Add(num);
				SkinHitResult result = SkinHitResult.GetResult(m_SemenPunto.bodyTransform.rotation, sender, collider, m_HitDirection, m_HitPoint, num, semenPunto.semenCollider.contactOffset, 0.5f + Mathf.Clamp01(m_failingTime), distanceAdd);
				if (result.data.usable)
				{
					m_results.Add(result);
				}
				if (m_checkHitsCoroutine == null)
				{
					m_checkHitsCoroutine = StartCoroutine(CheckHitsRoutine());
				}
			}
		}

		private void UnBind()
		{
			m_SemenPunto.UnBind();
		}

		private void M_SemenPunto_onUnBinded(SemenPunto obj)
		{
			m_bindedTo = null;
		}

		private IEnumerator CorregirPuntoInternoEnHoleRutine(IHole hole)
		{
			if (!(m_SemenPunto?.bodyTransform == null) && !(hole.entrada == null))
			{
				m_SemenPunto.bodyTransform.position = hole.entrada.position;
			}
			yield break;
		}

		private IEnumerator CheckHitsRoutine()
		{
			while (m_cooked.Count < m_VisualSkins.Count)
			{
				yield return null;
			}
			if (m_results.Count == 0 || m_bindedTo == null || this == null)
			{
				HitSkinBasica hitSkinBasica = m_bindedTo;
				m_failingTime += Time.deltaTime;
				UnBind();
				if (hitSkinBasica is IHoleHitSkin { hole: not null } holeHitSkin)
				{
					GlobalUpdater.instancia.StartCorrutinaOnEvent(GlobalUpdater.UpdateType.afterPhyscisConstraints, this, CorregirPuntoInternoEnHoleRutine(holeHitSkin.hole));
				}
				m_checkHitsCoroutine = null;
				yield break;
			}
			m_results.Sort((SkinHitResult a, SkinHitResult b) => a.data.prioridad.CompareTo(b.data.prioridad));
			currentTriangle = m_results[0];
			m_results.Clear();
			m_VisualSkins.Clear();
			m_cooked.Clear();
			if (!currentTriangle.skin.isTriangleAttachmentSystemInitiated)
			{
				yield return currentTriangle.skin.InitTriangleAttachmentSystem();
			}
			if (m_bindedTo == null || this == null)
			{
				m_failingTime += Time.deltaTime;
				UnBind();
				m_checkHitsCoroutine = null;
				yield break;
			}
			HitSkinBasica hitSkinBasica2 = m_bindedTo;
			m_SemenPunto.SetManualMode();
			m_bindedTo = hitSkinBasica2;
			if (m_bindedTo.gameObject.scene != base.gameObject.scene)
			{
				SceneManager.MoveGameObjectToScene(base.gameObject, m_bindedTo.gameObject.scene);
			}
			m_TriangleAttachmentUser = base.gameObject.AddComponent<SkinAndShapeTransformToTriangleSurfaceUser>();
			m_TriangleAttachmentUser.onSystemaDisabled += M_TriangleAttachmentUser_onSystemaDisabled;
			m_TriangleAttachmentUser.onSystemaDestroyed += M_TriangleAttachmentUser_onSystemaDisabled;
			m_TriangleAttachmentUser.barycentricsCoordinates = currentTriangle.data.barycentricCoordinate;
			m_TriangleAttachmentUser.deltaRotation = currentTriangle.data.deltaRotation;
			m_TriangleAttachmentUser.deltaPosition = new Vector3(0f, 0f, (currentTriangle.skin.materialZOffset + m_SemenPunto.particleWorldRarius * 0.25f) / (m_bindedTo?.owner?.character?.escala ?? 1f));
			m_TriangleAttachmentUser.Init(currentTriangle.skin.triangleAttachmentSystem, base.transform, currentTriangle.data.triangleIndex);
			this.onAttached?.Invoke(this);
			if (m_SemenPunto.previus != null && m_SemenPunto.previus.TryGetComponent<SemenPuntoCollisionContraSkin>(out var component))
			{
				component.onNextAttached?.Invoke(component);
			}
			SkinSensibleASemen component2 = m_bindedTo.GetComponent<SkinSensibleASemen>();
			if (component2 != null && m_SemenPunto.ownerPene != null)
			{
				component2.RegistrarContacto(m_SemenPunto.ownerPene, m_SemenPunto.tipo, currentTriangle.data.wPoint, currentTriangle.data.wNormal, m_bindedToVelocity, m_impactadas);
			}
			RegistrarSemen(registrar: true);
			m_duracionModificador.valor.valor = 2f;
			m_checkHitsCoroutine = null;
		}

		private void M_SemenPunto_onBreakRested(SemenPunto obj)
		{
			if (isAttachedToSkin)
			{
				this.onNextBrokenAfterAttached?.Invoke(this);
			}
		}

		private void RegistrarSemen(bool registrar)
		{
			RegistrarSemenImpactando(m_SemenPunto.tipo, m_bindedTo, m_impactadas, registrar);
		}

		public static void LoadPartesImpactadas(SemenPuntoCollisionContraSkin semenPunto, IList<(ParteDelCuerpoHumano, Side)> result)
		{
			if (!(semenPunto.m_bindedTo == null) && semenPunto.m_impactadas.Count != 0)
			{
				for (int i = 0; i < semenPunto.m_impactadas.Count; i++)
				{
					BodyPartEnum parte = semenPunto.m_impactadas[i];
					Side side = semenPunto.m_bindedTo.side;
					Side item = ((side != Side.none) ? side : parte.ParseASide());
					ParteDelCuerpoHumano item2 = parte.ParseAParteHumana();
					result.Add((item2, item));
				}
			}
		}

		public static void RegistrarSemenImpactando(TipoDeSemen tipo, HitSkinBasica bindedTo, IReadOnlyList<BodyPartEnum> impactadas, bool regitrarOrUnregistrar)
		{
			if (bindedTo == null || impactadas.Count == 0)
			{
				return;
			}
			CharAi componentEnRoot = bindedTo.GetComponentEnRoot<CharAi>();
			if (componentEnRoot == null)
			{
				return;
			}
			for (int i = 0; i < impactadas.Count; i++)
			{
				BodyPartEnum parte = impactadas[i];
				Side side = bindedTo.side;
				Side side2 = ((side != Side.none) ? side : parte.ParseASide());
				ParteDelCuerpoHumano parte2 = parte.ParseAParteHumana();
				if (regitrarOrUnregistrar)
				{
					componentEnRoot.RegistrarSemenSobre(parte2, tipo, side2);
				}
				else
				{
					componentEnRoot.UnRegistrarSemenSobre(parte2, tipo, side2);
				}
			}
		}

		private void M_TriangleAttachmentUser_onSystemaDisabled(SkinAndShapeTransformToTriangleSurfaceUser obj)
		{
			if (m_TriangleAttachmentUser != null)
			{
				UnityEngine.Object.Destroy(m_TriangleAttachmentUser);
			}
			m_TriangleAttachmentUser = null;
			UnityEngine.Object.Destroy(m_SemenPunto.gameObject);
		}
	}
}

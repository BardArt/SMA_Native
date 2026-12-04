using System;
using System.Collections;
using Assets.Base.Bones.Runtime.V2.ConstraintsV2.Users;
using Assets.Base.Tiempo.Runtime;
using Assets.TValle.BeachGirl.Runtime.Semens;
using Assets.TValle.BeachGirl.Runtime.Skins.Physics;
using Assets.TValle.BeachGirl.Sexual;
using Assets.TValle.MeshCalcules.ShapingSkinningPoints.Runtime.Triangles.SkinningShaping;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.Characters.Holes.Sonidos;
using Assets._ReusableScripts.CuchiCuchi.PhysicsAndBonesScripts;
using Assets._ReusableScripts.Sonidos;
using Unity.Mathematics;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Skins.Semen
{
	public sealed class SemenParaPene : AplicableBehaviour, PedidoDePhyscisBakeDeSkin.IUser
	{
		public struct EmitingMods
		{
			private bool m_abort;

			public float cantidad;

			public float velocidad;

			public static EmitingMods @default => new EmitingMods
			{
				cantidad = 1f,
				velocidad = 1f
			};

			public bool aborting => m_abort;

			public void Abort()
			{
				m_abort = true;
			}
		}

		public delegate void EmitingHandler(int cantidadDeParticulas, int cantidadDeEmiciones, int currentEmicion, ref EmitingMods mod, SemenParaPene sender);

		private struct CookData
		{
			public ISemenAcumulable acumulable;

			public int cantidadEmicion;

			public Vector3 tipPosition;

			public Vector3 tipForward;

			public float internalsScale;

			public (ParteDelCuerpoHumano, Side) impacto;
		}

		[SerializeField]
		private EmisorDeSemenChain.NextEmisionConfig m_defaultEmisionConfig = EmisorDeSemenChain.NextEmisionConfig.@default;

		private Penis m_pene;

		private EmisorDeSemenChain m_emisor;

		private CoroutineCapsule eyac;

		public int cantidadDeContracciones = 6;

		public float eyaculacionContraccionCoolDown = 0.666f;

		public float ultimaEyaculacionCoolDownMod = 2f;

		public float ultimaEyaculacionDisminicionDeParticulasMod = 0.3333f;

		public float ultimaEyaculacionDisminicionDeVelocidadMod = 0.125f;

		[Obsolete]
		public float eyaculacionAumentoCoolDownPorCadaContraccion = 1.15f;

		[Obsolete]
		public float eyaculacionDisminicionDeParticulasPorCadaContraccion = 0.8f;

		[Obsolete]
		public float eyaculacionDisminicionDeVelocidadPorCadaContraccion = 0.666f;

		[ReadOnlyUI]
		[SerializeField]
		private bool m_eyaculando;

		private ISonidosSegunInput m_sonidos;

		[SerializeField]
		private ModificableDeFloat m_contraccionesModificable = new ModificableDeFloat(1f);

		[SerializeField]
		private ModificableDeFloat m_cantidadModificable = new ModificableDeFloat(1f);

		public Penis penis => m_pene;

		public bool eyaculando => m_eyaculando;

		public ModificableDeFloat contraccionesModificable => m_contraccionesModificable;

		public ModificableDeFloat cantidadModificable => m_cantidadModificable;

		public override string aplicarButtonString => "Eyacular";

		public event Action<SemenParaPene> eyaculating;

		public event Action<SemenParaPene> eyaculated;

		public event EmitingHandler emiting;

		public event EmitingHandler emited;

		protected override void AwakeUnityEvent()
		{
			m_eyaculando = false;
			base.AwakeUnityEvent();
			eyac = new CoroutineCapsule(this);
			SetInicializable();
			SetManualStart();
			if (m_pene != null && m_emisor != null)
			{
				Init(m_pene, m_emisor);
			}
		}

		public void Init(Penis pene, EmisorDeSemenChain Emisor)
		{
			if (pene == null)
			{
				throw new ArgumentNullException("pene", "pene null reference.");
			}
			if (Emisor == null)
			{
				throw new ArgumentNullException("Emisor", "Emisor null reference.");
			}
			m_emisor = Emisor;
			m_pene = pene;
			if (pene.isStared)
			{
				Iniciar();
			}
			else
			{
				pene.stared += Pene_stared;
			}
		}

		private void Pene_stared(object obj)
		{
			Iniciar();
		}

		private void Iniciar()
		{
			Initialize();
			ManualStart();
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_sonidos = ColleccionDeReproductoresDeSonidoParaHoles.AddToPenisLiberadorTip(m_pene);
		}

		public bool TryEyacular(float cantidadMod = 1f, float velMod = 1f)
		{
			if (eyac.ejecutandose || m_eyaculando)
			{
				return false;
			}
			float contraccionesMod = m_contraccionesModificable.ModificarValor(1f);
			cantidadMod = m_cantidadModificable.ModificarValor(cantidadMod);
			eyac.Start(EyacCo(cantidadMod, contraccionesMod, velMod), null, delegate(BaseCoroutineCapsule<CustomMonobehaviourBase>.Contexto c)
			{
				c.onExeption += EyacCo_onExeption;
			});
			return true;
		}

		private void EyacCo_onExeption(Exception arg1, object arg2)
		{
			m_eyaculando = false;
		}

		void PedidoDePhyscisBakeDeSkin.IUser.OnCooked(Mesh mesh, MeshCollider collider, object extraData, Skin cooked, PedidoDePhyscisBakeDeSkin sender)
		{
			if (extraData == null)
			{
				return;
			}
			CookData cookData = (CookData)extraData;
			if (cookData.acumulable == null)
			{
				return;
			}
			Quaternion a = Quaternion.LookRotation(cookData.tipForward);
			Vector3 tipPosition = cookData.tipPosition;
			float maxDistance = cookData.internalsScale * 0.5f;
			float num = ((cookData.impacto.Item1 == ParteDelCuerpoHumano.vag) ? 0.02f : 0.04f);
			float minInclusive = ((cookData.impacto.Item1 == ParteDelCuerpoHumano.vag) ? 0.5f : 3f);
			float maxInclusive = ((cookData.impacto.Item1 == ParteDelCuerpoHumano.vag) ? 1.25f : 8f);
			float t = ((cookData.impacto.Item1 == ParteDelCuerpoHumano.vag) ? 20f : 40f) / 180f;
			int layer = ((cookData.impacto.Item1 == ParteDelCuerpoHumano.vag) ? ConfiguracionGlobal.layersStatic.holePrimario : ConfiguracionGlobal.layersStatic.holeSegundario);
			for (int i = 0; i < cookData.cantidadEmicion; i++)
			{
				Vector3 direction = Quaternion.Slerp(a, UnityEngine.Random.rotation, t) * Vector3.forward;
				Ray ray = new Ray(tipPosition, direction);
				Vector3 direction2 = Quaternion.Slerp(a, UnityEngine.Random.rotation, t) * Vector3.forward;
				Ray ray2 = new Ray(tipPosition, direction2);
				if (collider.Raycast(ray, out var hitInfo, maxDistance) && !(hitInfo.distance <= 0f) && collider.Raycast(ray2, out var hitInfo2, maxDistance) && !(hitInfo.distance <= 0f) && !(Vector3.Distance(hitInfo2.point, hitInfo.point) / cookData.internalsScale > num))
				{
					Quaternion quaternion = Quaternion.LookRotation(hitInfo2.point - hitInfo.point, hitInfo.normal);
					Quaternion quaternion2 = Quaternion.LookRotation(hitInfo.point - hitInfo2.point, hitInfo2.normal);
					GameObject particle = m_emisor.GetParticle(hitInfo.point, quaternion);
					SkinnedMeshRenderer componentInChildren = particle.GetComponentInChildren<SkinnedMeshRenderer>();
					Bounds bounds = componentInChildren.bounds;
					bounds.extents *= 10f;
					componentInChildren.bounds = bounds;
					particle.transform.ExecDeepChild(delegate(Transform transform)
					{
						transform.gameObject.layer = layer;
					});
					particle.AddComponent<DestroyGameObjectAfterTiempoDeJuego>().duration = 3600f;
					SemenPunto.FindSemenBones(particle.transform, out var _, out var _, out var bone2, out var bone3, out var StretchedBone);
					cookData.acumulable.AcumularParticleToDestroy(particle, bone2, bone3);
					StretchToAfterLastStandaloneUser componentNotNull = StretchedBone.GetComponentNotNull<StretchToAfterLastStandaloneUser>();
					componentNotNull.stretchToConfig.volumenVariation = new float2(1f, 1f);
					componentNotNull.stretchToConfig.maxScale = new float2(1f, 1f);
					componentNotNull.Init(StretchedBone, bone3);
					bone2.SetPositionAndRotation(hitInfo.point, quaternion);
					bone3.SetPositionAndRotation(hitInfo2.point, quaternion2);
					float num2 = UnityEngine.Random.Range(minInclusive, maxInclusive) * cookData.internalsScale * 0.1f;
					float num3 = UnityEngine.Random.Range(minInclusive, maxInclusive) * cookData.internalsScale * 0.1f;
					bone2.localScale = Vector3.one * num2;
					bone3.localScale = Vector3.one * num3;
					AddAtachement(num2 * 0.001f, cookData, hitInfo, quaternion, bone2, particle, sender);
					AddAtachement(num3 * 0.001f, cookData, hitInfo2, quaternion2, bone3, particle, sender);
				}
			}
			static SkinAndShapeTransformToTriangleSurfaceUser AddAtachement(float offset, CookData cookData2, RaycastHit raycastHit, Quaternion worldRotation, Transform transform, GameObject semenParticle, PedidoDePhyscisBakeDeSkin pedido)
			{
				pedido.GetWorldVerticesOfTriangle(raycastHit.triangleIndex, out var _, out var _, out var _, out var _, out var _, out var _, out var _, out var _, out var _, out var _, out var _, out var _, out var _, out var _, out var _, out var wNormal, out var wNormal2, out var wNormal3, out var wTangent, out var wTangent2, out var wTangent3);
				Vector3 forward = wNormal * raycastHit.barycentricCoordinate.x + wNormal2 * raycastHit.barycentricCoordinate.y + wNormal3 * raycastHit.barycentricCoordinate.z;
				Vector3 upwards = wTangent * raycastHit.barycentricCoordinate.x + wTangent2 * raycastHit.barycentricCoordinate.y + wTangent3 * raycastHit.barycentricCoordinate.z;
				SkinAndShapeTransformToTriangleSurfaceUser skinAndShapeTransformToTriangleSurfaceUser = transform.gameObject.AddComponent<SkinAndShapeTransformToTriangleSurfaceUser>();
				skinAndShapeTransformToTriangleSurfaceUser.onSystemaDisabled += delegate
				{
					UnityEngine.Object.Destroy(semenParticle);
				};
				skinAndShapeTransformToTriangleSurfaceUser.onSystemaDestroyed += delegate
				{
					UnityEngine.Object.Destroy(semenParticle);
				};
				Quaternion quaternion3 = Quaternion.Inverse(pedido.owner.skinnedMeshRenderer.transform.rotation) * worldRotation;
				Quaternion rotation = Quaternion.LookRotation(forward, upwards);
				skinAndShapeTransformToTriangleSurfaceUser.barycentricsCoordinates = raycastHit.barycentricCoordinate;
				skinAndShapeTransformToTriangleSurfaceUser.deltaRotation = Quaternion.Inverse(rotation) * quaternion3;
				skinAndShapeTransformToTriangleSurfaceUser.deltaPosition = new Vector3(0f, 0f, offset);
				skinAndShapeTransformToTriangleSurfaceUser.Init(pedido.owner.triangleAttachmentSystem, transform, raycastHit.triangleIndex);
				return skinAndShapeTransformToTriangleSurfaceUser;
			}
		}

		private IEnumerator EyacCo(float cantidadMod, float contraccionesMod, float velMod)
		{
			m_eyaculando = true;
			this.eyaculating?.Invoke(this);
			int cantidadContrac = Mathf.CeilToInt((float)(UnityEngine.Random.Range(-1, 1) + cantidadDeContracciones) * contraccionesMod);
			cantidadContrac = Mathf.Clamp(cantidadContrac, 1, 20);
			int cantidadEmicion = Mathf.CeilToInt((float)m_defaultEmisionConfig.count * UnityEngine.Random.Range(0.8f, 1.25f) * cantidadMod);
			cantidadEmicion = Mathf.Clamp(cantidadEmicion, 1, 200);
			for (int i = 0; i < cantidadContrac; i++)
			{
				float t = Mathf.InverseLerp(cantidadContrac, 0f, i);
				float valor = eyaculacionContraccionCoolDown * Mathf.Lerp(ultimaEyaculacionCoolDownMod, 1f, t);
				int localCantidadEmicion = Mathf.CeilToInt((float)cantidadEmicion * Mathf.Lerp(ultimaEyaculacionDisminicionDeParticulasMod, 1f, t));
				float localvelocidadMod = velMod * Mathf.Lerp(ultimaEyaculacionDisminicionDeVelocidadMod, 1f, t);
				if (i > 0)
				{
					yield return new WaitForSeconds(valor.Random(0.333f));
				}
				EmitingMods mod = EmitingMods.@default;
				this.emiting?.Invoke(localCantidadEmicion, cantidadContrac, i + 1, ref mod, this);
				if (mod.aborting)
				{
					break;
				}
				int num = Mathf.CeilToInt((float)localCantidadEmicion * mod.cantidad);
				EmisorDeSemenChain.NextEmisionConfig config = m_defaultEmisionConfig;
				config.count = num;
				config.maxVelocity = config.maxVelocity * mod.velocidad * localvelocidadMod;
				config.minVelocity = config.maxVelocity * mod.velocidad * localvelocidadMod;
				m_emisor.next = config;
				if (m_pene.isPenetrating)
				{
					BoneStretchedChain boneStretchedChain = m_pene.TryGetPenetratingHole();
					if (boneStretchedChain == null)
					{
						Debug.LogError("No se encontro penetrating hole", this);
					}
					else
					{
						float particleVolumenAproxV = EmisorDeSemenChain.GetParticleVolumenAproxV2(m_pene, ref config, m_emisor);
						if (!boneStretchedChain.TryGetComponent<ISemenAcumulable>(out var component))
						{
							Debug.LogError("hole: " + boneStretchedChain.name + " no puede acumular semen", this);
						}
						else
						{
							float num2 = component.GetParticleVolumenAproxMililiters(TipoDeSemen.semen) ?? particleVolumenAproxV;
							float num3 = particleVolumenAproxV / num2;
							int num4 = Mathf.CeilToInt((float)num * num3);
							component.Acumular(m_pene, TipoDeSemen.semen, num4, particleVolumenAproxV, m_emisor.direccionDeEmision * Mathf.Max(config.maxVelocity, config.minVelocity));
							CharAi componentEnRoot = boneStretchedChain.GetComponentEnRoot<CharAi>();
							if (componentEnRoot != null)
							{
								ParteDelCuerpoHumano parte;
								if (!(boneStretchedChain is IVagHole))
								{
									if (!(boneStretchedChain is IAnusHole))
									{
										if (!(boneStretchedChain is IBocaHole))
										{
											throw new ArgumentOutOfRangeException(boneStretchedChain.ToString());
										}
										parte = ParteDelCuerpoHumano.bocaInterno;
									}
									else
									{
										parte = ParteDelCuerpoHumano.ano;
									}
								}
								else
								{
									parte = ParteDelCuerpoHumano.vag;
								}
								componentEnRoot.RegistrarSemenSobre(parte, TipoDeSemen.semen, Side.none, num4);
							}
						}
					}
					if (boneStretchedChain == null)
					{
						Debug.LogError("No se encontro penetrating hole", this);
					}
					else
					{
						float num5 = 0f - Mathf.Clamp01(boneStretchedChain.profundidadPhysicsUnClampWeigth).OutPow(2f);
						if (m_sonidos != null)
						{
							float input = num5 * (2f / 3f) + (0f - Mathf.Clamp01(localvelocidadMod)) * (1f / 3f);
							m_sonidos.ReproducirParaInput(input);
						}
					}
				}
				else
				{
					m_emisor.EmitirDesdePene(m_pene, this);
					if (m_sonidos != null)
					{
						float input2 = Mathf.InverseLerp(2f, 0.5f, m_pene.worldScale) * (2f / 3f) + Mathf.Clamp01(localvelocidadMod) * (1f / 3f);
						m_sonidos.ReproducirParaInput(input2);
					}
				}
				this.emited?.Invoke(num, cantidadContrac, i + 1, ref mod, this);
			}
			m_eyaculando = false;
			if (eyac.ejecutandose)
			{
				eyac.Stop();
			}
			this.eyaculated?.Invoke(this);
		}

		protected override void OnAplicar()
		{
			base.OnAplicar();
			TryEyacular();
		}
	}
}

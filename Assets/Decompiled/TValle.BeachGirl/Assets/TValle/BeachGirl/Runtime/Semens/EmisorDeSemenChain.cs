using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Assets._ReusableScripts.CuchiCuchi;
using Assets._ReusableScripts.CuchiCuchi.PhysicsAndBonesScripts.Puntos;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Assets.TValle.BeachGirl.Runtime.Semens
{
	public sealed class EmisorDeSemenChain : AplicableCustomMonobehaviour
	{
		[Serializable]
		public struct NextEmisionConfig
		{
			public float scale;

			public float maxVelocity;

			public float minVelocity;

			public float impulseOutPower;

			public float maxScale;

			public float minScale;

			public float scaleOutPower;

			public float maxWaitToBind;

			public float minWaitToBind;

			public float waitToBindOutPower;

			[Range(0f, 1f)]
			public float scaleRandomization;

			[Range(0f, 1f)]
			public float velocityRandomization;

			[Range(0f, 1f)]
			public float velocityDirectionRandomization;

			[Range(0f, 1f)]
			public float waitToBindRandomization;

			[Range(0f, 180f)]
			public float velocityDirectionRandomizationMinAngle;

			[Range(0f, 180f)]
			public float velocityDirectionRandomizationMaxAngle;

			public float distanceToBreakMod;

			public int count;

			public bool corregirTrayectoria;

			public float corregiendTrayectoriaDragAdd;

			public bool puedeHacerBindMientrasCorregeTrayectoria;

			public bool ignorarCollisionesMientrasCorregeTrayectoria;

			public static NextEmisionConfig @default => new NextEmisionConfig
			{
				scale = 1f,
				maxVelocity = 3.75f,
				minVelocity = 2.5f,
				impulseOutPower = 1f / 3f,
				maxScale = 1f,
				minScale = 0.3333333f,
				scaleOutPower = 1f / 3f,
				maxWaitToBind = 0.01f,
				minWaitToBind = 0.01f,
				waitToBindOutPower = 1f,
				scaleRandomization = 1f,
				velocityRandomization = 0.25f,
				velocityDirectionRandomization = 0.2f,
				waitToBindRandomization = 0f,
				velocityDirectionRandomizationMinAngle = 0f,
				velocityDirectionRandomizationMaxAngle = 90f,
				distanceToBreakMod = 1f,
				count = 30,
				corregirTrayectoria = true,
				corregiendTrayectoriaDragAdd = 0f,
				puedeHacerBindMientrasCorregeTrayectoria = false,
				ignorarCollisionesMientrasCorregeTrayectoria = true
			};
		}

		public PuntoGenerico.Configuracion puntosConfig = new PuntoGenerico.Configuracion();

		public SemenPunto.Config semenPuntoConfig = new SemenPunto.Config();

		public NextEmisionConfig next = NextEmisionConfig.@default;

		public GameObject puntoPrefab;

		public TipoDeSemen tipo;

		private static List<Collider> m_TempPenisColliders = new List<Collider>();

		public Vector3 direccionDeEmision => -base.transform.forward;

		public event Action<SemenChain, EmisorDeSemenChain> onChainCreated;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
		}

		public SemenChain EmitirAnonimus()
		{
			return EmitirDesdePene(null, null);
		}

		public void EmitirTesting()
		{
			EmitirDesdePene(null, null);
		}

		public static float ParticleScale(IPeneSimple pene)
		{
			return Mathf.Lerp(pene.worldScale / 0.75f, 1f, 0.8f);
		}

		public static float ParticleScale(IHole hole)
		{
			return hole.worldScaleReal;
		}

		public static float GetParticleVolumenAproxV2(IHole hole, ref NextEmisionConfig config, EmisorDeSemenChain emisor)
		{
			return Mathf.Clamp(Mathf.Pow(ParticleScale(hole) * config.scale * Mathf.Max(config.maxScale, config.minScale) * emisor.semenPuntoConfig.colliderRadius * 100f * 2f, 3f), 0.01f, 1000f);
		}

		public static float GetParticleVolumenAproxV2(IPeneSimple pene, ref NextEmisionConfig config, EmisorDeSemenChain emisor)
		{
			return Mathf.Clamp(Mathf.Pow(ParticleScale(pene) * config.scale * Mathf.Max(config.maxScale, config.minScale) * emisor.semenPuntoConfig.colliderRadius * 100f * 2f, 3f), 0.01f, 1000f);
		}

		public static float GetParticleDefaultVolumenAproxV2()
		{
			return Mathf.Pow(0.4f, 3f);
		}

		public void EmitirDesdePeneConOverflow(IPeneSimple Owner, UnityEngine.Object sender, int overflow, Func<Vector3> positionGetter = null, Func<Quaternion> rotationGetter = null)
		{
			if (Owner == null)
			{
				Owner = CurrentMainCharacter<CurrentMainChar, MainChar>.current.GetComponentInChildren<IPeneSimple>();
			}
			float scaleMod = ParticleScale(Owner);
			float velMod = Mathf.Lerp(Owner.worldScale, 1f, 0.85f);
			if (positionGetter != null)
			{
				base.transform.position = positionGetter();
			}
			if (rotationGetter != null)
			{
				base.transform.rotation = rotationGetter() * Quaternion.AngleAxis(180f, Vector3.up);
			}
			emitir(Owner.inmediateOwner, sender, Owner, scaleMod, velMod, Owner.GetColliders, Owner.worldMaxWidth * 2f, next);
			for (int i = 0; i < overflow; i++)
			{
				emitir(Owner.inmediateOwner, sender, Owner, scaleMod, velMod, Owner.GetColliders, Owner.worldMaxWidth * 2f, next);
			}
		}

		public SemenChain EmitirDesdePene(IPeneSimple Owner, UnityEngine.Object sender, Func<Vector3> positionGetter = null, Func<Quaternion> rotationGetter = null)
		{
			if (Owner == null)
			{
				Owner = CurrentMainCharacter<CurrentMainChar, MainChar>.current.GetComponentInChildren<IPeneSimple>();
			}
			float scaleMod = ParticleScale(Owner);
			float velMod = Mathf.Lerp(Owner.worldScale, 1f, 0.85f);
			if (positionGetter != null)
			{
				base.transform.position = positionGetter();
			}
			if (rotationGetter != null)
			{
				base.transform.rotation = rotationGetter() * Quaternion.AngleAxis(180f, Vector3.up);
			}
			return emitir(Owner.inmediateOwner, sender, Owner, scaleMod, velMod, Owner.GetColliders, Owner.worldMaxWidth * 2f, next);
		}

		public SemenChain EmitirDesdeHole(ICharacter Owner, UnityEngine.Object sender, IHole from, Func<Vector3> positionGetter = null, Func<Quaternion> rotationGetter = null)
		{
			if (Owner == null)
			{
				Owner = CurrentMainCharacter<CurrentMainChar, MainChar>.current.character;
			}
			float scaleMod = ParticleScale(from);
			float velMod = Mathf.Lerp(from.worldScaleReal, 1f, 0.85f);
			if (positionGetter != null)
			{
				base.transform.position = positionGetter();
			}
			if (rotationGetter != null)
			{
				base.transform.rotation = rotationGetter() * Quaternion.AngleAxis(180f, Vector3.up);
			}
			return emitir(Owner, sender, null, scaleMod, velMod, from.GetWallColliders, null, next);
		}

		public GameObject GetParticle(Vector3 position, Quaternion rotation)
		{
			return UnityEngine.Object.Instantiate(puntoPrefab, position, rotation);
		}

		private SemenChain emitir(ICharacter Owner, UnityEngine.Object sender, IPeneSimple Pene, float scaleMod, float velMod, Action<List<Collider>> collidersToIgnoreLoader, float? rangoDeCorreccion, NextEmisionConfig emitConfig)
		{
			SemenChain semenChain = new GameObject("SemenChain").AddComponent<SemenChain>();
			SceneManager.MoveGameObjectToScene(semenChain.gameObject, Owner.rootBoneTransform.gameObject.scene);
			semenChain.SetManualStart();
			semenChain.transform.SetPositionAndRotation(base.transform.position, base.transform.rotation);
			semenChain.transform.localScale = Vector3.one * scaleMod;
			List<Transform> list = new List<Transform>();
			float num = semenPuntoConfig.colliderRadius * 2f;
			float num2 = 0f;
			for (int i = 0; i < emitConfig.count; i++)
			{
				GameObject gameObject = UnityEngine.Object.Instantiate(puntoPrefab, semenChain.transform.position, semenChain.transform.rotation, semenChain.transform);
				float num3 = emitConfig.scale * Mathf.Lerp(emitConfig.minScale, emitConfig.maxScale, Mathf.InverseLerp(emitConfig.count - 1, 0f, i).OutPow(emitConfig.scaleOutPower));
				if (emitConfig.scaleRandomization > 0f)
				{
					num3 = UnityEngine.Random.Range(Mathf.Lerp(num3, num3 * 0.5f, emitConfig.scaleRandomization), Mathf.Lerp(num3, num3 * 2f, emitConfig.scaleRandomization));
				}
				float num4 = num * num3;
				gameObject.transform.localScale = new Vector3(num3, num3, num3);
				gameObject.transform.localPosition = new Vector3(0f, 0f, num2);
				list.Add(gameObject.transform);
				num2 += num4;
			}
			semenChain.SetReferences(puntosConfig, semenPuntoConfig, tipo, Owner, Pene, this, sender, list);
			semenChain.ManualStart();
			this.onChainCreated?.Invoke(semenChain, this);
			try
			{
				collidersToIgnoreLoader?.Invoke(m_TempPenisColliders);
				for (int j = 0; j < semenChain.semenPuntos.Count; j++)
				{
					SemenPunto semenPunto = semenChain.semenPuntos[j];
					ExtendedMonoBehaviour.IgnorarCollisionesV2(semenPunto.semenCollider, m_TempPenisColliders);
					float num5 = velMod * Mathf.Lerp(emitConfig.minVelocity, emitConfig.maxVelocity, Mathf.InverseLerp(semenChain.semenPuntos.Count - 1, 0f, j).OutPow(emitConfig.impulseOutPower));
					if (emitConfig.velocityRandomization > 0f)
					{
						num5 = UnityEngine.Random.Range(Mathf.Lerp(num5, num5 * 0.5f, emitConfig.velocityRandomization), Mathf.Lerp(num5, num5 * 2f, emitConfig.velocityRandomization));
					}
					Vector3 vector = direccionDeEmision;
					if (emitConfig.velocityDirectionRandomization > 0f)
					{
						Vector3 b = base.transform.rotation * -MathfExtension.RandomLocalDirection(emitConfig.velocityDirectionRandomizationMinAngle, emitConfig.velocityDirectionRandomizationMaxAngle);
						vector = Vector3.Lerp(vector, b, emitConfig.velocityDirectionRandomization);
					}
					semenPunto.distanceToBreakMod = emitConfig.distanceToBreakMod;
					semenPunto.ChangeVelocity(vector, num5);
					float num6 = scaleMod * Mathf.Lerp(emitConfig.minWaitToBind, emitConfig.maxWaitToBind, Mathf.InverseLerp(semenChain.semenPuntos.Count - 1, 0f, j).OutPow(emitConfig.waitToBindOutPower));
					if (emitConfig.waitToBindRandomization > 0f)
					{
						num6 = UnityEngine.Random.Range(Mathf.Lerp(num6, num6 * 0.5f, emitConfig.waitToBindRandomization), Mathf.Lerp(num6, num6 * 2f, emitConfig.waitToBindRandomization));
					}
					semenPunto.SetWaitToBind(num6);
				}
			}
			finally
			{
				m_TempPenisColliders.Clear();
			}
			if (emitConfig.corregirTrayectoria)
			{
				GlobalUpdater.instancia.StartCorrutinaOnEvent(GlobalUpdater.UpdateType.meshGeneralModsUpdate1, this, CorregirTrayectoriaRutine(semenChain, base.transform, emitConfig));
			}
			else
			{
				for (int k = 0; k < semenChain.semenPuntos.Count; k++)
				{
					SemenPunto semenPunto2 = semenChain.semenPuntos[k];
					semenPunto2.StartCheckDuration();
					semenPunto2.StartWaitToBind();
				}
			}
			return semenChain;
		}

		private void ProyectToInternals(IHoleInternals holeInternals, Rigidbody body)
		{
			body.transform.position = holeInternals.ProyectTo(body.transform.position);
		}

		private IEnumerator CorregirTrayectoriaRutine(SemenChain chain, Transform emisor, NextEmisionConfig emitionConfig)
		{
			IHoleInternals holeInternals = emisor.GetComponentInParent<IHole>()?.internals;
			bool tieneInternals = holeInternals != null;
			List<SemenPunto> puntos = chain.semenPuntos.ToList();
			List<ModificadorDeBool> m_puedeHacerBindAnds = new List<ModificadorDeBool>();
			List<int> m_puntosCollidersLayers = new List<int>();
			List<float> m_puntosMaxTimeToReachEmitor = new List<float>();
			List<float> m_puntosDefaultDrags = new List<float>();
			List<Vector3> m_puntosStartPointsLocales = new List<Vector3>();
			for (int i = 0; i < puntos.Count; i++)
			{
				SemenPunto semenPunto = puntos[i];
				m_puedeHacerBindAnds.Add(semenPunto.puedeHacerBindAnd.ObtenerModificadorNotNull(emisor));
				m_puntosCollidersLayers.Add(semenPunto.semenCollider.gameObject.layer);
				m_puntosMaxTimeToReachEmitor.Add(Mathf.Clamp((emisor.position - semenPunto.bodyTransform.position).magnitude / emitionConfig.minVelocity, float.Epsilon, float.MaxValue));
				m_puntosStartPointsLocales.Add(emisor.InverseTransformPoint(semenPunto.bodyTransform.position));
				if (semenPunto.body != null)
				{
					m_puntosDefaultDrags.Add(semenPunto.body.linearDamping);
					if (tieneInternals)
					{
						ProyectToInternals(holeInternals, semenPunto.body);
						semenPunto.SendVisualToLayer(ConfiguracionGlobal.layersStatic.transparentFX);
					}
				}
			}
			float startTime = Time.time;
			yield return null;
			while (!(emisor == null))
			{
				bool todosLosPuntosFueraDeEmisor = true;
				float value = Time.time - startTime;
				Vector3 vector = -emisor.forward;
				Vector3 position = emisor.position;
				for (int num = puntos.Count - 1; num >= 0; num--)
				{
					SemenPunto semenPunto2 = puntos[num];
					ModificadorDeBool modificadorDeBool = m_puedeHacerBindAnds[num];
					modificadorDeBool.valor.valor = true;
					if (semenPunto2 == null || semenPunto2.isBinded || semenPunto2.isManualMode)
					{
						modificadorDeBool.TryRemoverDeOwner();
						m_puntosCollidersLayers.RemoveAt(num);
						m_puedeHacerBindAnds.RemoveAt(num);
						puntos.RemoveAt(num);
						m_puntosMaxTimeToReachEmitor.RemoveAt(num);
						m_puntosStartPointsLocales.RemoveAt(num);
						m_puntosDefaultDrags.RemoveAt(num);
					}
					else
					{
						if (semenPunto2.semenCollider != null)
						{
							semenPunto2.semenCollider.gameObject.layer = m_puntosCollidersLayers[num];
						}
						semenPunto2.DisableVisual(disable: false);
						Rigidbody body = semenPunto2.body;
						if (body == null || body.isKinematic)
						{
							modificadorDeBool.TryRemoverDeOwner();
							m_puntosCollidersLayers.RemoveAt(num);
							m_puedeHacerBindAnds.RemoveAt(num);
							puntos.RemoveAt(num);
							m_puntosMaxTimeToReachEmitor.RemoveAt(num);
							m_puntosStartPointsLocales.RemoveAt(num);
							m_puntosDefaultDrags.RemoveAt(num);
							semenPunto2.StartCheckDuration();
							semenPunto2.StartWaitToBind();
						}
						else
						{
							body.useGravity = true;
							body.linearDamping = m_puntosDefaultDrags[num];
							Vector3 vector2 = position + vector * semenPunto2.particleWorldRarius;
							if (Vector3.Dot(vector, (vector2 - body.transform.position).normalized) < 0f)
							{
								modificadorDeBool.TryRemoverDeOwner();
								m_puntosCollidersLayers.RemoveAt(num);
								m_puedeHacerBindAnds.RemoveAt(num);
								puntos.RemoveAt(num);
								m_puntosMaxTimeToReachEmitor.RemoveAt(num);
								m_puntosStartPointsLocales.RemoveAt(num);
								m_puntosDefaultDrags.RemoveAt(num);
								semenPunto2.StartCheckDuration();
								semenPunto2.StartWaitToBind();
							}
							else
							{
								todosLosPuntosFueraDeEmisor = false;
								if (!emitionConfig.puedeHacerBindMientrasCorregeTrayectoria)
								{
									modificadorDeBool.valor.valor = false;
								}
								if (emitionConfig.ignorarCollisionesMientrasCorregeTrayectoria && semenPunto2.semenCollider != null)
								{
									semenPunto2.semenCollider.gameObject.layer = ConfiguracionGlobal.layersStatic.ignoreAll;
								}
								semenPunto2.DisableVisual(disable: true);
								body.useGravity = false;
								body.linearDamping = m_puntosDefaultDrags[num] + emitionConfig.corregiendTrayectoriaDragAdd;
								Vector3 vector3 = Math3d.ProjectPointOnLine(vector2, -vector, body.transform.position);
								body.transform.position = vector3;
								float num2 = Mathf.InverseLerp(0f, m_puntosMaxTimeToReachEmitor[num], value);
								Vector3 vector4 = Vector3.Lerp(emisor.TransformPoint(m_puntosStartPointsLocales[num]), vector2, num2);
								if (Vector3.Distance(vector2, vector4) < Vector3.Distance(vector2, vector3))
								{
									body.transform.position = vector4;
								}
								if (tieneInternals)
								{
									ProyectToInternals(holeInternals, body);
									semenPunto2.SendVisualToLayer(ConfiguracionGlobal.layersStatic.transparentFX);
								}
								if (num2 >= 1f)
								{
									modificadorDeBool.valor.valor = true;
									if (semenPunto2.semenCollider != null)
									{
										semenPunto2.semenCollider.gameObject.layer = m_puntosCollidersLayers[num];
									}
									semenPunto2.DisableVisual(disable: false);
									body.useGravity = true;
									body.linearDamping = m_puntosDefaultDrags[num];
									modificadorDeBool.TryRemoverDeOwner();
									m_puntosCollidersLayers.RemoveAt(num);
									m_puedeHacerBindAnds.RemoveAt(num);
									puntos.RemoveAt(num);
									m_puntosMaxTimeToReachEmitor.RemoveAt(num);
									m_puntosStartPointsLocales.RemoveAt(num);
									m_puntosDefaultDrags.RemoveAt(num);
									semenPunto2.StartCheckDuration();
									semenPunto2.StartWaitToBind();
								}
							}
						}
					}
				}
				if (!todosLosPuntosFueraDeEmisor)
				{
					yield return null;
				}
				if (todosLosPuntosFueraDeEmisor)
				{
					break;
				}
			}
		}

		[Obsolete("implementar corutina en after physcis constraint")]
		private IEnumerator CorregirPuntosRutine(SemenChain chain, Transform emisor, float maxDistance)
		{
			WaitForFixedUpdate w = new WaitForFixedUpdate();
			SemenPunto[] puntos = chain.semenPuntos.ToArray();
			yield return w;
			while (!(emisor == null))
			{
				bool todosLosPuntosFueraDeEmisor = true;
				Vector3 forward = emisor.forward;
				Vector3 position = emisor.position;
				foreach (SemenPunto semenPunto in puntos)
				{
					if (semenPunto == null)
					{
						continue;
					}
					Rigidbody body = semenPunto.body;
					if (!(body == null) && !body.isKinematic && !(Vector3.Dot(forward, (body.position - position).normalized) >= 0f))
					{
						Vector3 vector = Math3d.ProjectPointOnLine(position, forward, body.position);
						if ((vector - body.position).sqrMagnitude < maxDistance * maxDistance)
						{
							todosLosPuntosFueraDeEmisor = false;
							body.position = vector;
						}
					}
				}
				if (!todosLosPuntosFueraDeEmisor)
				{
					yield return w;
				}
				if (todosLosPuntosFueraDeEmisor)
				{
					break;
				}
			}
		}

		protected override CustomMonobehaviourBotonConfig Boton1()
		{
			return new CustomMonobehaviourBotonConfig
			{
				editorTimeVisible = false,
				text = "Emitir"
			};
		}

		protected override void OnAplicar()
		{
			base.OnAplicar();
			EmitirAnonimus();
		}
	}
}

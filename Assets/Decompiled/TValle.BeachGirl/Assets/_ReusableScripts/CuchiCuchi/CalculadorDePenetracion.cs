using System;
using System.Collections;
using System.Collections.Generic;
using Assets.TValle.BeachGirl;
using Assets._ReusableScripts.CuchiCuchi.Penes;
using Assets._ReusableScripts.CuchiCuchi.PhysicsAndBonesScripts;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi
{
	[RequireComponent(typeof(BoneStretchedChain))]
	public class CalculadorDePenetracion : MonoBehaviour
	{
		[Serializable]
		public class RayTransformConfig
		{
			public Transform fondo;

			public Transform entrada;
		}

		[Serializable]
		public class RayConfig
		{
			public LayerMask layerMaskHelper = -1;

			public LayerMask layerMaskPenesInHole = -1;

			public float ancho = 0.02f;
		}

		public RayTransformConfig rayTransformConfig = new RayTransformConfig();

		public RayConfig rayConfig = new RayConfig();

		private Collider[] m_resultsColliderTemp = new Collider[100];

		private RaycastHit[] m_resultsTemp = new RaycastHit[100];

		private static RaycastHit[] m_GlobalresultsTemp = new RaycastHit[100];

		private Dictionary<Rigidbody, RaycastHit> m_resultRigidsTemp = new Dictionary<Rigidbody, RaycastHit>();

		private Dictionary<PenisPart, RaycastHit> m_resultPenisesDicTemp = new Dictionary<PenisPart, RaycastHit>();

		private Dictionary<PenisPart, RaycastHit> m_resultPenisesDicTempValidados = new Dictionary<PenisPart, RaycastHit>();

		private HashSet<PenisPart> m_PArtesTemp = new HashSet<PenisPart>();

		public bool isDebugHelper;

		public bool isDebugHayPenes;

		private BoneStretchedChain m_Circular8BoneChain;

		private void Awake()
		{
			m_Circular8BoneChain = GetComponent<BoneStretchedChain>();
		}

		public bool TryCastHelper(List<PenisPart> resultPuntas, List<RaycastHit> resultHits, float profundidadMod, out float distancia)
		{
			distancia = 0f;
			int num = 0;
			try
			{
				if (rayTransformConfig.fondo == null || rayTransformConfig.entrada == null)
				{
					return false;
				}
				Vector3 forward = rayTransformConfig.entrada.forward;
				Vector3 position = rayTransformConfig.entrada.position;
				float maxDistance = (distancia = Vector3.Distance(rayTransformConfig.fondo.position, rayTransformConfig.entrada.position) * profundidadMod);
				float radius = Mathf.Max(0.01f, rayConfig.ancho * 0.5f);
				num = PhysicsCast.SphereCastNonAlloc(position, radius, forward, m_resultsTemp, maxDistance, rayConfig.layerMaskHelper, QueryTriggerInteraction.Ignore);
				if (num > 0)
				{
					for (int i = 0; i < num; i++)
					{
						RaycastHit item = m_resultsTemp[i];
						if (!(item.rigidbody == null))
						{
							PenisPart component = item.rigidbody.GetComponent<PenisPart>();
							if (!(component == null) && m_PArtesTemp.Add(component))
							{
								resultHits.Add(item);
								resultPuntas.Add(component);
							}
						}
					}
				}
				if (isDebugHelper)
				{
					foreach (RaycastHit resultHit in resultHits)
					{
						_ = resultHit;
					}
				}
				return num > 0;
			}
			finally
			{
				m_PArtesTemp.Clear();
				Array.Clear(m_resultsTemp, 0, num);
			}
		}

		public bool TryEncontrarCercano(out IPene pene)
		{
			int num = 0;
			try
			{
				Vector3 position = rayTransformConfig.entrada.position;
				float radius = Vector3.Distance(rayTransformConfig.fondo.position, rayTransformConfig.entrada.position) * 2f;
				num = Physics.OverlapSphereNonAlloc(position, radius, m_resultsColliderTemp, rayConfig.layerMaskPenesInHole, QueryTriggerInteraction.Collide);
				if (num > 0)
				{
					for (int i = 0; i < num; i++)
					{
						Rigidbody attachedRigidbody = m_resultsColliderTemp[i].attachedRigidbody;
						if (!(attachedRigidbody == null))
						{
							PenisPart component = attachedRigidbody.GetComponent<PenisPart>();
							if (!(component == null) && component.pene != null)
							{
								pene = component.pene;
								return true;
							}
						}
					}
				}
				pene = null;
				return false;
			}
			finally
			{
				Array.Clear(m_resultsColliderTemp, 0, num);
			}
		}

		public bool TryCastMultipleTrayecto(IReadOnlyList<(Vector3 start, Vector3 end, float radius)> trayectos, PenetradorHits result)
		{
			bool result2 = false;
			try
			{
				((ILimpiarPenisHit)result).Limpiar();
				if (trayectos == null || trayectos.Count == 0)
				{
					return result2;
				}
				float num = 0f;
				for (int i = 0; i < trayectos.Count; i++)
				{
					(Vector3, Vector3, float) tuple = trayectos[i];
					Vector3 normalized = (tuple.Item2 - tuple.Item1).normalized;
					Vector3 vector = tuple.Item1 + -normalized * tuple.Item3;
					float num2 = Vector3.Distance(tuple.Item1, tuple.Item2);
					int num3 = 0;
					try
					{
						num3 = PhysicsCast.SphereCastNonAlloc(vector, tuple.Item3, normalized, m_resultsTemp, num2, rayConfig.layerMaskPenesInHole, QueryTriggerInteraction.Collide);
						if (num3 == 0)
						{
							continue;
						}
						for (int j = 0; j < num3; j++)
						{
							RaycastHit raycastHit = m_resultsTemp[j];
							if (raycastHit.distance != 0f)
							{
								raycastHit.distance += num;
								m_resultsTemp[j] = raycastHit;
							}
						}
						LimpiarDic(m_resultRigidsTemp);
						ClasificarRigidHit(m_resultRigidsTemp, num3, m_resultsTemp, tuple.Item1, tuple.Item3, normalized);
						if (m_resultRigidsTemp.Count != 0)
						{
							ClasificarPartHit(m_resultRigidsTemp, m_resultPenisesDicTemp);
							_ = m_resultPenisesDicTemp.Count;
						}
					}
					finally
					{
						if (isDebugHayPenes)
						{
							Debug.DrawLine(vector, vector + normalized * num2, Color.red, 0f, depthTest: false);
							for (int k = 0; k < num3; k++)
							{
								RaycastHit raycastHit2 = m_resultsTemp[k];
								Debug.DrawLine(vector, vector + normalized * (raycastHit2.distance - num), Color.green, 0f, depthTest: false);
							}
						}
						num += num2;
						Array.Clear(m_resultsTemp, 0, num3);
					}
				}
				foreach (KeyValuePair<PenisPart, RaycastHit> item in m_resultPenisesDicTemp)
				{
					PenisPart key = item.Key;
					RaycastHit value = item.Value;
					if (((IPenisPartPenetrationValidator)(key ?? throw new NotSupportedException())).IsValid(key, m_Circular8BoneChain, value) && (!key.inside || key.currentPenetratingHole == m_Circular8BoneChain))
					{
						m_resultPenisesDicTempValidados.Add(key, value);
					}
				}
				if (m_resultPenisesDicTempValidados.Count == 0)
				{
					return result2;
				}
				((IAñadirPenisHit)result).Añadir(m_resultPenisesDicTempValidados, num, m_resultPenisesDicTemp.Count);
				return result.count > 0;
			}
			catch (Exception ex)
			{
				Debug.LogError("Exepcion en CalculadorDePenetracion.TryCastMultipleTrayecto.", base.gameObject);
				throw ex;
			}
			finally
			{
				m_resultPenisesDicTemp.Clear();
				m_resultRigidsTemp.Clear();
				m_resultPenisesDicTempValidados.Clear();
			}
		}

		public bool TryCast(PenetradorHits result)
		{
			_ = Vector3.zero;
			float num = 0f;
			Vector3 zero = Vector3.zero;
			bool flag = false;
			int num2 = 0;
			try
			{
				((ILimpiarPenisHit)result).Limpiar();
				if (rayTransformConfig.fondo == null || rayTransformConfig.entrada == null)
				{
					return flag;
				}
				Vector3 position = rayTransformConfig.entrada.position;
				Vector3 position2 = rayTransformConfig.fondo.position;
				float num3 = rayConfig.ancho * 0.5f;
				zero = (position - position2).normalized;
				Vector3 vector = position2 + -zero * num3;
				num = Vector3.Distance(vector, position);
				num2 = PhysicsCast.SphereCastNonAlloc(vector, num3, zero, m_resultsTemp, num, rayConfig.layerMaskPenesInHole, QueryTriggerInteraction.Collide);
				if (num2 == 0)
				{
					return flag;
				}
				LimpiarDic(m_resultRigidsTemp);
				ClasificarRigidHit(m_resultRigidsTemp, num2, m_resultsTemp, position2, num3, zero);
				if (m_resultRigidsTemp.Count == 0)
				{
					return flag;
				}
				LimpiarDic(m_resultPenisesDicTemp);
				ClasificarPartHit(m_resultRigidsTemp, m_resultPenisesDicTemp);
				if (m_resultPenisesDicTemp.Count == 0)
				{
					return flag;
				}
				foreach (KeyValuePair<PenisPart, RaycastHit> item in m_resultPenisesDicTemp)
				{
					PenisPart key = item.Key;
					RaycastHit value = item.Value;
					if (((IPenisPartPenetrationValidator)(key ?? throw new NotSupportedException())).IsValid(key, m_Circular8BoneChain, value) && (!key.inside || key.currentPenetratingHole == m_Circular8BoneChain))
					{
						m_resultPenisesDicTempValidados.Add(key, value);
					}
				}
				if (m_resultPenisesDicTempValidados.Count == 0)
				{
					return flag;
				}
				((IAñadirPenisHit)result).Añadir(m_resultPenisesDicTempValidados, num, m_resultPenisesDicTemp.Count);
				flag = result.count > 0;
				return flag;
			}
			catch (Exception ex)
			{
				Debug.LogError("Exepcion en CalculadorDePenetracion.TryCast.", base.gameObject);
				throw ex;
			}
			finally
			{
				if (isDebugHayPenes && flag)
				{
					_ = rayTransformConfig.fondo.position;
					for (int i = 0; i < result.count; i++)
					{
						_ = result[i];
					}
				}
				m_resultPenisesDicTemp.Clear();
				m_resultRigidsTemp.Clear();
				m_resultPenisesDicTempValidados.Clear();
				Array.Clear(m_resultsTemp, 0, num2);
			}
		}

		private static void ClasificarRigidHit(Dictionary<Rigidbody, RaycastHit> result, int cantidad, RaycastHit[] hits, Vector3 origin, float castRadius, Vector3 castDirection)
		{
			for (int i = 0; i < cantidad; i++)
			{
				RaycastHit value = hits[i];
				Rigidbody attachedRigidbody = value.collider.attachedRigidbody;
				if (attachedRigidbody == null)
				{
					continue;
				}
				if (value.distance == 0f && value.point == Vector3.zero)
				{
					bool queriesHitBackfaces = Physics.queriesHitBackfaces;
					bool flag;
					try
					{
						Physics.queriesHitBackfaces = false;
						float num = castRadius * 2f * 1.00001f;
						Vector3 origin2 = origin - castDirection * num;
						Ray ray = new Ray(origin2, castDirection);
						flag = value.collider.Raycast(ray, out var _, num);
					}
					finally
					{
						Physics.queriesHitBackfaces = queriesHitBackfaces;
					}
					if (!flag)
					{
						continue;
					}
					value.point = origin;
				}
				if (result.ContainsKey(attachedRigidbody))
				{
					if (result[attachedRigidbody].distance > value.distance)
					{
						result[attachedRigidbody] = value;
					}
				}
				else
				{
					result.Add(attachedRigidbody, value);
				}
			}
		}

		private static void ClasificarPartHit(Dictionary<Rigidbody, RaycastHit> rigidsHits, Dictionary<PenisPart, RaycastHit> result)
		{
			foreach (KeyValuePair<Rigidbody, RaycastHit> rigidsHit in rigidsHits)
			{
				Rigidbody key = rigidsHit.Key;
				RaycastHit value = rigidsHit.Value;
				PenisPart component = key.GetComponent<PenisPart>();
				if (component == null)
				{
					continue;
				}
				if (result.ContainsKey(component))
				{
					if (result[component].distance > value.distance)
					{
						result[component] = value;
					}
				}
				else
				{
					result.Add(component, value);
				}
			}
		}

		private static void LimpiarDic(IDictionary dic)
		{
			if (dic != null && dic.Count > 0)
			{
				dic.Clear();
			}
		}
	}
}

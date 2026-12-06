using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.PhysicsAndBonesScripts.Puntos;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.PhysicsAndBonesScripts.Cadenas
{
	[RequireComponent(typeof(CadenaLinearDeLargoVariable))]
	public sealed class CollidersParaCadenaLinearDeLargoVariable : CustomUpdatedMonobehaviourBase
	{
		public PhysicsMaterial material;

		public bool addLast = true;

		[Range(0f, 1f)]
		public float largoAAnchoMod = 0.33f;

		private CadenaLinearDeLargoVariable m_cadena;

		[CoolArrayItem(removable = false)]
		private List<BoxCollider> m_collidersProducidos = new List<BoxCollider>();

		public IReadOnlyList<Collider> colliders => m_collidersProducidos;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_cadena = GetComponent<CadenaLinearDeLargoVariable>();
			if (m_cadena == null)
			{
				throw new ArgumentNullException("m_cadena", "m_cadena null reference.");
			}
			if (material == null)
			{
				throw new ArgumentNullException("material", "material null reference.");
			}
			m_cadena.pointsStared += M_cadena_pointsStared;
		}

		private void M_cadena_pointsStared(LinearChainTipo2<PuntoGenerico, PuntoGenerico.Configuracion> obj)
		{
			int cantidadDePuntos = m_cadena.cantidadDePuntos;
			for (int i = 0; i < cantidadDePuntos; i++)
			{
				bool flag = i == cantidadDePuntos - 1;
				if (flag && !addLast)
				{
					continue;
				}
				PuntoGenerico puntoGenerico = m_cadena[i];
				if (!flag)
				{
					Transform transform = m_cadena[i + 1].jointRigidbody.transform;
					if (!(transform == null))
					{
						float num = Vector3.Distance(puntoGenerico.jointRigidbody.transform.position, transform.position);
						if (!(num <= 0f))
						{
							BoxCollider boxCollider = puntoGenerico.jointRigidbody.transform.CreateChild(puntoGenerico.name + "Collider").gameObject.AddComponent<BoxCollider>();
							ExtendedMonoBehaviour.PointToPointCollider(boxCollider, puntoGenerico.jointRigidbody.transform, transform, largoAAnchoMod * num, isNub: false);
							m_collidersProducidos.Add(boxCollider);
							boxCollider.sharedMaterial = material;
						}
					}
				}
				else
				{
					Vector3 vector = m_cadena[i - 1].jointRigidbody.transform.position - puntoGenerico.jointRigidbody.transform.position;
					float magnitude = vector.magnitude;
					if (!(magnitude <= 0f))
					{
						BoxCollider boxCollider2 = puntoGenerico.jointRigidbody.transform.CreateChild(puntoGenerico.name + "Collider").gameObject.AddComponent<BoxCollider>();
						ExtendedMonoBehaviour.PointToPointCollider(boxCollider2, puntoGenerico.jointRigidbody.transform, puntoGenerico.jointRigidbody.transform.position + -vector.normalized * magnitude, largoAAnchoMod * magnitude, isNub: false);
						m_collidersProducidos.Add(boxCollider2);
						boxCollider2.sharedMaterial = material;
					}
				}
			}
		}
	}
}

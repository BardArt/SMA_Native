using System.Collections.Generic;
using UnityEngine;

namespace Assets._ReusableScripts.Miscellaneous
{
	public sealed class ProyectorDePuntos : CustomUpdatedMonobehaviourBase
	{
		public LayerMask layerMask;

		public Vector3 worldDirectionToProyect;

		public Vector3 rotationOffSet;

		public float maxDistance;

		public float backwardsDistanceMod;

		public float backwardsDistance = 0.01f;

		public float velocidad = 0.5f;

		public float velocidadAngular = 100f;

		[CoolArrayItem]
		public List<Transform> puntos = new List<Transform>();

		private Vector3? lastPosition;

		private Quaternion? lastRotation;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
		}

		public void Actualizar()
		{
			for (int i = 0; i < puntos.Count; i++)
			{
				Transform transform = puntos[i];
				PhysicsCast.ProyectarPunto(out var proyectedPoint, out var proyectedPointNormal, transform.position, worldDirectionToProyect, layerMask, maxDistance, backwardsDistanceMod, backwardsDistance);
				if (!lastPosition.HasValue || !lastRotation.HasValue)
				{
					lastPosition = proyectedPoint;
					lastRotation = Quaternion.LookRotation(-proyectedPointNormal, transform.up) * Quaternion.Euler(rotationOffSet);
					transform.SetPositionAndRotation(lastPosition.Value, lastRotation.Value);
				}
				else
				{
					lastPosition = Vector3.MoveTowards(lastPosition.Value, proyectedPoint, Time.deltaTime * velocidad);
					lastRotation = Quaternion.RotateTowards(lastRotation.Value, Quaternion.LookRotation(-proyectedPointNormal, transform.up) * Quaternion.Euler(rotationOffSet), Time.deltaTime * velocidadAngular);
					transform.SetPositionAndRotation(lastPosition.Value, lastRotation.Value);
				}
			}
		}

		public void Clear()
		{
			lastPosition = null;
			lastRotation = null;
		}
	}
}

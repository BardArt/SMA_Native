using UnityEngine;

namespace Assets._ReusableScripts.Testing
{
	public class CastSphereAndDrawHits : AplicableBehaviour
	{
		public enum Tipo
		{
			SphereCast,
			OverlapPlusClosestPoint,
			SphereCastZeroPlusClosestPoint
		}

		public LayerMask layerMask;

		public Tipo tipo;

		public float radius = 1f;

		public float largo = 100f;

		public float drawDuration = 3f;

		public override string aplicarButtonString => "CAST SPHERE";

		protected override void OnAplicar()
		{
			base.OnAplicar();
			if (tipo == Tipo.SphereCast)
			{
				RaycastHit[] array = Physics.SphereCastAll(base.transform.position, radius, base.transform.forward, largo, layerMask, QueryTriggerInteraction.Ignore);
				foreach (RaycastHit raycastHit in array)
				{
					_ = raycastHit.distance;
					_ = 0f;
				}
			}
			else if (tipo == Tipo.OverlapPlusClosestPoint)
			{
				Collider[] array2 = new Collider[50];
				int num = Physics.OverlapSphereNonAlloc(base.transform.position, radius, array2, layerMask, QueryTriggerInteraction.Ignore);
				for (int j = 0; j < num; j++)
				{
					array2[j].ClosestPoint(base.transform.position);
				}
			}
			else
			{
				if (tipo != Tipo.SphereCastZeroPlusClosestPoint)
				{
					return;
				}
				RaycastHit[] array = Physics.SphereCastAll(base.transform.position, radius, base.transform.forward, 0f, layerMask, QueryTriggerInteraction.Ignore);
				for (int i = 0; i < array.Length; i++)
				{
					RaycastHit raycastHit2 = array[i];
					if (!(raycastHit2.distance > 0f))
					{
						raycastHit2.collider.ClosestPointOnBounds(base.transform.position);
					}
				}
			}
		}
	}
}

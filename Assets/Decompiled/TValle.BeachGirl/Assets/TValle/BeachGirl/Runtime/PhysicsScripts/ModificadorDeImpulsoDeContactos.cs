using System;
using Unity.Collections;
using Unity.Mathematics;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Runtime.PhysicsScripts
{
	[Obsolete("bugueado en esta version")]
	public class ModificadorDeImpulsoDeContactos : ModificadorDeContactosBase<ModificadorDeImpulsoDeContactos, ModificadorDeImpulsoDeContactosUser, ModificadorDeImpulsoDeContactos.Data>
	{
		[Serializable]
		public struct Data
		{
			public int layer;

			public float2 separationRange;

			public float2[] separationRangePerLayer;

			public float impulseCap;

			public float[] impulseCapPerLayer;
		}

		protected override void Physics_ContactModifyEvent(PhysicsScene arg1, NativeArray<ModifiableContactPair> arg2)
		{
			for (int i = 0; i < arg2.Length; i++)
			{
				ModifiableContactPair modifiableContactPair = arg2[i];
				bool flag = m_collidersIds.Contains(modifiableContactPair.colliderInstanceID);
				bool flag2 = m_collidersIds.Contains(modifiableContactPair.otherColliderInstanceID);
				if (!flag && !flag2)
				{
					continue;
				}
				for (int j = 0; j < modifiableContactPair.contactCount; j++)
				{
					float num = modifiableContactPair.GetMaxImpulse(i);
					float separation = modifiableContactPair.GetSeparation(i);
					if (flag)
					{
						float num2 = Procesar(modifiableContactPair.colliderInstanceID, flag2 ? new int?(modifiableContactPair.otherColliderInstanceID) : ((int?)null), separation);
						num = ((num2 < num) ? num2 : num);
					}
					if (flag2)
					{
						float num3 = Procesar(modifiableContactPair.otherColliderInstanceID, flag ? new int?(modifiableContactPair.colliderInstanceID) : ((int?)null), separation);
						num = ((num3 < num) ? num3 : num);
					}
					modifiableContactPair.SetMaxImpulse(i, num);
					modifiableContactPair.IgnoreContact(i);
				}
			}
		}

		private float Procesar(int colliderInstanceID, int? otherColliderInstanceID, float separacion)
		{
			int key = m_colliderToUserID[colliderInstanceID];
			Data data = m_dataDeUserID[key];
			float t = Mathf.InverseLerp(data.separationRange.y, data.separationRange.x, separacion);
			float num = Mathf.Lerp(data.impulseCap, 0f, t);
			if (otherColliderInstanceID.HasValue)
			{
				int key2 = m_colliderToUserID[otherColliderInstanceID.Value];
				int layer = m_dataDeUserID[key2].layer;
				float2 @float = data.separationRangePerLayer[layer];
				float a = data.impulseCapPerLayer[layer];
				float t2 = Mathf.InverseLerp(@float.y, @float.x, separacion);
				float num2 = Mathf.Lerp(a, 0f, t2);
				num = ((num2 < num) ? num2 : num);
			}
			return num;
		}
	}
}

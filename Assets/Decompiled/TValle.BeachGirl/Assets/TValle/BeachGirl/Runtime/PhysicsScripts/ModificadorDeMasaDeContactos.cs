using System;
using Unity.Collections;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Runtime.PhysicsScripts
{
	public class ModificadorDeMasaDeContactos : ModificadorDeContactosBase<ModificadorDeMasaDeContactos, ModificadorDeMasaDeContactosUser, ModificadorDeMasaDeContactos.Data>
	{
		[Serializable]
		public struct Data
		{
			public int layer;

			public float otherInverseMassScaleMod;

			public float inverseMassScaleMod;

			public float[] inverseMassScalePerLayer;
		}

		protected override void Physics_ContactModifyEvent(PhysicsScene arg1, NativeArray<ModifiableContactPair> arg2)
		{
			for (int i = 0; i < arg2.Length; i++)
			{
				ModifiableContactPair modifiableContactPair = arg2[i];
				bool flag = m_collidersIds.Contains(modifiableContactPair.colliderInstanceID);
				bool flag2 = m_collidersIds.Contains(modifiableContactPair.otherColliderInstanceID);
				if (flag || flag2)
				{
					ModifiableMassProperties massProperties = modifiableContactPair.massProperties;
					if (flag)
					{
						Procesar(modifiableContactPair.colliderInstanceID, flag2 ? new int?(modifiableContactPair.otherColliderInstanceID) : ((int?)null), ref massProperties.inverseInertiaScale, ref massProperties.inverseMassScale);
					}
					if (flag2)
					{
						Procesar(modifiableContactPair.otherColliderInstanceID, flag ? new int?(modifiableContactPair.colliderInstanceID) : ((int?)null), ref massProperties.otherInverseInertiaScale, ref massProperties.otherInverseMassScale);
					}
					modifiableContactPair.massProperties = massProperties;
				}
			}
		}

		private void Procesar(int colliderInstanceID, int? otherColliderInstanceID, ref float inverseInertiaScale, ref float inverseMassScale)
		{
			int key = m_colliderToUserID[colliderInstanceID];
			Data data = m_dataDeUserID[key];
			inverseInertiaScale *= data.inverseMassScaleMod;
			inverseMassScale *= data.inverseMassScaleMod;
			if (otherColliderInstanceID.HasValue)
			{
				int key2 = m_colliderToUserID[otherColliderInstanceID.Value];
				Data data2 = m_dataDeUserID[key2];
				float num = data.inverseMassScalePerLayer[data2.layer];
				inverseInertiaScale *= num * data2.otherInverseMassScaleMod;
				inverseMassScale *= num * data2.otherInverseMassScaleMod;
			}
		}
	}
}

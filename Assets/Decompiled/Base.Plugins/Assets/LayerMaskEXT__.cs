using UnityEngine;

namespace Assets
{
	public static class LayerMaskEXT__
	{
		public static bool Contains(this LayerMask mask, int layer)
		{
			return mask.value == (mask.value | (1 << layer));
		}

		public static bool Contains(this LayerMask mask, LayerMask other)
		{
			return mask.value == (mask.value | (1 << other.value));
		}

		public static bool ContainsLayer(this int mask, int layer)
		{
			return mask == (mask | (1 << layer));
		}

		public static LayerMask GetPhysicsLayerMask(this int currentLayer)
		{
			int num = 0;
			for (int i = 0; i < 32; i++)
			{
				if (!Physics.GetIgnoreLayerCollision(currentLayer, i))
				{
					num |= 1 << i;
				}
			}
			return num;
		}
	}
}

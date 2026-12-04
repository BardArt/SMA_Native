using System;

namespace Assets
{
	public static class IntExt
	{
		public static int FromMaskToLayer(this int mask)
		{
			return 1 >> mask;
		}

		public static int ToLayerMask(this int layer)
		{
			return 1 << layer;
		}

		public static bool IsLastIndex(this int index, int largo)
		{
			return index >= largo - 1;
		}

		public static Guid ToGuid(this int value)
		{
			byte[] array = new byte[16];
			BitConverter.GetBytes(value).CopyTo(array, 0);
			return new Guid(array);
		}
	}
}

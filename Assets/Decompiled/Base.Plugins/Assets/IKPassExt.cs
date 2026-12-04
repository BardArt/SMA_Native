using System;

namespace Assets
{
	public static class IKPassExt
	{
		public static IKOrderFlag IndexToIKOrder(this int index)
		{
			return index switch
			{
				0 => IKOrderFlag.primero, 
				1 => IKOrderFlag.segundo, 
				2 => IKOrderFlag.tercero, 
				_ => throw new ArgumentOutOfRangeException(index.ToString()), 
			};
		}

		public static IKLayerFlag LayerToIKLayer(this int layer)
		{
			return layer switch
			{
				0 => IKLayerFlag.primero, 
				1 => IKLayerFlag.segundo, 
				2 => IKLayerFlag.tercero, 
				3 => IKLayerFlag.cuarto, 
				_ => throw new ArgumentOutOfRangeException(layer.ToString()), 
			};
		}

		private static int IKLayerToLayerFlag(this IKLayerFlag layer)
		{
			switch (layer)
			{
			case IKLayerFlag.None:
			case IKLayerFlag.todos:
				return -1;
			case IKLayerFlag.primero:
				return 0;
			case IKLayerFlag.segundo:
				return 1;
			case IKLayerFlag.tercero:
				return 2;
			case IKLayerFlag.cuarto:
				return 3;
			case IKLayerFlag.ultimo:
				return 3;
			default:
				throw new ArgumentOutOfRangeException(layer.ToString());
			}
		}

		public static IKLayerFlag IKLayerFromTo(this int start, int end)
		{
			int num = end + 1 - start;
			IKLayerFlag iKLayerFlag = IKLayerFlag.None;
			for (int i = 0; i < num; i++)
			{
				int layer = start + i;
				iKLayerFlag |= layer.LayerToIKLayer();
			}
			return iKLayerFlag;
		}

		public static IKLayerFlag IKLayerFromToLast(this int start)
		{
			return start.IKLayerFromTo(IKLayerFlag.cuarto.IKLayerToLayerFlag());
		}

		[Obsolete("", true)]
		private static IKPassFlag IndexToIKPass(int index)
		{
			return index switch
			{
				0 => IKPassFlag.primero, 
				1 => IKPassFlag.segundo, 
				2 => IKPassFlag.tercero, 
				3 => IKPassFlag.cuarto, 
				4 => IKPassFlag.quinto, 
				_ => throw new ArgumentOutOfRangeException(index.ToString()), 
			};
		}

		private static IKPassOrderFlag IndexToIKPassOrder(int index)
		{
			return index switch
			{
				0 => IKPassOrderFlag.primero, 
				1 => IKPassOrderFlag.segundo, 
				2 => IKPassOrderFlag.tercero, 
				3 => IKPassOrderFlag.cuarto, 
				4 => IKPassOrderFlag.quinto, 
				_ => throw new ArgumentOutOfRangeException(index.ToString()), 
			};
		}

		public static bool EsParaCurrentIkLayer(this IKLayerFlag paraFlags, int layer)
		{
			int enumValue = (int)layer.LayerToIKLayer();
			return ((int)paraFlags).HasFlag(enumValue);
		}

		public static bool EsParaCurrentIkLayer(this IKLayerFlag paraFlags, IKOrderFlag paraFlags2, ref IKEventData data)
		{
			int enumValue = (int)data.layer.LayerToIKLayer();
			int enumValue2 = (int)data.indexEnLayer.IndexToIKOrder();
			if (((int)paraFlags).HasFlag(enumValue) || (data.esUltimoLayer && ((int)paraFlags).HasFlag(16)))
			{
				if (!((int)paraFlags2).HasFlag(enumValue2))
				{
					if (data.esUltimoDeLayer)
					{
						return ((int)paraFlags2).HasFlag(8);
					}
					return false;
				}
				return true;
			}
			return false;
		}

		[Obsolete("", true)]
		public static bool EsParaCurrentPass(this IKPassFlag paraFlags, ref IKPassEventData data)
		{
			int enumValue = (int)IndexToIKPass(data.index);
			if (!((int)paraFlags).HasFlag(enumValue))
			{
				if (data.esUltimo)
				{
					return ((int)paraFlags).HasFlag(32);
				}
				return false;
			}
			return true;
		}

		public static bool EsParaCurrentPassOrder(this IKPassOrderFlag paraFlags, ref IKPassEventData data)
		{
			int enumValue = (int)IndexToIKPassOrder(data.index);
			if (!((int)paraFlags).HasFlag(enumValue))
			{
				if (data.esUltimo)
				{
					return ((int)paraFlags).HasFlag(32);
				}
				return false;
			}
			return true;
		}

		[Obsolete("", true)]
		public static bool EsParaCurrentPass(this IKPass para, ref IKPassEventData data)
		{
			if (para != (IKPass)data.index)
			{
				if (data.esUltimo)
				{
					return para == IKPass.ultimo;
				}
				return false;
			}
			return true;
		}

		public static bool EsParaCurrentPassOrder(this IKPassOrder para, ref IKPassEventData data)
		{
			if (para != (IKPassOrder)data.index)
			{
				if (data.esUltimo)
				{
					return para == IKPassOrder.ultimo;
				}
				return false;
			}
			return true;
		}

		[Obsolete("", true)]
		public static bool EsParaCurrentPass(this IKPass para, ref IKEventData data)
		{
			if (IKPass.ultimo == para)
			{
				if (data.esUltimoLayer)
				{
					return data.esUltimoDeLayer;
				}
				return false;
			}
			if (para == (IKPass)data.layer)
			{
				return data.esUltimoDeLayer;
			}
			return false;
		}

		public static bool EsParaCurrentPass(this IKLayer layer, IKOrder order, ref IKEventData data)
		{
			if (layer == (IKLayer)data.layer || (data.esUltimoLayer && layer == IKLayer.ultimo))
			{
				if (order != (IKOrder)data.indexEnLayer)
				{
					if (data.esUltimoDeLayer)
					{
						return order == IKOrder.ultimo;
					}
					return false;
				}
				return true;
			}
			return false;
		}
	}
}

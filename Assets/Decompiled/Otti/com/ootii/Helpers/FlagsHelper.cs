namespace com.ootii.Helpers
{
	public class FlagsHelper
	{
		public static bool ContainsValue(int rValues, int rTest)
		{
			return (rValues & rTest) != 0;
		}

		public static int AddValue(int rValues, int rValue)
		{
			return rValues | rValue;
		}

		public static void AddValue(ref int rValues, int rValue)
		{
			rValues |= rValue;
		}

		public static int RemoveValue(int rValues, int rValue)
		{
			return rValues & ~rValue;
		}

		public static void RemoveValue(ref int rValues, int rValue)
		{
			rValues &= ~rValue;
		}
	}
}

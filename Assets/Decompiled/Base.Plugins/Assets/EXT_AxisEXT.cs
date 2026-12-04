namespace Assets
{
	public static class EXT_AxisEXT
	{
		public static Axis Parse(this AxisPolarizado polar)
		{
			return (Axis)polar;
		}

		public static AxisPolarizado Parse(this Axis polar)
		{
			return (AxisPolarizado)polar;
		}
	}
}

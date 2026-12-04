namespace Assets.Base.RootMotion.BeachGirl.Runtime.Controllers.Interacciones.MaleInteractions
{
	public static class __InteraccionName_Ext
	{
		private static int? m_maxPriID;

		public static int maxPriID
		{
			get
			{
				if (!m_maxPriID.HasValue)
				{
					m_maxPriID = typeof(InteraccionesBasicasDeMale.InteraccionPrimariaName).MaxEnumValue();
				}
				return m_maxPriID.Value;
			}
		}

		public static int GetInteractionID(this InteraccionesBasicasDeMale.InteraccionSegundariaName segundaria)
		{
			return (int)(maxPriID + 1 + segundaria);
		}

		public static int GetInteractionID(this InteraccionesBasicasDeMale.InteraccionPrimariaName pri)
		{
			return (int)pri;
		}
	}
}

namespace Assets._ReusableScripts.CuchiCuchi.AI
{
	public class EmptyZonaErogenaData<Tdata> : IZonaErogenaData<Tdata>, IDataSet<Tdata>
	{
		private static EmptyZonaErogenaData<Tdata> m_inst;

		public static EmptyZonaErogenaData<Tdata> instance
		{
			get
			{
				if (m_inst == null)
				{
					m_inst = new EmptyZonaErogenaData<Tdata>();
				}
				return m_inst;
			}
		}

		public Tdata altaSensibilidad => default(Tdata);

		public Tdata bajaSensibilidad => default(Tdata);

		public Tdata muyAltaSensibilidad => default(Tdata);

		public Tdata muyBajaSensibilidad => default(Tdata);

		public Tdata normalSensibilidad => default(Tdata);
	}
}

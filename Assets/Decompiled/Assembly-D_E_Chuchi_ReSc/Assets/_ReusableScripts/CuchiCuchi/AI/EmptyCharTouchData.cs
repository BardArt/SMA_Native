using System;

namespace Assets._ReusableScripts.CuchiCuchi.AI
{
	[Obsolete]
	public class EmptyCharTouchData<Tdata> : ICharTouchData<Tdata>, IDataSet<Tdata>
	{
		private static EmptyCharTouchData<Tdata> m_inst;

		public static EmptyCharTouchData<Tdata> instance
		{
			get
			{
				if (m_inst == null)
				{
					m_inst = new EmptyCharTouchData<Tdata>();
				}
				return m_inst;
			}
		}

		public Tdata anus => default(Tdata);

		public Tdata ass => default(Tdata);

		public Tdata boob => default(Tdata);

		public Tdata chest => default(Tdata);

		public Tdata facial => default(Tdata);

		public Tdata hand => default(Tdata);

		public Tdata head => default(Tdata);

		public Tdata hips => default(Tdata);

		public Tdata others => default(Tdata);

		public Tdata upperLegs => default(Tdata);

		public Tdata vag => default(Tdata);

		public Tdata waist => default(Tdata);
	}
}

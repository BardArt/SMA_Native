using System;

namespace Assets._ReusableScripts.CuchiCuchi.Controllers.Discursos.LipSync
{
	[Serializable]
	public struct SilabaPronunciableEnTiempo
	{
		public float tiempo;

		public SilabaPronunciable silabaPronunciable;

		public float duration => silabaPronunciable.duration;

		public SilabaPronunciableEnTiempo(SilabaPronunciable silabaPronunciable, float tiempo)
		{
			this.tiempo = tiempo;
			this.silabaPronunciable = silabaPronunciable;
		}
	}
}

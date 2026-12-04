using System;
using System.Collections.Generic;
using Assets._ReusableScripts.Globales.Mapas;

namespace Assets.Base.BeachGirl.Mapas.Runtime
{
	public abstract class MapaSingletonDeFemaleGuiasBase<T_Map> : MapaSingletonDeValoresUnicos<T_Map> where T_Map : MapaSingletonDeFemaleGuiasBase<T_Map>
	{
		[Serializable]
		public abstract class GuiasSlavesBase
		{
			public abstract string master { get; }

			public abstract IReadOnlyList<string> slaves { get; }
		}

		public const string RootDeGuiasName = "Guias";

		public abstract IReadOnlyList<GuiasSlavesBase> slavesBonesConMaestro { get; }
	}
}

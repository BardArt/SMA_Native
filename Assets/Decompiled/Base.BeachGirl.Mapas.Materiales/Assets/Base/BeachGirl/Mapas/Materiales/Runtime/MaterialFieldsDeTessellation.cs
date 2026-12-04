using System;

namespace Assets.Base.BeachGirl.Mapas.Materiales.Runtime
{
	[Serializable]
	public class MaterialFieldsDeTessellation<T>
	{
		public T amount;

		public T smoothness;

		public T startFadeDistance;

		public T endFadeDistance;
	}
}

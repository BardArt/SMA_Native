using System;

namespace GPUTools.Hair.Scripts
{
	public interface IHairUpdaterTValle
	{
		bool enabled { get; set; }

		event Action<IHairUpdaterTValle> fixedUpdate;

		event Action<IHairUpdaterTValle> lateUpdated;

		void Start();

		void FixedUpdate();

		void LateUpdate();
	}
}

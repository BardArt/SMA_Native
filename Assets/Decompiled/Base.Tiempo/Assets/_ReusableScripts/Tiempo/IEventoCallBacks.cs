using UnityEngine;

namespace Assets._ReusableScripts.Tiempo
{
	internal interface IEventoCallBacks
	{
		void Stared(Component owner);

		void Stayed();

		void Ended();
	}
}

using UnityEngine;

namespace Assets._ReusableScripts.Globales
{
	public class SceneSingletonesFinalizador : SceneSingletonV2<SceneSingletonesFinalizador>
	{
		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void BeforeJuegoLanzado()
		{
			SceneSingletonV2.Finalizar();
		}

		protected override void FinalizarData()
		{
		}

		protected override void InitData(bool esEditorTime)
		{
		}

		protected override void OnAwake()
		{
		}

		protected override void OnDestroyed()
		{
		}
	}
}

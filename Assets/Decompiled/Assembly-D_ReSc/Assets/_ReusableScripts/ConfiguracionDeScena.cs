using Assets._ReusableScripts.Globales;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Assets._ReusableScripts
{
	public class ConfiguracionDeScena : ScenaManager<ConfiguracionDeScena>, IInicializable
	{
		public bool setSceneActive;

		public bool overrideGI;

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void BeforeJuegoLanzado()
		{
			SceneSingletonV2.Finalizar();
		}

		protected override void OnSceneCargada(LoadSceneMode arg1)
		{
			if (setSceneActive && SceneManager.GetActiveScene() != ownScena)
			{
				SceneManager.SetActiveScene(ownScena);
			}
			if (overrideGI)
			{
				LightProbes.TetrahedralizeAsync();
			}
		}

		protected override void OnSceneDescargada()
		{
		}
	}
}

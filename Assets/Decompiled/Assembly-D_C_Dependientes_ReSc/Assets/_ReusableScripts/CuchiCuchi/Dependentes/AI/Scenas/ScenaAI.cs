using UnityEngine.SceneManagement;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Ai.Scenas
{
	public abstract class ScenaAI : CustomUpdatedMonobehaviourBase
	{
		protected Scene ownScena;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			ownScena = base.gameObject.scene;
			SceneManager.sceneUnloaded += SceneManager_sceneUnloaded;
		}

		private void SceneManager_sceneUnloaded(Scene arg0)
		{
			if (ownScena == arg0)
			{
				OnUnload();
			}
		}

		protected abstract void OnUnload();
	}
}

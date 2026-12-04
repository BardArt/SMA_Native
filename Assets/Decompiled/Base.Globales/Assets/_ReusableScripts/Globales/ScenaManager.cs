using System;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Assets._ReusableScripts.Globales
{
	public abstract class ScenaManager<T> : SceneSingletonV2<T> where T : ScenaManager<T>
	{
		protected Scene ownScena;

		[SerializeField]
		[ReadOnlyUI]
		private bool m_scenaLoaded;

		public bool scenaLoaded => m_scenaLoaded;

		protected override void OnAwake()
		{
			ownScena = base.gameObject.scene;
			if (ownScena.isLoaded)
			{
				throw new NotSupportedException("OnAwake debe ser antes que sceneLoaded");
			}
			SceneManager.sceneLoaded += SceneManager_sceneLoaded;
			SceneManager.sceneUnloaded += SceneManager_sceneUnloaded;
		}

		protected override void OnDestroyed()
		{
			SceneManager.sceneUnloaded -= SceneManager_sceneUnloaded;
			SceneManager.sceneLoaded -= SceneManager_sceneLoaded;
		}

		protected override void InitData(bool esEditorTime)
		{
		}

		protected override void FinalizarData()
		{
		}

		private void SceneManager_sceneLoaded(Scene arg0, LoadSceneMode arg1)
		{
			if (ownScena == arg0)
			{
				m_scenaLoaded = true;
				SceneManager.sceneLoaded -= SceneManager_sceneLoaded;
				OnSceneCargada(arg1);
			}
		}

		private void SceneManager_sceneUnloaded(Scene arg0)
		{
			if (ownScena == arg0)
			{
				m_scenaLoaded = false;
				OnSceneDescargada();
				SceneManager.sceneUnloaded -= SceneManager_sceneUnloaded;
			}
		}

		protected abstract void OnSceneCargada(LoadSceneMode arg1);

		protected abstract void OnSceneDescargada();
	}
}

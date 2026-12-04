using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.BeachGirl.UI.Runtime.Globales;
using Assets._ReusableScripts;
using Assets._ReusableScripts.Globales;
using Assets._ReusableScripts.Scenes;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Assets.Productos.Juegos.Reception.Scripts.Entrevistas
{
	[RequireComponent(typeof(PanelGameOptions))]
	public class GoBackToMainMenuHandler : CustomMonobehaviour
	{
		private PanelGameOptions m_PanelGameOptions;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_PanelGameOptions = GetComponent<PanelGameOptions>();
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			m_PanelGameOptions.onGoingBackToMainMenu += M_PanelGameOptions_onGoingBackToMainMenu;
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			if ((bool)m_PanelGameOptions)
			{
				m_PanelGameOptions.onGoingBackToMainMenu -= M_PanelGameOptions_onGoingBackToMainMenu;
			}
		}

		private void M_PanelGameOptions_onGoingBackToMainMenu(PanelGameOptions obj)
		{
			m_PanelGameOptions.Clear();
			int sceneCount = SceneManager.sceneCount;
			Scene[] array = new Scene[sceneCount];
			for (int i = 0; i < sceneCount; i++)
			{
				array[i] = SceneManager.GetSceneAt(i);
			}
			SceneLoader.Pedido pedido = SceneLoader.Pedido.@default;
			pedido.scene.index = 8;
			pedido.doLoadOrDoUnload = true;
			Singleton<SceneLoader>.instance.AddPedido(pedido);
			for (int num = sceneCount - 1; num >= 0; num--)
			{
				Scene scene = array[num];
				SceneLoader.Pedido pedido2 = SceneLoader.Pedido.@default;
				pedido2.scene.scene = scene;
				pedido2.doLoadOrDoUnload = false;
				if (num == 0)
				{
					pedido2.onPedidoFinalizado += delegate
					{
						GlobalSingletonV2<MemoriaJson>.instance.ResetLoadedMemoria();
					};
				}
				Singleton<SceneLoader>.instance.AddPedido(pedido2);
			}
			SceneLoader.Pedido pedido3 = SceneLoader.Pedido.@default;
			pedido3.scene.index = 0;
			pedido3.doLoadOrDoUnload = true;
			Singleton<SceneLoader>.instance.AddPedido(pedido3);
			SceneLoader.Pedido pedido4 = SceneLoader.Pedido.@default;
			pedido4.scene.index = 8;
			pedido4.doLoadOrDoUnload = false;
			Singleton<SceneLoader>.instance.AddPedido(pedido4);
			SceneLoader.Pedido pedido5 = SceneLoader.Pedido.@default;
			pedido5.scene.index = 1;
			pedido5.doLoadOrDoUnload = true;
			Singleton<SceneLoader>.instance.AddPedido(pedido5);
			SceneLoader.Pedido pedido6 = SceneLoader.Pedido.@default;
			pedido6.scene.index = 2;
			pedido6.doLoadOrDoUnload = true;
			Singleton<SceneLoader>.instance.AddPedido(pedido6);
		}
	}
}

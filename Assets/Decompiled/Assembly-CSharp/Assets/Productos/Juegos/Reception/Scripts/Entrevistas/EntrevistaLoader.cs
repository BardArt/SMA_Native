using System;
using Assets.Productos.Juegos.Reception.Scripts.TimepoEventosDeJuego;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.Scenes;
using Assets._ReusableScripts.Tiempo;
using UnityEngine;

namespace Assets.Productos.Juegos.Reception.Scripts.Entrevistas
{
	[Obsolete("reemplazado por actividades", true)]
	public class EntrevistaLoader : CustomMonobehaviour
	{
		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			foreach (EventoDiarioHorario eventosDeEntrevista in Singleton<HorariosNormalesDeEntrevistas>.instance.eventosDeEntrevistas)
			{
				_ = eventosDeEntrevista;
			}
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			if (!Singleton<HorariosNormalesDeEntrevistas>.IsInScene)
			{
				return;
			}
			foreach (EventoDiarioHorario eventosDeEntrevista in Singleton<HorariosNormalesDeEntrevistas>.instance.eventosDeEntrevistas)
			{
				_ = eventosDeEntrevista;
			}
		}

		private void Item_ended(Evento obj)
		{
			if (!Singleton<SceneLoader>.IsInScene)
			{
				Debug.LogError("Cant change scene, SceneLoader is not in the scene");
				return;
			}
			Debug.LogError("ya esto deberia ser obsoleto");
			SceneLoader.Pedido pedido = SceneLoader.Pedido.@default;
			pedido.scene.index = 5;
			pedido.doLoadOrDoUnload = false;
			SceneLoader.Pedido pedido2 = SceneLoader.Pedido.@default;
			pedido2.scene.index = 4;
			pedido2.doLoadOrDoUnload = false;
			Singleton<SceneLoader>.instance.AddPedido(pedido);
			Singleton<SceneLoader>.instance.AddPedido(pedido2);
		}

		private void Item_stared(Evento obj)
		{
			if (!Singleton<SceneLoader>.IsInScene)
			{
				Debug.LogError("Cant change scene, SceneLoader is not in the scene");
				return;
			}
			Debug.LogError("ya esto deberia ser obsoleto");
			SceneLoader.Pedido pedido = SceneLoader.Pedido.@default;
			pedido.scene.index = 4;
			pedido.doLoadOrDoUnload = true;
			Singleton<SceneLoader>.instance.AddPedido(pedido);
		}
	}
}

using System;
using System.Collections.Generic;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Assets.SingletonesAndSystemasGlobales.AbstractLayer
{
	public class ColleccionDeSingletonesDeScene : MonoBehaviour
	{
		[SerializeField]
		private List<Singleton> Existentes;

		private void Awake()
		{
			Scene scene = base.gameObject.scene;
			if (!scene.IsValid())
			{
				throw new NotSupportedException();
			}
			Existentes = new List<Singleton>();
			GameObject[] rootGameObjects = scene.GetRootGameObjects();
			for (int i = 0; i < rootGameObjects.Length; i++)
			{
				Existentes.AddRange(rootGameObjects[i].GetComponentsInChildren<Singleton>());
			}
			for (int num = Existentes.Count - 1; num >= 0; num--)
			{
				Singleton singleton = Existentes[num];
				if (singleton.esGlobal || singleton.esGlobalSlave)
				{
					Existentes.RemoveAt(num);
				}
				else
				{
					ColleccionDeSingletones.AddSystem(singleton);
				}
			}
		}

		private void OnDestroy()
		{
			if (Existentes == null)
			{
				return;
			}
			for (int num = Existentes.Count - 1; num >= 0; num--)
			{
				Singleton singleton = Existentes[num];
				if (singleton.esGlobal || singleton.esGlobalSlave)
				{
					Existentes.RemoveAt(num);
				}
				else
				{
					ColleccionDeSingletones.RemoveSystem(singleton);
				}
			}
			Existentes.Clear();
		}
	}
}

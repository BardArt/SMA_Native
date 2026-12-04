using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem
{
	public abstract class CheckRegistroDeFunciones<T> : CheckRegistroDeFunciones where T : Component
	{
		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			T componentNotNull = Singleton<MainDialogueSystemEvents>.instance.dialogueSystemEvents.transform.Find("FuncionesRegistradas").GetComponentNotNull<T>();
			OnAdded(componentNotNull);
		}

		protected virtual void OnAdded(T registroDeFunciones)
		{
		}
	}
	public abstract class CheckRegistroDeFunciones : CustomUpdatedMonobehaviourBase
	{
		public const string rootName = "FuncionesRegistradas";

		public static T TryGetRegistroDeFunciones<T>() where T : Component
		{
			Transform transform = Singleton<MainDialogueSystemEvents>.instance.dialogueSystemEvents.transform.Find("FuncionesRegistradas");
			if (transform == null)
			{
				return null;
			}
			if (transform.TryGetComponent<T>(out var component))
			{
				return component;
			}
			return null;
		}
	}
}

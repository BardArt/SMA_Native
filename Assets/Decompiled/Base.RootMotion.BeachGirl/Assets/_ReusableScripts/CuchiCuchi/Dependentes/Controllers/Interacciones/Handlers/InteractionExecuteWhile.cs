using System;
using System.Collections.Generic;
using Assets._ReusableScripts.Globales.Updater;
using TValleCustomClases;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones.Handlers
{
	[RequireComponent(typeof(Interaccion))]
	public class InteractionExecuteWhile : CustomUpdatedMonobehaviourBase
	{
		public bool debugLog;

		[ReadOnlyUI]
		[SerializeField]
		private GlobalUpdater.UpdateType m_updateType;

		private Interaccion m_Interaccion;

		[ReadOnlyUI]
		[SerializeField]
		private CoolDown m_CoolDown;

		private IEnumerator<bool> m_iterator;

		public override GlobalUpdater.UpdateType? updateEvent1 => m_updateType;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_Interaccion = GetComponent<Interaccion>();
			SetManualStart();
			SetInicializable();
		}

		public void Init<T_Args>(GlobalUpdater.UpdateType updateType, T_Args argumentos, Func<Interaccion, T_Args, bool> whileDelegate, float interval)
		{
			if (base.isInitiated)
			{
				throw new InvalidOperationException("handler YA estaba iniciado");
			}
			if (m_Interaccion == null)
			{
				throw new ArgumentNullException("interaccion", "interaccion null reference.");
			}
			if (whileDelegate == null)
			{
				throw new ArgumentNullException("whileDelegate", "whileDelegate null reference.");
			}
			if (whileDelegate.Target == null)
			{
				throw new ArgumentNullException("Target", "delegado NO puede ser anonimo.");
			}
			m_updateType = updateType;
			m_CoolDown = new CoolDown(interval);
			m_iterator = InteractionExecuteWhileCoroutine(m_Interaccion, argumentos, whileDelegate);
			m_CoolDown.Apply();
			Initialize();
			ManualStart();
		}

		public override void OnUpdateEvent1()
		{
			if (m_CoolDown.isOn)
			{
				return;
			}
			m_CoolDown.Apply();
			if (!m_iterator.MoveNext() || !m_iterator.Current)
			{
				if (debugLog)
				{
					Debug.Log("Deteniendo interaccion y destruyendo handler", this);
				}
				m_Interaccion?.Detener();
				UnityEngine.Object.Destroy(this);
			}
		}

		private IEnumerator<bool> InteractionExecuteWhileCoroutine<T_Args>(Interaccion interaccion, T_Args argumentos, Func<Interaccion, T_Args, bool> whileDelegate)
		{
			while (true)
			{
				if (interaccion?.ejecutandose != true)
				{
					if (debugLog)
					{
						Debug.Log("Interaccion NO puede seguir ejecutando: Interaccion es null", this);
					}
					yield return false;
				}
				if (whileDelegate.Target == null)
				{
					if (debugLog)
					{
						Debug.Log("Interaccion NO puede seguir ejecutando: Target es null", this);
					}
					yield return false;
				}
				bool flag = whileDelegate(interaccion, argumentos);
				if (debugLog)
				{
					if (!flag)
					{
						Debug.Log("Interaccion NO puede seguir ejecutando: Delegado NO lo permitio", this);
					}
					else
					{
						Debug.Log("Interaccion SI puede seguir ejecutando: Delegado SI lo permitio", this);
					}
				}
				yield return flag;
			}
		}
	}
}

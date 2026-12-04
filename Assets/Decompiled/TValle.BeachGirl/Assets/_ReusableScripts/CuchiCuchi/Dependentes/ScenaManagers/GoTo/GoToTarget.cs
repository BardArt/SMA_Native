using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.ScenaManagers.GoTo
{
	public class GoToTarget : AplicableCustomMonobehaviour
	{
		public bool registrarEnAwake;

		[SerializeField]
		private GoToScenaManager.GoTo m_data;

		public GoToScenaManager.GoTo data => m_data;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			if (registrarEnAwake)
			{
				Registrar();
			}
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			if (base.isStared)
			{
				Registrar();
			}
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			Registrar();
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			Unregistrar();
		}

		protected virtual void OnUsing(ICharacterNavegable navegable, ICharacterTeleportable teleportable, ICharacter character)
		{
		}

		private void OnUsingCallBack(ICharacterNavegable navegable, ICharacterTeleportable teleportable, ICharacter character, GoToScenaManager.GoTo sender)
		{
			OnUsing(navegable, teleportable, character);
		}

		public virtual void Registrar()
		{
			if (!m_data.isValid)
			{
				throw new InvalidOperationException();
			}
			m_data.onUsing -= OnUsingCallBack;
			m_data.onUsing += OnUsingCallBack;
			Singleton<GoToScenaManager>.TryIniciar();
			GoToScenaManager instance = Singleton<GoToScenaManager>.instance;
			if (instance == null)
			{
				Debug.LogError("No se pudo registrar GoTo target, no existe GoTo ScenaManager en scena " + base.gameObject.scene.name, this);
			}
			else if (!instance.TryAdd(m_data))
			{
				Debug.LogError("No se pudo registrar GoTo target.", this);
			}
		}

		public void Unregistrar()
		{
			m_data.onUsing -= OnUsingCallBack;
			if (Singleton<GoToScenaManager>.IsInScene)
			{
				GoToScenaManager instance = Singleton<GoToScenaManager>.instance;
				if (!(instance == null))
				{
					instance.Remove(m_data);
				}
			}
		}

		protected override CustomMonobehaviourBotonConfig Boton2()
		{
			return new CustomMonobehaviourBotonConfig
			{
				text = "Go To Main Heroina",
				editorTimeVisible = false
			};
		}

		protected override void OnAplicar2()
		{
			base.OnAplicar2();
			Singleton<GoToScenaManager>.instance.NavTo(CurrentMainCharacter<CurrentTargetChar, TargetChar>.current?.character?.GetComponentEnRoot<ICharacterNavegable>(), isTurnedAround: false, m_data, 1f, 1f, OnlyStrafe: false);
		}

		protected override CustomMonobehaviourBotonConfig Boton3()
		{
			return new CustomMonobehaviourBotonConfig
			{
				text = "Go To Main Heroina Precise",
				editorTimeVisible = false
			};
		}

		protected override void OnAplicar3()
		{
			base.OnAplicar3();
			Singleton<GoToScenaManager>.instance.NavTo(CurrentMainCharacter<CurrentTargetChar, TargetChar>.current?.character?.GetComponentEnRoot<ICharacterNavegable>(), isTurnedAround: false, m_data, 1f, 0.25f, OnlyStrafe: false);
		}

		protected override CustomMonobehaviourBotonConfig Boton4()
		{
			return new CustomMonobehaviourBotonConfig
			{
				text = "Go To Main Heroina Teleport",
				editorTimeVisible = false
			};
		}

		protected override void OnAplicar4()
		{
			base.OnAplicar4();
			Singleton<GoToScenaManager>.instance.Apply(CurrentMainCharacter<CurrentTargetChar, TargetChar>.current.character, isTurnedAround: false, m_data);
		}
	}
}

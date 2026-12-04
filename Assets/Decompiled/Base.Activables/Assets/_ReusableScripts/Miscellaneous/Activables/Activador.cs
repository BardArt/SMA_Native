using System.Collections;
using UnityEngine;

namespace Assets._ReusableScripts.Miscellaneous.Activables
{
	public abstract class Activador : CustomUpdatedMonobehaviourBase
	{
		public delegate void OnStateChangeHandler(Activador sender);

		[ReadOnlyUI]
		[SerializeField]
		private bool m_activado;

		[Range(0f, 10f)]
		public float checkFrequency = 1f;

		private Coroutine coroutine;

		public bool activado
		{
			get
			{
				return m_activado;
			}
			private set
			{
				m_activado = value;
				OnSetted(value);
			}
		}

		public event OnStateChangeHandler stateChanged;

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			coroutine = StartCoroutine(CheckConeActivator());
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			if (base.isStared)
			{
				coroutine = StartCoroutine(CheckConeActivator());
			}
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			if (coroutine != null)
			{
				StopCoroutine(coroutine);
			}
			coroutine = null;
			bool num = activado;
			activado = false;
			if (num != activado)
			{
				this.stateChanged?.Invoke(this);
			}
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			activado = false;
		}

		private IEnumerator CheckConeActivator()
		{
			WaitForSeconds y = new WaitForSeconds(checkFrequency);
			WaitForFixedUpdate fu = new WaitForFixedUpdate();
			while (true)
			{
				yield return y;
				yield return fu;
				if (PuedeHacerCheck())
				{
					bool num = activado;
					activado = false;
					activado = Check();
					if (num != activado)
					{
						this.stateChanged?.Invoke(this);
					}
				}
			}
		}

		protected abstract bool PuedeHacerCheck();

		protected abstract bool Check();

		protected abstract void OnSetted(bool estado);
	}
}

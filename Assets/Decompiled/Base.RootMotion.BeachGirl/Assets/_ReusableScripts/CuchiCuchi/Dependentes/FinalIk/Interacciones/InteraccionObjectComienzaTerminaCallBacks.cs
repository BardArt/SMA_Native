using System;
using RootMotion.FinalIK;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk.Interacciones
{
	[RequireComponent(typeof(InteractionObject))]
	public abstract class InteraccionObjectComienzaTerminaCallBacks : InteraccionObjectCallBacks
	{
		[ReadOnlyUI]
		[SerializeField]
		private bool m_flagWaitingToEnd;

		[Range(0f, 1f)]
		public float comienzaTime = 0.3f;

		[Range(0f, 1f)]
		public float terminaTime = 0.7f;

		public event Action<InteraccionObjectComienzaTerminaCallBacks> comenzada;

		public event Action<InteraccionObjectComienzaTerminaCallBacks> terminada;

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			Termina();
		}

		public void Comienza()
		{
			if (m_flagWaitingToEnd)
			{
				Termina();
			}
			if (base.enabled)
			{
				m_flagWaitingToEnd = true;
				OnComienza();
				this.comenzada?.Invoke(this);
			}
		}

		public void Termina()
		{
			if (m_flagWaitingToEnd)
			{
				m_flagWaitingToEnd = false;
				OnTermina();
				this.terminada?.Invoke(this);
			}
		}

		protected abstract void OnComienza();

		protected abstract void OnTermina();

		protected override void SetCallBacks()
		{
			float num = CurrentInteractionObjectDuracion();
			SetCallBack(Comienza, num * comienzaTime);
			SetCallBack(Termina, num * terminaTime);
		}
	}
}

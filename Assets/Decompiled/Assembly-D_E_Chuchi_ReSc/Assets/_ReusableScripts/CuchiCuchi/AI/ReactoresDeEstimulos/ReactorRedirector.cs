using System;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.AI.ReactoresDeEstimulos
{
	public sealed class ReactorRedirector : ReactorSegundario
	{
		[Header("Redireccionando A:")]
		public ReactorSegundario target;

		protected override void ResetUnityEvent()
		{
			base.ResetUnityEvent();
			baseConfig.coolDownGeneral = 0f;
			baseConfig.probabilidadPorSegundo = 100f;
		}

		public override bool ReactorPadrePuedeReaccionar(ReactorPadre padre, object arg, out bool negarTodos)
		{
			negarTodos = false;
			return true;
		}

		protected override bool ArgumentoEsValido(object arg)
		{
			return target != null;
		}

		protected override float CoolDownModificador(object arg)
		{
			return 1f;
		}

		protected override float ProbabilidadPorSegundoModificador(object arg)
		{
			return 1f;
		}

		protected override bool ReaccionarArgumento(object arg)
		{
			throw new InvalidOperationException();
		}

		public override bool Reaccionar(object arg)
		{
			bool flag = false;
			OnArgumentoReaccionando(arg);
			try
			{
				if (PuedeReaccionar(arg))
				{
					flag = target.Reaccionar(arg);
					return flag;
				}
				return flag;
			}
			finally
			{
				OnArgumentoReaccionado(arg, flag);
			}
		}
	}
}

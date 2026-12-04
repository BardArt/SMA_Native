using UnityEngine;

namespace Assets.Base.RootMotion.BeachGirl.Runtime.Controllers.Interacciones.TargetsDynamicos
{
	public abstract class TargetDynamicoDeInteracionBase : CustomMonobehaviour
	{
		public void Actualizar(ICharacter para)
		{
			if (base.isActiveAndEnabled)
			{
				if (para == null)
				{
					Debug.Log("No se pueden calcular correctamente los target dinamicos sin una referencia de character", this);
				}
				actualizar(para);
			}
		}

		public abstract void ResetTarget();

		protected abstract void actualizar(ICharacter para);
	}
}

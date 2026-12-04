using System;
using Assets._ReusableScripts.CuchiCuchi.Controllers;
using UnityEngine;

namespace Assets
{
	public abstract class ConfiguracionParaTarget<Ttarget>
	{
		public bool TryAplicarOnFemale(Ttarget target, FemaleAnimController controller)
		{
			try
			{
				if (Validar(target))
				{
					OnAplicarOnFemale(target, controller);
					return true;
				}
				return false;
			}
			catch (Exception message)
			{
				Debug.LogWarning("Exepcion tratando de aplicar configuracion para " + typeof(Ttarget).Name);
				Debug.LogError(message);
				return false;
			}
		}

		public void AplicarOnFemale(Ttarget target, FemaleAnimController controller)
		{
			TryAplicarOnFemale(target, controller);
		}

		public virtual bool Validar(Ttarget target)
		{
			if (target == null)
			{
				return false;
			}
			return true;
		}

		protected abstract void OnAplicarOnFemale(Ttarget target, FemaleAnimController controller);
	}
}

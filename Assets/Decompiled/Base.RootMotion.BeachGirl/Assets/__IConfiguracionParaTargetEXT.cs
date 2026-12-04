using System;
using Assets._ReusableScripts.CuchiCuchi.Controllers;
using UnityEngine;

namespace Assets
{
	public static class __IConfiguracionParaTargetEXT
	{
		public static bool TryAplicarOnFemale<Ttarget>(this ConfiguracionParaTarget<Ttarget> @this, Ttarget target, FemaleAnimController controller)
		{
			try
			{
				if (@this.Validar(target))
				{
					@this.AplicarOnFemale(target, controller);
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
	}
}

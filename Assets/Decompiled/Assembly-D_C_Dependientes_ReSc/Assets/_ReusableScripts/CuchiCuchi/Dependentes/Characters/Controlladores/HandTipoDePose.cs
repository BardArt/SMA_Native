using System;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Characters.Controlladores
{
	public enum HandTipoDePose
	{
		None,
		massage,
		finger,
		phoneCam,
		camera,
		[Obsolete("ahora la mano pasa a mono pick desde massage", true)]
		pick,
		grab
	}
}

using System;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Interactables.Penetradores
{
	public class RecorridoDeLinearesOnMaleBody : CustomMonobehaviour
	{
		public enum Recorrido
		{
			None,
			nepe,
			nepeVirtual
		}

		[SerializeField]
		private InteraccionRootRecorridoLinear m_nepe;

		[SerializeField]
		private InteraccionRootRecorridoLinear m_nepeVirtual;

		public InteraccionRootRecorridoLinear pene => m_nepe;

		public InteraccionRootRecorridoLinear peneVirtual => m_nepeVirtual;

		public InteraccionRootRecorridoLinear GetRecorrido(Recorrido recorrido, Side side)
		{
			return recorrido switch
			{
				Recorrido.nepe => m_nepe, 
				Recorrido.nepeVirtual => m_nepeVirtual, 
				_ => throw new ArgumentOutOfRangeException(recorrido.ToString()), 
			};
		}

		private InteraccionRootRecorridoLinear GetRecorrido((InteraccionRootRecorridoLinear r, InteraccionRootRecorridoLinear l) par, Side side)
		{
			return side switch
			{
				Side.L => par.l, 
				Side.R => par.r, 
				_ => throw new ArgumentOutOfRangeException(side.ToString()), 
			};
		}
	}
}

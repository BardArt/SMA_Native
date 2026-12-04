using System;
using Assets._ReusableScripts.UI.Interacciones.Donas.Abstracts;

namespace Assets._ReusableScripts.CuchiCuchi.Ropa.UI
{
	[Obsolete("usar la version para THS")]
	public class OpcionesDeDonaDePiezaDeRopaPuesta : GenericOpcionesDeDonaDeKeys<string, OpcionesDeDonaDePiezaDeRopaPuesta.CurrentClicked>
	{
		[Serializable]
		public class CurrentClicked : OpcionesDeDonaCurrentClickedKey<string>
		{
			public bool puedeDesvestirse = true;
		}

		private IRopaManager m_manager;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_manager = this.GetComponentEnRoot<IRopaManager>();
			if (m_manager == null)
			{
				throw new ArgumentNullException("m_manager", "m_manager null reference.");
			}
		}

		protected override void LoadKeys(HashSetList<string> resultado)
		{
			m_manager.ObtenerPiezasIDs(resultado, ignorarOcultas: false);
		}

		public override string TextDeKey(string key)
		{
			try
			{
				return m_manager.ObtenerMapa().ObtenerData(key).nombreCorto.GetLocalizedText();
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}
	}
}

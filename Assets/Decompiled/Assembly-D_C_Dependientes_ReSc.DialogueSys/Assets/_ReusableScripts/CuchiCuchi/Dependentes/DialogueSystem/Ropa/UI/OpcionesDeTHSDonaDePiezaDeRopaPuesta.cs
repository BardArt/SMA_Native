using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.IU.Runtime.Interacciones.THS.Donas;
using Assets._ReusableScripts.CuchiCuchi.Ropa;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem.Ropa.UI
{
	public abstract class OpcionesDeTHSDonaDePiezaDeRopaPuesta : GenericOpcionesDeTHSDonaDeKeys<string>
	{
		private IRopaManager m_manager;

		public bool puedeDesvestirse = true;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_manager = this.GetComponentEnRoot<IRopaManager>();
			if (m_manager == null)
			{
				throw new ArgumentNullException("m_manager", "m_manager null reference.");
			}
		}

		protected override void OnDonaShowed(THSDonaController.CurrentUserData currentUserData, THSDonaController sender)
		{
			base.OnDonaShowed(currentUserData, sender);
			puedeDesvestirse = true;
		}

		protected override void LoadKeys(HashSetList<string> resultado)
		{
			m_manager.ObtenerPiezasIDs(resultado, ignorarOcultas: false);
		}

		protected override string TextDeKey(string key)
		{
			try
			{
				return AsyncSingleton<RopaParaAvatarUnificado>.instance.ObtenerData(key).nombreCorto.GetLocalizedText();
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		protected override string KeyDeItemKey(string key, int index)
		{
			return m_dibujando[index];
		}

		protected override string KeyDeIndex(int index)
		{
			return m_dibujando[index].ToString();
		}
	}
}

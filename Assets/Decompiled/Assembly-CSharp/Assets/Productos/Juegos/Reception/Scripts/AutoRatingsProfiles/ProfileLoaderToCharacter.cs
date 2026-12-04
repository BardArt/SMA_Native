using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Ai.Interpretadores;
using UnityEngine;

namespace Assets.Productos.Juegos.Reception.Scripts.AutoRatingsProfiles
{
	[RequireComponent(typeof(InterpretadorDeFemales))]
	public class ProfileLoaderToCharacter : AplicableCustomMonobehaviour
	{
		private InterpretadorDeFemales m_interpretador;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_interpretador = GetComponent<InterpretadorDeFemales>();
		}

		protected override CustomMonobehaviourBotonConfig Boton2()
		{
			return new CustomMonobehaviourBotonConfig
			{
				editorTimeVisible = false,
				text = "Do Load"
			};
		}

		protected override void OnAplicar2()
		{
			base.OnAplicar2();
			AutoRatingProfile autoRatingProfile = Singleton<SimplifiedAutoRatings>.instance.autoRatingProfile;
			if (autoRatingProfile != null)
			{
				m_interpretador.interpretacion = autoRatingProfile.completa;
				m_interpretador.InverseInterpretar();
			}
		}
	}
}

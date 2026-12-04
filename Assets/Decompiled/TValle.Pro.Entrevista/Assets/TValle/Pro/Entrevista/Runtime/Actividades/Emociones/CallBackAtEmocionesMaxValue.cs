using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.CuchiCuchi;
using Assets._ReusableScripts.CuchiCuchi.AI;

namespace Assets.TValle.Pro.Entrevista.Runtime.Actividades.Emociones
{
	public class CallBackAtEmocionesMaxValue : CustomMonobehaviour
	{
		private EmocionesHumanasBase m_emociones;

		private Character m_character;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_character = GetComponentInParent<Character>();
			if (m_character == null)
			{
				throw new ArgumentNullException("m_character", "m_character null reference.");
			}
			m_emociones = this.GetComponentEnRoot<EmocionesHumanasBase>();
			if (m_emociones == null)
			{
				throw new ArgumentNullException("m_emociones", "m_emociones null reference.");
			}
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			foreach (ReaccionHumana item in typeof(ReaccionHumana).GetEnumValoresObject())
			{
				Emocion emocion = m_emociones.ObtenerEmocion(item);
				if (emocion != null)
				{
					emocion.onMaxValue += M_emocion_onMaxValue;
				}
			}
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			if (!(m_emociones != null))
			{
				return;
			}
			foreach (ReaccionHumana item in typeof(ReaccionHumana).GetEnumValoresObject())
			{
				Emocion emocion = m_emociones.ObtenerEmocion(item);
				if (emocion != null)
				{
					emocion.onMaxValue -= M_emocion_onMaxValue;
				}
			}
		}

		private void M_emocion_onMaxValue(Emocion obj)
		{
			Singleton<ActividadesManager>.instance.OnEmotionMaxValue(m_character, obj);
		}
	}
}

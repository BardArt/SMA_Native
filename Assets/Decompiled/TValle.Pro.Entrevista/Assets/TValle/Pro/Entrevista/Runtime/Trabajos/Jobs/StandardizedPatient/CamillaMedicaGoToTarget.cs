using System;
using Assets.TValle.BeachGirl.Runtime.GoTo;
using UnityEngine;

namespace Assets.TValle.Pro.Entrevista.Runtime.Trabajos.Jobs.StandardizedPatient
{
	public class CamillaMedicaGoToTarget : SillaGoToTarget
	{
		private const float medCamillaScale = 0.7099046f;

		private static readonly Vector3 medLocalPosToCenter = new Vector3(0.4451303f, 0f, 0.483164f);

		private const float altaCamillaScale = 1f;

		private static readonly Vector3 altaLocalPosToCenter = new Vector3(0.1450001f, 0f, 0.4450002f);

		private const float muyAltaCamillaScale = 1.428566f;

		private static readonly Vector3 muyAltaLocalPosToCenter = new Vector3(-0.05600018f, 0f, 0.4200018f);

		private CamillaMedica m_CamillaMedica;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_CamillaMedica = GetComponentInParent<CamillaMedica>();
			if (m_CamillaMedica == null)
			{
				throw new ArgumentNullException("m_CamillaMedica", "m_CamillaMedica null reference.");
			}
		}

		protected override void OnUsing(ICharacterNavegable navegable, ICharacterTeleportable teleportable, ICharacter character)
		{
			float value = base.transform.lossyScale.Escala() / character.escala;
			float t = MathfExtension.InverseLerpConMedio(0.7099046f, 1f, 1.428566f, value);
			Vector3 position = MathfExtension.LerpConMedio(medLocalPosToCenter, altaLocalPosToCenter, muyAltaLocalPosToCenter, t);
			Vector3 position2 = new Vector3(position.x, position.y, 0f);
			Vector3 position3 = m_CamillaMedica.transform.TransformPoint(position2);
			m_SillaGenerica.pivot.position = position3;
			m_SillaGenerica.ForceLocalPivotPosition(m_SillaGenerica.pivot.InverseTransformPoint(m_CamillaMedica.transform.TransformPoint(position)));
			base.OnUsing(navegable, teleportable, character);
		}
	}
}

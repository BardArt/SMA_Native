using System;
using Assets.TValle.BeachGirl.Runtime.Semens;
using Assets._ReusableScripts.CuchiCuchi.Characters.Holes.Sonidos;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Props;
using Assets._ReusableScripts.Sonidos;
using UnityEngine;

namespace Assets.TValle.Pro.Entrevista.Runtime.Penes
{
	public class JeringaAction : GrabbablePropFireActionWithPoser
	{
		[SerializeField]
		private EmisorDeSemenChain m_emisor;

		[SerializeField]
		private SkinnedMeshRenderer m_liquidoRenderer;

		[SerializeField]
		private Transform m_pistonBone;

		[SerializeField]
		private Transform m_pistonStartBone;

		[SerializeField]
		private Transform m_pistonEndBone;

		[SerializeField]
		private float emissionDensity = 0.6f;

		private ISonidosSegunInput m_sonidos;

		private ShapeKey m_presionadaShape;

		private Jeringa m_jeringa;

		private float m_emissionAccumulator;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_presionadaShape = new ShapeKey("NoLiquido");
			m_jeringa = GetComponent<Jeringa>();
			if (m_jeringa == null)
			{
				throw new ArgumentNullException("m_jeringa", "m_jeringa null reference.");
			}
			if (m_emisor == null)
			{
				throw new ArgumentNullException("m_emisor", "m_emisor null reference.");
			}
			if (m_liquidoRenderer == null)
			{
				throw new ArgumentNullException("m_liquidoRenderer", "m_liquidoRenderer null reference.");
			}
			if (m_pistonBone == null)
			{
				throw new ArgumentNullException("m_pistonBone", "m_pistonBone null reference.");
			}
			if (m_pistonStartBone == null)
			{
				throw new ArgumentNullException("m_pistonStartBone", "m_pistonStartBone null reference.");
			}
			if (m_pistonEndBone == null)
			{
				throw new ArgumentNullException("m_pistonEndBone", "m_pistonEndBone null reference.");
			}
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			SonidosGenericosSegunInputDual sonidosGenericosSegunInputDual = ColleccionDeReproductoresDeSonidoParaHoles.AddToPenisLiberadorTip(m_jeringa.tipBone, ConfiguracionGlobal.layersStatic.penes);
			sonidosGenericosSegunInputDual.altos.config.maxPitch *= 3f;
			sonidosGenericosSegunInputDual.altos.config.medPitch *= 3f;
			sonidosGenericosSegunInputDual.altos.config.minPitch *= 3f;
			sonidosGenericosSegunInputDual.bajos.config.maxPitch *= 0.75f;
			sonidosGenericosSegunInputDual.bajos.config.medPitch *= 0.75f;
			sonidosGenericosSegunInputDual.bajos.config.minPitch *= 0.75f;
			sonidosGenericosSegunInputDual.altos.config.maxVol *= 0.5f;
			sonidosGenericosSegunInputDual.altos.config.medVol *= 0.5f;
			sonidosGenericosSegunInputDual.altos.config.minVol *= 0.5f;
			sonidosGenericosSegunInputDual.bajos.config.maxVol *= 0.5f;
			sonidosGenericosSegunInputDual.bajos.config.medVol *= 0.5f;
			sonidosGenericosSegunInputDual.bajos.config.minVol *= 0.5f;
			m_sonidos = sonidosGenericosSegunInputDual;
			m_pistonBone.localPosition = m_pistonEndBone.localPosition;
		}

		protected override void OnFireActionWeightUpdated(bool changed, bool increasing)
		{
			base.OnFireActionWeightUpdated(changed, increasing);
			if (m_liquidoRenderer != null)
			{
				m_presionadaShape.SetValor(m_liquidoRenderer, m_currentFireActionValue * 100f);
			}
			if (m_pistonBone != null)
			{
				m_pistonBone.localPosition = Vector3.Lerp(m_pistonEndBone.localPosition, m_pistonStartBone.localPosition, m_currentFireActionValue);
			}
			if (!changed || !increasing)
			{
				return;
			}
			float num = (m_emisor.next.minScale + m_emisor.next.maxScale) * 0.5f * m_emisor.next.scale;
			float num2 = 0.008f * num * (float)m_emisor.next.count;
			float num3 = (m_emisor.next.minVelocity + m_emisor.next.maxVelocity) * 0.5f;
			float num4 = num2 / num3;
			num4 /= m_currentFireActionSpeedMod * emissionDensity;
			num4 = Mathf.Max(num4, 0.0001f);
			m_emissionAccumulator += Time.deltaTime / num4;
			int num5 = Mathf.Min(Mathf.FloorToInt(m_emissionAccumulator), 5);
			m_emissionAccumulator -= num5;
			if (num5 > 0)
			{
				if (!m_jeringa.isPenetrating)
				{
					m_emisor.EmitirDesdePeneConOverflow(m_jeringa, this, num5 - 1);
					m_sonidos.ReproducirParaInput(1f);
				}
				else
				{
					m_sonidos.ReproducirParaInput(-1f);
				}
			}
		}
	}
}

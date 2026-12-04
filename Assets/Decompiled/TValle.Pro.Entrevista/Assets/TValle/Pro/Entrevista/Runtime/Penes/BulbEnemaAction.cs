using System;
using Assets.TValle.BeachGirl.Runtime.Semens;
using Assets.TValle.BeachGirl.Sexual;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.Characters.Holes.Sonidos;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Penes;
using Assets._ReusableScripts.CuchiCuchi.Skins.Semen;
using Assets._ReusableScripts.Sonidos;
using UnityEngine;

namespace Assets.TValle.Pro.Entrevista.Runtime.Penes
{
	public class BulbEnemaAction : GrabbableToyFireActionWithPoser
	{
		[SerializeField]
		private EmisorDeSemenChain m_emisor;

		[SerializeField]
		private float emissionDensity = 0.6f;

		private ShapeKey m_presionadaShape;

		private ISonidosSegunInput m_sonidos;

		private float m_emissionAccumulator;

		protected override void AwakeUnityEvent()
		{
			Debug.LogError("si un hole llega al maximo de us capacidad de alvergar liquido, deberia botarlo de inmediato");
			base.AwakeUnityEvent();
			m_presionadaShape = new ShapeKey("presionada");
			if (m_emisor == null)
			{
				throw new ArgumentNullException("m_emisor", "m_emisor null reference.");
			}
		}

		protected override void OnToyStared()
		{
			SonidosGenericosSegunInputDual sonidosGenericosSegunInputDual = ColleccionDeReproductoresDeSonidoParaHoles.AddToPenisLiberadorTip(m_GrabbableToy.toy);
			sonidosGenericosSegunInputDual.altos.config.maxPitch *= 1.5f;
			sonidosGenericosSegunInputDual.altos.config.medPitch *= 1.5f;
			sonidosGenericosSegunInputDual.altos.config.minPitch *= 1.5f;
			sonidosGenericosSegunInputDual.bajos.config.maxPitch *= 1.25f;
			sonidosGenericosSegunInputDual.bajos.config.medPitch *= 1.25f;
			sonidosGenericosSegunInputDual.bajos.config.minPitch *= 1.25f;
			sonidosGenericosSegunInputDual.altos.config.maxVol *= 1.25f;
			sonidosGenericosSegunInputDual.altos.config.medVol *= 1.25f;
			sonidosGenericosSegunInputDual.altos.config.minVol *= 1.25f;
			sonidosGenericosSegunInputDual.bajos.config.maxVol *= 1.25f;
			sonidosGenericosSegunInputDual.bajos.config.medVol *= 1.25f;
			sonidosGenericosSegunInputDual.bajos.config.minVol *= 1.25f;
			m_sonidos = sonidosGenericosSegunInputDual;
		}

		protected override void OnFireActionWeightUpdated(bool changed, bool increasing)
		{
			base.OnFireActionWeightUpdated(changed, increasing);
			if (!changed)
			{
				return;
			}
			if (m_GrabbableToy?.toy?.penisLinearChain?.penisLinearChainRenderer?.skinnedMeshRenderer != null)
			{
				m_presionadaShape.SetValor(m_GrabbableToy.toy.penisLinearChain.penisLinearChainRenderer.skinnedMeshRenderer, m_currentFireActionValue * 100f);
			}
			if (!increasing)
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
			if (num5 <= 0)
			{
				return;
			}
			if (!m_GrabbableToy.toy.IsPenetratingHole(out var hole))
			{
				m_emisor.EmitirDesdePeneConOverflow(m_GrabbableToy.toy, this, num5 - 1);
				m_sonidos.ReproducirParaInput(1f);
				return;
			}
			float num6 = 0f - Mathf.Clamp01(hole.profundidadPhysicsUnClampWeigth).OutPow(3f);
			if (m_sonidos != null)
			{
				float input = num6 * (2f / 3f) + (0f - Mathf.Clamp01(m_emisor.next.maxVelocity)) * (1f / 3f);
				m_sonidos.ReproducirParaInput(input);
			}
			if (!hole.TryGetComponent<ISemenAcumulable>(out var component))
			{
				Debug.LogError("hole: " + hole.name + " no puede acumular semen", this);
				return;
			}
			ParteDelCuerpoHumano parte;
			int num7;
			if (!(hole is IVagHole))
			{
				if (!(hole is IAnusHole))
				{
					if (!(hole is IBocaHole))
					{
						throw new ArgumentOutOfRangeException(hole.ToString());
					}
					parte = ParteDelCuerpoHumano.bocaInterno;
					num7 = 5;
				}
				else
				{
					parte = ParteDelCuerpoHumano.ano;
					num7 = 25;
				}
			}
			else
			{
				parte = ParteDelCuerpoHumano.vag;
				num7 = 5;
			}
			float particleVolumenAproxV = EmisorDeSemenChain.GetParticleVolumenAproxV2(m_GrabbableToy.toy, ref m_emisor.next, m_emisor);
			float num8 = component.GetParticleVolumenAproxMililiters(TipoDeSemen.water) ?? particleVolumenAproxV;
			float num9 = particleVolumenAproxV / num8;
			int num10 = Mathf.CeilToInt((float)m_emisor.next.count * num9) * num7;
			component.Acumular(m_GrabbableToy.toy, TipoDeSemen.water, num10 * num5, particleVolumenAproxV, m_emisor.direccionDeEmision * Mathf.Max(m_emisor.next.maxVelocity, m_emisor.next.minVelocity));
			CharAi componentEnRoot = hole.GetComponentEnRoot<CharAi>();
			if (componentEnRoot != null)
			{
				componentEnRoot.RegistrarSemenSobre(parte, TipoDeSemen.water, Side.none, num10 * num5);
			}
		}
	}
}

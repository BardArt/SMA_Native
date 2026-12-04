using System;
using Assets;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Characters;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Ootii;
using TValleCustomClases;
using UnityEngine;

namespace PixelCrushers.DialogueSystem.SequencerCommands
{
	public class SequencerCommandPlayerPuppetMoveAwayIf : SequencerCommand
	{
		private CoolDown m_puedeMoverseTimer = new CoolDown();

		private CoolDown m_EmulateAxisTimer = new CoolDown();

		private ModificadorDeBool m_goFaster;

		private ModificadorDeFloat m_xAxis;

		private ModificadorDeFloat m_yAxis;

		private ModificadorDeBool m_MotionAndActorForzados;

		public void Start()
		{
			try
			{
				IPuppetChar componentEnRoot;
				IPuppetChar componentEnRoot2;
				if (GetParameterAsBool(3))
				{
					componentEnRoot = base.Sequencer.Speaker.GetComponentEnRoot<IPuppetChar>();
					componentEnRoot2 = base.Sequencer.Listener.GetComponentEnRoot<IPuppetChar>();
				}
				else
				{
					componentEnRoot = base.Sequencer.Listener.GetComponentEnRoot<IPuppetChar>();
					componentEnRoot2 = base.Sequencer.Speaker.GetComponentEnRoot<IPuppetChar>();
				}
				if (componentEnRoot == null)
				{
					throw new ArgumentNullException("player", "player null reference.");
				}
				if (componentEnRoot2 == null)
				{
					throw new ArgumentNullException("other", "other null reference.");
				}
				MotionAndActorControllerActivable componentInChildren = componentEnRoot.self.GetComponentInChildren<MotionAndActorControllerActivable>();
				if (componentInChildren == null)
				{
					throw new ArgumentNullException("motionAndActorControllerActivable", "motionAndActorControllerActivable null reference.");
				}
				if ((componentEnRoot.self.GetComponentInChildren<IInteraccionesDeCharacter>() ?? throw new ArgumentNullException("interaccionesDePlayer", "interaccionesDePlayer null reference.")).ObtenerFirstEjecutandosePrimaria() != null)
				{
					Stop();
					return;
				}
				m_MotionAndActorForzados = componentInChildren.estanForzadamenteActivosModificable.ObtenerModificadorNotNull(this);
				m_MotionAndActorForzados.valor.valor = true;
				Vector3 position = componentEnRoot2.musculos.hips.rigidbody.transform.position;
				Vector3 position2 = componentEnRoot.musculos.hips.rigidbody.transform.position;
				Quaternion rotacion = componentEnRoot.self.rotacion;
				Vector3 planeNormal = rotacion * Vector3.up;
				Vector3 vector = position - position2;
				Vector3 vector2 = Math3d.ProjectVectorOnPlane(planeNormal, vector);
				Vector3 vector3 = Math3d.InverseTransformDirectionMath(rotacion, vector2);
				Vector2 normalized = new Vector2(vector3.x, vector3.z).normalized;
				IEmulableMovementInputs emulables = Singleton<PlayerInputProxy>.instance.emulables;
				float num = Mathf.InverseLerp(GetParameterAsFloat(0, 9999f), 0f, vector2.magnitude).OutPow(2f);
				float parameterAsFloat = GetParameterAsFloat(2, 1f);
				float parameterAsFloat2 = GetParameterAsFloat(1, 1f);
				bool parameterAsBool = GetParameterAsBool(4);
				m_puedeMoverseTimer.ApplyNext(parameterAsFloat2);
				m_EmulateAxisTimer.ApplyNext(Mathf.Clamp(parameterAsFloat2 - 0.75f, parameterAsFloat2 * 0.5f, parameterAsFloat2));
				m_goFaster = emulables.isGoingFaster.ObtenerModificadorNotNull(this);
				m_xAxis = emulables.xValorPromedio.ObtenerModificadorNotNull(this);
				m_yAxis = emulables.zValorPromedio.ObtenerModificadorNotNull(this);
				m_goFaster.valor.valor = parameterAsBool;
				m_xAxis.valor.valor = (0f - normalized.x) * num * parameterAsFloat;
				m_yAxis.valor.valor = (0f - normalized.y) * num * parameterAsFloat;
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				Stop();
			}
		}

		public void Update()
		{
			if (!m_puedeMoverseTimer.isOn)
			{
				m_MotionAndActorForzados.valor.valor = false;
			}
			if (!m_EmulateAxisTimer.isOn)
			{
				m_goFaster.valor.valor = false;
				m_xAxis.valor.valor = 0f;
				m_yAxis.valor.valor = 0f;
			}
			if (!m_puedeMoverseTimer.isOn && !m_EmulateAxisTimer.isOn)
			{
				Stop();
			}
		}

		public void OnDestroy()
		{
			m_goFaster?.TryRemoverDeOwner();
			m_xAxis?.TryRemoverDeOwner();
			m_yAxis?.TryRemoverDeOwner();
			m_MotionAndActorForzados?.TryRemoverDeOwner();
		}
	}
}

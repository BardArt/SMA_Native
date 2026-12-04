using System;
using Assets.TValle.BeachGirl.Runtime.PhysicsScripts.Controlladores;
using Assets._ReusableScripts;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Runtime.PhysicsScripts.Chains.CharacterScripts.Boquita
{
	public class ControlladorDeSuccion : ControllerColaDePrioridadBase<ControlladorDeSuccion.Stado, ControlladorDeSuccion.Orden, ControlladorDeSuccion.Colas, ControlladorDeSuccion, int>, ICharacterChupador
	{
		[Serializable]
		public sealed class Orden : OrdenBaseDeControllador
		{
			public Func<bool> isValidToJoint;

			public Func<bool> isValidToSuck;

			public float weight;

			public float inTime = 1f;

			public float outTime = 1f;

			public JointData jointData;

			private ControlladorDeSuccionJoints m_ControlladorDeSuccionJoints;

			private ControlladorDeSuccionJoints.Orden m_jointOrder;

			public Orden(Func<bool> IsValidToCreateJoint, Func<bool> IsValidToSuck, float weight, int prioridad, ControllerPrioridadConfig priConfig, float duracion, float InTime, float OutTime, JointData jointData)
				: base(0, prioridad, duracion, priConfig, duracionEsFixed: false)
			{
				isValidToSuck = IsValidToSuck;
				isValidToJoint = IsValidToCreateJoint;
				this.weight = weight;
				inTime = Mathf.Clamp(InTime, 0.001f, float.MaxValue);
				outTime = Mathf.Clamp(OutTime, 0.001f, float.MaxValue);
				this.jointData = jointData;
			}

			public float VelPorWeight(float currentValue)
			{
				return Mathf.Clamp(Mathf.Max(weight, currentValue), 0.05f, float.MaxValue);
			}

			protected override void OnDetenidaPorUsuario(ControlladorDeSuccion dataUpdate)
			{
			}

			protected override bool OnTerminando(ControlladorDeSuccion dataUpdate, bool primerUpdate, Orden ordenEsperandoDetencion)
			{
				if (m_jointOrder != null && !m_jointOrder.Termino())
				{
					m_jointOrder.Detener();
				}
				dataUpdate.m_minWeigthModificador.valor.valor = Mathf.MoveTowards(dataUpdate.m_minWeigthModificador.valor.valor, 0f, VelPorWeight(dataUpdate.m_minWeigthModificador.valor.valor) * (1f / outTime) * base.estadoDeltaTime);
				dataUpdate.m_weigthModificador.valor.valor = Mathf.MoveTowards(dataUpdate.m_weigthModificador.valor.valor, 1f, VelPorWeight(dataUpdate.m_weigthModificador.valor.valor) * (1f / outTime) * base.estadoDeltaTime);
				if (dataUpdate.m_minWeigthModificador.valor.valor == 0f)
				{
					return dataUpdate.m_weigthModificador.valor.valor == 1f;
				}
				return false;
			}

			protected override void OnTerminada(ControlladorDeSuccion dataUpdate, bool abruptamente)
			{
				if (m_jointOrder != null && !m_jointOrder.Termino())
				{
					m_jointOrder.Detener(abrutamente: true);
				}
				m_jointOrder = null;
				dataUpdate.m_minWeigthModificador.valor.valor = 0f;
				dataUpdate.m_weigthModificador.valor.valor = 1f;
			}

			protected override void OnStart(ControlladorDeSuccion dataUpdate)
			{
				dataUpdate.CheckModsInstances();
				m_ControlladorDeSuccionJoints = dataUpdate.m_ControlladorDeSuccionJoints;
				DoJoint();
			}

			protected override void OnWasReused()
			{
				if (m_jointOrder != null && !m_jointOrder.Termino() && (jointData.slotID != m_jointOrder.tipoId || jointData.target != m_jointOrder.target))
				{
					m_jointOrder.Detener(abrutamente: true);
					m_jointOrder = null;
				}
				DoJoint();
			}

			private void DoJoint()
			{
				if (!jointData.isValid || !isValidToJoint())
				{
					if (m_jointOrder != null)
					{
						m_jointOrder.Detener(abrutamente: true);
						m_jointOrder = null;
					}
				}
				else if (m_ControlladorDeSuccionJoints.DoSuccion(jointData.weigth, jointData.maxWorldDistance, jointData.slotID, jointData.target, base.prioridad, base.priConfig, base.duracion, jointData.InTime, jointData.OutTime, jointData.breakForce, isValidToJoint))
				{
					m_jointOrder = m_ControlladorDeSuccionJoints.justProcesedOrder;
				}
			}

			protected override bool UpdateOrden(ControlladorDeSuccion dataUpdate, bool esPrimerUpdate)
			{
				if (Termino() || !isValidToSuck())
				{
					return false;
				}
				GetMinAndModFromWeight(weight, out var min, out var mod);
				dataUpdate.m_minWeigthModificador.valor.valor = Mathf.MoveTowards(dataUpdate.m_minWeigthModificador.valor.valor, min, VelPorWeight(dataUpdate.m_minWeigthModificador.valor.valor) * (1f / inTime) * base.estadoDeltaTime);
				dataUpdate.m_weigthModificador.valor.valor = Mathf.MoveTowards(dataUpdate.m_weigthModificador.valor.valor, mod, VelPorWeight(dataUpdate.m_weigthModificador.valor.valor) * (1f / inTime) * base.estadoDeltaTime);
				return true;
			}

			private static void GetMinAndModFromWeight(float weight, out float min, out float mod)
			{
				min = 0.5f * weight.OutPow(1.59f);
				mod = Mathf.Lerp(1f, 2f, weight);
			}
		}

		[Serializable]
		public struct JointData
		{
			public float weigth;

			public float maxWorldDistance;

			public int slotID;

			public Rigidbody target;

			public float InTime;

			public float OutTime;

			public float breakForce;

			public bool isValid => target != null;

			public static JointData Nuevo(float weigth, float maxWorldDistance, int slotID, Rigidbody target, float InTime, float OutTime, float? breakForce = null)
			{
				return new JointData
				{
					weigth = weigth,
					maxWorldDistance = maxWorldDistance,
					slotID = slotID,
					target = target,
					InTime = InTime,
					OutTime = OutTime,
					breakForce = (breakForce.HasValue ? breakForce.Value : (-1f))
				};
			}
		}

		public sealed class Colas : ColasBase
		{
		}

		public sealed class Stado : StadoBase
		{
		}

		[SerializeField]
		[ReadOnlyUI]
		private bool m_estaChupando;

		[SerializeField]
		private ModificadorDeFloat m_minWeigthModificador;

		[SerializeField]
		private ModificadorDeFloat m_weigthModificador;

		private Boca m_boca;

		private ControlladorDeSuccionJoints m_ControlladorDeSuccionJoints;

		private LabiosSuckPose m_LabiosSuckPose;

		private Func<bool> m_ConstantTrue = () => true;

		public bool presionEstaAislada => m_boca.presionEstaAislada;

		public bool estaChupandoPene
		{
			get
			{
				if (m_estaChupando && presionEstaAislada)
				{
					return m_boca.hole.isPenetrated;
				}
				return false;
			}
		}

		public float aislamientoWeight
		{
			get
			{
				if (!m_boca.presionEstaAislada)
				{
					return 0f;
				}
				return m_boca.aisladoWeight;
			}
		}

		protected override int cantidadDeEstados => 1;

		protected override GlobalUpdater.UpdateType? updateTypeAutomatico => GlobalUpdater.UpdateType.update1;

		public override int cantidadMaximaEnCola => 0;

		public bool estaChupando => m_estaChupando;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_ControlladorDeSuccionJoints = this.GetComponentEnRoot<ControlladorDeSuccionJoints>();
			if (m_ControlladorDeSuccionJoints == null)
			{
				throw new ArgumentNullException("m_ControlladorDeSuccionJoints", "m_ControlladorDeSuccionJoints null reference.");
			}
			m_boca = this.GetComponentEnRoot<Boca>();
			m_LabiosSuckPose = m_boca.labiosSuckPose;
			if (m_LabiosSuckPose == null)
			{
				throw new ArgumentNullException("m_LabiosSuckPose", "m_LabiosSuckPose null reference.");
			}
			CheckModsInstances();
		}

		private void CheckModsInstances()
		{
			m_minWeigthModificador = m_LabiosSuckPose.minValorModificable.ObtenerModificadorNotNull(this);
			m_weigthModificador = m_LabiosSuckPose.valorModificable.ObtenerModificadorNotNull(this);
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			m_minWeigthModificador?.TryRemoverDeOwner();
			m_weigthModificador?.TryRemoverDeOwner();
		}

		protected override void ControllerUpdated()
		{
			Orden orden = base.currentStado.FirstOrDefaultEjecutandose();
			m_estaChupando = orden != null && orden.weight > 0.01f;
		}

		public bool Chupar(float weight, int prioridad, ControllerPrioridadConfig priConfig, float duracion, float InTime, float OutTime, Func<bool> isValidToSuck = null, Func<bool> isValidToJoint = null, JointData jointData = default(JointData))
		{
			bool puedePonerEnCola = false;
			if (!VerificarSiPuedeEjecutarse(out var ordenOcupandoSlot, out var librePorquePrioridadEsMayor, 0, prioridad, priConfig, out var entraraACola, ref puedePonerEnCola, inclusive: true))
			{
				return false;
			}
			if (isValidToSuck == null)
			{
				isValidToSuck = m_ConstantTrue;
			}
			if (isValidToJoint == null)
			{
				isValidToJoint = m_ConstantTrue;
			}
			if (PuedeAcumularseORevivir(ordenOcupandoSlot, out var ordenAReusar, priConfig, 0, out var tipoDeReUsoDeOrden))
			{
				ordenAReusar.isValidToSuck = isValidToSuck;
				ordenAReusar.isValidToJoint = isValidToJoint;
				ordenAReusar.weight = weight;
				ordenAReusar.inTime = InTime;
				ordenAReusar.outTime = OutTime;
				ordenAReusar.jointData = jointData;
				AcumularseORevivir(ordenAReusar, duracion, prioridad, tipoDeReUsoDeOrden);
				return true;
			}
			if (entraraACola && !puedePonerEnCola)
			{
				return false;
			}
			Orden o = new Orden(isValidToJoint, isValidToSuck, weight, prioridad, priConfig, duracion, InTime, OutTime, jointData);
			Procesar(ordenOcupandoSlot == null, librePorquePrioridadEsMayor, priConfig, o, interrumpirOrdenAbrutamente: false);
			return true;
		}

		public override int ParseIndexToTipoId(int index)
		{
			return index;
		}

		public override int ParseTipoIdToindex(int tipoId)
		{
			return tipoId;
		}

		protected override ControlladorDeSuccion ObtenerUpdateData()
		{
			return this;
		}
	}
}

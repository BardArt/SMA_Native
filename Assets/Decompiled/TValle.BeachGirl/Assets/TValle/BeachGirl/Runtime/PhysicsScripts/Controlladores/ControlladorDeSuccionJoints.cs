using System;
using System.Collections.Generic;
using System.Linq;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.BeachGirl.Sexual;
using Assets._ReusableScripts;
using Assets._ReusableScripts.CuchiCuchi;
using Assets._ReusableScripts.Globales.Updater;
using Assets._ReusableScripts.PhysicsScripts;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Runtime.PhysicsScripts.Controlladores
{
	public class ControlladorDeSuccionJoints : ControllerColaDePrioridadBase<ControlladorDeSuccionJoints.Stado, ControlladorDeSuccionJoints.Orden, ControlladorDeSuccionJoints.Colas, ControlladorDeSuccionJoints, int>
	{
		[Serializable]
		public sealed class Orden : OrdenBaseDeControllador
		{
			public Func<bool> isValidToJoint;

			public float weigth;

			public float maxWorldDistance;

			public ConfigurableJoint joint;

			public Rigidbody source;

			public Rigidbody target;

			public float inTime = 1f;

			public float outTime = 1f;

			public float breakForce = 1f;

			public JointDrive drive = new JointDrive
			{
				maximumForce = float.MaxValue
			};

			public IPeneEstirable estirableTarget;

			[SerializeField]
			private ModificadorDeBool m_modEstirable;

			[SerializeField]
			private ModificadorDeDriversDeJoint m_modDrivers;

			public Orden(Func<bool> IsValidToJoint, float weigth, float maxWorldDistance, int SlotID, Rigidbody Source, Rigidbody Target, int prioridad, ControllerPrioridadConfig priConfig, float duracion, float InTime, float OutTime, float breakForce)
				: base(SlotID, prioridad, duracion, priConfig, duracionEsFixed: false)
			{
				isValidToJoint = IsValidToJoint;
				source = Source;
				target = Target;
				inTime = InTime;
				outTime = OutTime;
				this.weigth = weigth;
				this.maxWorldDistance = maxWorldDistance;
				this.breakForce = breakForce;
			}

			protected override void OnDetenidaPorUsuario(ControlladorDeSuccionJoints dataUpdate)
			{
			}

			protected override bool OnTerminando(ControlladorDeSuccionJoints dataUpdate, bool primerUpdate, Orden ordenEsperandoDetencion)
			{
				if (joint == null)
				{
					return true;
				}
				bool num = CalculeDisminucionDriver(ref drive, weigth, target, joint, dataUpdate.maximoSping, outTime, dataUpdate.damperMod, base.estadoDeltaTime);
				if (m_modDrivers?.spring != null)
				{
					m_modDrivers.spring.z = Mathf.MoveTowards(m_modDrivers.spring.z, 1f, 1f / outTime * base.estadoDeltaTime);
				}
				if (num || float.IsNaN(drive.positionSpring) || float.IsNaN(drive.positionDamper))
				{
					return true;
				}
				if (joint != null)
				{
					CambiarMotions(ConfigurableJointMotion.Free);
					CambiarAngularMotions(ConfigurableJointMotion.Free);
					UpdateDrivers();
				}
				return false;
			}

			protected override void OnTerminada(ControlladorDeSuccionJoints dataUpdate, bool abruptamente)
			{
				if ((bool)joint)
				{
					UnityEngine.Object.Destroy(joint);
				}
				if (m_modDrivers?.spring != null)
				{
					m_modDrivers.spring.z = 0f;
				}
				if (m_modEstirable != null)
				{
					m_modEstirable.valor.valor = false;
				}
				source = null;
				target = null;
				joint = null;
				ClearMods();
			}

			protected override void OnStart(ControlladorDeSuccionJoints dataUpdate)
			{
				joint = source.gameObject.AddComponent<ConfigurableJoint>();
				joint.autoConfigureConnectedAnchor = false;
				joint.connectedAnchor = Vector3.zero;
				joint.anchor = -Vector3.forward * source.transform.localScale.Escala() * 0.015f;
				joint.projectionMode = JointProjectionMode.PositionAndRotation;
				joint.connectedBody = target;
				estirableTarget = target.GetComponentInParent<IPeneEstirable>();
				StartMods();
			}

			private void ClearMods()
			{
				m_modEstirable?.TryRemoverDeOwner();
				estirableTarget?.suavisable?.TryRemoverModificador(m_modDrivers);
			}

			private void StartMods()
			{
				if (estirableTarget != null)
				{
					m_modEstirable = estirableTarget.estirandoOR.ObtenerModificadorNotNull(GetHashCode());
					m_modEstirable.valor.valor = true;
					m_modDrivers = estirableTarget.suavisable.ObtenerModificadorNotNull(GetHashCode());
				}
			}

			protected override bool UpdateOrden(ControlladorDeSuccionJoints dataUpdate, bool esPrimerUpdate)
			{
				if (joint == null)
				{
					if (dataUpdate.debugLog)
					{
						Debug.Log("Joint broked");
					}
					return false;
				}
				if (Termino() || !isValidToJoint())
				{
					return false;
				}
				if (Vector3.Distance(target.position, source.position) > maxWorldDistance)
				{
					return false;
				}
				m_modDrivers.spring.z = Mathf.MoveTowards(m_modDrivers.spring.z, dataUpdate.minPenisSpringMod, 1f / inTime * base.estadoDeltaTime);
				if (CalculeDriver(ref drive, weigth, target, joint, dataUpdate.maximoSping, inTime, dataUpdate.damperMod, base.estadoDeltaTime))
				{
					joint.zMotion = ConfigurableJointMotion.Limited;
				}
				UpdateDrivers();
				ConfigurableJoint configurableJoint = joint;
				float breakTorque = (joint.breakForce = ((breakForce >= 0f) ? (breakForce * joint.connectedBody.mass) : (dataUpdate.defaultBreakForce * joint.connectedBody.mass)));
				configurableJoint.breakTorque = breakTorque;
				joint.linearLimit = new SoftJointLimit
				{
					limit = maxWorldDistance * 0.95f,
					contactDistance = maxWorldDistance * 0.95f * 0.5f
				};
				return true;
			}

			public void UpdateDrivers()
			{
				ConfigurableJoint configurableJoint = joint;
				ConfigurableJoint configurableJoint2 = joint;
				JointDrive jointDrive = (joint.xDrive = drive);
				JointDrive zDrive = (configurableJoint2.yDrive = jointDrive);
				configurableJoint.zDrive = zDrive;
			}

			public void CambiarMotions(ConfigurableJointMotion motion)
			{
				ConfigurableJoint configurableJoint = joint;
				ConfigurableJoint configurableJoint2 = joint;
				ConfigurableJointMotion configurableJointMotion = (joint.yMotion = motion);
				ConfigurableJointMotion xMotion = (configurableJoint2.zMotion = configurableJointMotion);
				configurableJoint.xMotion = xMotion;
			}

			public void CambiarAngularMotions(ConfigurableJointMotion motion)
			{
				ConfigurableJoint configurableJoint = joint;
				ConfigurableJoint configurableJoint2 = joint;
				ConfigurableJointMotion configurableJointMotion = (joint.angularYMotion = motion);
				ConfigurableJointMotion angularXMotion = (configurableJoint2.angularZMotion = configurableJointMotion);
				configurableJoint.angularXMotion = angularXMotion;
			}

			public static bool CalculeDisminucionDriver(ref JointDrive drive, float weigth, Rigidbody rigid, ConfigurableJoint joint, float maximaRigidez, float Time, float damperMod, float deltatime)
			{
				if (drive.positionSpring <= 0f)
				{
					return true;
				}
				maximaRigidez *= weigth * rigid.mass;
				float positionSpring = Mathf.MoveTowards(drive.positionSpring, 0f, Mathf.Clamp(Mathf.Max(maximaRigidez, drive.positionSpring), 0.001f, float.MaxValue) * (1f / Time) * deltatime);
				drive.positionSpring = positionSpring;
				drive.positionDamper = drive.positionSpring * damperMod;
				return false;
			}

			public static bool CalculeDriver(ref JointDrive drive, float weigth, Rigidbody rigid, ConfigurableJoint joint, float maximaRigidez, float Time, float damperMod, float deltatime)
			{
				maximaRigidez *= weigth * rigid.mass;
				float positionSpring = Mathf.MoveTowards(drive.positionSpring, maximaRigidez, Mathf.Clamp(Mathf.Max(maximaRigidez, drive.positionSpring), 0.001f, float.MaxValue) * (1f / Time) * deltatime);
				drive.positionSpring = positionSpring;
				drive.positionDamper = drive.positionSpring * damperMod;
				return drive.positionSpring >= maximaRigidez;
			}
		}

		public sealed class Colas : ColasBase
		{
		}

		public sealed class Stado : StadoBase
		{
		}

		public bool debugLog;

		public float damperMod = 1f;

		public float maximoSping = 20000f;

		public float minPenisSpringMod = 0.074925f;

		public float defaultBreakForce = 1f;

		private IBocaHole m_boca;

		private Func<bool> m_ConstantTrue = () => true;

		protected override int cantidadDeEstados => 20;

		protected override GlobalUpdater.UpdateType? updateTypeAutomatico => GlobalUpdater.UpdateType.fixedUpdate1;

		public override int cantidadMaximaEnCola => 0;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_boca = this.GetComponentEnRoot<IBocaHole>();
			if (m_boca == null)
			{
				throw new ArgumentNullException("m_boca", "m_boca null reference.");
			}
		}

		private bool OrdenEnConpatible(Orden ordenAReusar, int SlotID, Rigidbody source, Rigidbody target)
		{
			if (ordenAReusar.tipoId == SlotID && ordenAReusar.source == source)
			{
				return ordenAReusar.target == target;
			}
			return false;
		}

		private void UpdateDataDeOrdenAResuar(Func<bool> isValidToJoint, float weigth, float maxWorldDistance, Orden ordenAReusar, float InTime, float OutTime, float breakForce)
		{
			ordenAReusar.isValidToJoint = isValidToJoint;
			ordenAReusar.weigth = weigth;
			ordenAReusar.maxWorldDistance = maxWorldDistance;
			ordenAReusar.inTime = InTime;
			ordenAReusar.outTime = OutTime;
			ordenAReusar.breakForce = breakForce;
		}

		public bool DoSuccion(float weigth, float maxWorldDistance, int slotID, Rigidbody target, int prioridad, ControllerPrioridadConfig priConfig, float duracion, float InTime, float OutTime, float breakForce, Func<bool> isValidToJoint = null)
		{
			if (target == null)
			{
				throw new ArgumentNullException("target", "target null reference.");
			}
			Rigidbody rootParaNoPenetracionSuckJoints = m_boca.rootParaNoPenetracionSuckJoints;
			if (rootParaNoPenetracionSuckJoints == null)
			{
				throw new ArgumentNullException("source", "source null reference.");
			}
			bool puedePonerEnCola = false;
			if (!VerificarSiPuedeEjecutarse(out var ordenOcupandoSlot, out var librePorquePrioridadEsMayor, slotID, prioridad, priConfig, out var entraraACola, ref puedePonerEnCola, inclusive: true))
			{
				return false;
			}
			if (isValidToJoint == null)
			{
				isValidToJoint = m_ConstantTrue;
			}
			if (ordenOcupandoSlot == null)
			{
				if (base.currentStado.ExisteOrdenDeteniendose(slotID, out var deteniendose) && PuedeReusarse(deteniendose, priConfig, slotID) && OrdenEnConpatible(deteniendose, slotID, rootParaNoPenetracionSuckJoints, target) && base.currentStado.TryRevivirOrden(deteniendose))
				{
					UpdateDataDeOrdenAResuar(isValidToJoint, weigth, maxWorldDistance, deteniendose, InTime, OutTime, breakForce);
					ResusarOrden(deteniendose, duracion, prioridad);
					return true;
				}
			}
			else if (PuedeAcumularse(ordenOcupandoSlot, priConfig, slotID) && OrdenEnConpatible(ordenOcupandoSlot, slotID, rootParaNoPenetracionSuckJoints, target))
			{
				UpdateDataDeOrdenAResuar(isValidToJoint, weigth, maxWorldDistance, ordenOcupandoSlot, InTime, OutTime, breakForce);
				ResusarOrden(ordenOcupandoSlot, duracion, prioridad);
				return true;
			}
			if (entraraACola && !puedePonerEnCola)
			{
				return false;
			}
			Orden o = new Orden(isValidToJoint, weigth, maxWorldDistance, slotID, rootParaNoPenetracionSuckJoints, target, prioridad, priConfig, duracion, InTime, OutTime, breakForce);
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

		protected override ControlladorDeSuccionJoints ObtenerUpdateData()
		{
			return this;
		}

		protected override void OnAplicar2()
		{
			base.OnAplicar2();
			IFemaleChar firstFem = (IFemaleChar)Singleton<CharacteresActivos>.instance.characteres.First((ICharacterUnico c) => c is IFemaleChar);
			PenisPart penisPart = (from c in Physics.OverlapSphere(firstFem.bocaHole.entrada.position, 10f, Singleton<ConfiguracionGeneral>.instance.layers.penes.ToLayerMask(), QueryTriggerInteraction.Ignore)
				select c.GetComponentInParent<PenisPart>() into p
				where p != null
				orderby Vector3.Distance(p.physicBone.transform.position, firstFem.bocaHole.entrada.position)
				select p).First();
			DoSuccion(1f, 1f, 9, penisPart.physicBone, int.MaxValue, ControllerPrioridadConfig.prioridad, 5f, 0.0333f, 0.333f, defaultBreakForce);
		}

		protected override CustomMonobehaviourBotonConfig Boton2()
		{
			return new CustomMonobehaviourBotonConfig
			{
				editorTimeVisible = false,
				text = "TEST do joint with first female againts closes part 10 meters"
			};
		}

		protected override void OnAplicar3()
		{
			base.OnAplicar2();
			IEnumerable<PenisPart> source = from c in Physics.OverlapSphere(((IFemaleChar)Singleton<CharacteresActivos>.instance.characteres.First((ICharacterUnico c) => c is IFemaleChar)).bocaHole.entrada.position, 10f, Singleton<ConfiguracionGeneral>.instance.layers.penes.ToLayerMask(), QueryTriggerInteraction.Ignore)
				select c.GetComponentInParent<PenisPart>() into p
				where p != null
				select p;
			int num = UnityEngine.Random.Range(0, source.Count());
			PenisPart penisPart = source.ElementAt(num);
			DoSuccion(1f, 1f, num, penisPart.physicBone, int.MaxValue, ControllerPrioridadConfig.prioridad, 5f, 0.0333f, 0.333f, defaultBreakForce);
		}

		protected override CustomMonobehaviourBotonConfig Boton3()
		{
			return new CustomMonobehaviourBotonConfig
			{
				editorTimeVisible = false,
				text = "TEST do joint with first female againts random Part"
			};
		}
	}
}

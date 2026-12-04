using System;
using System.Collections.Generic;
using Assets.Base.RootMotion.BeachGirl.Runtime.Puppet.Clases.Configuraciones;
using Assets._ReusableScripts.CuchiCuchi.Controllers;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Puppet;
using RootMotion.Dynamics;
using RootMotion.Dynamics.TavoRootMotion;
using UnityEngine;

namespace Assets.Base.RootMotion.BeachGirl.Runtime.Puppet
{
	[RequireComponent(typeof(PuppetMaster))]
	[RequireComponent(typeof(IPuppetUpdater))]
	[RequireComponent(typeof(PuppetMusclePropMods))]
	public class PuppetMuscleModsSegunOffsets : CustomMonobehaviour
	{
		[Serializable]
		public class CurrentVals<T>
		{
			[Header("Spine")]
			public T hips;

			public T spine1;

			public T spine2;

			public T neck;

			public T head;

			[Header("Legs")]
			public T thighs;

			public T calfs;

			public T feets;

			[Header("Arms")]
			public T shoulders;

			public T upperarms;

			public T forearms;

			public T hands;
		}

		[SerializeField]
		private MusclescConfigPinChangeSegunDistanceOffsets pinMods = MusclescConfigPinChangeSegunDistanceOffsets.defaultDesactivado;

		[SerializeField]
		private MusclesConfigPropModsSegunRotationOffsets springDamperMods = MusclesConfigPropModsSegunRotationOffsets.defaultDesactivado;

		[SerializeField]
		private CurrentVals<float> m_currentDistances = new CurrentVals<float>();

		[SerializeField]
		private CurrentVals<float> m_currentAngles = new CurrentVals<float>();

		[SerializeField]
		[ReadOnlyUI]
		private bool m_musclesSubcribed;

		private PuppetMaster m_PuppetMaster;

		private IPuppetUpdater m_Updater;

		private PuppetMusclePropMods m_PropModsHolder;

		private ICharacter m_ICharacter;

		private List<ModificadorDeFloat> m_pinMods = new List<ModificadorDeFloat>();

		private List<ModificadorDeFloat> m_springMods = new List<ModificadorDeFloat>();

		private List<ModificadorDeFloat> m_damperMods = new List<ModificadorDeFloat>();

		private Dictionary<Transform, ModificadorDeFloat> m_pinModsPorTarget = new Dictionary<Transform, ModificadorDeFloat>();

		private Dictionary<Transform, ModificadorDeFloat> m_springModsPorTarget = new Dictionary<Transform, ModificadorDeFloat>();

		private Dictionary<Transform, ModificadorDeFloat> m_damperModsPorTarget = new Dictionary<Transform, ModificadorDeFloat>();

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_PuppetMaster = GetComponent<PuppetMaster>();
			m_Updater = GetComponent<IPuppetUpdater>();
			m_PropModsHolder = GetComponent<PuppetMusclePropMods>();
			m_ICharacter = this.GetComponentEnRoot<ICharacter>();
			if (m_ICharacter == null)
			{
				throw new ArgumentNullException("m_ICharacter", "m_ICharacter null reference.");
			}
			if (!m_PuppetMaster.initiated)
			{
				PuppetMaster puppetMaster = m_PuppetMaster;
				puppetMaster.OnPostInitiate = (PuppetMaster.UpdateDelegate)Delegate.Combine(puppetMaster.OnPostInitiate, new PuppetMaster.UpdateDelegate(OnPupperInitiated));
			}
			else
			{
				OnPupperInitiated();
			}
		}

		private void OnPupperInitiated()
		{
			CrearMods();
			if (!m_musclesSubcribed)
			{
				SubscribeToMuscles();
			}
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			if (!m_musclesSubcribed)
			{
				SubscribeToMuscles();
			}
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			UnsubscribeToMuscles();
			ResetMods();
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			m_pinMods.ForEach(delegate(ModificadorDeFloat m)
			{
				m.TryRemoverDeOwner();
			});
			m_springMods.ForEach(delegate(ModificadorDeFloat m)
			{
				m.TryRemoverDeOwner();
			});
			m_damperMods.ForEach(delegate(ModificadorDeFloat m)
			{
				m.TryRemoverDeOwner();
			});
			m_pinMods = null;
			m_springMods = null;
			m_damperMods = null;
			m_pinModsPorTarget = null;
			m_springModsPorTarget = null;
			m_damperModsPorTarget = null;
		}

		private void SubscribeToMuscles()
		{
			for (int i = 0; i < m_PuppetMaster.muscles.Length; i++)
			{
				m_PuppetMaster.muscles[i].updating += PuppetMuscleModsSegunOffsets_updating;
			}
			m_musclesSubcribed = true;
		}

		private void UnsubscribeToMuscles()
		{
			for (int i = 0; i < m_PuppetMaster.muscles.Length; i++)
			{
				Muscle muscle = m_PuppetMaster.muscles[i];
				if (muscle != null)
				{
					muscle.updating -= PuppetMuscleModsSegunOffsets_updating;
				}
			}
			m_musclesSubcribed = false;
		}

		private void CrearMods()
		{
			for (int i = 0; i < m_PuppetMaster.muscles.Length; i++)
			{
				Muscle muscle = m_PuppetMaster.muscles[i];
				PuppetMusclePropMods.PropModificables.Modificables obj = m_PropModsHolder.Obtener(muscle)?.modificables;
				ModificadorDeFloat modificadorDeFloat = (m_PropModsHolder.Obtener(muscle)?.valoresMinimos).pinWeight.ObtenerModificadorNotNull(this);
				ModificadorDeFloat modificadorDeFloat2 = obj.muscleWeight.ObtenerModificadorNotNull(this);
				ModificadorDeFloat modificadorDeFloat3 = obj.muscleDamper.ObtenerModificadorNotNull(this);
				m_pinModsPorTarget.Add(muscle.target, modificadorDeFloat);
				m_springModsPorTarget.Add(muscle.target, modificadorDeFloat2);
				m_damperModsPorTarget.Add(muscle.target, modificadorDeFloat3);
				m_pinMods.Add(modificadorDeFloat);
				m_springMods.Add(modificadorDeFloat2);
				m_damperMods.Add(modificadorDeFloat3);
			}
		}

		private void PuppetMuscleModsSegunOffsets_updating(Muscle obj)
		{
			if (!base.enabled)
			{
				return;
			}
			MusclePinChangeSegunDistanceOffsets pinConfig = GetPinConfig(obj.grupo);
			ModificadorDeFloat modificadorDeFloat = m_pinModsPorTarget[obj.target];
			if (pinConfig.activated)
			{
				PuppetMusclePropMods.PropModificables propModificables = m_PropModsHolder.Obtener(obj);
				float num = Vector3.Distance(obj.targetAnimatedPosition, obj.rigidbody.position);
				num /= m_ICharacter.escala;
				float x = Mathf.InverseLerp(0f, pinConfig.distanceToMaxPinChange, num);
				x = x.InPow(pinConfig.distanceInPower);
				modificadorDeFloat.valor.valor = Mathf.Clamp01(propModificables.valoresReales.pinWeight + pinConfig.maxPin * x);
				modificadorDeFloat.valor.valor = (ExtendedMonoBehaviour.AlmostEqual(modificadorDeFloat.valor.valor, 0f, 0.01f) ? 0f : modificadorDeFloat.valor.valor);
				if (Application.isEditor)
				{
					SetOffset(m_currentDistances, num, obj.grupo);
				}
			}
			else
			{
				modificadorDeFloat.valor.valor = 0f;
			}
			MusclePropModsSegunRotationOffsets springDamperConfig = GetSpringDamperConfig(obj.grupo);
			ModificadorDeFloat modificadorDeFloat2 = m_springModsPorTarget[obj.target];
			ModificadorDeFloat modificadorDeFloat3 = m_damperModsPorTarget[obj.target];
			if (springDamperConfig.activated)
			{
				Quaternion b = Quaternion.Inverse(obj.parentRotationTValle) * obj.rigidbody.rotation;
				float num2 = Quaternion.Angle(obj.localRotationBeforeMap, b);
				float x2 = Mathf.InverseLerp(0f, springDamperConfig.angleToMaxModChange, num2);
				x2 = x2.InPow(springDamperConfig.angleInPower);
				modificadorDeFloat2.valor.valor = Mathf.Lerp(1f, springDamperConfig.maxSpringMod, x2);
				modificadorDeFloat3.valor.valor = Mathf.Lerp(1f, springDamperConfig.maxDamperMod, x2);
				if (Application.isEditor)
				{
					SetOffset(m_currentAngles, num2, obj.grupo);
				}
			}
			else
			{
				modificadorDeFloat2.valor.valor = 1f;
				modificadorDeFloat3.valor.valor = 1f;
			}
		}

		public void ResetMods()
		{
			ResetPinMods();
			ResetSpringDamperMods();
		}

		public void ResetPinMods()
		{
			m_pinMods.ForEach(delegate(ModificadorDeFloat m)
			{
				m.valor.valor = 0f;
			});
		}

		public void ResetSpringDamperMods()
		{
			m_springMods.ForEach(delegate(ModificadorDeFloat m)
			{
				m.valor.valor = 1f;
			});
			m_damperMods.ForEach(delegate(ModificadorDeFloat m)
			{
				m.valor.valor = 1f;
			});
		}

		public MusclePropModsSegunRotationOffsets GetSpringDamperConfig(Muscle.GroupCompleto grupo)
		{
			return grupo switch
			{
				Muscle.GroupCompleto.Hips => springDamperMods.hips, 
				Muscle.GroupCompleto.Spine => springDamperMods.spine1, 
				Muscle.GroupCompleto.Head => springDamperMods.head, 
				Muscle.GroupCompleto.Arm => springDamperMods.upperarms, 
				Muscle.GroupCompleto.Hand => springDamperMods.hands, 
				Muscle.GroupCompleto.Leg => springDamperMods.thighs, 
				Muscle.GroupCompleto.Foot => springDamperMods.feets, 
				Muscle.GroupCompleto.Neck => springDamperMods.neck, 
				Muscle.GroupCompleto.Chest => springDamperMods.spine2, 
				Muscle.GroupCompleto.ForeArm => springDamperMods.forearms, 
				Muscle.GroupCompleto.Calf => springDamperMods.calfs, 
				Muscle.GroupCompleto.Shoulder => springDamperMods.shoulders, 
				_ => throw new ArgumentOutOfRangeException(grupo.ToString()), 
			};
		}

		public MusclePinChangeSegunDistanceOffsets GetPinConfig(Muscle.GroupCompleto grupo)
		{
			return grupo switch
			{
				Muscle.GroupCompleto.Hips => pinMods.hips, 
				Muscle.GroupCompleto.Spine => pinMods.spine1, 
				Muscle.GroupCompleto.Head => pinMods.head, 
				Muscle.GroupCompleto.Arm => pinMods.upperarms, 
				Muscle.GroupCompleto.Hand => pinMods.hands, 
				Muscle.GroupCompleto.Leg => pinMods.thighs, 
				Muscle.GroupCompleto.Foot => pinMods.feets, 
				Muscle.GroupCompleto.Neck => pinMods.neck, 
				Muscle.GroupCompleto.Chest => pinMods.spine2, 
				Muscle.GroupCompleto.ForeArm => pinMods.forearms, 
				Muscle.GroupCompleto.Calf => pinMods.calfs, 
				Muscle.GroupCompleto.Shoulder => pinMods.shoulders, 
				_ => throw new ArgumentOutOfRangeException(grupo.ToString()), 
			};
		}

		private void SetOffset(CurrentVals<float> target, float valor, Muscle.GroupCompleto grupo)
		{
			switch (grupo)
			{
			case Muscle.GroupCompleto.Hips:
				target.hips = valor;
				break;
			case Muscle.GroupCompleto.Spine:
				target.spine1 = valor;
				break;
			case Muscle.GroupCompleto.Head:
				target.head = valor;
				break;
			case Muscle.GroupCompleto.Arm:
				target.upperarms = valor;
				break;
			case Muscle.GroupCompleto.Hand:
				target.hands = valor;
				break;
			case Muscle.GroupCompleto.Leg:
				target.thighs = valor;
				break;
			case Muscle.GroupCompleto.Foot:
				target.feets = valor;
				break;
			case Muscle.GroupCompleto.Neck:
				target.neck = valor;
				break;
			case Muscle.GroupCompleto.Chest:
				target.spine2 = valor;
				break;
			case Muscle.GroupCompleto.ForeArm:
				target.forearms = valor;
				break;
			case Muscle.GroupCompleto.Calf:
				target.calfs = valor;
				break;
			case Muscle.GroupCompleto.Shoulder:
				target.shoulders = valor;
				break;
			default:
				throw new ArgumentOutOfRangeException(grupo.ToString());
			}
		}

		public void LoadOnFemale(MusclescConfigPinChangeSegunDistanceOffsets PinMods, FemaleAnimController femaleController)
		{
			PinMods.AplicarOnFemale(pinMods, femaleController);
		}

		public void LoadOnFemale(MusclesConfigPropModsSegunRotationOffsets SpringDamperMods, FemaleAnimController femaleController)
		{
			SpringDamperMods.AplicarOnFemale(springDamperMods, femaleController);
		}
	}
}

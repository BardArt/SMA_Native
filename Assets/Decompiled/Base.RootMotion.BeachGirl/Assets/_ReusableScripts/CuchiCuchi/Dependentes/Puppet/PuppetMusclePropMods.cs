using System;
using System.Collections.Generic;
using RootMotion.Dynamics;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Puppet
{
	[RequireComponent(typeof(PuppetMaster))]
	[RequireComponent(typeof(IJustPuppetEvents))]
	public sealed class PuppetMusclePropMods : CustomUpdatedMonobehaviourBase
	{
		[Serializable]
		public class PropModificables
		{
			[Serializable]
			public class Modificables
			{
				[SerializeField]
				private ModificableDeFloat m_mappingWeight = new ModificableDeFloat(1f);

				[SerializeField]
				private ModificableDeFloat m_pinWeight = new ModificableDeFloat(1f);

				[SerializeField]
				private ModificableDeFloat m_muscleWeight = new ModificableDeFloat(1f);

				[SerializeField]
				private ModificableDeFloat m_muscleDamper = new ModificableDeFloat(1f);

				[SerializeField]
				private ModificableDeFloat m_muscleMass = new ModificableDeFloat(1f);

				public ModificableDeFloat mappingWeight => m_mappingWeight;

				public ModificableDeFloat pinWeight => m_pinWeight;

				public ModificableDeFloat muscleWeight => m_muscleWeight;

				public ModificableDeFloat muscleDamper => m_muscleDamper;

				public ModificableDeFloat muscleMass => m_muscleMass;
			}

			[Serializable]
			public class ValoresMinimos
			{
				[SerializeField]
				private ModificableDeFloat m_mappingWeight = new ModificableDeFloat(0f);

				[SerializeField]
				private ModificableDeFloat m_pinWeight = new ModificableDeFloat(0f);

				[SerializeField]
				private ModificableDeFloat m_muscleWeight = new ModificableDeFloat(0f);

				[SerializeField]
				private ModificableDeFloat m_muscleDamper = new ModificableDeFloat(0f);

				[SerializeField]
				private ModificableDeFloat m_muscleMass = new ModificableDeFloat(0f);

				public ModificableDeFloat mappingWeight => m_mappingWeight;

				public ModificableDeFloat pinWeight => m_pinWeight;

				public ModificableDeFloat muscleWeight => m_muscleWeight;

				public ModificableDeFloat muscleDamper => m_muscleDamper;

				public ModificableDeFloat muscleMass => m_muscleMass;
			}

			[Serializable]
			public class ValoresMaximos
			{
				[SerializeField]
				private ModificableDeFloat m_mappingWeight = new ModificableDeFloat(1f);

				[SerializeField]
				private ModificableDeFloat m_pinWeight = new ModificableDeFloat(1f);

				[SerializeField]
				private ModificableDeFloat m_muscleWeight = new ModificableDeFloat(1f);

				[SerializeField]
				private ModificableDeFloat m_muscleDamper = new ModificableDeFloat(1f);

				[SerializeField]
				private ModificableDeFloat m_muscleMass = new ModificableDeFloat(1E+12f);

				public ModificableDeFloat mappingWeight => m_mappingWeight;

				public ModificableDeFloat pinWeight => m_pinWeight;

				public ModificableDeFloat muscleWeight => m_muscleWeight;

				public ModificableDeFloat muscleDamper => m_muscleDamper;

				public ModificableDeFloat muscleMass => m_muscleMass;
			}

			[Serializable]
			public struct Props
			{
				[Range(0f, 1f)]
				public float mappingWeight;

				[Range(0f, 1f)]
				public float pinWeight;

				[Range(0f, 10f)]
				public float muscleWeight;

				[Range(0f, 10f)]
				public float muscleDamper;

				public float muscleMass;

				public void Clamp()
				{
					mappingWeight = Mathf.Clamp(mappingWeight, 0f, 1f);
					pinWeight = Mathf.Clamp(pinWeight, 0f, 1f);
					muscleWeight = Mathf.Clamp(muscleWeight, 0f, 1000f);
					muscleDamper = Mathf.Clamp(muscleDamper, 0f, 1000f);
					muscleMass = Mathf.Clamp(muscleMass, 0f, float.MaxValue);
				}

				public void Save(Muscle muscle)
				{
					mappingWeight = muscle.props.mappingWeight;
					pinWeight = muscle.props.pinWeight;
					muscleWeight = muscle.props.muscleWeight;
					muscleDamper = muscle.props.muscleDamper;
				}

				public void Load(Muscle muscle)
				{
					muscle.props.mappingWeight = mappingWeight;
					muscle.props.pinWeight = pinWeight;
					muscle.props.muscleWeight = muscleWeight;
					muscle.props.muscleDamper = muscleDamper;
				}

				public void SaveMass(Muscle muscle)
				{
					muscleMass = muscle.rigidbody.mass;
				}

				public void LoadMass(Muscle muscle)
				{
					muscle.rigidbody.mass = muscleMass;
				}

				public bool Igual(Muscle muscle)
				{
					if (!ExtendedMonoBehaviour.AlmostEqual(muscle.props.mappingWeight, mappingWeight, 0.0001f))
					{
						return false;
					}
					if (!ExtendedMonoBehaviour.AlmostEqual(muscle.props.pinWeight, pinWeight, 0.0001f))
					{
						return false;
					}
					if (!ExtendedMonoBehaviour.AlmostEqual(muscle.props.muscleWeight, muscleWeight, 0.0001f))
					{
						return false;
					}
					if (!ExtendedMonoBehaviour.AlmostEqual(muscle.props.muscleDamper, muscleDamper, 0.0001f))
					{
						return false;
					}
					return true;
				}
			}

			public string name;

			public Muscle muscle;

			[SerializeField]
			private Modificables m_Modificables = new Modificables();

			[SerializeField]
			private ValoresMinimos m_ValoresMinimos = new ValoresMinimos();

			[SerializeField]
			private ValoresMaximos m_ValoresMaximos = new ValoresMaximos();

			[NonSerialized]
			private bool m_primerUpdate = true;

			private bool m_updating;

			[SerializeField]
			private Props m_puppetValues;

			[SerializeField]
			private Props m_resultValues;

			[SerializeField]
			private Props m_puppetValuesModificados;

			private Func<float> m_timeGetter;

			private float m_lastTime;

			private float m_mappingWeightCurrentVel;

			private float m_pinWeightCurrentVel;

			private float m_muscleWeightCurrentVel;

			private float m_muscleDamperCurrentVel;

			private float m_muscleMassCurrentVel;

			public Modificables modificables => m_Modificables;

			public ValoresMinimos valoresMinimos => m_ValoresMinimos;

			public ValoresMaximos valoresMaximos => m_ValoresMaximos;

			public Props valoresReales => m_puppetValues;

			public bool updating => m_updating;

			public void Init(Muscle muscle, Func<float> timeGetter)
			{
				if (muscle == null)
				{
					throw new ArgumentNullException("muscle", "muscle null reference.");
				}
				this.muscle = muscle;
				name = muscle.name;
				m_timeGetter = timeGetter;
			}

			public void Updating()
			{
				try
				{
					if (m_updating)
					{
						throw new InvalidOperationException();
					}
					m_updating = true;
					if (m_primerUpdate)
					{
						m_primerUpdate = false;
						m_puppetValuesModificados.Save(muscle);
						m_puppetValuesModificados.SaveMass(muscle);
						m_puppetValues.SaveMass(muscle);
					}
					m_puppetValues.Save(muscle);
					m_puppetValues.LoadMass(muscle);
					HacerModificaciones();
					float deltaTime = Time.time - m_lastTime;
					SmoothModificaciones(deltaTime, m_timeGetter());
					m_puppetValuesModificados.Load(muscle);
					m_puppetValuesModificados.LoadMass(muscle);
				}
				finally
				{
					m_lastTime = Time.time;
				}
			}

			private void HacerModificaciones()
			{
				m_resultValues.mappingWeight = m_ValoresMinimos.mappingWeight.MaximoValorIncluyendo(muscle.props.mappingWeight);
				m_resultValues.pinWeight = m_ValoresMinimos.pinWeight.MaximoValorIncluyendo(muscle.props.pinWeight);
				m_resultValues.muscleWeight = m_ValoresMinimos.muscleWeight.MaximoValorIncluyendo(muscle.props.muscleWeight);
				m_resultValues.muscleDamper = m_ValoresMinimos.muscleDamper.MaximoValorIncluyendo(muscle.props.muscleDamper);
				m_resultValues.muscleMass = m_ValoresMinimos.muscleMass.MaximoValorIncluyendo(muscle.rigidbody.mass);
				m_resultValues.mappingWeight = m_Modificables.mappingWeight.ModificarValor(m_resultValues.mappingWeight);
				m_resultValues.pinWeight = m_Modificables.pinWeight.ModificarValor(m_resultValues.pinWeight);
				m_resultValues.muscleWeight = m_Modificables.muscleWeight.ModificarValor(m_resultValues.muscleWeight);
				m_resultValues.muscleDamper = m_Modificables.muscleDamper.ModificarValor(m_resultValues.muscleDamper);
				m_resultValues.muscleMass = m_Modificables.muscleMass.ModificarValor(m_resultValues.muscleMass);
				m_resultValues.mappingWeight = m_ValoresMaximos.mappingWeight.MinimoValorIncluyendo(m_resultValues.mappingWeight);
				m_resultValues.pinWeight = m_ValoresMaximos.pinWeight.MinimoValorIncluyendo(m_resultValues.pinWeight);
				m_resultValues.muscleWeight = m_ValoresMaximos.muscleWeight.MinimoValorIncluyendo(m_resultValues.muscleWeight);
				m_resultValues.muscleDamper = m_ValoresMaximos.muscleDamper.MinimoValorIncluyendo(m_resultValues.muscleDamper);
				m_resultValues.muscleMass = m_ValoresMaximos.muscleMass.MinimoValorIncluyendo(m_resultValues.muscleMass);
			}

			private void SmoothModificaciones(float deltaTime, float timeSmooth)
			{
				float deltaTime2 = ((deltaTime <= 0f) ? Time.deltaTime : deltaTime);
				m_puppetValuesModificados.mappingWeight = Mathf.SmoothDamp(m_puppetValuesModificados.mappingWeight, m_resultValues.mappingWeight, ref m_mappingWeightCurrentVel, timeSmooth, float.PositiveInfinity, deltaTime2);
				m_puppetValuesModificados.pinWeight = Mathf.SmoothDamp(m_puppetValuesModificados.pinWeight, m_resultValues.pinWeight, ref m_pinWeightCurrentVel, timeSmooth, float.PositiveInfinity, deltaTime2);
				m_puppetValuesModificados.muscleWeight = Mathf.SmoothDamp(m_puppetValuesModificados.muscleWeight, m_resultValues.muscleWeight, ref m_muscleWeightCurrentVel, timeSmooth, float.PositiveInfinity, deltaTime2);
				m_puppetValuesModificados.muscleDamper = Mathf.SmoothDamp(m_puppetValuesModificados.muscleDamper, m_resultValues.muscleDamper, ref m_muscleDamperCurrentVel, timeSmooth, float.PositiveInfinity, deltaTime2);
				m_puppetValuesModificados.muscleMass = Mathf.SmoothDamp(m_puppetValuesModificados.muscleMass, m_resultValues.muscleMass, ref m_muscleMassCurrentVel, timeSmooth, float.PositiveInfinity, deltaTime);
				m_puppetValuesModificados.mappingWeight = (MathfExtension.AlmostEqual(m_puppetValuesModificados.mappingWeight, m_resultValues.mappingWeight, 0.001f) ? m_resultValues.mappingWeight : m_puppetValuesModificados.mappingWeight);
				m_puppetValuesModificados.pinWeight = (MathfExtension.AlmostEqual(m_puppetValuesModificados.pinWeight, m_resultValues.pinWeight, 0.001f) ? m_resultValues.pinWeight : m_puppetValuesModificados.pinWeight);
				m_puppetValuesModificados.muscleWeight = (MathfExtension.AlmostEqual(m_puppetValuesModificados.muscleWeight, m_resultValues.muscleWeight, 0.001f) ? m_resultValues.muscleWeight : m_puppetValuesModificados.muscleWeight);
				m_puppetValuesModificados.muscleDamper = (MathfExtension.AlmostEqual(m_puppetValuesModificados.muscleDamper, m_resultValues.muscleDamper, 0.001f) ? m_resultValues.muscleDamper : m_puppetValuesModificados.muscleDamper);
				m_puppetValuesModificados.muscleMass = (MathfExtension.AlmostEqual(m_puppetValuesModificados.muscleMass, m_resultValues.muscleMass, 0.001f) ? m_resultValues.muscleMass : m_puppetValuesModificados.muscleMass);
				m_puppetValuesModificados.mappingWeight = (MathfExtension.AlmostEqual(m_puppetValuesModificados.mappingWeight, 0f, 1E-05f) ? 0f : m_puppetValuesModificados.mappingWeight);
				m_puppetValuesModificados.pinWeight = (MathfExtension.AlmostEqual(m_puppetValuesModificados.pinWeight, 0f, 1E-05f) ? 0f : m_puppetValuesModificados.pinWeight);
				m_puppetValuesModificados.muscleWeight = (MathfExtension.AlmostEqual(m_puppetValuesModificados.muscleWeight, 0f, 1E-05f) ? 0f : m_puppetValuesModificados.muscleWeight);
				m_puppetValuesModificados.muscleDamper = (MathfExtension.AlmostEqual(m_puppetValuesModificados.muscleDamper, 0f, 1E-05f) ? 0f : m_puppetValuesModificados.muscleDamper);
			}

			public void Updated()
			{
				if (!m_updating)
				{
					throw new InvalidOperationException();
				}
				m_updating = false;
				if (Application.isEditor && !m_puppetValuesModificados.Igual(muscle))
				{
					Debug.LogWarning("props de musculo " + muscle.name + ", fueron cambiadas mientras se esta actualizando, esto puede causar problemas", muscle.rigidbody);
				}
				m_puppetValues.Load(muscle);
			}
		}

		[SerializeField]
		private float m_smoothTime = 1f;

		private PuppetMaster m_PuppetMaster;

		private IJustPuppetEvents m_puppetUpdaterEvents;

		private Animator m_anim;

		[SerializeField]
		private List<PropModificables> m_modificables = new List<PropModificables>();

		private Dictionary<Transform, PropModificables> m_modificablesDeBone = new Dictionary<Transform, PropModificables>();

		[NonSerialized]
		private bool m_initiated;

		public IReadOnlyList<PropModificables> propModificables => m_modificables;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			Init();
		}

		private void Init()
		{
			if (!m_initiated && Application.isPlaying)
			{
				m_initiated = true;
				m_PuppetMaster = GetComponent<PuppetMaster>();
				m_puppetUpdaterEvents = GetComponent<IJustPuppetEvents>();
				ICharacter componentInParent = GetComponentInParent<ICharacter>();
				m_anim = componentInParent.bodyAnimator;
				OnPostInitiatePuppet();
			}
		}

		public PropModificables Obtener(Muscle muscle)
		{
			if (!m_initiated)
			{
				Init();
			}
			return m_modificablesDeBone[muscle.target];
		}

		public PropModificables Obtener(HumanBodyBones humanBodyBones)
		{
			if (!m_initiated)
			{
				Init();
			}
			return ObtenerDeBone(m_anim.GetBoneTransform(humanBodyBones));
		}

		public PropModificables ObtenerDeBone(Transform bone)
		{
			if (!m_initiated)
			{
				Init();
			}
			if (!m_modificablesDeBone.TryGetValue(bone, out var value))
			{
				return null;
			}
			return value;
		}

		private void OnPostInitiatePuppet()
		{
			Func<float> timeGetter = () => m_smoothTime;
			Muscle[] muscles = m_PuppetMaster.muscles;
			foreach (Muscle muscle in muscles)
			{
				PropModificables propModificables = new PropModificables();
				propModificables.Init(muscle, timeGetter);
				m_modificablesDeBone.Add(muscle.target, propModificables);
				m_modificables.Add(propModificables);
			}
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			if (m_puppetUpdaterEvents != null)
			{
				m_puppetUpdaterEvents.justFixedUpdating += OnJustUpdating;
				m_puppetUpdaterEvents.justFixedUpdated += OnJustUpdated;
				m_puppetUpdaterEvents.justUpdating += OnJustUpdating;
				m_puppetUpdaterEvents.justUpdated += OnJustUpdated;
				m_puppetUpdaterEvents.justLateUpdating += OnJustUpdating;
				m_puppetUpdaterEvents.justLateUpdated += OnJustUpdated;
			}
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			if (m_puppetUpdaterEvents != null)
			{
				m_puppetUpdaterEvents.justFixedUpdating -= OnJustUpdating;
				m_puppetUpdaterEvents.justFixedUpdated -= OnJustUpdated;
				m_puppetUpdaterEvents.justUpdating -= OnJustUpdating;
				m_puppetUpdaterEvents.justUpdated -= OnJustUpdated;
				m_puppetUpdaterEvents.justLateUpdating -= OnJustUpdating;
				m_puppetUpdaterEvents.justLateUpdated -= OnJustUpdated;
			}
		}

		private void OnJustUpdating(PuppetMasterUpdater arg1, PuppetMaster arg2)
		{
			for (int i = 0; i < m_modificables.Count; i++)
			{
				m_modificables[i].Updating();
			}
		}

		private void OnJustUpdated(PuppetMasterUpdater arg1, PuppetMaster arg2)
		{
			for (int i = 0; i < m_modificables.Count; i++)
			{
				m_modificables[i].Updated();
			}
		}
	}
}

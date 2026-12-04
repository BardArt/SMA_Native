using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Puppet;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk.Interacciones
{
	public abstract class InteraccionObjectReducirMappingDeMusculos : InteraccionObjectComienzaTerminaCallBacks
	{
		[Serializable]
		public class MappingConfig
		{
			public bool aplicar;

			[Range(0f, 1f)]
			public float onStartMappingMod;
		}

		[Serializable]
		public class PinMinValueConfig
		{
			public bool aplicar;

			[Range(0f, 1f)]
			public float onStartMinValue = 1f;
		}

		[Serializable]
		public class MuscleWeightMinValueConfig
		{
			public bool aplicar;

			[Range(0f, 1f)]
			public float onStartMinValue = 1f;
		}

		[Serializable]
		public class MuscleDamperMinValueConfig
		{
			public bool aplicar;

			[Range(0f, 1f)]
			public float onStartMinValue = 1f;
		}

		[Serializable]
		public class MuscleDamperMaxValueConfig
		{
			public bool aplicar;

			[Range(0f, 1f)]
			public float onStartMaxValue = 1f;
		}

		[Header("Mapping")]
		public MappingConfig mappingConfig = new MappingConfig();

		[Header("Pin")]
		public PinMinValueConfig pinMinValueConfig = new PinMinValueConfig();

		[Header("Spring")]
		public MuscleWeightMinValueConfig muscleWeightMinValueConfig = new MuscleWeightMinValueConfig();

		[Header("Damper")]
		public MuscleDamperMinValueConfig muscleDamperMinValueConfig = new MuscleDamperMinValueConfig();

		public MuscleDamperMaxValueConfig muscleDamperMaxValueConfig = new MuscleDamperMaxValueConfig();

		private PuppetMusclePropMods m_Modificables;

		private List<ModificadorDeFloat> m_modificadorDeMapping = new List<ModificadorDeFloat>();

		private List<ModificadorDeFloat> m_modificadorDePinMinValue = new List<ModificadorDeFloat>();

		private List<ModificadorDeFloat> m_modificadorDeMuscleDamperMinValue = new List<ModificadorDeFloat>();

		private List<ModificadorDeFloat> m_modificadorMuscleDamperMinValue = new List<ModificadorDeFloat>();

		private List<ModificadorDeFloat> m_modificadorMuscleDamperMaxValue = new List<ModificadorDeFloat>();

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			Clear();
		}

		protected abstract IReadOnlyList<Transform> ObtenerBonesToUnMap();

		protected void Clear()
		{
			if (m_modificadorDeMapping.Count > 0)
			{
				for (int i = 0; i < m_modificadorDeMapping.Count; i++)
				{
					m_modificadorDeMapping[i].TryRemoverDeOwner();
				}
			}
			if (m_modificadorDePinMinValue.Count > 0)
			{
				for (int j = 0; j < m_modificadorDePinMinValue.Count; j++)
				{
					m_modificadorDePinMinValue[j].TryRemoverDeOwner();
				}
			}
			if (m_modificadorDeMuscleDamperMinValue.Count > 0)
			{
				for (int k = 0; k < m_modificadorDeMuscleDamperMinValue.Count; k++)
				{
					m_modificadorDeMuscleDamperMinValue[k].TryRemoverDeOwner();
				}
			}
			if (m_modificadorMuscleDamperMinValue.Count > 0)
			{
				for (int l = 0; l < m_modificadorMuscleDamperMinValue.Count; l++)
				{
					m_modificadorMuscleDamperMinValue[l].TryRemoverDeOwner();
				}
			}
			if (m_modificadorMuscleDamperMaxValue.Count > 0)
			{
				for (int m = 0; m < m_modificadorMuscleDamperMaxValue.Count; m++)
				{
					m_modificadorMuscleDamperMaxValue[m].TryRemoverDeOwner();
				}
			}
			m_modificadorDeMapping.Clear();
			m_modificadorDePinMinValue.Clear();
			m_modificadorDeMuscleDamperMinValue.Clear();
			m_modificadorMuscleDamperMinValue.Clear();
			m_modificadorMuscleDamperMaxValue.Clear();
			m_Modificables = null;
		}

		protected override void OnComienza()
		{
			Clear();
			if (!base.isActiveAndEnabled)
			{
				return;
			}
			ICharacter character = m_InteractionObject?.GetComponentInParent<Interaccion>()?.owner?.character;
			if (character == null)
			{
				throw new ArgumentNullException("@character", "@character null reference.");
			}
			m_Modificables = character.GetComponentInChildren<PuppetMusclePropMods>();
			IReadOnlyList<Transform> readOnlyList = ObtenerBonesToUnMap();
			if (readOnlyList == null || readOnlyList.Count == 0)
			{
				Debug.LogWarning("Ningun Bone De musculo para cambiar mapping", this);
			}
			if (m_Modificables != null)
			{
				for (int i = 0; i < readOnlyList.Count; i++)
				{
					Transform transform = readOnlyList[i];
					if (transform == null)
					{
						continue;
					}
					PuppetMusclePropMods.PropModificables propModificables = m_Modificables.ObtenerDeBone(transform);
					if (propModificables != null)
					{
						if (mappingConfig.aplicar)
						{
							ModificadorDeFloat item = propModificables.modificables.mappingWeight.ObtenerModificadorNotNull(this);
							m_modificadorDeMapping.Add(item);
						}
						if (pinMinValueConfig.aplicar)
						{
							ModificadorDeFloat item2 = propModificables.valoresMinimos.pinWeight.ObtenerModificadorNotNull(this);
							m_modificadorDePinMinValue.Add(item2);
						}
						if (muscleWeightMinValueConfig.aplicar)
						{
							ModificadorDeFloat item3 = propModificables.valoresMinimos.muscleWeight.ObtenerModificadorNotNull(this);
							m_modificadorDeMuscleDamperMinValue.Add(item3);
						}
						if (muscleDamperMinValueConfig.aplicar)
						{
							ModificadorDeFloat item4 = propModificables.valoresMinimos.muscleDamper.ObtenerModificadorNotNull(this);
							m_modificadorMuscleDamperMinValue.Add(item4);
						}
						if (muscleDamperMaxValueConfig.aplicar)
						{
							ModificadorDeFloat item5 = propModificables.valoresMaximos.muscleDamper.ObtenerModificadorNotNull(this);
							m_modificadorMuscleDamperMaxValue.Add(item5);
						}
					}
				}
			}
			for (int j = 0; j < m_modificadorDeMapping.Count; j++)
			{
				m_modificadorDeMapping[j].valor = new ModificadorDeFloatBase.Data
				{
					valor = mappingConfig.onStartMappingMod
				};
			}
			for (int k = 0; k < m_modificadorDePinMinValue.Count; k++)
			{
				m_modificadorDePinMinValue[k].valor = new ModificadorDeFloatBase.Data
				{
					valor = pinMinValueConfig.onStartMinValue
				};
			}
			for (int l = 0; l < m_modificadorDeMuscleDamperMinValue.Count; l++)
			{
				m_modificadorDeMuscleDamperMinValue[l].valor = new ModificadorDeFloatBase.Data
				{
					valor = muscleWeightMinValueConfig.onStartMinValue
				};
			}
			for (int m = 0; m < m_modificadorMuscleDamperMinValue.Count; m++)
			{
				m_modificadorMuscleDamperMinValue[m].valor = new ModificadorDeFloatBase.Data
				{
					valor = muscleDamperMinValueConfig.onStartMinValue
				};
			}
			for (int n = 0; n < m_modificadorMuscleDamperMaxValue.Count; n++)
			{
				m_modificadorMuscleDamperMaxValue[n].valor = new ModificadorDeFloatBase.Data
				{
					valor = muscleDamperMaxValueConfig.onStartMaxValue
				};
			}
		}

		protected override void OnTermina()
		{
			Clear();
		}
	}
}

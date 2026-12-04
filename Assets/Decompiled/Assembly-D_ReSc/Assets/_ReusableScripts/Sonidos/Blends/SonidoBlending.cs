using System;
using System.Collections.Generic;
using Assets._ReusableScripts.Globales.Updater;
using InterfaceFields;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

namespace Assets._ReusableScripts.Sonidos.Blends
{
	public abstract class SonidoBlending<TSonido> : CustomUpdatedMonobehaviourBase, ISonidoBlending, ISonido where TSonido : class, ISonido
	{
		[NonSerialized]
		public bool useBurstToSetWeights;

		[Range(0f, 1f)]
		public float weight = 1f;

		[Range(0f, 1f)]
		public float blendWeight;

		public bool invertido;

		public bool startFormRandomTime;

		public float fadeInSpeed = float.MaxValue;

		public float fadeOutSpeed = float.MaxValue;

		public float volumen = 1f;

		public float pitch = 1f;

		public Vector3 virtualWorldPosition;

		[ConstraintType(typeof(ISonido), true)]
		[SerializeField]
		private List<UnityEngine.Object> m_toLoadBends = new List<UnityEngine.Object>();

		public abstract GlobalUpdater.UpdateType? updateEvent { get; }

		public abstract bool soloUnSonido { get; }

		public sealed override int updateEvent1Index
		{
			get
			{
				if (!updateEvent.HasValue)
				{
					return -1;
				}
				return (int)updateEvent.Value;
			}
		}

		public List<TSonido> blends { get; private set; } = new List<TSonido>();

		float ISonido.weight
		{
			get
			{
				return weight;
			}
			set
			{
				weight = value;
			}
		}

		bool ISonido.invertido
		{
			get
			{
				return invertido;
			}
			set
			{
				invertido = value;
			}
		}

		bool ISonido.startFormRandomTime
		{
			get
			{
				return startFormRandomTime;
			}
			set
			{
				startFormRandomTime = value;
			}
		}

		float ISonido.fadeInSpeed
		{
			get
			{
				return fadeInSpeed;
			}
			set
			{
				fadeInSpeed = value;
			}
		}

		float ISonido.fadeOutSpeed
		{
			get
			{
				return fadeOutSpeed;
			}
			set
			{
				fadeOutSpeed = value;
			}
		}

		float ISonido.volumen
		{
			get
			{
				return volumen;
			}
			set
			{
				volumen = value;
			}
		}

		float ISonido.pitch
		{
			get
			{
				return pitch;
			}
			set
			{
				pitch = value;
			}
		}

		Vector3 ISonido.position
		{
			get
			{
				return virtualWorldPosition;
			}
			set
			{
				virtualWorldPosition = value;
			}
		}

		float ISonidoBlending.blendWeight
		{
			get
			{
				return blendWeight;
			}
			set
			{
				blendWeight = value;
			}
		}

		bool ISonido.autoActualizandose => updateEvent1Index > -1;

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			UpdateSonidosToBend();
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			if (!base.isStared)
			{
				return;
			}
			UpdateSonidosToBend();
			for (int i = 0; i < blends.Count; i++)
			{
				TSonido val = blends[i];
				if (val != null)
				{
					val.enabled = false;
				}
			}
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			Actualizar();
			for (int i = 0; i < blends.Count; i++)
			{
				TSonido val = blends[i];
				if (val != null)
				{
					val.enabled = false;
				}
			}
		}

		public void AddSonidosToBend(TSonido sonido)
		{
			UnityEngine.Object obj = sonido as UnityEngine.Object;
			if (obj != null)
			{
				m_toLoadBends.Add(obj);
			}
		}

		public void UpdateSonidosToBend()
		{
			blends.Clear();
			for (int i = 0; i < m_toLoadBends.Count; i++)
			{
				if (m_toLoadBends[i] is TSonido item)
				{
					blends.Add(item);
				}
			}
		}

		public override void OnUpdateEvent1()
		{
			Actualizar();
		}

		protected void SetConfigToSlaves(float volMod, float pitchMod)
		{
			for (int num = blends.Count - 1; num >= 0; num--)
			{
				TSonido val = blends[num];
				if (val == null)
				{
					blends.RemoveAt(num);
				}
				else
				{
					val.startFormRandomTime = startFormRandomTime;
					val.fadeInSpeed = fadeInSpeed;
					val.fadeOutSpeed = fadeOutSpeed;
					val.volumen = volumen * volMod;
					val.pitch = pitch * pitchMod;
					val.position = virtualWorldPosition;
					val.invertido = invertido;
					OnSettedConfigToSlave(val);
				}
			}
		}

		protected virtual void OnSettedConfigToSlave(TSonido slave)
		{
		}

		protected void SetWeightsToSlaves()
		{
			if (useBurstToSetWeights)
			{
				SetWeightsToSlavesBurst();
			}
			else
			{
				SetWeightsToSlavesNormal();
			}
		}

		private void SetWeightsToSlavesBurst()
		{
			NativeArray<float> weightResult = new NativeArray<float>(blends.Count, Allocator.TempJob);
			SonidoBlendingSetWeightsToSlavesJob jobData = new SonidoBlendingSetWeightsToSlavesJob
			{
				blendWeight = blendWeight,
				slotsCount = blends.Count,
				soloUnSonido = soloUnSonido,
				weightResult = weightResult
			};
			try
			{
				jobData.Run();
				for (int i = 0; i < blends.Count; i++)
				{
					TSonido val = blends[i];
					float num = (val.weight = weightResult[i]);
					if (num == 0f)
					{
						OnSlaveWeightedZero(val);
						continue;
					}
					if (num > 0f)
					{
						OnSlaveWeightedMayorAZero(val);
						continue;
					}
					throw new NotSupportedException();
				}
			}
			finally
			{
				weightResult.Dispose();
			}
		}

		private void SetWeightsToSlavesNormal()
		{
			SonidoBlendingCalcules.GetIndexYWeight(blendWeight, blends.Count, out var indexA, out var indexB, out var weightA, out var weightB);
			for (int i = 0; i < blends.Count; i++)
			{
				TSonido val = blends[i];
				if (!soloUnSonido)
				{
					if (i != indexA && i != indexB)
					{
						val.weight = 0f;
						OnSlaveWeightedZero(val);
					}
					else if (i == indexA)
					{
						val.weight = weightA;
						OnSlaveWeightedMayorAZero(val);
					}
					else if (i == indexB)
					{
						val.weight = weightB;
						OnSlaveWeightedMayorAZero(val);
					}
				}
				else
				{
					int num = ((weightA >= weightB) ? indexA : indexB);
					int num2 = 1;
					if (i != num)
					{
						val.weight = 0f;
						OnSlaveWeightedZero(val);
					}
					else
					{
						val.weight = num2;
						OnSlaveWeightedMayorAZero(val);
					}
				}
			}
		}

		protected virtual void OnSlaveWeightedZero(TSonido slave)
		{
		}

		protected virtual void OnSlaveWeightedMayorAZero(TSonido slave)
		{
		}

		protected void ActualizarSlaves(bool force)
		{
			for (int i = 0; i < blends.Count; i++)
			{
				TSonido val = blends[i];
				if (val != null && (!val.autoActualizandose || force))
				{
					blends[i]?.Actualizar();
				}
			}
		}

		public abstract void Actualizar(float volMod = 1f, float pitchMod = 1f);

		bool ISonido.enabled
		{
			get
			{
				return base.enabled;
			}

			set
			{
				base.enabled = value;
			}
		}

	}
}

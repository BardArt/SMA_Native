using System;
using System.Collections.Generic;
using Assets.TValle.Tools.Runtime.Characters.Atts.Emotions;
using Assets._ReusableScripts;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.BuffAndDebuff;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Scenas.BuffAndDebuff.Clases;
using Assets._ReusableScripts.CuchiCuchi.Skins;
using UnityEngine;

namespace Assets.TValle.Pro.Entrevista.Runtime.Penes.BuffAndDebuff
{
	public class JeringaBuffCaster : AplicableBehaviour
	{
		public delegate void UpdateArgumentDataHandler<TArg, TExtraData>(TArg argument, TExtraData extradata, bool justInstantiated, float aplicatingWeight) where TArg : ArgumentoDeEfecto;

		public delegate void UpdateBuffConfigHandler<TBuff, TExtraData>(TBuff buff, TExtraData extradata, bool justInstantiated, float aplicatingWeight) where TBuff : BuffEvento;

		[Serializable]
		public class BuffDataForAlteratorFemAppa : BuffData<DisplayableBuff, BuffOnAlteratorValueChangeArg, BuffDataForAlteratorFemAppa.ExtraData>
		{
			[Serializable]
			public struct ExtraData
			{
				public int index;

				public float value;
			}

			public string alteradorID;

			public BuffDataForAlteratorFemAppa(string AlteradorID, int Index, float Value, BuffMap.Duracion duracion = null, params string[] extraIDs)
			{
				buffID = "Tvalle.Buff.AlteratorFemAppaValueChange";
				alteradorID = AlteradorID;
				string idA = AlteradorID + ((Index >= 0) ? $"[{Index}]" : string.Empty);
				string idB = BuffMap.GenerateIdSegundaria(extraIDs);
				idSegundaria = BuffMap.GenerateIdSegundaria(idA, idB);
				argumentUpdater = DefaultUpdateArgumentDatar;
				extraData = new ExtraData
				{
					index = Index,
					value = Value
				};
				if (duracion == null)
				{
					duracion = new BuffMap.Duracion
					{
						infinite = true
					};
				}
				duracionOverride = duracion;
			}

			private void DefaultUpdateArgumentDatar(BuffOnAlteratorValueChangeArg argument, ExtraData extradata, bool justInstantiated, float aplicatingWeight)
			{
				if (!justInstantiated)
				{
					if (argument.alteradorID != alteradorID)
					{
						Debug.LogError("argumento tien un id diferente, save game puede estar corrupto");
					}
					if (argument.index != extraData.index)
					{
						Debug.LogError("argumento tien un index diferente, save game puede estar corrupto");
					}
				}
				else
				{
					argument.value = 0f;
				}
				argument.alteradorID = alteradorID;
				argument.value += m_aplicatingWeight * extraData.value;
				argument.index = extraData.index;
			}
		}

		[Serializable]
		public class BuffDataForEmotionAdd : BuffData<DisplayableBuff, BuffOnEmocionAddArg, BuffDataForEmotionAdd.ExtraData>
		{
			[Serializable]
			public struct ExtraData
			{
				public Emotion emo;

				public float add;
			}

			public BuffDataForEmotionAdd(Emotion emo, float add, BuffMap.Duracion duracion = null, params string[] extraIDs)
			{
				buffID = "Tvalle.Buff.EmotionAdd";
				string idB = BuffMap.GenerateIdSegundaria(extraIDs);
				idSegundaria = BuffMap.GenerateIdSegundaria(emo.ToString(), idB);
				argumentUpdater = DefaultUpdateArgumentDatar;
				extraData = new ExtraData
				{
					emo = emo,
					add = add
				};
				if (duracion == null)
				{
					duracion = new BuffMap.Duracion
					{
						infinite = true
					};
				}
				duracionOverride = duracion;
			}

			private void DefaultUpdateArgumentDatar(BuffOnEmocionAddArg argument, ExtraData extradata, bool justInstantiated, float aplicatingWeight)
			{
				if (!justInstantiated)
				{
					if (argument.emo != extraData.emo)
					{
						Debug.LogError("argumento tien un id diferente, save game puede estar corrupto");
					}
				}
				else
				{
					argument.add = 0f;
				}
				argument.emo = extraData.emo;
				argument.add += m_aplicatingWeight * extraData.add;
			}
		}

		[Serializable]
		public class BuffDataForEmotionGain : BuffData<DisplayableBuff, BuffOnEmocionGainArg, BuffDataForEmotionGain.ExtraData>
		{
			[Serializable]
			public struct ExtraData
			{
				public Emotion emo;

				public float gainMod;
			}

			public BuffDataForEmotionGain(Emotion emo, float gainMod, BuffMap.Duracion duracion = null, params string[] extraIDs)
			{
				buffID = "Tvalle.Buff.EmotionGainMod";
				string idB = BuffMap.GenerateIdSegundaria(extraIDs);
				idSegundaria = BuffMap.GenerateIdSegundaria(emo.ToString(), idB);
				argumentUpdater = DefaultUpdateArgumentDatar;
				extraData = new ExtraData
				{
					emo = emo,
					gainMod = gainMod
				};
				if (duracion == null)
				{
					duracion = new BuffMap.Duracion
					{
						infinite = true
					};
				}
				duracionOverride = duracion;
			}

			private void DefaultUpdateArgumentDatar(BuffOnEmocionGainArg argument, ExtraData extradata, bool justInstantiated, float aplicatingWeight)
			{
				if (!justInstantiated)
				{
					if (argument.emo != extraData.emo)
					{
						Debug.LogError("argumento tien un id diferente, save game puede estar corrupto");
					}
				}
				else
				{
					argument.gainMod = 1f;
				}
				argument.emo = extraData.emo;
				argument.gainMod *= m_aplicatingWeight * extraData.gainMod;
			}
		}

		[Serializable]
		public class BuffData<TBuff, TArg, TExtraData> : BuffDataBase where TBuff : BuffEvento, new() where TArg : ArgumentoDeEfecto
		{
			[SerializeReference]
			protected TBuff m_buff;

			public TExtraData extraData;

			public UpdateArgumentDataHandler<TArg, TExtraData> argumentUpdater;

			public UpdateBuffConfigHandler<TBuff, TExtraData> buffUpdater;

			public string nombresPorID;

			public TBuff buff => m_buff;

			protected BuffData()
			{
				buffUpdater = DefaultUpdateBuffConfig;
			}

			protected override void OnApply(BuffDeCharacter buffDeCharacter, UnityEngine.Object context)
			{
				m_buff = BuffAndDebuffGeneratorHelper.AddOrUpdateBuff(buffDeCharacter, buffID, context, (argumentUpdater == null) ? null : new BuffAndDebuffGeneratorHelper.UpdateArgumentDataHandler<TArg>(UpdateArgumentData), (buffUpdater == null) ? null : new BuffAndDebuffGeneratorHelper.UpdateBuffConfigHandler<TBuff>(UpdateBuffConfig), idSegundaria, duracionOverride);
			}

			protected virtual void UpdateArgumentData(TArg argument, bool justInstantiated)
			{
				argumentUpdater?.Invoke(argument, extraData, justInstantiated, m_aplicatingWeight);
			}

			protected virtual void UpdateBuffConfig(TBuff buff, bool justInstantiated)
			{
				buffUpdater?.Invoke(buff, extraData, justInstantiated, m_aplicatingWeight);
			}

			protected override void OnRemove(BuffDeCharacter buffDeCharacter, UnityEngine.Object context)
			{
				BuffAndDebuffGeneratorHelper.RemoveBuffImmediately(buffDeCharacter, buffID, context, idSegundaria);
			}

			private void DefaultUpdateBuffConfig(TBuff buff, TExtraData extradata, bool justInstantiated, float aplicatingWeight)
			{
				if (buff is DisplayableBuff)
				{
					DisplayableBuff displayableBuff = buff as DisplayableBuff;
					displayableBuff.nombresPorID = nombresPorID;
					if (!justInstantiated)
					{
						displayableBuff.ShowBuffAppliedMsg();
						displayableBuff.showSmallMsgOnApplied = false;
					}
					else
					{
						displayableBuff.showSmallMsgOnApplied = true;
					}
				}
			}
		}

		[Serializable]
		public abstract class BuffDataBase
		{
			public string buffID;

			public string idSegundaria;

			[SerializeReference]
			public BuffMap.Duracion duracionOverride;

			[SerializeField]
			protected float m_aplicatingWeight;

			public bool isValid => !string.IsNullOrEmpty(buffID);

			public void Apply(BuffDeCharacter buffDeCharacter, float aplicatingWeight, UnityEngine.Object context)
			{
				m_aplicatingWeight = Mathf.Clamp01(aplicatingWeight);
				OnApply(buffDeCharacter, context);
			}

			public void Remove(BuffDeCharacter buffDeCharacter, float aplicatingWeight, UnityEngine.Object context)
			{
				m_aplicatingWeight = Mathf.Clamp01(aplicatingWeight);
				OnRemove(buffDeCharacter, context);
			}

			protected abstract void OnApply(BuffDeCharacter buffDeCharacter, UnityEngine.Object context);

			protected abstract void OnRemove(BuffDeCharacter buffDeCharacter, UnityEngine.Object context);
		}

		private Jeringa m_jeringa;

		[SerializeReference]
		private List<BuffDataBase> m_data = new List<BuffDataBase>();

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_jeringa = GetComponent<Jeringa>();
			if (m_jeringa == null)
			{
				throw new ArgumentNullException("m_jeringa", "m_jeringa null reference.");
			}
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			m_jeringa.OnAplicating += M_jeringa_OnAplicating;
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			m_jeringa.OnAplicating -= M_jeringa_OnAplicating;
		}

		public void AddBuff(BuffDataBase data)
		{
			if (data.isValid)
			{
				m_data.Add(data);
			}
		}

		private void M_jeringa_OnAplicating(float aplicatingWeight, HitSkinBasica lastTarget)
		{
			if (lastTarget == null)
			{
				return;
			}
			BuffDeCharacter componentEnRoot = lastTarget.GetComponentEnRoot<BuffDeCharacter>();
			if (!(componentEnRoot == null))
			{
				for (int i = 0; i < m_data.Count; i++)
				{
					m_data[i].Apply(componentEnRoot, aplicatingWeight, this);
				}
			}
		}
	}
}

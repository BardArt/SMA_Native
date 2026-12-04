using System;
using System.Collections.Generic;
using Assets.TValle.Tools.Runtime.Characters.Atts.Emotions;
using Assets.TValle.Tools.Runtime.Characters.Intections;
using Assets._ReusableScripts.CuchiCuchi.Chars.Memorias;
using Assets._ReusableScripts.Memorias.JsonMemorias.Clases;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Characters.Memorias
{
	[MemoriaRelatedBehaviour]
	public class MemoriaDeIntereaccionesDeCharacter : MemoriaDeCharacterBase
	{
		public enum TipoDeRegistro
		{
			allTime,
			past,
			session
		}

		public enum DireccionDeRegistro
		{
			recibido,
			dado
		}

		[Serializable]
		public class MemoriaDiccsOtherCharacter
		{
			public Dictionary<Guid, MemoriaDiccs> interacciones = new Dictionary<Guid, MemoriaDiccs>();

			public void AddOrChange(ref Interaction registro, ref Guid otherID)
			{
				if (!interacciones.TryGetValue(otherID, out var value))
				{
					value = new MemoriaDiccs();
					interacciones.Add(otherID, value);
				}
				value.Add(ref registro, clearFrom: false, clearTo: false);
			}
		}

		[Serializable]
		public class MemoriaDiccs
		{
			public Dictionary<(TriggeringBodyPart, SensitiveBodyPart, InterationReceivedType, Emotion, bool), InteractionBox> past = new Dictionary<(TriggeringBodyPart, SensitiveBodyPart, InterationReceivedType, Emotion, bool), InteractionBox>();

			public Dictionary<(TriggeringBodyPart, SensitiveBodyPart, InterationReceivedType, Emotion, bool), InteractionBox> allTime = new Dictionary<(TriggeringBodyPart, SensitiveBodyPart, InterationReceivedType, Emotion, bool), InteractionBox>();

			public Dictionary<(TriggeringBodyPart, SensitiveBodyPart, InterationReceivedType, Emotion, bool), InteractionBox> session = new Dictionary<(TriggeringBodyPart, SensitiveBodyPart, InterationReceivedType, Emotion, bool), InteractionBox>();

			public void Add(ref Interaction registro, bool clearFrom, bool clearTo)
			{
				(TriggeringBodyPart, SensitiveBodyPart, InterationReceivedType, Emotion, bool) key = registro.GetKey();
				if (!session.TryGetValue(key, out var value))
				{
					value = new InteractionBox();
					session.Add(key, value);
				}
				value.interaction = registro;
				if (clearFrom)
				{
					value.interaction.fromID = string.Empty;
				}
				if (clearTo)
				{
					value.interaction.toID = string.Empty;
				}
				past.TryGetValue(key, out var value2);
				if (!allTime.TryGetValue(key, out var value3))
				{
					value3 = new InteractionBox();
					allTime.Add(key, value3);
				}
				if (value2 != null)
				{
					Interaction mutable = value2.interaction;
					Interaction.AddFromDifferentRecordings(ref mutable, ref registro);
					value3.interaction = mutable;
				}
				else
				{
					value3.interaction = registro;
				}
				if (clearFrom)
				{
					value3.interaction.fromID = string.Empty;
				}
				if (clearTo)
				{
					value3.interaction.toID = string.Empty;
				}
			}
		}

		[Serializable]
		public class InteractionBox
		{
			public Interaction interaction;
		}

		[Serializable]
		public struct Key
		{
			public TriggeringBodyPart fr;

			public SensitiveBodyPart to;

			public InterationReceivedType tp;

			public Emotion emo;

			public bool mV;

			public static Key SetKey(TriggeringBodyPart fromPart, SensitiveBodyPart toPart, InterationReceivedType interationReceivedType, Emotion emotion, bool triggerMaxValue)
			{
				return new Key
				{
					fr = fromPart,
					to = toPart,
					tp = interationReceivedType,
					emo = emotion,
					mV = triggerMaxValue
				};
			}

			public static Key SetKey(ref (TriggeringBodyPart, SensitiveBodyPart, InterationReceivedType, Emotion, bool) key)
			{
				return new Key
				{
					fr = key.Item1,
					to = key.Item2,
					tp = key.Item3,
					emo = key.Item4,
					mV = key.Item5
				};
			}

			public (TriggeringBodyPart, SensitiveBodyPart, InterationReceivedType, Emotion, bool) GetKey()
			{
				return (fr, to, tp, emo, mV);
			}
		}

		private const string DataKey = "Interactions";

		private const string RecibidasDataKey = "Taken";

		private const string DadasDataKey = "Given";

		private ReportadorInteraccionesEnScenaAMemoria m_ReportadorInteraccionesEnScenaAMemoria;

		private MemoriaDiccsOtherCharacter m_RecibidoDesdeCharacter = new MemoriaDiccsOtherCharacter();

		private MemoriaDiccsOtherCharacter m_DadoHaciaCharacter = new MemoriaDiccsOtherCharacter();

		private MemoriaDiccs m_Recibidas = new MemoriaDiccs();

		private MemoriaDiccs m_Dadas = new MemoriaDiccs();

		private Character m_ownCharacter;

		public override bool permanente => true;

		public override string selfMemKeyName => "Interactions";

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_ownCharacter = this.GetComponentEnRoot<Character>();
			if (m_ownCharacter == null)
			{
				throw new ArgumentNullException("m_ownCharacter", "m_ownCharacter null reference.");
			}
			m_ReportadorInteraccionesEnScenaAMemoria = this.GetComponentEnRoot<ReportadorInteraccionesEnScenaAMemoria>();
			if (m_ReportadorInteraccionesEnScenaAMemoria == null)
			{
				throw new ArgumentNullException("m_ReportadorInteraccionesEnScenaAMemoria", "m_ReportadorInteraccionesEnScenaAMemoria null reference.");
			}
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			if (m_ReportadorInteraccionesEnScenaAMemoria != null)
			{
				m_ReportadorInteraccionesEnScenaAMemoria.onRegistroDadoChanged += M_ReportadorInteraccionesEnScenaAMemoria_onRegistroDadoChanged;
				m_ReportadorInteraccionesEnScenaAMemoria.onRegistroRecibidoChanged += M_ReportadorInteraccionesEnScenaAMemoria_onRegistroRecibidoChanged;
			}
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			if (m_ReportadorInteraccionesEnScenaAMemoria != null)
			{
				m_ReportadorInteraccionesEnScenaAMemoria.onRegistroDadoChanged -= M_ReportadorInteraccionesEnScenaAMemoria_onRegistroDadoChanged;
				m_ReportadorInteraccionesEnScenaAMemoria.onRegistroRecibidoChanged -= M_ReportadorInteraccionesEnScenaAMemoria_onRegistroRecibidoChanged;
			}
		}

		private void M_ReportadorInteraccionesEnScenaAMemoria_onRegistroRecibidoChanged(ref Interaction registro)
		{
			if (m_ownCharacter.ID_UnicoString != registro.toID)
			{
				Debug.LogError("registro no pertenece a este character", m_ownCharacter);
				return;
			}
			if (Guid.TryParse(registro.fromID, out var result))
			{
				m_RecibidoDesdeCharacter.AddOrChange(ref registro, ref result);
			}
			m_Recibidas.Add(ref registro, clearFrom: true, clearTo: false);
		}

		private void M_ReportadorInteraccionesEnScenaAMemoria_onRegistroDadoChanged(ref Interaction registro)
		{
			if (m_ownCharacter.ID_UnicoString != registro.fromID)
			{
				Debug.LogError("registro no pertenece a este character", m_ownCharacter);
				return;
			}
			if (Guid.TryParse(registro.toID, out var result))
			{
				m_DadoHaciaCharacter.AddOrChange(ref registro, ref result);
			}
			m_Dadas.Add(ref registro, clearFrom: false, clearTo: true);
		}

		protected override void OnLoadMemory(JsonMemoryNode fromMemory)
		{
			m_RecibidoDesdeCharacter = new MemoriaDiccsOtherCharacter();
			m_DadoHaciaCharacter = new MemoriaDiccsOtherCharacter();
			m_Recibidas = new MemoriaDiccs();
			m_Dadas = new MemoriaDiccs();
			JsonMemoryNode memoria = fromMemory.FindChildNotNull("Taken");
			JsonMemoryNode memoria2 = fromMemory.FindChildNotNull("Given");
			LoadDicc(m_RecibidoDesdeCharacter.interacciones, memoria, m_ownCharacter.ID_UnicoString, selfIdIsFromOrTo: false);
			LoadDicc(m_Recibidas.past, m_Recibidas.allTime, memoria, string.Empty, m_ownCharacter.ID_UnicoString);
			LoadDicc(m_DadoHaciaCharacter.interacciones, memoria2, m_ownCharacter.ID_UnicoString, selfIdIsFromOrTo: true);
			LoadDicc(m_Dadas.past, m_Dadas.allTime, memoria2, m_ownCharacter.ID_UnicoString, string.Empty);
		}

		protected override void OnSavingMemory(JsonMemoryNode toMemory)
		{
			JsonMemoryNode jsonMemoryNode = toMemory.FindChildNotNull("Taken");
			JsonMemoryNode jsonMemoryNode2 = toMemory.FindChildNotNull("Given");
			jsonMemoryNode.ResetMemoria();
			jsonMemoryNode2.ResetMemoria();
			SaveDicc(m_RecibidoDesdeCharacter.interacciones, jsonMemoryNode);
			SaveDicc(m_Recibidas.allTime, jsonMemoryNode);
			SaveDicc(m_DadoHaciaCharacter.interacciones, jsonMemoryNode2);
			SaveDicc(m_Dadas.allTime, jsonMemoryNode2);
		}

		public void GetRegistro(Guid otherChar, TipoDeRegistro type, DireccionDeRegistro direccion, TriggeringBodyPart fromPart, SensitiveBodyPart toPart, InterationReceivedType interationReceivedType, Emotion emotion, bool triggerMaxValue, out Interaction registro)
		{
			registro = default(Interaction);
			(TriggeringBodyPart, SensitiveBodyPart, InterationReceivedType, Emotion, bool) key = (fromPart, toPart, interationReceivedType, emotion, triggerMaxValue);
			MemoriaDiccs value;
			switch (direccion)
			{
			case DireccionDeRegistro.recibido:
				m_RecibidoDesdeCharacter.interacciones.TryGetValue(otherChar, out value);
				break;
			case DireccionDeRegistro.dado:
				m_DadoHaciaCharacter.interacciones.TryGetValue(otherChar, out value);
				break;
			default:
				throw new ArgumentOutOfRangeException(direccion.ToString());
			}
			if (value == null)
			{
				return;
			}
			switch (type)
			{
			case TipoDeRegistro.allTime:
			{
				if (value.allTime.TryGetValue(key, out var value3))
				{
					registro = value3.interaction;
				}
				break;
			}
			case TipoDeRegistro.past:
			{
				if (value.past.TryGetValue(key, out var value4))
				{
					registro = value4.interaction;
				}
				break;
			}
			case TipoDeRegistro.session:
			{
				if (value.session.TryGetValue(key, out var value2))
				{
					registro = value2.interaction;
				}
				break;
			}
			default:
				throw new ArgumentOutOfRangeException(type.ToString());
			}
		}

		public void GetRegistro(TipoDeRegistro type, DireccionDeRegistro direccion, TriggeringBodyPart fromPart, SensitiveBodyPart toPart, InterationReceivedType interationReceivedType, Emotion emotion, bool triggerMaxValue, out Interaction registro)
		{
			registro = default(Interaction);
			(TriggeringBodyPart, SensitiveBodyPart, InterationReceivedType, Emotion, bool) key = (fromPart, toPart, interationReceivedType, emotion, triggerMaxValue);
			MemoriaDiccs memoriaDiccs = direccion switch
			{
				DireccionDeRegistro.recibido => m_Recibidas, 
				DireccionDeRegistro.dado => m_Dadas, 
				_ => throw new ArgumentOutOfRangeException(direccion.ToString()), 
			};
			if (memoriaDiccs == null)
			{
				return;
			}
			switch (type)
			{
			case TipoDeRegistro.allTime:
			{
				if (memoriaDiccs.allTime.TryGetValue(key, out var value2))
				{
					registro = value2.interaction;
				}
				break;
			}
			case TipoDeRegistro.past:
			{
				if (memoriaDiccs.past.TryGetValue(key, out var value3))
				{
					registro = value3.interaction;
				}
				break;
			}
			case TipoDeRegistro.session:
			{
				if (memoriaDiccs.session.TryGetValue(key, out var value))
				{
					registro = value.interaction;
				}
				break;
			}
			default:
				throw new ArgumentOutOfRangeException(type.ToString());
			}
		}

		public int CantidadDeOrgasmosJunto(Guid otherChar, TipoDeRegistro type, DireccionDeRegistro direccion)
		{
			GetRegistro(otherChar, type, direccion, TriggeringBodyPart.All, SensitiveBodyPart.All, InterationReceivedType.All, Emotion.pleasure, triggerMaxValue: true, out var registro);
			return registro.times;
		}

		public int CantidadDePlacenterosJunto(Guid otherChar, TipoDeRegistro type, DireccionDeRegistro direccion, InterationReceivedType interationReceivedType)
		{
			GetRegistro(otherChar, type, direccion, TriggeringBodyPart.All, SensitiveBodyPart.All, interationReceivedType, Emotion.pleasure, triggerMaxValue: false, out var registro);
			return registro.times;
		}

		public int CantidadDePlacenterosJunto(Guid otherChar, TipoDeRegistro type, DireccionDeRegistro direccion, InterationReceivedType interationReceivedType, SensitiveBodyPart toPart)
		{
			GetRegistro(otherChar, type, direccion, TriggeringBodyPart.All, toPart, interationReceivedType, Emotion.pleasure, triggerMaxValue: false, out var registro);
			return registro.times;
		}

		private static void SaveDicc(Dictionary<Guid, MemoriaDiccs> interaccionesConOtherCharacter, JsonMemoryNode memoria)
		{
			foreach (KeyValuePair<Guid, MemoriaDiccs> item in interaccionesConOtherCharacter)
			{
				Guid key = item.Key;
				MemoriaDiccs value = item.Value;
				SaveDicc(memoria: memoria.FindChildNotNull(key.ToString()), allTimeData: value.allTime);
			}
		}

		private static void LoadDicc(Dictionary<Guid, MemoriaDiccs> interaccionesConOtherCharacter, JsonMemoryNode memoria, string selfID, bool selfIdIsFromOrTo)
		{
			foreach (JsonMemoryNode child in memoria.children)
			{
				if (!Guid.TryParse(child.id, out var result))
				{
					Debug.LogError("no se puedo convertirt string a id " + child.id);
				}
				else if (MemoriaDeCharacterBase.PersonajeExisteAndLog(memoria.memory, memoria.id, child.id))
				{
					MemoriaDiccs memoriaDiccs = new MemoriaDiccs();
					if (!interaccionesConOtherCharacter.TryAdd(result, memoriaDiccs))
					{
						Debug.LogError("ya existia otras interacciones de personaje " + child.id + " en memoria");
					}
					else
					{
						LoadDicc(memoriaDiccs.past, memoriaDiccs.allTime, child, selfIdIsFromOrTo ? selfID : child.id, (!selfIdIsFromOrTo) ? selfID : child.id);
					}
				}
			}
		}

		private static void SaveDicc(Dictionary<(TriggeringBodyPart, SensitiveBodyPart, InterationReceivedType, Emotion, bool), InteractionBox> allTimeData, JsonMemoryNode memoria)
		{
			foreach (KeyValuePair<(TriggeringBodyPart, SensitiveBodyPart, InterationReceivedType, Emotion, bool), InteractionBox> allTimeDatum in allTimeData)
			{
				(TriggeringBodyPart, SensitiveBodyPart, InterationReceivedType, Emotion, bool) key = allTimeDatum.Key;
				Key id = Key.SetKey(ref key);
				InteractionToDisk data = allTimeDatum.Value.interaction.ToDiskInter();
				data.tID = string.Empty;
				data.fID = string.Empty;
				memoria.AddDataValue(ref id, ref data);
			}
		}

		private static void LoadDicc(Dictionary<(TriggeringBodyPart, SensitiveBodyPart, InterationReceivedType, Emotion, bool), InteractionBox> pastData, Dictionary<(TriggeringBodyPart, SensitiveBodyPart, InterationReceivedType, Emotion, bool), InteractionBox> allTimeData, JsonMemoryNode memoria, string formID, string toID)
		{
			foreach (KeyValuePair<string, string> datum in memoria.data)
			{
				string key = datum.Key;
				if (!memoria.TryFindDataValue<Key, InteractionToDisk>(key, out var key2, out var value))
				{
					Debug.LogError("no se puedo des serializar interacion de character " + key + " con valor " + datum.Value);
					continue;
				}
				Interaction interaction = value.ToInter();
				interaction.toID = toID;
				interaction.fromID = formID;
				InteractionBox interactionBox = new InteractionBox();
				interactionBox.interaction = interaction;
				if (!pastData.TryAdd(key2.GetKey(), interactionBox))
				{
					Debug.LogError("ya existia otra interaccion " + key2.GetKey().ToString() + " en memoria");
					continue;
				}
				InteractionBox interactionBox2 = new InteractionBox();
				interactionBox2.interaction = interaction;
				if (!allTimeData.TryAdd(key2.GetKey(), interactionBox2))
				{
					Debug.LogError("ya existia otra interaccion " + key2.GetKey().ToString() + " en memoria");
				}
			}
		}
	}
}

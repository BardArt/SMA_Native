using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.BuffAndDebuff;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Scenas.BuffAndDebuff.Clases;
using UnityEngine;

public static class BuffAndDebuffGeneratorHelper
{
	public delegate void UpdateArgumentDataHandler<TArg>(TArg argument, bool justInstantiated) where TArg : ArgumentoDeEfecto;

	public delegate void UpdateBuffConfigHandler<TBuff>(TBuff buff, bool justInstantiated) where TBuff : BuffEvento;

	public static void RemoveBuffImmediately(BuffDeCharacter buffDeCharacter, string buffMapId, UnityEngine.Object context, params string[] idsSegundarias)
	{
		string idSegundaria = BuffMap.GenerateIdSegundaria(idsSegundarias);
		RemoveBuffImmediately(buffDeCharacter, buffMapId, context, idSegundaria);
	}

	public static void RemoveBuffImmediately(BuffDeCharacter buffDeCharacter, string buffMapId, UnityEngine.Object context, string idSegundaria = null)
	{
		BuffMap map = Singleton<BuffManager>.instance.GetMap(buffMapId);
		if (map == null)
		{
			Debug.LogException(new ArgumentNullException("map", "map null reference."), context);
		}
		string eventoID = BuffMap.GenerateBuffID(map, idSegundaria ?? string.Empty);
		if (buffDeCharacter.eventos.Contains(eventoID))
		{
			BuffEvento buffEvento = buffDeCharacter.eventos.Get(eventoID);
			buffEvento.ForceRemoverEfecto();
			buffDeCharacter.eventos.Remover(buffEvento);
		}
	}

	public static TBuff AddOrUpdateBuff<TBuff, TArg>(BuffDeCharacter buffDeCharacter, string buffMapId, UnityEngine.Object context, UpdateArgumentDataHandler<TArg> argumentUpdater = null, UpdateBuffConfigHandler<TBuff> buffUpdater = null, BuffMap.Duracion duracionOverride = null, params string[] idsSegundarias) where TBuff : BuffEvento, new() where TArg : ArgumentoDeEfecto
	{
		string idSegundaria = BuffMap.GenerateIdSegundaria(idsSegundarias);
		return AddOrUpdateBuff(buffDeCharacter, buffMapId, context, argumentUpdater, buffUpdater, idSegundaria, duracionOverride);
	}

	public static TBuff AddOrUpdateBuff<TBuff, TArg>(BuffDeCharacter buffDeCharacter, string buffMapId, UnityEngine.Object context, UpdateArgumentDataHandler<TArg> argumentUpdater = null, UpdateBuffConfigHandler<TBuff> buffUpdater = null, string idSegundaria = null, BuffMap.Duracion duracionOverride = null) where TBuff : BuffEvento, new() where TArg : ArgumentoDeEfecto
	{
		BuffMap map = Singleton<BuffManager>.instance.GetMap(buffMapId);
		if (map == null)
		{
			Debug.LogException(new ArgumentNullException("map", "map null reference."), context);
		}
		string eventoID = BuffMap.GenerateBuffID(map, idSegundaria ?? string.Empty);
		if (!buffDeCharacter.eventos.Contains(eventoID))
		{
			Efecto efecto = Singleton<EfectosManager>.instance.GetEfecto(map.efectoId);
			if (!Singleton<ArgumentosDeEfectosManager>.instance.TryInstantiateArg<TArg>(efecto.argumentoID, out var instance))
			{
				Debug.LogError("arg id :" + efecto.argumentoID + " no fue encontrado o es de tipo incorrecto");
			}
			argumentUpdater?.Invoke(instance, justInstantiated: true);
			TBuff eventoBuff = map.GetEventoBuff<TBuff>(Singleton<TiempoDeJuego>.instance.now, idSegundaria ?? string.Empty, instance, duracionOverride);
			if (eventoBuff == null)
			{
				Debug.LogException(new ArgumentNullException("buff", "buff null reference."), context);
			}
			buffUpdater?.Invoke(eventoBuff, justInstantiated: true);
			buffDeCharacter.eventos.AddOrStackUp(eventoBuff, sortAfter: false, UpdateStartTimeAndEndTime: false);
			return eventoBuff;
		}
		TBuff val = buffDeCharacter.eventos.Get(eventoID) as TBuff;
		if (val is DisplayableBuff)
		{
			(val as DisplayableBuff).ForceUpdateLocalizedText();
		}
		val.ForceRemoverEfecto();
		TArg val2 = (TArg)val.efectoArgumento;
		argumentUpdater?.Invoke(val2, justInstantiated: false);
		if (val2 is IDisplayableArgumentoDeEfecto)
		{
			(val2 as IDisplayableArgumentoDeEfecto).flagUpdateNonLocalizedTextV2 = true;
		}
		buffUpdater?.Invoke(val, justInstantiated: false);
		val.ForceApplyEfecto();
		return val;
	}

	public static void GenerarBuffMap<T_arg>(string buffMapID, out BuffMap map, out T_arg painArgument) where T_arg : ArgumentoDeEfecto
	{
		map = Singleton<BuffManager>.instance.GetMap(buffMapID);
		if (map == null)
		{
			Debug.LogException(new ArgumentNullException(buffMapID, buffMapID + " map is null reference."));
		}
		Efecto efecto = Singleton<EfectosManager>.instance.GetEfecto(map.efectoId);
		if (!Singleton<ArgumentosDeEfectosManager>.instance.TryInstantiateArg<T_arg>(efecto.argumentoID, out painArgument))
		{
			Debug.LogError("arg id :" + efecto.argumentoID + " no fue encontrado o es de tipo incorrecto");
		}
	}

	public static void AddNoStackBuff<T_arg>(BuffDeCharacter buffDeCharacter, BuffMap map, string idSegundaria, T_arg argument, BuffMap.Duracion duracionOverride = null) where T_arg : ArgumentoDeEfecto
	{
		string eventoID = BuffMap.GenerateBuffID(map, idSegundaria);
		buffDeCharacter.eventos.Remove(eventoID);
		DisplayableBuff eventoBuff = map.GetEventoBuff<DisplayableBuff>(Singleton<TiempoDeJuego>.instance.now, idSegundaria, argument, duracionOverride);
		if (eventoBuff == null)
		{
			Debug.LogException(new ArgumentNullException("buff", "buff null reference."), buffDeCharacter);
		}
		eventoBuff.showSmallMsgOnApplied = false;
		eventoBuff.showSmallMsgOnEnd = false;
		eventoBuff.showSmallMsgOnStart = false;
		buffDeCharacter.eventos.AddOrStackUp(eventoBuff, sortAfter: false, UpdateStartTimeAndEndTime: false);
	}

	public static void GenerarAgreementBuffes<T_arg>(BuffDeCharacter buffDeCharacter, string buffMapID, out BuffMap map, out T_arg painArgument) where T_arg : ArgumentoDeEfecto
	{
		string text = BuffMap.GenerateBuffID(buffMapID, string.Empty);
		buffDeCharacter.eventos.Remove(text);
		map = Singleton<BuffManager>.instance.GetMap(text);
		if (map == null)
		{
			Debug.LogException(new ArgumentNullException(buffMapID, buffMapID + " map is null reference."), buffDeCharacter);
		}
		Efecto efecto = Singleton<EfectosManager>.instance.GetEfecto(map.efectoId);
		if (!Singleton<ArgumentosDeEfectosManager>.instance.TryInstantiateArg<T_arg>(efecto.argumentoID, out painArgument))
		{
			Debug.LogError("arg id :" + efecto.argumentoID + " no fue encontrado o es de tipo incorrecto", buffDeCharacter);
		}
	}

	public static void AddBuff<T_arg>(BuffDeCharacter buffDeCharacter, BuffMap map, T_arg argument) where T_arg : ArgumentoDeEfecto
	{
		DisplayableBuff eventoBuff = map.GetEventoBuff<DisplayableBuff>(Singleton<TiempoDeJuego>.instance.now, string.Empty, argument);
		if (eventoBuff == null)
		{
			Debug.LogException(new ArgumentNullException("buff", "buff null reference."), buffDeCharacter);
		}
		eventoBuff.showSmallMsgOnApplied = false;
		eventoBuff.showSmallMsgOnEnd = false;
		eventoBuff.showSmallMsgOnStart = false;
		buffDeCharacter.eventos.AddOrStackUp(eventoBuff, sortAfter: false, UpdateStartTimeAndEndTime: false);
	}
}

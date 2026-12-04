using System;
using System.Collections.Generic;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.BeachGirl.Characters.Male.Runtime.Memoria;
using Assets.TValle.Pro.Entrevista.Runtime.Economia.Agencias.Eventos;
using Assets.TValle.Pro.Entrevista.Runtime.Economia.Agencias.Mapas;
using Assets.TValle.Tools.Runtime.Characters.Atts.Emotions;
using Assets.TValle.Tools.Runtime.Characters.Intections;
using Assets._ReusableScripts;
using Assets._ReusableScripts.CuchiCuchi.Characters.Memorias;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.BuffAndDebuff;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using Assets._ReusableScripts.Globales;
using Assets._ReusableScripts.Memorias.JsonMemorias;
using UnityEngine;

namespace Assets.TValle.Pro.Entrevista.Runtime.Economia.Agencias.BuffAndDebuff.Clases.Efectos
{
	[Serializable]
	public abstract class DesblokeoDeAgenciasEfecto<T> : Efecto<T, DesblokeoDeAgenciasArg> where T : DesblokeoDeAgenciasEfecto<T>
	{
		public override void Apply(object affected, ArgumentoDeEfecto argument, int stacks, object buff, object caster)
		{
		}

		public override void Stay(object affected, ArgumentoDeEfecto argument, int stacks, object buff, object caster)
		{
			if (!HanSidoDesblokeadas(affected, argument, stacks, buff, caster) || !(argument is DesblokeoDeAgenciasArg desblokeoDeAgenciasArg))
			{
				return;
			}
			EmailsInbox emailsInbox = (affected as MonoBehaviour)?.GetComponentEnRoot<EmailsInbox>();
			if (emailsInbox == null)
			{
				return;
			}
			IJsonMemoryNode jsonMemoryNode = GlobalSingletonV2<MemoriaJson>.instance.LeerDeep("Agencias", crear: true);
			for (int i = 0; i < desblokeoDeAgenciasArg.agenciasID.Count; i++)
			{
				string text = desblokeoDeAgenciasArg.agenciasID[i];
				IJsonMemoryNode node = jsonMemoryNode.FindChildNotNull<IJsonMemoryNode>(text);
				if (!node.FindDataBool("EsUnlocked", defaultValue: false))
				{
					node.AddData("EsUnlocked", data: true);
					Agencia agencia = Singleton<OtrasAgencias>.instance.ObtenerAgencia(text);
					string msgUnloked = Singleton<OtrasAgencias>.instance.GetMsgUnloked(text);
					EmailAgencyUnlockedEvento emailAgencyUnlockedEvento = new EmailAgencyUnlockedEvento();
					emailAgencyUnlockedEvento.agencyID = text;
					emailAgencyUnlockedEvento.id = text;
					emailAgencyUnlockedEvento.nombre = agencia.nombre;
					emailAgencyUnlockedEvento.showMessageOnStart = false;
					emailAgencyUnlockedEvento.startDateTime = Singleton<TiempoDeJuego>.instance.tiempoActual;
					emailAgencyUnlockedEvento.endDateTime = Singleton<TiempoDeJuego>.instance.tiempoActual + new TimeSpan(14, 0, 0, 0);
					emailAgencyUnlockedEvento.msg = msgUnloked;
					emailsInbox.eventos.Add(emailAgencyUnlockedEvento, sortAfter: false);
				}
			}
			emailsInbox.eventos.Sort();
		}

		public override void Remove(object affected, ArgumentoDeEfecto argument, int stacks, object buff, object caster)
		{
		}

		protected abstract bool HanSidoDesblokeadas(object affected, ArgumentoDeEfecto argument, int stacks, object buff, object caster);

		[Obsolete("reemplazado por memoria de interacciones", true)]
		public static int HanSidoInteractuadaCantidad(MemoriaDePlaylableCharacterNoVolatil memoria, TipoDeEstimulo tipoDeEstimulo, ParteDelCuerpoHumano parteDelCuerpo, IReadOnlyList<ParteQuePuedeEstimular> estimulantes)
		{
			int num = 0;
			for (int i = 0; i < estimulantes.Count; i++)
			{
				ParteQuePuedeEstimular item = estimulantes[i];
				if (memoria.estimulosSingulares.TryGetValue((tipoDeEstimulo, DireccionDeEstimulo.dada, parteDelCuerpo, item), out var value))
				{
					num += (value?.cantidad).GetValueOrDefault();
				}
			}
			return num;
		}

		public static int HanSidoInteractuadaCantidad(MemoriaDeIntereaccionesDeCharacter memoria, TipoDeEstimulo tipoDeEstimulo, DireccionDeEstimulo direccion, ParteDelCuerpoHumano parteDelCuerpo, IReadOnlyList<ParteQuePuedeEstimular> estimulantes)
		{
			int num = 0;
			for (int i = 0; i < estimulantes.Count; i++)
			{
				ParteQuePuedeEstimular parteQuePuedeEstimular = estimulantes[i];
				int subtipo = parteQuePuedeEstimular.ObtenerTipoDeEstimulo(tipoDeEstimulo, parteDelCuerpo);
				InterationReceivedType interationReceivedType = tipoDeEstimulo.GetInterationReceivedType(subtipo, direccion, parteDelCuerpo, parteQuePuedeEstimular);
				memoria.GetRegistro(MemoriaDeIntereaccionesDeCharacter.TipoDeRegistro.allTime, MemoriaDeIntereaccionesDeCharacter.DireccionDeRegistro.dado, parteQuePuedeEstimular.GetPartSimple(), parteDelCuerpo.GetPart(), interationReceivedType, Emotion.pleasure, triggerMaxValue: false, out var registro);
				num += registro.times;
			}
			return num;
		}

		[Obsolete("reemplazado por memoria de interacciones", true)]
		public static int HanSidoInteractuadaCantidad(MemoriaDePlaylableCharacterNoVolatil memoria, TipoDeEstimulo tipoDeEstimulo1, TipoDeEstimulo tipoDeEstimulo2, ParteDelCuerpoHumano parteDelCuerpo, IReadOnlyList<ParteQuePuedeEstimular> estimulantes)
		{
			if (tipoDeEstimulo1 == tipoDeEstimulo2)
			{
				throw new InvalidOperationException();
			}
			return HanSidoInteractuadaCantidad(memoria, tipoDeEstimulo1, parteDelCuerpo, estimulantes) + HanSidoInteractuadaCantidad(memoria, tipoDeEstimulo2, parteDelCuerpo, estimulantes);
		}

		public static int HanSidoInteractuadaCantidad(MemoriaDeIntereaccionesDeCharacter memoria, TipoDeEstimulo tipoDeEstimulo1, DireccionDeEstimulo direccion1, TipoDeEstimulo tipoDeEstimulo2, DireccionDeEstimulo direccion2, ParteDelCuerpoHumano parteDelCuerpo, IReadOnlyList<ParteQuePuedeEstimular> estimulantes)
		{
			if (tipoDeEstimulo1 == tipoDeEstimulo2)
			{
				throw new InvalidOperationException();
			}
			return HanSidoInteractuadaCantidad(memoria, tipoDeEstimulo1, direccion1, parteDelCuerpo, estimulantes) + HanSidoInteractuadaCantidad(memoria, tipoDeEstimulo2, direccion2, parteDelCuerpo, estimulantes);
		}

		[Obsolete("reemplazado por memoria de interacciones", true)]
		public static int HanSidoEntrevistadaCantidad(MemoriaDePlaylableCharacterNoVolatil memoria, int value, params string[] ruta)
		{
			if (!memoria.interpretacionesGenerales.TryGetValue((string.Join('.', ruta), value), out var value2))
			{
				return 0;
			}
			return value2.cantidad;
		}

		public static int HanSidoEntrevistadaCantidad(MaleCharInterpretacionesMemory memoria, int value, params string[] ruta)
		{
			if (!memoria.interpretacionesGenerales.TryGetValue((string.Join('.', ruta), value), out var value2))
			{
				return 0;
			}
			return value2.cantidad;
		}

		[Obsolete("reemplazado por memoria de interacciones", true)]
		public static int HanSidoEntrevistadaCantidad(MemoriaDePlaylableCharacterNoVolatil memoria, int value1, int value2, params string[] ruta)
		{
			string item = string.Join('.', ruta);
			int num = 0;
			if (memoria.interpretacionesGenerales.TryGetValue((item, value1), out var value3))
			{
				num += value3.cantidad;
			}
			if (memoria.interpretacionesGenerales.TryGetValue((item, value2), out var value4))
			{
				num += value4.cantidad;
			}
			return num;
		}

		[Obsolete("reemplazado por memoria de interacciones", true)]
		public static int HanSidoEntrevistadaCantidad(MemoriaDePlaylableCharacterNoVolatil memoria, int value1, int value2, int value3, params string[] ruta)
		{
			string item = string.Join('.', ruta);
			int num = 0;
			if (memoria.interpretacionesGenerales.TryGetValue((item, value1), out var value4))
			{
				num += value4.cantidad;
			}
			if (memoria.interpretacionesGenerales.TryGetValue((item, value2), out var value5))
			{
				num += value5.cantidad;
			}
			if (memoria.interpretacionesGenerales.TryGetValue((item, value3), out var value6))
			{
				num += value6.cantidad;
			}
			return num;
		}

		public static int HanSidoEntrevistadaCantidad(MaleCharInterpretacionesMemory memoria, int value1, int value2, params string[] ruta)
		{
			string item = string.Join('.', ruta);
			int num = 0;
			if (memoria.interpretacionesGenerales.TryGetValue((item, value1), out var value3))
			{
				num += value3.cantidad;
			}
			if (memoria.interpretacionesGenerales.TryGetValue((item, value2), out var value4))
			{
				num += value4.cantidad;
			}
			return num;
		}

		public static int HanSidoEntrevistadaCantidad(MaleCharInterpretacionesMemory memoria, int value1, int value2, int value3, params string[] ruta)
		{
			string item = string.Join('.', ruta);
			int num = 0;
			if (memoria.interpretacionesGenerales.TryGetValue((item, value1), out var value4))
			{
				num += value4.cantidad;
			}
			if (memoria.interpretacionesGenerales.TryGetValue((item, value2), out var value5))
			{
				num += value5.cantidad;
			}
			if (memoria.interpretacionesGenerales.TryGetValue((item, value3), out var value6))
			{
				num += value6.cantidad;
			}
			return num;
		}
	}
}

using System;
using System.Collections.Generic;
using Assets.Base.Plugins.Runtime;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Mapas.Genetica.NPCs.Handlers;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.BuffAndDebuff;
using Assets._ReusableScripts.Globales;
using Assets._ReusableScripts.Tiempo;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Scenas.BuffAndDebuff.Clases
{
	[Serializable]
	public class BuffOnMinFavorabilityValueEffecto : Efecto<BuffOnMinFavorabilityValueEffecto, BuffOnMinFavorabilityValueArg>
	{
		public static float ReduceValorByFatigue(float added, float fatigaMod, out float substractedByFatigue)
		{
			substractedByFatigue = Mathf.Lerp(0f, added, fatigaMod);
			return added - substractedByFatigue;
		}

		public static float SimularMaximoValor(IReadOnlyList<IDataOfInteractionArg> data, ConsentNecesario consentNecesario, EmocionesFemeninasValues? emos)
		{
			float num = 0f;
			for (int i = 0; i < data.Count; i++)
			{
				IDataOfInteractionArg dataOfInteractionArg = data[i];
				for (int j = 0; j < dataOfInteractionArg.estimuladas.Length; j++)
				{
					float num2 = consentNecesario.ParaConJerarquia(ConsentNecesario.Contextos.buff, dataOfInteractionArg.tipo, dataOfInteractionArg.direccion, dataOfInteractionArg.estimuladas[j], dataOfInteractionArg.estiulante, emos);
					if (num2 > num)
					{
						num = num2;
					}
				}
			}
			return num;
		}

		public override void Apply(object affected, ArgumentoDeEfecto argument, int stacks, object buff, object caster)
		{
			BuffEvento buffEvento = (BuffEvento)buff;
			BuffOnMinFavorabilityValueArg buffOnMinFavorabilityValueArg = (BuffOnMinFavorabilityValueArg)argument;
			buffOnMinFavorabilityValueArg.flagUpdateNonLocalizedTextV2 = true;
			ConsentToHero consentToHero = (affected as MonoBehaviour)?.GetComponentEnRoot<ConsentToHero>();
			if (consentToHero == null)
			{
				return;
			}
			ConsentNecesario consentNecesario = (affected as MonoBehaviour)?.GetComponentEnRoot<ConsentNecesario>();
			if (consentNecesario == null)
			{
				return;
			}
			EmocionesFemeninasValues emptyValid = EmocionesFemeninasValues.emptyValid;
			float num = float.MinValue;
			if (buffOnMinFavorabilityValueArg.contexto == ConsentNecesario.Contexto.None)
			{
				Debug.LogError("BuffOnMinFavorabilityValueEffecto| context was None, context.contract will be used; this error should appear only once per character., " + buffEvento.id, consentNecesario);
				buffOnMinFavorabilityValueArg.contexto = ConsentNecesario.Contexto.contrato;
			}
			num = SimularMaximoValor(buffOnMinFavorabilityValueArg.data, consentNecesario, emptyValid);
			ModificadorDeFloat modificadorDeFloat = consentToHero.minimoLimiteValor.ObtenerModificadorNotNull(buffEvento.id);
			buffOnMinFavorabilityValueArg.added = (modificadorDeFloat.valor.valor = num * 1.0001f);
			if (buffOnMinFavorabilityValueArg.changedByFatigue)
			{
				Character character = (affected as MonoBehaviour)?.GetComponentEnRoot<Character>();
				float applyableFatigueMod = MemoriaDeNpc.GetApplyableFatigueMod(GlobalSingletonV2<MemoriaJson>.instance, character.ID_UnicoString, 1f);
				num = (modificadorDeFloat.valor.valor = ReduceValorByFatigue(buffOnMinFavorabilityValueArg.added, applyableFatigueMod, out buffOnMinFavorabilityValueArg.substractedByFatigue));
			}
			EmocionesFemeninasValues value = consentNecesario.emociones.ObtenerModsFemeninos(NoLimitado: true);
			for (int i = 0; i < buffOnMinFavorabilityValueArg.dataExcluir.Length; i++)
			{
				BuffOnMinFavorabilityValueArg.ExclusionData exclusionData = buffOnMinFavorabilityValueArg.dataExcluir[i];
				for (int j = 0; j < exclusionData.estimuladas.Length; j++)
				{
					if (!consentNecesario.EsConsentidoConJerarquia(ConsentNecesario.Contextos.buff, exclusionData.tipo, exclusionData.direccion, exclusionData.estimuladas[j], exclusionData.estiulante, out var _, out var _, 1f, value))
					{
						consentNecesario.GetModificadorNotNull(buffOnMinFavorabilityValueArg.contexto, exclusionData.tipo, exclusionData.estimuladas[j], exclusionData.estiulante, exclusionData.direccion).minimo.ObtenerModificadorNotNull(buffEvento.id).valor.valor = num * 1f * exclusionData.weight;
					}
				}
			}
			if (buffOnMinFavorabilityValueArg.force)
			{
				for (int k = 0; k < buffOnMinFavorabilityValueArg.data.Length; k++)
				{
					BuffOnMinFavorabilityValueArg.Data data = buffOnMinFavorabilityValueArg.data[k];
					for (int l = 0; l < data.estimuladas.Length; l++)
					{
						consentNecesario.GetModificadorNotNull(buffOnMinFavorabilityValueArg.contexto, data.tipo, data.estimuladas[l], data.estiulante, data.direccion).maximo.ObtenerModificadorNotNull(buffEvento.id).valor.valor = 100f;
					}
				}
			}
			buffEvento.quality = (ItemQuality)Mathf.RoundToInt(Mathf.Lerp(7f, 13f, ((buffOnMinFavorabilityValueArg.added - buffOnMinFavorabilityValueArg.substractedByFatigue) / 100f).OutPow(4f)));
		}

		public override void Stay(object affected, ArgumentoDeEfecto argument, int stacks, object buff, object caster)
		{
			Apply(affected, argument, stacks, buff, caster);
		}

		public override void Remove(object affected, ArgumentoDeEfecto argument, int stacks, object buff, object caster)
		{
			Evento evento = (Evento)buff;
			BuffOnMinFavorabilityValueArg buffOnMinFavorabilityValueArg = (BuffOnMinFavorabilityValueArg)argument;
			ConsentToHero consentToHero = (affected as MonoBehaviour)?.GetComponentEnRoot<ConsentToHero>();
			if (consentToHero != null && !consentToHero.minimoLimiteValor.TryRemoverModificador(evento.id))
			{
				Debug.LogError("no se puedo remover buff " + evento.id + " no existia en modificables ", caster as MonoBehaviour);
			}
			ConsentNecesario consentNecesario = (affected as MonoBehaviour)?.GetComponentEnRoot<ConsentNecesario>();
			if (!(consentNecesario != null))
			{
				return;
			}
			for (int i = 0; i < buffOnMinFavorabilityValueArg.dataExcluir.Length; i++)
			{
				BuffOnMinFavorabilityValueArg.ExclusionData exclusionData = buffOnMinFavorabilityValueArg.dataExcluir[i];
				for (int j = 0; j < exclusionData.estimuladas.Length; j++)
				{
					foreach (ConsentNecesario.Contexto item in typeof(ConsentNecesario.Contexto).GetEnumValoresLimpiosObject())
					{
						RemoveAll(item, consentNecesario, exclusionData, j, evento, esMinimo: true);
					}
				}
			}
			for (int k = 0; k < buffOnMinFavorabilityValueArg.data.Length; k++)
			{
				BuffOnMinFavorabilityValueArg.Data data = buffOnMinFavorabilityValueArg.data[k];
				for (int l = 0; l < data.estimuladas.Length; l++)
				{
					foreach (ConsentNecesario.Contexto item2 in typeof(ConsentNecesario.Contexto).GetEnumValoresLimpiosObject())
					{
						RemoveAll(item2, consentNecesario, data, l, evento, esMinimo: false);
					}
				}
			}
			static void RemoveAll(ConsentNecesario.Contexto contexto, ConsentNecesario consentNecesario2, BuffOnMinFavorabilityValueArg.Data data2, int num, Evento buffEvento, bool esMinimo)
			{
				ConsentNecesario.Modificables modificador = consentNecesario2.GetModificador(contexto, data2.tipo, data2.estimuladas[num], data2.estiulante, data2.direccion);
				if (modificador != null)
				{
					if (esMinimo)
					{
						modificador.minimo.TryRemoverModificador(buffEvento.id);
					}
					else
					{
						modificador.maximo.TryRemoverModificador(buffEvento.id);
					}
				}
			}
		}
	}
}

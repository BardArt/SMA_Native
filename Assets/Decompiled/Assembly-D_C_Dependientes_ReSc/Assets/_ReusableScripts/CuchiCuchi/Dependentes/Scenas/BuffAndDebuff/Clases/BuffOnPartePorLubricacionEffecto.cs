using System;
using Assets.TValle.Tools.Runtime.Characters.Atts.Emotions;
using Assets.TValle.Tools.Runtime.Characters.Intections;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers.FrameCalculos.Modificadores;
using Assets._ReusableScripts.CuchiCuchi.Characters.Holes.Controllers;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.BuffAndDebuff;
using Assets._ReusableScripts.CuchiCuchi.Holes.Controlladores;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Scenas.BuffAndDebuff.Clases
{
	public class BuffOnPartePorLubricacionEffecto : Efecto<BuffOnPartePorLubricacionEffecto, BuffOnPartePorLubricacionArg>
	{
		public override void Apply(object affected, ArgumentoDeEfecto argument, int stacks, object buff, object caster)
		{
			if (!(buff is BuffEvento buffEvento))
			{
				return;
			}
			EmocionesHumanasBase emocionesHumanasBase = (affected as MonoBehaviour)?.GetComponentEnRoot<EmocionesHumanasBase>();
			if (emocionesHumanasBase == null)
			{
				return;
			}
			BuffOnPartePorLubricacionArg buffOnPartePorLubricacionArg = (BuffOnPartePorLubricacionArg)argument;
			if (buffOnPartePorLubricacionArg.parte.CanBePenetrated())
			{
				HoleController holeController;
				switch (buffOnPartePorLubricacionArg.parte)
				{
				case SensitiveBodyPart.throat:
				case SensitiveBodyPart.throatBottom:
				case SensitiveBodyPart.throatWalls:
					holeController = (affected as MonoBehaviour)?.GetComponentEnRoot<BocaHoleController>();
					break;
				case SensitiveBodyPart.vag:
				case SensitiveBodyPart.vagBottom:
				case SensitiveBodyPart.vagWalls:
					holeController = (affected as MonoBehaviour)?.GetComponentEnRoot<VagHoleController>();
					break;
				case SensitiveBodyPart.anus:
				case SensitiveBodyPart.anusBottom:
				case SensitiveBodyPart.anusWalls:
					holeController = (affected as MonoBehaviour)?.GetComponentEnRoot<AnusHoleController>();
					break;
				default:
					throw new ArgumentOutOfRangeException(buffOnPartePorLubricacionArg.parte.ToString());
				}
				ModificadorDeFloat modificadorDeFloat = holeController.timeTryingToOpenHoleModificable.ObtenerModificadorNotNull(buffEvento.id);
				ModificadorDeFloat modificadorDeFloat2 = holeController.modificableDeHardPointsDesgastePorSegundo.ObtenerModificadorNotNull(buffEvento.id);
				modificadorDeFloat.valor.valor = Mathf.Lerp(1f, 0.01f, buffOnPartePorLubricacionArg.weight);
				modificadorDeFloat2.valor.valor = Mathf.Lerp(1f, 1.5f, buffOnPartePorLubricacionArg.weight);
			}
			Emocion some = emocionesHumanasBase.ObtenerEmocion(ReaccionHumana.dolor);
			Emocion some2 = emocionesHumanasBase.ObtenerEmocion(ReaccionHumana.placer);
			ModifiicablesDeDamageAndIntervalsEnEmocionDeInteraccion componentNotNull = some.GetComponentNotNull<ModifiicablesDeDamageAndIntervalsEnEmocionDeInteraccion>();
			ModifiicablesDeDamageAndIntervalsEnEmocionDeInteraccion componentNotNull2 = some2.GetComponentNotNull<ModifiicablesDeDamageAndIntervalsEnEmocionDeInteraccion>();
			if (buffOnPartePorLubricacionArg.parte.CanBePenetrated())
			{
				foreach (IntercouseInterationReceivedType item in typeof(IntercouseInterationReceivedType).GetEnumValoresLimpiosObject())
				{
					for (int i = 0; i < TriggeringBodyPartHelper.canPenetrateParts.Count; i++)
					{
						TriggeringBodyPart fromPart = TriggeringBodyPartHelper.canPenetrateParts[i];
						ModifiicablesDeDamageAndIntervalsEnEmocionDeInteraccion.ModificablesAdvanced modificadorAdvancedNotNull = componentNotNull.GetModificadorAdvancedNotNull((InterationReceivedType)item, fromPart, buffOnPartePorLubricacionArg.parte);
						modificadorAdvancedNotNull.gainModificable.ObtenerModificadorNotNull(buffEvento.id).valor.valor = Mathf.Lerp(1f, 0.01f, buffOnPartePorLubricacionArg.weight);
						modificadorAdvancedNotNull.interPositionMinMaxModificable.ObtenerModificadorNotNull(buffEvento.id).valor.valor = Mathf.Lerp(1f, 5f, buffOnPartePorLubricacionArg.weight);
						componentNotNull2.GetModificadorAdvancedNotNull((InterationReceivedType)item, fromPart, buffOnPartePorLubricacionArg.parte).gainModificable.ObtenerModificadorNotNull(buffEvento.id).valor.valor = Mathf.Lerp(1f, 0.5f, buffOnPartePorLubricacionArg.pleasureReductionWeight);
					}
				}
			}
			foreach (AllTocuhInterationReceivedType item2 in typeof(AllTocuhInterationReceivedType).GetEnumValoresLimpiosObject())
			{
				for (int j = 0; j < TriggeringBodyPartHelper.canTouchParts.Count; j++)
				{
					TriggeringBodyPart fromPart2 = TriggeringBodyPartHelper.canTouchParts[j];
					ModifiicablesDeDamageAndIntervalsEnEmocionDeInteraccion.ModificablesAdvanced modificadorAdvancedNotNull2 = componentNotNull.GetModificadorAdvancedNotNull((InterationReceivedType)item2, fromPart2, buffOnPartePorLubricacionArg.parte);
					modificadorAdvancedNotNull2.gainModificable.ObtenerModificadorNotNull(buffEvento.id).valor.valor = Mathf.Lerp(1f, 0.01f, buffOnPartePorLubricacionArg.weight);
					modificadorAdvancedNotNull2.interPositionMinMaxModificable.ObtenerModificadorNotNull(buffEvento.id).valor.valor = Mathf.Lerp(1f, 5f, buffOnPartePorLubricacionArg.weight);
					componentNotNull2.GetModificadorAdvancedNotNull((InterationReceivedType)item2, fromPart2, buffOnPartePorLubricacionArg.parte).gainModificable.ObtenerModificadorNotNull(buffEvento.id).valor.valor = Mathf.Lerp(1f, 0.5f, buffOnPartePorLubricacionArg.pleasureReductionWeight);
				}
			}
		}

		public override void Stay(object affected, ArgumentoDeEfecto argument, int stacks, object buff, object caster)
		{
			Apply(affected, argument, stacks, buff, caster);
		}

		public override void Remove(object affected, ArgumentoDeEfecto argument, int stacks, object buff, object caster)
		{
			if (!(buff is BuffEvento buffEvento))
			{
				return;
			}
			EmocionesHumanasBase emocionesHumanasBase = (affected as MonoBehaviour)?.GetComponentEnRoot<EmocionesHumanasBase>();
			if (emocionesHumanasBase == null)
			{
				return;
			}
			BuffOnPartePorLubricacionArg buffOnPartePorLubricacionArg = (BuffOnPartePorLubricacionArg)argument;
			if (buffOnPartePorLubricacionArg.parte.CanBePenetrated())
			{
				HoleController holeController;
				switch (buffOnPartePorLubricacionArg.parte)
				{
				case SensitiveBodyPart.throat:
				case SensitiveBodyPart.throatBottom:
				case SensitiveBodyPart.throatWalls:
					holeController = (affected as MonoBehaviour)?.GetComponentEnRoot<BocaHoleController>();
					break;
				case SensitiveBodyPart.vag:
				case SensitiveBodyPart.vagBottom:
				case SensitiveBodyPart.vagWalls:
					holeController = (affected as MonoBehaviour)?.GetComponentEnRoot<VagHoleController>();
					break;
				case SensitiveBodyPart.anus:
				case SensitiveBodyPart.anusBottom:
				case SensitiveBodyPart.anusWalls:
					holeController = (affected as MonoBehaviour)?.GetComponentEnRoot<AnusHoleController>();
					break;
				default:
					throw new ArgumentOutOfRangeException(buffOnPartePorLubricacionArg.parte.ToString());
				}
				holeController.timeTryingToOpenHoleModificable.RemoverModificador(buffEvento.id);
				holeController.modificableDeHardPointsDesgastePorSegundo.RemoverModificador(buffEvento.id);
			}
			Emocion some = emocionesHumanasBase.ObtenerEmocion(ReaccionHumana.dolor);
			Emocion some2 = emocionesHumanasBase.ObtenerEmocion(ReaccionHumana.placer);
			ModifiicablesDeDamageAndIntervalsEnEmocionDeInteraccion componentNotNull = some.GetComponentNotNull<ModifiicablesDeDamageAndIntervalsEnEmocionDeInteraccion>();
			ModifiicablesDeDamageAndIntervalsEnEmocionDeInteraccion componentNotNull2 = some2.GetComponentNotNull<ModifiicablesDeDamageAndIntervalsEnEmocionDeInteraccion>();
			if (buffOnPartePorLubricacionArg.parte.CanBePenetrated())
			{
				foreach (IntercouseInterationReceivedType item in typeof(IntercouseInterationReceivedType).GetEnumValoresLimpiosObject())
				{
					for (int i = 0; i < TriggeringBodyPartHelper.canPenetrateParts.Count; i++)
					{
						TriggeringBodyPart fromPart = TriggeringBodyPartHelper.canPenetrateParts[i];
						ModifiicablesDeDamageAndIntervalsEnEmocionDeInteraccion.ModificablesAdvanced modificadorAdvanced = componentNotNull.GetModificadorAdvanced((InterationReceivedType)item, fromPart, buffOnPartePorLubricacionArg.parte);
						if (modificadorAdvanced != null)
						{
							modificadorAdvanced.gainModificable.RemoverModificador(buffEvento.id);
							modificadorAdvanced.interPositionMinModificable.RemoverModificador(buffEvento.id);
						}
						ModifiicablesDeDamageAndIntervalsEnEmocionDeInteraccion.ModificablesAdvanced modificadorAdvanced2 = componentNotNull2.GetModificadorAdvanced((InterationReceivedType)item, fromPart, buffOnPartePorLubricacionArg.parte);
						if (modificadorAdvanced2 != null)
						{
							modificadorAdvanced2.gainModificable.RemoverModificador(buffEvento.id);
							modificadorAdvanced2.interPositionMinModificable.RemoverModificador(buffEvento.id);
						}
					}
				}
			}
			foreach (AllTocuhInterationReceivedType item2 in typeof(AllTocuhInterationReceivedType).GetEnumValoresLimpiosObject())
			{
				for (int j = 0; j < TriggeringBodyPartHelper.canTouchParts.Count; j++)
				{
					TriggeringBodyPart fromPart2 = TriggeringBodyPartHelper.canTouchParts[j];
					ModifiicablesDeDamageAndIntervalsEnEmocionDeInteraccion.ModificablesAdvanced modificadorAdvanced3 = componentNotNull.GetModificadorAdvanced((InterationReceivedType)item2, fromPart2, buffOnPartePorLubricacionArg.parte);
					if (modificadorAdvanced3 != null)
					{
						modificadorAdvanced3.gainModificable.RemoverModificador(buffEvento.id);
						modificadorAdvanced3.interPositionMinModificable.RemoverModificador(buffEvento.id);
					}
					ModifiicablesDeDamageAndIntervalsEnEmocionDeInteraccion.ModificablesAdvanced modificadorAdvanced4 = componentNotNull2.GetModificadorAdvanced((InterationReceivedType)item2, fromPart2, buffOnPartePorLubricacionArg.parte);
					if (modificadorAdvanced4 != null)
					{
						modificadorAdvanced4.gainModificable.RemoverModificador(buffEvento.id);
						modificadorAdvanced4.interPositionMinModificable.RemoverModificador(buffEvento.id);
					}
				}
			}
		}
	}
}

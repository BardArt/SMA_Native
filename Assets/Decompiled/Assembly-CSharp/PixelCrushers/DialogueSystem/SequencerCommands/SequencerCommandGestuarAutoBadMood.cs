using System;
using Assets;
using Assets.Base.BeachGirl.Runtime;
using Assets._ReusableScripts.CuchiCuchi;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.Controllers;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem.Controlladores;
using UnityEngine;

namespace PixelCrushers.DialogueSystem.SequencerCommands
{
	public class SequencerCommandGestuarAutoBadMood : SequencerCommand
	{
		public void Start()
		{
			try
			{
				Personalidad.Tipo tipo = DialogueLua.GetVariable("MAYOR_PERSONALIDAD").AsString.ToEnum(Personalidad.Tipo.None);
				if (tipo == Personalidad.Tipo.All)
				{
					Debug.LogError("Cant gestuar a All personality", this);
					return;
				}
				FemaleChar componentInParent = base.Sequencer.Speaker.GetComponentInParent<FemaleChar>();
				if (componentInParent == null)
				{
					return;
				}
				ControlladorDeGestosFacialesEmocionales componentInChildren = componentInParent.GetComponentInChildren<ControlladorDeGestosFacialesEmocionales>();
				if (componentInChildren == null)
				{
					return;
				}
				ControladorDeGestosConCabeza componentInChildren2 = componentInParent.GetComponentInChildren<ControladorDeGestosConCabeza>();
				if (componentInChildren2 == null)
				{
					return;
				}
				ControladorDeGestosConHombros componentInChildren3 = componentInParent.GetComponentInChildren<ControladorDeGestosConHombros>();
				if (!(componentInChildren3 == null))
				{
					float parameterAsFloat = GetParameterAsFloat(1, 1f);
					float num = GetParameterAsFloat(2, 0f);
					float parameterAsFloat2 = GetParameterAsFloat(3, 0f);
					bool parameterAsBool = GetParameterAsBool(4);
					float parameterAsFloat3 = GetParameterAsFloat(0, 1f);
					float duracionFace = (parameterAsBool ? parameterAsFloat3 : (base.Sequencer.SubtitleEndTime * parameterAsFloat3));
					SequencerCommandGestuarAuto.TipoDeRespuesta tipoDeRespuesta = GetParameter(5, string.Empty).ToEnum(SequencerCommandGestuarAuto.TipoDeRespuesta.Default);
					switch (tipoDeRespuesta)
					{
					case SequencerCommandGestuarAuto.TipoDeRespuesta.No:
						num = 1f;
						RegistroDeFuncionesDeGestos.Cabeza.overrrideNext = TipoDeGestoDeCabeza.no;
						break;
					case SequencerCommandGestuarAuto.TipoDeRespuesta.Yes:
						num = 1f;
						RegistroDeFuncionesDeGestos.Cabeza.overrrideNext = TipoDeGestoDeCabeza.si;
						break;
					default:
						throw new ArgumentOutOfRangeException(tipoDeRespuesta.ToString());
					case SequencerCommandGestuarAuto.TipoDeRespuesta.Default:
						break;
					}
					switch (tipo)
					{
					case Personalidad.Tipo.None:
					case Personalidad.Tipo.neutral:
						RegistroDeFuncionesDeGestos.EnojarSufrir.Gestuar(componentInChildren, componentInChildren2, componentInChildren3, parameterAsFloat * 0.75f, num * 0.75f, parameterAsFloat2 * 0.75f, duracionFace);
						break;
					case Personalidad.Tipo.timido:
						SequencerCommandAsustar.Gestuar(componentInChildren, componentInChildren2, componentInChildren3, parameterAsFloat, num * 0.5f, parameterAsFloat2 * 0.5f, duracionFace);
						break;
					case Personalidad.Tipo.extrovertido:
						SequencerCommandSonrreir.Gestuar(componentInChildren, componentInChildren2, componentInChildren3, parameterAsFloat * 0.66f, num * 0.66f, parameterAsFloat2 * 0.66f, duracionFace);
						break;
					case Personalidad.Tipo.sumiso:
						SequencerCommandLamentar.Gestuar(componentInChildren, componentInChildren2, componentInChildren3, parameterAsFloat, num * 0.5f, parameterAsFloat2 * 0.5f, duracionFace);
						break;
					case Personalidad.Tipo.pervertido:
						RegistroDeFuncionesDeGestos.EnojarSufrir.Gestuar(componentInChildren, componentInChildren2, componentInChildren3, parameterAsFloat * 0.5f, num * 0.5f, parameterAsFloat2 * 0.5f, duracionFace);
						break;
					case Personalidad.Tipo.exhibicionista:
						RegistroDeFuncionesDeGestos.EnojarSufrir.Gestuar(componentInChildren, componentInChildren2, componentInChildren3, parameterAsFloat * 0.5f, num * 0.5f, parameterAsFloat2 * 0.5f, duracionFace);
						break;
					case Personalidad.Tipo.respetuoso:
						RegistroDeFuncionesDeGestos.EnojarSufrir.Gestuar(componentInChildren, componentInChildren2, componentInChildren3, parameterAsFloat * 0.25f, num * 0.25f, parameterAsFloat2 * 0.25f, duracionFace);
						break;
					case Personalidad.Tipo.grosero:
						SequencerCommandEnojar.Gestuar(componentInChildren, componentInChildren2, componentInChildren3, parameterAsFloat, num * 0.5f, parameterAsFloat2 * 0.5f, duracionFace);
						break;
					case Personalidad.Tipo.honesto:
						RegistroDeFuncionesDeGestos.EnojarSufrir.Gestuar(componentInChildren, componentInChildren2, componentInChildren3, parameterAsFloat, num, parameterAsFloat2, duracionFace);
						break;
					default:
						throw new ArgumentOutOfRangeException(tipo.ToString());
					}
				}
			}
			finally
			{
				Stop();
			}
		}

		public void Update()
		{
		}

		public void OnDestroy()
		{
		}
	}
}

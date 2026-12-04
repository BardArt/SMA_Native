using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

namespace Assets.TValle.Pro.Entrevista.Runtime.Actividades
{
	public class ActividadConMaleAndFemaleCharacterConfigAndData : CustomMonobehaviour
	{
		[FormerlySerializedAs("m_opcionesDeInteraccionDeInterface")]
		[SerializeField]
		public ActividadConMaleAndFemaleCharacter.OpcionesDeDona opcionesDeInteraccionDeInterface = new ActividadConMaleAndFemaleCharacter.OpcionesDeDona();

		[FormerlySerializedAs("m_NoReducirMaxEmocionValueHastaSalirDeConversacion")]
		[SerializeField]
		public ActividadConMaleAndFemaleCharacter.NoReducirMaxEmocionValueHastaSalirDeConversacion noReducirMaxEmocionValueHastaSalirDeConversacion = new ActividadConMaleAndFemaleCharacter.NoReducirMaxEmocionValueHastaSalirDeConversacion();

		[Tooltip("la razon por la q hay glitches es q algunas penticiones o forzamients se ejecutan justo despues de la conversacion y otros en medio de esta, por eso hay q ignorarlos")]
		[FormerlySerializedAs("m_DeshabilitarCalculadoresDeEstimulosEnConversacion")]
		[SerializeField]
		public ActividadConMaleAndFemaleCharacter.DeshabilitarCalculadoresDeEstimulosEnConversacion deshabilitarCalculadoresDeEstimulosEnConversacion = new ActividadConMaleAndFemaleCharacter.DeshabilitarCalculadoresDeEstimulosEnConversacion();

		[Tooltip("si esta editando pose, es mejor des activar algunos AI")]
		[FormerlySerializedAs("m_DeshabilitarCalculadoresDeEstimulosEnEdicionPose")]
		[SerializeField]
		public ActividadConMaleAndFemaleCharacter.DeshabilitarCalculadoresDeEstimulosEnEdicionPose deshabilitarCalculadoresDeEstimulosEnEdicionPose = new ActividadConMaleAndFemaleCharacter.DeshabilitarCalculadoresDeEstimulosEnEdicionPose();

		[Header("Overrides")]
		[FormerlySerializedAs("m_Overrides")]
		[SerializeField]
		public ActividadConMaleAndFemaleCharacter.Overrides overrides = new ActividadConMaleAndFemaleCharacter.Overrides();

		[Header("Extra Objects")]
		[FormerlySerializedAs("m_extraObjectsPrefabs")]
		[SerializeField]
		public List<GameObject> extraObjectsPrefabs = new List<GameObject>();
	}
}

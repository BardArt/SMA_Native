using System.Collections.Generic;
using Assets.TValle.BeachGirl.MapasDeAlteradores.Runtime.Nombres;
using UnityEngine;

namespace Assets.TValle.Pro.Entrevista.Runtime.Trabajos.Jobs.StandardizedPatient
{
	public class StandardizedPatientDebugger : CustomMonobehaviour
	{
		public bool activado;

		public bool forceDocMaxLvl;

		[Header("FastModeScene")]
		public bool loadFastModeScene;

		[Header("Dialogues")]
		public bool ignoreWelcomeDialogue;

		[Header("Lvl")]
		public bool forceLvl;

		public int lvl;

		[Header("Male Scale")]
		public bool forceMaleHeight;

		public float maleHeight = 50f;

		[Header("Female Scale")]
		public bool forceFemaleHeight;

		public float femaleHeight = 50f;

		[Header("Male Penis")]
		public bool forceMalePenis;

		public float penisSize = 50f;

		public float penisThickness = 50f;

		[Header("Sickness")]
		public bool forceExamen;

		public StandardizedPatientJob.Examen examen;

		[Tooltip("para q este enferma, se tiene q forzar q es modelo")]
		public bool forceIsModel;

		[StringSelector(typeof(DiccionarioDeNombresDeAlteradoresFemeninosCondicionesMedicas), "nombres")]
		public List<string> forcedConditions = new List<string>();
	}
}

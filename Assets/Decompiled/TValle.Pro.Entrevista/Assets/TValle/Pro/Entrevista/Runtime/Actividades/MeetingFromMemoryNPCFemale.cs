using System;
using Assets.Productos.Juegos.Reception;
using Assets._ReusableScripts;
using Assets._ReusableScripts.CuchiCuchi;
using Assets._ReusableScripts.CuchiCuchi.Ropa;
using Assets._ReusableScripts.Genetica.NPCs;
using Assets._ReusableScripts.Globales;
using UnityEngine;

namespace Assets.TValle.Pro.Entrevista.Runtime.Actividades
{
	public abstract class MeetingFromMemoryNPCFemale : ActrividadConFemaleNpc
	{
		public override bool usesCustomLightingByUser => true;

		protected override bool DoLoadNpc => true;

		protected override bool destruirNpcOnEndAvtivity => true;

		protected override bool deleteFromMemNpcOnEndAvtivity => false;

		protected override bool saveNpcOnEndAvtivity => true;

		protected override bool generateFemaleRopa => false;

		protected override ISujetoIdentificableNpc LoadNpc(FemaleChar characterEnScena, Transform rootForManagerLogicInCharacter)
		{
			try
			{
				string text = PlayerPrefs.GetString("SelectedModelToMeet");
				if (string.IsNullOrWhiteSpace(text))
				{
					throw new InvalidOperationException();
				}
				LoaderDeNpcFemeninos.ReadFromGameMemoryNPC_Character(text, characterEnScena, out var asNPC);
				IConjuntoDeRopa conjuntoDeRopa = LoaderDeNpcFemeninos.LoadFemaleRopaFromMemory(GlobalSingletonV2<MemoriaJson>.instance, text);
				IRopaManager componentInChildren = base.currentFemaleCharacter.self.GetComponentInChildren<IRopaManager>();
				if (componentInChildren != null && conjuntoDeRopa != null)
				{
					((MonoBehaviour)componentInChildren).StartCoroutine(componentInChildren.LoadConjuntoAsset(conjuntoDeRopa, removerExistentes: true));
				}
				else
				{
					Debug.LogWarning("cant load female outfit from memory, it was empty or null or no Manager found");
				}
				return asNPC;
			}
			finally
			{
				PlayerPrefs.SetString("SelectedModelToMeet", string.Empty);
			}
		}

		protected override void EscribirFemaleRopaToMemory(IConjuntoDeRopa loadedConjunto)
		{
			if (loadedConjunto == null || loadedConjunto.piezas.Count == 0)
			{
				Debug.LogError("cant save female outfit to memory, it was empty or null", base.currentFemaleCharacter);
			}
			else
			{
				LoaderDeNpcFemeninos.SaveFemaleRopaToMemory(GlobalSingletonV2<MemoriaJson>.instance, base.npc.NpcID.ToString(), loadedConjunto);
			}
		}
	}
}

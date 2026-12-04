using System;
using System.Collections;
using Assets.Productos.Juegos.Reception;
using Assets._ReusableScripts;
using Assets._ReusableScripts.CuchiCuchi;
using Assets._ReusableScripts.Genetica;
using Assets._ReusableScripts.Genetica.NPCs;
using Assets._ReusableScripts.Globales;
using InterfaceFields;
using UnityEngine;

namespace Assets.TValle.Pro.Entrevista.Runtime.Actividades
{
	public abstract class ActrividadConSoloFemaleNpc : ActividadConSoloFemaleCharacter
	{
		[Header("-> Actrividad Con Female Npc <-")]
		[ReadOnlyUI]
		[SerializeField]
		private int m_femaleCharacterEnScenaLvl;

		[ConstraintType(typeof(ISujetoIdentificableNpc), true)]
		[SerializeField]
		private UnityEngine.Object m_npc;

		protected abstract bool destruirNpcOnEndAvtivity { get; }

		protected abstract bool deleteFromMemNpcOnEndAvtivity { get; }

		protected abstract bool saveNpcOnEndAvtivity { get; }

		protected abstract bool DoLoadNpc { get; }

		public int currentFemaleCharacterLvl => m_femaleCharacterEnScenaLvl;

		public ISujetoIdentificableNpc npc
		{
			get
			{
				return m_npc as ISujetoIdentificableNpc;
			}
			private set
			{
				m_npc = value as UnityEngine.Object;
			}
		}

		protected sealed override void OnScenaAndFemaleCharacterLoaded(FemaleChar characterEnScena, Transform rootForManagerLogicInCharacter)
		{
			if (DoLoadNpc)
			{
				LoadingNPC(characterEnScena, rootForManagerLogicInCharacter);
				npc = LoadNpc(characterEnScena, rootForManagerLogicInCharacter);
				if (npc == null)
				{
					throw new ArgumentNullException("npc", "npc null reference.");
				}
				m_femaleCharacterEnScenaLvl = ((npc as ISujetoNivel)?.nivel).GetValueOrDefault();
			}
		}

		protected abstract void LoadingNPC(FemaleChar characterEnScena, Transform rootForManagerLogicInCharacter);

		protected abstract ISujetoIdentificableNpc LoadNpc(FemaleChar characterEnScena, Transform rootForManagerLogicInCharacter);

		protected override IEnumerator OnEnd()
		{
			if (saveNpcOnEndAvtivity && deleteFromMemNpcOnEndAvtivity)
			{
				Debug.LogError("se quiere borrar y guardar npc al mismo tiempo", this);
			}
			if (saveNpcOnEndAvtivity)
			{
				if (base.currentFemaleCharacterAlteradoresApariencia.mapaDeValores != null)
				{
					base.currentFemaleCharacterAlteradoresApariencia.Save();
				}
				if (base.currentFemaleCharacterAlteradoresPersonalidad.mapaDeValores != null)
				{
					base.currentFemaleCharacterAlteradoresPersonalidad.Save();
				}
				LoaderDeNpcFemeninos.SaveToMemory(GlobalSingletonV2<MemoriaJson>.instance, npc, base.currentFemaleCharacter);
			}
			Guid npcID = npc.NpcID;
			if (destruirNpcOnEndAvtivity)
			{
				LoaderDeNpcFemeninos.DestroyNPC(npcID.ToString());
				m_npc = null;
			}
			if (deleteFromMemNpcOnEndAvtivity)
			{
				LoaderDeNpcFemeninos.EraseNPCFromGameMemory(npcID.ToString());
			}
			yield break;
		}
	}
}

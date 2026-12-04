using System;
using Assets.Base.Genetica.Runtime.NPCs;
using Assets.Base.Plugins.Runtime;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Mapas.Genetica.Handlers;
using Assets._ReusableScripts.Genetica;
using Assets._ReusableScripts.Genetica.NPCs;
using RandomNameGeneratorLibrary;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Mapas.Genetica.NPCs.Handlers
{
	[RequireComponent(typeof(IPiscinaDeSujetosNPCs<ISujetoIdentificableNpc, ISujetoIdentificable>))]
	public class ProductorDeSujetosNpcFemenina : CustomMonobehaviour, ISujetoNpcProductor<ISujetoIdentificableNpc>
	{
		public SujetoIdentificableNpcAlteradoresFemeninos @default;

		private ISujetoNpcProductorDefaultOverrider m_DefaultOverrider;

		private System.Random m_randomGen;

		private IPiscinaDeSujetosNPCs<ISujetoIdentificableNpc, ISujetoIdentificable> m_piscina;

		public static ISujetoIdentificableNpc DeepInstantiate(ISujetoIdentificableNpc original)
		{
			SujetoIdentificableNpcAlteradoresFemeninos sujetoIdentificableNpcAlteradoresFemeninos = original as SujetoIdentificableNpcAlteradoresFemeninos;
			if (sujetoIdentificableNpcAlteradoresFemeninos == null)
			{
				throw new ArgumentNullException("sujetoOriginal", "sujetoOriginal null reference.");
			}
			SujetoIdentificableNpcAlteradoresFemeninos sujetoIdentificableNpcAlteradoresFemeninos2 = UnityEngine.Object.Instantiate(sujetoIdentificableNpcAlteradoresFemeninos);
			sujetoIdentificableNpcAlteradoresFemeninos2.name = sujetoIdentificableNpcAlteradoresFemeninos.name;
			sujetoIdentificableNpcAlteradoresFemeninos2.aparienciaFisicaMapa = (SujetoIdentificableAlteradoresAparienciaFemeninos)ProductorDeSujetosDeAparienciaFisicaFemenina.DeepInstantiate(sujetoIdentificableNpcAlteradoresFemeninos.aparienciaFisicaMapa);
			sujetoIdentificableNpcAlteradoresFemeninos2.personalidadMapa = (SujetoIdentificableAlteradoresPersonalidadFemeninos)ProductorDeSujetosDePersonalidadFemenina.DeepInstantiate(sujetoIdentificableNpcAlteradoresFemeninos.personalidadMapa);
			return sujetoIdentificableNpcAlteradoresFemeninos2;
		}

		public static ISujetoIdentificableNpc ProducirSujetoNpc(System.Random m_randomGen, int sourceAparienciaNivel, int sourcePersonalidadNivel, ISujeto aparienciaSource, ISujeto personalidadSource, bool dummy, TipoDeRandomizadoParaSujeto tipoDeRandomApariencia, TipoDeRandomizadoParaSujeto tipoDeRandomPersonalidad)
		{
			ISujetoIdentificableNpc sujetoIdentificableNpc = ProducirSujetoNpc(m_randomGen, sourceAparienciaNivel, sourcePersonalidadNivel);
			ProducirSubMapasDeSujetoNpc(sujetoIdentificableNpc as SujetoIdentificableNpcAlteradoresFemeninos, sourceAparienciaNivel, sourcePersonalidadNivel, aparienciaSource, personalidadSource, dummy, tipoDeRandomApariencia, tipoDeRandomPersonalidad);
			return sujetoIdentificableNpc;
		}

		public static void SetName(SujetoIdentificableNpcAlteradoresFemeninos npc, string nombre, string apellido)
		{
			npc.dataContainer.AddData("Nombre", nombre);
			npc.dataContainer.AddData("Apellido", apellido);
		}

		public static void SetRandomName(SujetoIdentificableNpcAlteradoresFemeninos npc, System.Random m_randomGen)
		{
			PersonNameGenerator personNameGenerator = new PersonNameGenerator(m_randomGen);
			string data = personNameGenerator.GenerateRandomFemaleFirstName();
			string data2 = personNameGenerator.GenerateRandomLastName();
			npc.dataContainer.AddData("Nombre", data);
			npc.dataContainer.AddData("Apellido", data2);
		}

		public static void SetID(SujetoIdentificableNpcAlteradoresFemeninos npc, Guid ID)
		{
			npc.NpcID = ID;
			npc.name = ID.ToString();
		}

		public static void SetRandomID(SujetoIdentificableNpcAlteradoresFemeninos npc)
		{
			npc.NpcID = Guid.NewGuid();
			npc.name = npc.NpcID.ToString();
		}

		private static ISujetoIdentificableNpc ProducirSujetoNpc(System.Random m_randomGen, int sourceAparienciaNivel, int sourcePersonalidadNivel)
		{
			if (m_randomGen == null)
			{
				throw new ArgumentNullException("m_randomGen", "m_randomGen null reference.");
			}
			SujetoIdentificableNpcAlteradoresFemeninos sujetoIdentificableNpcAlteradoresFemeninos = ScriptableObject.CreateInstance<SujetoIdentificableNpcAlteradoresFemeninos>();
			SetRandomID(sujetoIdentificableNpcAlteradoresFemeninos);
			SetRandomName(sujetoIdentificableNpcAlteradoresFemeninos, m_randomGen);
			sujetoIdentificableNpcAlteradoresFemeninos.dataContainer.AddData("SourceNivel", (float)(sourceAparienciaNivel + sourcePersonalidadNivel) / 2f);
			return sujetoIdentificableNpcAlteradoresFemeninos;
		}

		private static void ProducirSubMapasDeSujetoNpc(SujetoIdentificableNpcAlteradoresFemeninos produciendo, int sourceAparienciaNivel, int sourcePersonalidadNivel, ISujeto aparienciaDefault, ISujeto personalidadDefault, bool dummy, TipoDeRandomizadoParaSujeto tipoDeRandomApariencia, TipoDeRandomizadoParaSujeto tipoDeRandomPersonalidad)
		{
			if (aparienciaDefault != null)
			{
				produciendo.aparienciaFisicaMapa = ProductorDeSujetosDeAparienciaFisicaFemenina.ProducirSujeto(aparienciaDefault, sourceAparienciaNivel, dummy, tipoDeRandomApariencia) as SujetoIdentificableAlteradoresAparienciaFemeninos;
			}
			if (personalidadDefault != null)
			{
				produciendo.personalidadMapa = ProductorDeSujetosDePersonalidadFemenina.ProducirSujeto(personalidadDefault, sourcePersonalidadNivel, dummy, tipoDeRandomPersonalidad) as SujetoIdentificableAlteradoresPersonalidadFemeninos;
			}
		}

		public static void DestriurSujetoNpc(UnityEngine.Object posibleSujeto)
		{
			if (!(posibleSujeto == null) && !TValleEditorTools.IsPersistent(posibleSujeto) && posibleSujeto is ISujetoIdentificableNpc sujetoIdentificableNpc)
			{
				sujetoIdentificableNpc.Destruir();
			}
		}

		public static ISujetoIdentificableNpc ProducirSujetoNpcConOverride(SujetoIdentificableNpcAlteradoresFemeninos @default, ISujetoNpcProductorDefaultOverrider m_DefaultOverrider, System.Random m_randomGen, string piscinaID, bool dummy, UnityEngine.Object context)
		{
			if (m_DefaultOverrider == null || dummy)
			{
				int valueOrDefault = ((@default.aparienciaFisica as ISujetoNivel)?.nivel).GetValueOrDefault();
				int valueOrDefault2 = ((@default.personalidad as ISujetoNivel)?.nivel).GetValueOrDefault();
				return ProducirSujetoNpcConOverride((valueOrDefault > 0) ? TipoDeRandomizadoParaSujeto.nerfed : TipoDeRandomizadoParaSujeto.guiada, (valueOrDefault2 > 0) ? TipoDeRandomizadoParaSujeto.nerfed : TipoDeRandomizadoParaSujeto.guiada, @default, m_DefaultOverrider, m_randomGen, piscinaID, dummy, context);
			}
			SujetoIdentificableNpcAlteradoresFemeninos sujetoIdentificableNpcAlteradoresFemeninos = m_DefaultOverrider.GetDefault<SujetoIdentificableNpcAlteradoresFemeninos>(piscinaID);
			int valueOrDefault3 = ((sujetoIdentificableNpcAlteradoresFemeninos.aparienciaFisica as ISujetoNivel)?.nivel).GetValueOrDefault();
			int valueOrDefault4 = ((sujetoIdentificableNpcAlteradoresFemeninos.personalidad as ISujetoNivel)?.nivel).GetValueOrDefault();
			return ProducirSujetoNpcConOverride((valueOrDefault3 > 0) ? TipoDeRandomizadoParaSujeto.nerfed : TipoDeRandomizadoParaSujeto.guiada, (valueOrDefault4 > 0) ? TipoDeRandomizadoParaSujeto.nerfed : TipoDeRandomizadoParaSujeto.guiada, @default, m_DefaultOverrider, m_randomGen, piscinaID, dummy, context);
		}

		public static ISujetoIdentificableNpc ProducirSujetoNpcConOverride(TipoDeRandomizadoParaSujeto tipoDeRandomizadoApariencia, TipoDeRandomizadoParaSujeto tipoDeRandomizadoPersonalidad, SujetoIdentificableNpcAlteradoresFemeninos @default, ISujetoNpcProductorDefaultOverrider m_DefaultOverrider, System.Random m_randomGen, string piscinaID, bool dummy, UnityEngine.Object context)
		{
			if (m_DefaultOverrider == null || dummy)
			{
				return ProducirSujetoNpc(tipoDeRandomizadoApariencia, tipoDeRandomizadoPersonalidad, @default, m_randomGen, dummy, context);
			}
			SujetoIdentificableNpcAlteradoresFemeninos sujetoIdentificableNpcAlteradoresFemeninos = m_DefaultOverrider.GetDefault<SujetoIdentificableNpcAlteradoresFemeninos>(piscinaID);
			int valueOrDefault = ((sujetoIdentificableNpcAlteradoresFemeninos.aparienciaFisica as ISujetoNivel)?.nivel).GetValueOrDefault();
			int valueOrDefault2 = ((sujetoIdentificableNpcAlteradoresFemeninos.personalidad as ISujetoNivel)?.nivel).GetValueOrDefault();
			return ProducirSujetoNpc(m_randomGen, valueOrDefault, valueOrDefault2, sujetoIdentificableNpcAlteradoresFemeninos.aparienciaFisica, sujetoIdentificableNpcAlteradoresFemeninos.personalidad, dummy, tipoDeRandomizadoApariencia, tipoDeRandomizadoPersonalidad);
		}

		public static ISujetoIdentificableNpc ProducirSujetoNpc(TipoDeRandomizadoParaSujeto tipoDeRandomizadoApariencia, TipoDeRandomizadoParaSujeto tipoDeRandomizadoPersonalidad, SujetoIdentificableNpcAlteradoresFemeninos @default, System.Random m_randomGen, bool dummy, UnityEngine.Object context)
		{
			int valueOrDefault = ((@default.aparienciaFisica as ISujetoNivel)?.nivel).GetValueOrDefault();
			int valueOrDefault2 = ((@default.personalidad as ISujetoNivel)?.nivel).GetValueOrDefault();
			Debug.Log("usando @default mapa de npc en lugar de overrider", context);
			return ProducirSujetoNpc(m_randomGen, valueOrDefault, valueOrDefault2, @default.aparienciaFisica, @default.personalidad, dummy, tipoDeRandomizadoApariencia, tipoDeRandomizadoPersonalidad);
		}

		void ISujetoNpcProductor<ISujetoIdentificableNpc>.DestriurSujetoNpc(UnityEngine.Object posibleSujeto)
		{
			DestriurSujetoNpc(posibleSujeto);
		}

		public ISujetoIdentificableNpc ProducirSujetoNpc(bool dummy)
		{
			return ProducirSujetoNpcConOverride(@default, m_DefaultOverrider, m_randomGen, m_piscina.ID, dummy, this);
		}

		public ISujetoIdentificableNpc ProducirSujetoNpc(TipoDeRandomizadoParaSujeto tipoDeRandomizadoApariencia, TipoDeRandomizadoParaSujeto tipoDeRandomizadoPersonalidad, bool dummy)
		{
			return ProducirSujetoNpcConOverride(tipoDeRandomizadoApariencia, tipoDeRandomizadoPersonalidad, @default, m_DefaultOverrider, m_randomGen, m_piscina.ID, dummy, this);
		}

		ISujetoIdentificableNpc ISujetoNpcProductor<ISujetoIdentificableNpc>.DeepInstantiate(ISujetoIdentificableNpc original)
		{
			return DeepInstantiate(original);
		}

		public void Init()
		{
			if (!base.isAwaken)
			{
				ManualAwake();
			}
			m_piscina = GetComponent<IPiscinaDeSujetosNPCs<ISujetoIdentificableNpc, ISujetoIdentificable>>();
			if (m_piscina == null)
			{
				throw new ArgumentNullException("m_piscina", "m_piscina null reference.");
			}
			m_randomGen = new System.Random(Guid.NewGuid().GetHashCode());
			if (@default == null)
			{
				throw new ArgumentNullException("someObject", "someObject null reference.");
			}
			if (@default == null)
			{
				throw new ArgumentNullException("@default", "@default null reference.");
			}
			m_DefaultOverrider = GetComponent<ISujetoNpcProductorDefaultOverrider>();
		}
	}
}

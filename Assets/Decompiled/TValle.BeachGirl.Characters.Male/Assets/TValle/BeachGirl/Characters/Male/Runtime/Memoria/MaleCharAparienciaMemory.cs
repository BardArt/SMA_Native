using System;
using Assets._ReusableScripts.CuchiCuchi;
using Assets._ReusableScripts.CuchiCuchi.Characters.Memorias.Abstracts;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores;
using Assets._ReusableScripts.CuchiCuchi.Chars.Memorias;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Characters.Alteradores.Holders.Masculinos;
using Assets._ReusableScripts.Globales.Mapas;

namespace Assets.TValle.BeachGirl.Characters.Male.Runtime.Memoria
{
	public class MaleCharAparienciaMemory : SingleControllerDeMemoriaDeCharacter
	{
		public const string MemID = "Stats";

		private AlteradoresDeCharacterMasculino m_AlteradoresDeCharacterMasculino;

		private AlteracionesDependientesDeMaleDeMeshGeneral m_AlteracionesDependientesDeMaleDeMeshGeneral;

		protected override string nodeID => "Stats";

		public static int GetBuildInOutfit(string personajeID)
		{
			return MemoriaDeCharacterBase.LeerIntFromNonVolatil(personajeID, "Stats", "Conjunto", 0);
		}

		public static void RegistrarBuildInOutfit(string personajeID, int outfitIndex)
		{
			MemoriaDeCharacterBase.RegistrarToNonVolatil(personajeID, "Stats", "Conjunto", outfitIndex);
		}

		public static void BorrarBuildInOutfit(string personajeID)
		{
			MemoriaDeCharacterBase.BorrarFromNonVolatil(personajeID, "Stats", "Conjunto");
		}

		public static void Registrar(string personajeID, float fat, float thin, float muscle, float old, float s, float v, float h, float height, float package, float dickSize, float dickGirth, float dickStiffness)
		{
			MapaDeMaleBlendShapes instance = MapaSingleton<MapaDeMaleBlendShapes>.instance;
			MemoriaDeCharacterBase.RegistrarToNonVolatil(personajeID, "Stats", instance.fat, fat);
			MemoriaDeCharacterBase.RegistrarToNonVolatil(personajeID, "Stats", instance.thin, thin);
			MemoriaDeCharacterBase.RegistrarToNonVolatil(personajeID, "Stats", instance.muscle, muscle);
			MemoriaDeCharacterBase.RegistrarToNonVolatil(personajeID, "Stats", instance.old, old);
			MemoriaDeCharacterBase.RegistrarToNonVolatil(personajeID, "Stats", "S", s);
			MemoriaDeCharacterBase.RegistrarToNonVolatil(personajeID, "Stats", "V", v);
			MemoriaDeCharacterBase.RegistrarToNonVolatil(personajeID, "Stats", "H", h);
			MemoriaDeCharacterBase.RegistrarToNonVolatil(personajeID, "Stats", "Height", height);
			MemoriaDeCharacterBase.RegistrarToNonVolatil(personajeID, "Stats", instance.package, package);
			MemoriaDeCharacterBase.RegistrarToNonVolatil(personajeID, "Stats", "DickSize", dickSize);
			MemoriaDeCharacterBase.RegistrarToNonVolatil(personajeID, "Stats", "DickGirth", dickGirth);
			MemoriaDeCharacterBase.RegistrarToNonVolatil(personajeID, "Stats", "DickStiffness", dickStiffness);
		}

		public static void RegistrarPleasure(string personajeID, float pleasureGain, float pleasureInterExp, float pleasureInterInc, float pleasureMaxValue)
		{
			MemoriaDeCharacterBase.RegistrarToNonVolatil(personajeID, "Stats", "PleasureGain", pleasureGain);
			MemoriaDeCharacterBase.RegistrarToNonVolatil(personajeID, "Stats", "PleasureInterExp", pleasureInterExp);
			MemoriaDeCharacterBase.RegistrarToNonVolatil(personajeID, "Stats", "PleasureInterInc", pleasureInterInc);
			MemoriaDeCharacterBase.RegistrarToNonVolatil(personajeID, "Stats", "PleasureMaxValue", pleasureMaxValue);
		}

		public static void RegistrarEyaculation(string personajeID, float eyaculacionContraciones, float eyaculacionCantidad)
		{
			MemoriaDeCharacterBase.RegistrarToNonVolatil(personajeID, "Stats", "EyaculacionContraciones", eyaculacionContraciones);
			MemoriaDeCharacterBase.RegistrarToNonVolatil(personajeID, "Stats", "EyaculacionCantidad", eyaculacionCantidad);
		}

		public static void Borrar(string personajeID)
		{
			MapaDeMaleBlendShapes instance = MapaSingleton<MapaDeMaleBlendShapes>.instance;
			MemoriaDeCharacterBase.BorrarFromNonVolatil(personajeID, "Stats", instance.fat);
			MemoriaDeCharacterBase.BorrarFromNonVolatil(personajeID, "Stats", instance.thin);
			MemoriaDeCharacterBase.BorrarFromNonVolatil(personajeID, "Stats", instance.muscle);
			MemoriaDeCharacterBase.BorrarFromNonVolatil(personajeID, "Stats", instance.old);
			MemoriaDeCharacterBase.BorrarFromNonVolatil(personajeID, "Stats", "S");
			MemoriaDeCharacterBase.BorrarFromNonVolatil(personajeID, "Stats", "V");
			MemoriaDeCharacterBase.BorrarFromNonVolatil(personajeID, "Stats", "H");
			MemoriaDeCharacterBase.BorrarFromNonVolatil(personajeID, "Stats", "Height");
			MemoriaDeCharacterBase.BorrarFromNonVolatil(personajeID, "Stats", instance.package);
			MemoriaDeCharacterBase.BorrarFromNonVolatil(personajeID, "Stats", "DickSize");
			MemoriaDeCharacterBase.BorrarFromNonVolatil(personajeID, "Stats", "DickGirth");
			MemoriaDeCharacterBase.BorrarFromNonVolatil(personajeID, "Stats", "DickStiffness");
		}

		public static void BorrarPleasure(string personajeID)
		{
			MemoriaDeCharacterBase.BorrarFromNonVolatil(personajeID, "Stats", "PleasureGain");
			MemoriaDeCharacterBase.BorrarFromNonVolatil(personajeID, "Stats", "PleasureInterExp");
			MemoriaDeCharacterBase.BorrarFromNonVolatil(personajeID, "Stats", "PleasureInterInc");
			MemoriaDeCharacterBase.BorrarFromNonVolatil(personajeID, "Stats", "PleasureMaxValue");
		}

		public static void BorrarEyaculation(string personajeID)
		{
			MemoriaDeCharacterBase.BorrarFromNonVolatil(personajeID, "Stats", "EyaculacionContraciones");
			MemoriaDeCharacterBase.BorrarFromNonVolatil(personajeID, "Stats", "EyaculacionCantidad");
		}

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_AlteradoresDeCharacterMasculino = this.GetComponentEnRoot<AlteradoresDeCharacterMasculino>();
			if (m_AlteradoresDeCharacterMasculino == null)
			{
				throw new ArgumentNullException("m_AlteradoresDeCharacterMasculino", "m_AlteradoresDeCharacterMasculino null reference.");
			}
			m_AlteracionesDependientesDeMaleDeMeshGeneral = this.GetComponentEnRoot<AlteracionesDependientesDeMaleDeMeshGeneral>();
			if (m_AlteracionesDependientesDeMaleDeMeshGeneral == null)
			{
				throw new ArgumentNullException("m_AlteracionesDependientesDeMaleDeMeshGeneral", "m_AlteracionesDependientesDeMaleDeMeshGeneral null reference.");
			}
		}

		public override void LoadFromMemory()
		{
			MapaDeMaleBlendShapes instance = MapaSingleton<MapaDeMaleBlendShapes>.instance;
			m_AlteradoresDeCharacterMasculino.ForzarAlteradoresToStart();
			m_AlteracionesDependientesDeMaleDeMeshGeneral.ForzarAlteradoresToStart();
			m_AlteradoresDeCharacterMasculino.alteradorDeFatValor = m_memoria.FindDataFloat(instance.fat, 0f);
			m_AlteradoresDeCharacterMasculino.alteradorDeThinValor = m_memoria.FindDataFloat(instance.thin, 0f);
			m_AlteradoresDeCharacterMasculino.alteradorDeMuscleValor = m_memoria.FindDataFloat(instance.muscle, 0f);
			m_AlteradoresDeCharacterMasculino.alteradorDeOldValor = m_memoria.FindDataFloat(instance.old, 0f);
			m_AlteradoresDeCharacterMasculino.skinSaturationMod = m_memoria.FindDataFloat("S", 1f);
			m_AlteradoresDeCharacterMasculino.skinValueMod = m_memoria.FindDataFloat("V", 1f);
			m_AlteradoresDeCharacterMasculino.skinHueMod = m_memoria.FindDataFloat("H", 1f);
			m_AlteracionesDependientesDeMaleDeMeshGeneral.alteradorDeEscalaValor = m_memoria.FindDataFloat("Height", 50f);
			m_AlteradoresDeCharacterMasculino.alteradorDePackageValor = m_memoria.FindDataFloat(instance.package, 0f);
			m_AlteradoresDeCharacterMasculino.alteradorDePenisSizeValor = m_memoria.FindDataFloat("DickSize", 50f);
			m_AlteradoresDeCharacterMasculino.alteradorDePenisGirthValor = m_memoria.FindDataFloat("DickGirth", 50f);
			m_AlteradoresDeCharacterMasculino.alteradorDePenisStiffnessValor = m_memoria.FindDataFloat("DickStiffness", 50f);
			m_AlteradoresDeCharacterMasculino.alteradorDePleasureGainValor = m_memoria.FindDataFloat("PleasureGain", 50f);
			m_AlteradoresDeCharacterMasculino.alteradorDePleasureIntervalExpandValor = m_memoria.FindDataFloat("PleasureInterExp", 50f);
			m_AlteradoresDeCharacterMasculino.alteradorDePleasureIntervalIncreaseValor = m_memoria.FindDataFloat("PleasureInterInc", 50f);
			m_AlteradoresDeCharacterMasculino.alteradorDePleasureMaxValueValor = m_memoria.FindDataFloat("PleasureMaxValue", 50f);
			m_AlteradoresDeCharacterMasculino.alteradorDeEyaculacionContracionesValor = m_memoria.FindDataFloat("EyaculacionContraciones", 50f);
			m_AlteradoresDeCharacterMasculino.alteradorDeEyaculacionCantidadValor = m_memoria.FindDataFloat("EyaculacionCantidad", 50f);
		}

		public override void SaveToMemory()
		{
			MapaDeMaleBlendShapes instance = MapaSingleton<MapaDeMaleBlendShapes>.instance;
			m_memoria.AddData(instance.fat, m_AlteradoresDeCharacterMasculino.alteradorDeFatValor);
			m_memoria.AddData(instance.thin, m_AlteradoresDeCharacterMasculino.alteradorDeThinValor);
			m_memoria.AddData(instance.muscle, m_AlteradoresDeCharacterMasculino.alteradorDeMuscleValor);
			m_memoria.AddData(instance.old, m_AlteradoresDeCharacterMasculino.alteradorDeOldValor);
			m_memoria.AddData("S", m_AlteradoresDeCharacterMasculino.skinSaturationMod);
			m_memoria.AddData("V", m_AlteradoresDeCharacterMasculino.skinValueMod);
			m_memoria.AddData("H", m_AlteradoresDeCharacterMasculino.skinHueMod);
			m_memoria.AddData("Height", m_AlteracionesDependientesDeMaleDeMeshGeneral.alteradorDeEscalaValor);
			m_memoria.AddData(instance.package, m_AlteradoresDeCharacterMasculino.alteradorDePackageValor);
			m_memoria.AddData("DickSize", m_AlteradoresDeCharacterMasculino.alteradorDePenisSizeValor);
			m_memoria.AddData("DickGirth", m_AlteradoresDeCharacterMasculino.alteradorDePenisGirthValor);
			m_memoria.AddData("DickStiffness", m_AlteradoresDeCharacterMasculino.alteradorDePenisStiffnessValor);
			m_memoria.AddData("PleasureGain", m_AlteradoresDeCharacterMasculino.alteradorDePleasureGainValor);
			m_memoria.AddData("PleasureInterExp", m_AlteradoresDeCharacterMasculino.alteradorDePleasureIntervalExpandValor);
			m_memoria.AddData("PleasureInterInc", m_AlteradoresDeCharacterMasculino.alteradorDePleasureIntervalIncreaseValor);
			m_memoria.AddData("PleasureMaxValue", m_AlteradoresDeCharacterMasculino.alteradorDePleasureMaxValueValor);
			m_memoria.AddData("EyaculacionContraciones", m_AlteradoresDeCharacterMasculino.alteradorDeEyaculacionContracionesValor);
			m_memoria.AddData("EyaculacionCantidad", m_AlteradoresDeCharacterMasculino.alteradorDeEyaculacionCantidadValor);
		}
	}
}

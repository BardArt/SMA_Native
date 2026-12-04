using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.AI.Clases;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Clases.Abstracts;
using Assets._ReusableScripts.Globales.Updater;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.AI.Holders
{
	public sealed class AlteracionesDeTraitsDePersonalidad : HolderDeAlteradores<AlteradorDeTraitDePersonalidad>
	{
		public static readonly DiccionaryEnum<TraitHumano, string> nombresDeAlteradoresDeTraitHumanoTodos;

		public static readonly DiccionaryEnum<TraitHumano, string> nombresDeAlteradoresDeTraitHumanoServicing;

		public static readonly DiccionaryEnum<TraitHumano, string> nombresDeAlteradoresDeTraitHumanoGustosPorHombres;

		private Personalidad m_Personalidad;

		private FemaleSimpleAi m_FemaleSimpleAi;

		private bool flagToSetTraits;

		protected override GlobalUpdater.UpdateType updateType => GlobalUpdater.UpdateType.update2;

		public static float HumanTraitScoreToMod(HumanTraitScore score)
		{
			return AlteradorDeEnumValueConZero<HumanTraitScore>.EnumToMod(score, AlteradorDeEnumValueConZero<HumanTraitScore>.count);
		}

		public static int ModToIndex(float mod)
		{
			return AlteradorDeEnumValueBasePara100Max.ModToIndex(mod, AlteradorDeEnumValueConZero<HumanTraitScore>.count);
		}

		unsafe static AlteracionesDeTraitsDePersonalidad()
		{
			nombresDeAlteradoresDeTraitHumanoTodos = new DiccionaryEnum<TraitHumano, string>((TraitHumano r) => (int)r);
			foreach (int item in typeof(TraitHumano).GetEnumValoresInt())
			{
				string value = "Personalidad_TraitHumano_" + *(TraitHumano*)(&item);
				nombresDeAlteradoresDeTraitHumanoTodos.Add((TraitHumano)item, value);
			}
			nombresDeAlteradoresDeTraitHumanoServicing = new DiccionaryEnum<TraitHumano, string>((TraitHumano r) => (int)r);
			foreach (int item2 in TraitHumanoHelper.traitsDeServicing)
			{
				string value2 = "Personalidad_TraitHumano_" + *(TraitHumano*)(&item2);
				nombresDeAlteradoresDeTraitHumanoServicing.Add((TraitHumano)item2, value2);
			}
			nombresDeAlteradoresDeTraitHumanoGustosPorHombres = new DiccionaryEnum<TraitHumano, string>((TraitHumano r) => (int)r);
			foreach (int traitsDeGustosPorHombre in TraitHumanoHelper.traitsDeGustosPorHombres)
			{
				string value3 = "Personalidad_TraitHumano_" + *(TraitHumano*)(&traitsDeGustosPorHombre);
				nombresDeAlteradoresDeTraitHumanoGustosPorHombres.Add((TraitHumano)traitsDeGustosPorHombre, value3);
			}
		}

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_Personalidad = this.GetComponentEnRoot<Personalidad>();
			if (m_Personalidad == null)
			{
				throw new ArgumentNullException("m_Personalidad", "m_Personalidad null reference.");
			}
			m_FemaleSimpleAi = this.GetComponentEnRoot<FemaleSimpleAi>();
			if (m_FemaleSimpleAi == null)
			{
				throw new ArgumentNullException("m_FemaleSimpleAi", "m_FemaleSimpleAi null reference.");
			}
		}

		protected override void InstanciarAlteradores(List<AlteradorDeTraitDePersonalidad> resultado)
		{
			foreach (int trait in typeof(TraitHumano).GetEnumValoresInt())
			{
				Func<HumanTraitScore> enumGetter = () => m_Personalidad.GetTraitScore((TraitHumano)trait);
				Action<HumanTraitScore> enumSetter = delegate(HumanTraitScore s)
				{
					m_Personalidad.SetTraitScore((TraitHumano)trait, s);
					flagToSetTraits = true;
				};
				AlteradorDeTraitDePersonalidad item = new AlteradorDeTraitDePersonalidad(nombresDeAlteradoresDeTraitHumanoTodos[(TraitHumano)trait], this, enumGetter, enumSetter);
				resultado.Add(item);
			}
		}

		public override void OnUpdateEvent1()
		{
			base.OnUpdateEvent1();
			if (flagToSetTraits)
			{
				m_FemaleSimpleAi.ApplyTraits();
				flagToSetTraits = false;
			}
		}
	}
}

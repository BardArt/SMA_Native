using System.Collections.Generic;
using Assets.Base.Controllers;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers;
using Assets._ReusableScripts.CuchiCuchi.Holes.Internals.Controlladores;
using Assets._ReusableScripts.CuchiCuchi.Holes.Internals.Controlladores.Pieles;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Characters.Alteradores.Holders.CondicionesMedicas
{
	public class AlteracionesDeCondicionesMedicas : HolderPentaDeAlteradores<AlteradorGenericoDirectoDual, AlteradorGenericoDirectoQuadruple, AlteradorGenericoDirectoQuintuple, AlteradorGenericoDirectoSextuple, AlteradorGenericoDirectoSeptuple>
	{
		public const float cutOff = 0.75f;

		public const float cutOffOutPower = 6f;

		protected override GlobalUpdater.UpdateType updateType => GlobalUpdater.UpdateType.onAI3;

		protected override GlobalUpdater.UpdateType? updateTypeB => updateType;

		protected override GlobalUpdater.UpdateType? updateTypeC => updateType;

		protected override GlobalUpdater.UpdateType? updateTypeE => updateType;

		protected override GlobalUpdater.UpdateType? updateTypeD => updateType;

		public static float GetSickessLvl(float sickesWeight)
		{
			return Mathf.InverseLerp(0.75f, 1f, sickesWeight).OutPow(6f);
		}

		protected override void InstanciarAlteradores(List<AlteradorGenericoDirectoDual> resultado)
		{
			TemperaturaCorporal componentEnCharacter = this.GetComponentEnCharacter<TemperaturaCorporal>();
			ModificadorDeFloat fiebreAdding;
			if (componentEnCharacter != null)
			{
				fiebreAdding = componentEnCharacter.fiebreWeightModificable.ObtenerModificadorNotNull(this);
				AlteradorGenericoDirectoDual item = new AlteradorGenericoDirectoDual(DiccionarioDeNombresDeAlteradoresFemeninos.Sick_Fiebre, this, Setter, 0f, 1f, 0f, 1f);
				resultado.Add(item);
			}
			ControlladorDeIntestinesPiel componentEnCharacter2 = this.GetComponentEnCharacter<ControlladorDeIntestinesPiel>();
			ModificadorDeFloat n3;
			ModificadorDeFloat n4;
			ModificadorDeFloat s3;
			ModificadorDeFloat s4;
			if (componentEnCharacter != null)
			{
				n3 = componentEnCharacter2.veinsVisibility3.ObtenerModificadorNotNull(this);
				n4 = componentEnCharacter2.veinsVisibility4.ObtenerModificadorNotNull(this);
				s3 = componentEnCharacter2.veinsScale3.ObtenerModificadorNotNull(this);
				s4 = componentEnCharacter2.veinsScale4.ObtenerModificadorNotNull(this);
				AlteradorGenericoDirectoDual item2 = new AlteradorGenericoDirectoDual(DiccionarioDeNombresDeAlteradoresFemeninos.Sick_MucosalVascularProminence, this, Setter2, 0f, 1f, 0f, 1f);
				resultado.Add(item2);
			}
			void Setter(float a, float b)
			{
				float sickessLvl = GetSickessLvl(a);
				fiebreAdding.valor.valor = b * sickessLvl;
			}
			void Setter2(float a, float b)
			{
				float sickessLvl = GetSickessLvl(a);
				n3.valor.valor = (n4.valor.valor = Mathf.Lerp(1f, 4f, b * sickessLvl));
				s3.valor.valor = (s4.valor.valor = Mathf.Lerp(1f, 0.5f, b * sickessLvl));
			}
		}

		protected override void InstanciarAlteradoresB(List<AlteradorGenericoDirectoQuadruple> resultado)
		{
			ControlladorDeShapeDeAmigdalas componentEnCharacter = this.GetComponentEnCharacter<ControlladorDeShapeDeAmigdalas>();
			if (componentEnCharacter != null)
			{
				AddInternalsModsToResutlado(DiccionarioDeNombresDeAlteradoresFemeninos.Sick_Amigdalitis, componentEnCharacter, this, resultado, "FACE_AmigInflaA", "FACE_AmigInflaB", "FACE_AmigInflaC");
			}
			ControlladorDeShapeDeInternalOrgans componentEnCharacter2 = this.GetComponentEnCharacter<ControlladorDeShapeDeInternalOrgans>();
			if (componentEnCharacter2 != null)
			{
				AddInternalsModsToResutlado(DiccionarioDeNombresDeAlteradoresFemeninos.Sick_Constripacion, componentEnCharacter2, this, resultado, "BODY_ConstipationA", "BODY_ConstipationB", "BODY_ConstipationC");
				AddInternalsModsToResutlado(DiccionarioDeNombresDeAlteradoresFemeninos.Sick_ColonIrritable, componentEnCharacter2, this, resultado, "BODY_ColonIrritadoA", "BODY_ColonIrritadoB", "BODY_ColonIrritadoC");
			}
			ControlladorDeShapeDeAnusInternals componentEnCharacter3 = this.GetComponentEnCharacter<ControlladorDeShapeDeAnusInternals>();
			if (componentEnCharacter3 != null)
			{
				AddInternalsModsToResutlado(DiccionarioDeNombresDeAlteradoresFemeninos.Sick_Hemorroides, componentEnCharacter3, this, resultado, "Hemo1", "Hemo2", "Hemo3");
			}
		}

		protected override void InstanciarAlteradoresC(List<AlteradorGenericoDirectoQuintuple> resultado)
		{
			ControlladorDeShapeDeInternalOrgans componentEnCharacter = this.GetComponentEnCharacter<ControlladorDeShapeDeInternalOrgans>();
			if (componentEnCharacter != null)
			{
				AddInternalsModsToResutlado(DiccionarioDeNombresDeAlteradoresFemeninos.Sick_FibrocysticBreast, componentEnCharacter, this, resultado, "BODY_BreastQuisteA", "BODY_BreastQuisteB", "BODY_BreastQuisteC", "BODY_BreastQuisteD");
			}
			ControlladorDeShapeDeVagInternals componentEnCharacter2 = this.GetComponentEnCharacter<ControlladorDeShapeDeVagInternals>();
			if (componentEnCharacter2 != null)
			{
				AddInternalsModsToResutlado(DiccionarioDeNombresDeAlteradoresFemeninos.Sick_FornixSwelling, componentEnCharacter2, this, resultado, "FornixSwelling1", "FornixSwelling2", "FornixSwelling3", "FornixSwelling4");
			}
		}

		protected override void InstanciarAlteradoresD(List<AlteradorGenericoDirectoSextuple> resultado)
		{
			ControlladorDeShapeDeVagInternals componentEnCharacter = this.GetComponentEnCharacter<ControlladorDeShapeDeVagInternals>();
			if (componentEnCharacter != null)
			{
				AddInternalsModsToResutlado(DiccionarioDeNombresDeAlteradoresFemeninos.Sick_VaginalCyst, componentEnCharacter, this, resultado, "Swelling1", "Swelling2", "Swelling3", "Swelling4", "Swelling5");
				AddInternalsModsToResutlado(DiccionarioDeNombresDeAlteradoresFemeninos.Sick_NabothianCysts, componentEnCharacter, this, resultado, "Nabothian1", "Nabothian2", "Nabothian3", "Nabothian4", "Nabothian5");
			}
		}

		protected override void InstanciarAlteradoresE(List<AlteradorGenericoDirectoSeptuple> resultado)
		{
			ControlladorDeShapeDeAnusInternals componentEnCharacter = this.GetComponentEnCharacter<ControlladorDeShapeDeAnusInternals>();
			if (componentEnCharacter != null)
			{
				AddInternalsModsToResutlado(DiccionarioDeNombresDeAlteradoresFemeninos.Sick_MucosalIrregularity, componentEnCharacter, this, resultado, "Irregular1", "Irregular2", "Irregular3", "Irregular4", "Irregular5", "Irregular6");
			}
		}

		private static void AddInternalsModsToResutlado(string alterName, ControllerGenericoDeShapesKey controller, HolderDeAlteradores holder, List<AlteradorGenericoDirectoQuadruple> resultado, params string[] shapes)
		{
			ControllerGenericoDeShapesKey.ShapeKeyValores bS = controller.GetModificablesDeShape(shapes[0]);
			ControllerGenericoDeShapesKey.ShapeKeyValores cS = controller.GetModificablesDeShape(shapes[1]);
			ControllerGenericoDeShapesKey.ShapeKeyValores dS = controller.GetModificablesDeShape(shapes[2]);
			AlteradorGenericoDirectoQuadruple item = new AlteradorGenericoDirectoQuadruple(alterName, holder, Setter, 0f, 100f, 0f, 100f, 0f, 100f, 0f, 100f);
			resultado.Add(item);
			void Setter(float a, float b, float c, float d)
			{
				float sickessLvl = GetSickessLvl(a / 100f);
				bS.ForceNewValue(b * sickessLvl, normalizar: false);
				cS.ForceNewValue(c * sickessLvl, normalizar: false);
				dS.ForceNewValue(d * sickessLvl, normalizar: false);
			}
		}

		private static void AddInternalsModsToResutlado(string alterName, ControllerGenericoDeShapesKey controller, HolderDeAlteradores holder, List<AlteradorGenericoDirectoQuintuple> resultado, params string[] shapes)
		{
			ControllerGenericoDeShapesKey.ShapeKeyValores bS = controller.GetModificablesDeShape(shapes[0]);
			ControllerGenericoDeShapesKey.ShapeKeyValores cS = controller.GetModificablesDeShape(shapes[1]);
			ControllerGenericoDeShapesKey.ShapeKeyValores dS = controller.GetModificablesDeShape(shapes[2]);
			ControllerGenericoDeShapesKey.ShapeKeyValores eS = controller.GetModificablesDeShape(shapes[3]);
			AlteradorGenericoDirectoQuintuple item = new AlteradorGenericoDirectoQuintuple(alterName, holder, Setter, 0f, 100f, 0f, 100f, 0f, 100f, 0f, 100f, 0f, 100f);
			resultado.Add(item);
			void Setter(float a, float b, float c, float d, float e)
			{
				float sickessLvl = GetSickessLvl(a / 100f);
				bS.ForceNewValue(b * sickessLvl, normalizar: false);
				cS.ForceNewValue(c * sickessLvl, normalizar: false);
				dS.ForceNewValue(d * sickessLvl, normalizar: false);
				eS.ForceNewValue(e * sickessLvl, normalizar: false);
			}
		}

		private static void AddInternalsModsToResutlado(string alterName, ControllerGenericoDeShapesKey controller, HolderDeAlteradores holder, List<AlteradorGenericoDirectoSextuple> resultado, params string[] shapes)
		{
			ControllerGenericoDeShapesKey.ShapeKeyValores bS = controller.GetModificablesDeShape(shapes[0]);
			ControllerGenericoDeShapesKey.ShapeKeyValores cS = controller.GetModificablesDeShape(shapes[1]);
			ControllerGenericoDeShapesKey.ShapeKeyValores dS = controller.GetModificablesDeShape(shapes[2]);
			ControllerGenericoDeShapesKey.ShapeKeyValores eS = controller.GetModificablesDeShape(shapes[3]);
			ControllerGenericoDeShapesKey.ShapeKeyValores fS = controller.GetModificablesDeShape(shapes[4]);
			AlteradorGenericoDirectoSextuple item = new AlteradorGenericoDirectoSextuple(alterName, holder, Setter, 0f, 100f, 0f, 100f, 0f, 100f, 0f, 100f, 0f, 100f, 0f, 100f);
			resultado.Add(item);
			void Setter(float a, float b, float c, float d, float e, float f)
			{
				float sickessLvl = GetSickessLvl(a / 100f);
				bS.ForceNewValue(b * sickessLvl, normalizar: false);
				cS.ForceNewValue(c * sickessLvl, normalizar: false);
				dS.ForceNewValue(d * sickessLvl, normalizar: false);
				eS.ForceNewValue(e * sickessLvl, normalizar: false);
				fS.ForceNewValue(f * sickessLvl, normalizar: false);
			}
		}

		private static void AddInternalsModsToResutlado(string alterName, ControllerGenericoDeShapesKey controller, HolderDeAlteradores holder, List<AlteradorGenericoDirectoSeptuple> resultado, params string[] shapes)
		{
			ControllerGenericoDeShapesKey.ShapeKeyValores bS = controller.GetModificablesDeShape(shapes[0]);
			ControllerGenericoDeShapesKey.ShapeKeyValores cS = controller.GetModificablesDeShape(shapes[1]);
			ControllerGenericoDeShapesKey.ShapeKeyValores dS = controller.GetModificablesDeShape(shapes[2]);
			ControllerGenericoDeShapesKey.ShapeKeyValores eS = controller.GetModificablesDeShape(shapes[3]);
			ControllerGenericoDeShapesKey.ShapeKeyValores fS = controller.GetModificablesDeShape(shapes[4]);
			ControllerGenericoDeShapesKey.ShapeKeyValores gS = controller.GetModificablesDeShape(shapes[5]);
			AlteradorGenericoDirectoSeptuple item = new AlteradorGenericoDirectoSeptuple(alterName, holder, Setter, 0f, 100f, 0f, 100f, 0f, 100f, 0f, 100f, 0f, 100f, 0f, 100f, 0f, 100f);
			resultado.Add(item);
			void Setter(float a, float b, float c, float d, float e, float f, float g)
			{
				float sickessLvl = GetSickessLvl(a / 100f);
				bS.ForceNewValue(b * sickessLvl, normalizar: false);
				cS.ForceNewValue(c * sickessLvl, normalizar: false);
				dS.ForceNewValue(d * sickessLvl, normalizar: false);
				eS.ForceNewValue(e * sickessLvl, normalizar: false);
				fS.ForceNewValue(f * sickessLvl, normalizar: false);
				gS.ForceNewValue(g * sickessLvl, normalizar: false);
			}
		}

		public override void OnMissingInMap(IReadOnlyDictionary<string, Alterador> missing)
		{
			base.OnMissingInMap(missing);
			if (missing.TryGetValue(DiccionarioDeNombresDeAlteradoresFemeninos.Sick_Amigdalitis, out var value))
			{
				value.SetRandomValue((0f, 1f, 1f), (0.1f, 1f, 0.5f), (0.1f, 1f, 0.5f), (0.1f, 1f, 0.5f));
			}
			if (missing.TryGetValue(DiccionarioDeNombresDeAlteradoresFemeninos.Sick_Constripacion, out value))
			{
				value.SetRandomValue((0f, 1f, 1f), (0.1f, 1f, 0.5f), (0.1f, 1f, 0.5f), (0.1f, 1f, 0.5f));
			}
			if (missing.TryGetValue(DiccionarioDeNombresDeAlteradoresFemeninos.Sick_ColonIrritable, out value))
			{
				value.SetRandomValue((0f, 1f, 1f), (0.1f, 1f, 0.5f), (0.1f, 1f, 0.5f), (0.1f, 1f, 0.5f));
			}
			if (missing.TryGetValue(DiccionarioDeNombresDeAlteradoresFemeninos.Sick_FibrocysticBreast, out value))
			{
				value.SetRandomValue((0f, 1f, 1f), (0.1f, 1f, 0.5f), (0.1f, 1f, 0.5f), (0.1f, 1f, 0.5f), (0.1f, 1f, 0.5f));
			}
			if (missing.TryGetValue(DiccionarioDeNombresDeAlteradoresFemeninos.Sick_Fiebre, out value))
			{
				value.SetRandomValue((0f, 1f, 1f), (0.25f, 1f, 0.5f));
			}
			if (missing.TryGetValue(DiccionarioDeNombresDeAlteradoresFemeninos.Sick_MucosalVascularProminence, out value))
			{
				value.SetRandomValue((0f, 1f, 1f), (0.1f, 1f, 0.5f));
			}
			if (missing.TryGetValue(DiccionarioDeNombresDeAlteradoresFemeninos.Sick_VaginalCyst, out value))
			{
				value.SetRandomValue((0f, 1f, 1f), (0.05f, 1f, 0.1f), (0.05f, 1f, 0.1f), (0.05f, 1f, 0.1f), (0.05f, 1f, 0.1f), (0.05f, 1f, 0.1f));
			}
			if (missing.TryGetValue(DiccionarioDeNombresDeAlteradoresFemeninos.Sick_Hemorroides, out value))
			{
				value.SetRandomValue((0f, 1f, 1f), (0.1f, 1f, 0.5f), (0.1f, 1f, 0.5f), (0.1f, 1f, 0.5f));
			}
			if (missing.TryGetValue(DiccionarioDeNombresDeAlteradoresFemeninos.Sick_NabothianCysts, out value))
			{
				value.SetRandomValue((0f, 1f, 1f), (0.1f, 1f, 0.5f), (0.1f, 1f, 0.5f), (0.1f, 1f, 0.5f), (0.1f, 1f, 0.5f), (0.1f, 1f, 0.5f));
			}
			if (missing.TryGetValue(DiccionarioDeNombresDeAlteradoresFemeninos.Sick_MucosalIrregularity, out value))
			{
				value.SetRandomValue((0f, 1f, 1f), (0.1f, 1f, 0.5f), (0.1f, 1f, 0.5f), (0.1f, 1f, 0.5f), (0.1f, 1f, 0.5f), (0.1f, 1f, 0.5f), (0.1f, 1f, 0.5f));
			}
			if (missing.TryGetValue(DiccionarioDeNombresDeAlteradoresFemeninos.Sick_FornixSwelling, out value))
			{
				value.SetRandomValue((0f, 1f, 1f), (0.1f, 1f, 0.5f), (0.1f, 1f, 0.5f), (0.1f, 1f, 0.5f), (0.1f, 1f, 0.5f));
			}
		}
	}
}

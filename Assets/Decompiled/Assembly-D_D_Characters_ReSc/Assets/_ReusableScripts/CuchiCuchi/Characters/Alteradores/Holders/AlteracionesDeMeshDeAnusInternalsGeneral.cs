using System.Collections.Generic;
using Assets.Base.Controllers;
using Assets._ReusableScripts.CuchiCuchi.Characters.Alteradores.Holders.Extenciones;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores;
using Assets._ReusableScripts.CuchiCuchi.Controllers;
using Assets._ReusableScripts.CuchiCuchi.Holes.Internals.Controlladores;
using Assets._ReusableScripts.CuchiCuchi.PhysicsAndBonesScripts;
using Assets._ReusableScripts.Globales.Updater;

namespace Assets._ReusableScripts.CuchiCuchi.Characters.Alteradores.Holders
{
	[LabelLocalizado("<i>Mesh:</i> Intestines", "US")]
	public class AlteracionesDeMeshDeAnusInternalsGeneral : HolderDualDeAlteradores<AlteradorGenericoSingle, AlteradorGenericoDirectoSingle>
	{
		protected override GlobalUpdater.UpdateType updateType => GlobalUpdater.UpdateType.onAI3;

		protected override GlobalUpdater.UpdateType? updateTypeB => null;

		protected override void InstanciarAlteradores(List<AlteradorGenericoSingle> resultado)
		{
			IAnusInternals componentEnCharacter = this.GetComponentEnCharacter<IAnusInternals>();
			if (componentEnCharacter != null)
			{
				ModificadorDeFloat m_modifcadorDeInternalScale = componentEnCharacter.scaleModificador.ObtenerModificadorNotNull(this);
				AlteradorGenericoSingle item = new AlteradorGenericoSingle(DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_Intestines, this, delegate(float v)
				{
					m_modifcadorDeInternalScale.valor.valor = v;
				}, () => 1f, 0.82f, 1.05f);
				resultado.Add(item);
			}
		}

		protected override void InstanciarAlteradoresB(List<AlteradorGenericoDirectoSingle> resultado)
		{
			AnusController componentEnCharacter = this.GetComponentEnCharacter<AnusController>();
			if (componentEnCharacter != null)
			{
				ModificadorDeFloat m_sumadorDeDesgasteMotionAnus = componentEnCharacter.motion.minimo.ObtenerModificadorNotNull(this);
				ModificadorDeFloat m_sumadorDeDesgasteProfundidadAnus = componentEnCharacter.profundidad.minimo.ObtenerModificadorNotNull(this);
				ModificadorDeFloat m_sumadorDeDesgasteAnchuraAnus = componentEnCharacter.anchura.minimo.ObtenerModificadorNotNull(this);
				resultado.Add(EXTHolderDeAlteradoresEXT.ProducirGenericoDirecto(this, DiccionarioDeNombresDeAlteradoresFemeninos.Controller_AnusDesgaste, delegate(float v)
				{
					m_sumadorDeDesgasteMotionAnus.valor.valor = v * 0.01f;
					m_sumadorDeDesgasteProfundidadAnus.valor.valor = v * 0.01f;
					m_sumadorDeDesgasteAnchuraAnus.valor.valor = v * 0.01f;
				}, 0f, 33.3f, applyOnEveryUpdate: false));
			}
			ControlladorDeShapeDeAnusInternals componentEnCharacter2 = this.GetComponentEnCharacter<ControlladorDeShapeDeAnusInternals>();
			if (componentEnCharacter2 != null)
			{
				AddInternalsModsToResutlado("AnusInternal.Shape1.In", DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_IntestinesVar1, componentEnCharacter2, this, resultado);
				AddInternalsModsToResutlado("AnusInternal.Shape2.In", DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_IntestinesVar2, componentEnCharacter2, this, resultado);
				AddInternalsModsToResutlado("AnusInternal.Shape3.In", DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_IntestinesVar3, componentEnCharacter2, this, resultado);
			}
		}

		private static void AddInternalsModsToResutlado(string shape, string alterName, ControlladorDeShapeDeAnusInternals controller, HolderDeAlteradores holder, List<AlteradorGenericoDirectoSingle> resultado)
		{
			ControllerGenericoDeShapesKey.ShapeKeyValores mod = controller.GetModificablesDeShape(shape);
			AlteradorGenericoDirectoSingle item = new AlteradorGenericoDirectoSingle(alterName, holder, delegate(float v)
			{
				mod.ForceNewValue(v, normalizar: false);
			}, 0f, 100f);
			resultado.Add(item);
		}

		public override void OnMissingInMap(IReadOnlyDictionary<string, Alterador> missing)
		{
			base.OnMissingInMap(missing);
			if (missing.TryGetValue(DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_Intestines, out var value))
			{
				value.SetRandomValue();
			}
			if (missing.TryGetValue(DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_IntestinesVar1, out value))
			{
				value.SetRandomValue(0.333f);
			}
			if (missing.TryGetValue(DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_IntestinesVar2, out value))
			{
				value.SetRandomValue(0.333f);
			}
			if (missing.TryGetValue(DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_IntestinesVar3, out value))
			{
				value.SetRandomValue(0.333f);
			}
		}
	}
}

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
	[LabelLocalizado("<i>Mesh:</i> Uterus", "US")]
	public class AlteracionesDeMeshDeVagInternalsGeneral : HolderTetraDeAlteradores<AlteradorGenericoSingle, AlteradorGenericoDirectoSingle, AlteradorGenericoDirectoSingle, AlteradorGenericoDirectoSingle>
	{
		protected override GlobalUpdater.UpdateType updateType => GlobalUpdater.UpdateType.onAI3;

		protected override GlobalUpdater.UpdateType? updateTypeB => null;

		protected override GlobalUpdater.UpdateType? updateTypeC => null;

		protected override GlobalUpdater.UpdateType? updateTypeD => null;

		protected override void InstanciarAlteradores(List<AlteradorGenericoSingle> resultado)
		{
			IVagInternals componentEnCharacter = this.GetComponentEnCharacter<IVagInternals>();
			if (componentEnCharacter != null)
			{
				ModificadorDeFloat m_modifcadorDeInternalScale = componentEnCharacter.scaleModificador.ObtenerModificadorNotNull(this);
				AlteradorGenericoSingle item = new AlteradorGenericoSingle(DiccionarioDeNombresDeAlteradoresFemeninos.Scale_Uterus, this, delegate(float v)
				{
					m_modifcadorDeInternalScale.valor.valor = v;
				}, () => 1f, 0.8f, 1.05f);
				resultado.Add(item);
			}
			ControlladorDeShapeDeVagInternals componentEnCharacter2 = this.GetComponentEnCharacter<ControlladorDeShapeDeVagInternals>();
			if (componentEnCharacter2 != null)
			{
				AddInternalsModsToResutlado("UterusSize_P", "UterusSize_N", DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_UterusThickness, componentEnCharacter2, this, resultado);
				AddInternalsModsToResutlado("CervixSize_P", "CervixSize_N", DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_CervixSize, componentEnCharacter2, this, resultado);
				AddInternalsModsToResutlado("CervixProyeccion_P", "CervixProyeccion_N", DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_CervixProyeccion, componentEnCharacter2, this, resultado);
			}
		}

		protected override void InstanciarAlteradoresB(List<AlteradorGenericoDirectoSingle> resultado)
		{
			VagController componentEnCharacter = this.GetComponentEnCharacter<VagController>();
			if (componentEnCharacter != null)
			{
				ModificadorDeFloat m_sumadorDeDesgasteMotionVag = componentEnCharacter.motion.minimo.ObtenerModificadorNotNull(this);
				ModificadorDeFloat m_sumadorDeDesgasteProfundidadVag = componentEnCharacter.profundidad.minimo.ObtenerModificadorNotNull(this);
				ModificadorDeFloat m_sumadorDeDesgasteAnchuraVag = componentEnCharacter.anchura.minimo.ObtenerModificadorNotNull(this);
				resultado.Add(EXTHolderDeAlteradoresEXT.ProducirGenericoDirecto(this, DiccionarioDeNombresDeAlteradoresFemeninos.Controller_VagDesgaste, delegate(float v)
				{
					m_sumadorDeDesgasteMotionVag.valor.valor = v * 0.01f;
					m_sumadorDeDesgasteProfundidadVag.valor.valor = v * 0.01f;
					m_sumadorDeDesgasteAnchuraVag.valor.valor = v * 0.01f;
				}, 0f, 66.6f, applyOnEveryUpdate: false));
			}
			ControlladorDeShapeDeVagInternals componentEnCharacter2 = this.GetComponentEnCharacter<ControlladorDeShapeDeVagInternals>();
			if (componentEnCharacter2 != null)
			{
				AddInternalsModsToResutlado("PlieguesVerticales1", DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_BirthCanalVFolds1, componentEnCharacter2, this, resultado);
				AddInternalsModsToResutlado("PlieguesHorizontales1", DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_BirthCanalHFolds1, componentEnCharacter2, this, resultado);
				AddInternalsModsToResutlado("PlieguesVerticales2", DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_BirthCanalVFolds2, componentEnCharacter2, this, resultado);
				AddInternalsModsToResutlado("PlieguesHorizontales2", DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_BirthCanalHFolds2, componentEnCharacter2, this, resultado);
			}
		}

		protected override void InstanciarAlteradoresC(List<AlteradorGenericoDirectoSingle> resultado)
		{
			ControlladorDeShapeDeVagInternals componentEnCharacter = this.GetComponentEnCharacter<ControlladorDeShapeDeVagInternals>();
			if (componentEnCharacter != null)
			{
				AddInternalsModsToResutlado("CanalCama", DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_BirthCanalCama, componentEnCharacter, this, resultado);
				AddInternalsModsToResutlado("BeforePenSurfDefCanal000", DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_BirthCanal000Thickness, componentEnCharacter, this, resultado);
				AddInternalsModsToResutlado("BeforePenSurfDef2Canal000", DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_BirthCanal000Rotation, componentEnCharacter, this, resultado);
				AddInternalsModsToResutlado("BeforePenSurfDefCanal001", DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_BirthCanal001Thickness, componentEnCharacter, this, resultado);
				AddInternalsModsToResutlado("BeforePenSurfDef2Canal001", DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_BirthCanal001Rotation, componentEnCharacter, this, resultado);
				AddInternalsModsToResutlado("BeforePenSurfDefCanal002", DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_BirthCanal002Thickness, componentEnCharacter, this, resultado);
				AddInternalsModsToResutlado("BeforePenSurfDef2Canal002", DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_BirthCanal002Rotation, componentEnCharacter, this, resultado);
				AddInternalsModsToResutlado("BeforePenSurfDefCanal003", DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_BirthCanal003Thickness, componentEnCharacter, this, resultado);
				AddInternalsModsToResutlado("BeforePenSurfDef2Canal003", DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_BirthCanal003Rotation, componentEnCharacter, this, resultado);
				AddInternalsModsToResutlado("BeforePenSurfDefCanal004", DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_BirthCanal004Thickness, componentEnCharacter, this, resultado);
				AddInternalsModsToResutlado("BeforePenSurfDef2Canal004", DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_BirthCanal004Rotation, componentEnCharacter, this, resultado);
				AddInternalsModsToResutlado("BeforePenSurfDefCanal005", DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_BirthCanal005Thickness, componentEnCharacter, this, resultado);
				AddInternalsModsToResutlado("BeforePenSurfDef2Canal005", DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_BirthCanal005Rotation, componentEnCharacter, this, resultado);
				AddInternalsModsToResutlado("Rugae1", DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_BirthCanalRugaeA, componentEnCharacter, this, resultado);
				AddInternalsModsToResutlado("Rugae2", DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_BirthCanalRugaeB, componentEnCharacter, this, resultado);
			}
		}

		protected override void InstanciarAlteradoresD(List<AlteradorGenericoDirectoSingle> resultado)
		{
			ControlladorDeShapeDeVagInternals componentEnCharacter = this.GetComponentEnCharacter<ControlladorDeShapeDeVagInternals>();
			if (componentEnCharacter != null)
			{
				AddInternalsModsToResutlado("CervixCapsulePliegues1", DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_CapsulaPliegue1, componentEnCharacter, this, resultado);
				AddInternalsModsToResutlado("CervixCapsulePliegues2", DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_CapsulaPliegue2, componentEnCharacter, this, resultado);
				AddInternalsModsToResutlado("CervixCapsulePliegues3", DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_CapsulaPliegue3, componentEnCharacter, this, resultado);
				AddInternalsModsToResutlado("CervixCapsulePliegues4", DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_CapsulaPliegue4, componentEnCharacter, this, resultado);
				AddInternalsModsToResutlado("CervixCapsulePliegues5", DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_CapsulaPliegue5, componentEnCharacter, this, resultado);
				AddInternalsModsToResutlado("CervixCapsuleVariacion1", DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_CapsulaVar1, componentEnCharacter, this, resultado);
				AddInternalsModsToResutlado("CervixCapsuleVariacion2", DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_CapsulaVar2, componentEnCharacter, this, resultado);
				AddInternalsModsToResutlado("CervixCapsuleVariacion3", DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_CapsulaVar3, componentEnCharacter, this, resultado);
				AddInternalsModsToResutlado("CervixCapsuleApertura", DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_CapsulaAper, componentEnCharacter, this, resultado);
				AddInternalsModsToResutlado("CervixVariacion1", DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_CervixVar1, componentEnCharacter, this, resultado);
				AddInternalsModsToResutlado("CervixVariacion2", DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_CervixVar2, componentEnCharacter, this, resultado);
				AddInternalsModsToResutlado("CervixVariacion3", DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_CervixVar3, componentEnCharacter, this, resultado);
				AddInternalsModsToResutlado("CervixVariacion4", DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_CervixVar4, componentEnCharacter, this, resultado);
			}
		}

		public override void OnMissingInMap(IReadOnlyDictionary<string, Alterador> missing)
		{
			base.OnMissingInMap(missing);
			if (missing.TryGetValue(DiccionarioDeNombresDeAlteradoresFemeninos.Scale_Uterus, out var value))
			{
				value.SetRandomValue();
			}
			if (missing.TryGetValue(DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_UterusThickness, out value))
			{
				value.SetRandomValue();
			}
			if (missing.TryGetValue(DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_CervixSize, out value))
			{
				value.SetRandomValue();
			}
			if (missing.TryGetValue(DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_CervixProyeccion, out value))
			{
				value.SetRandomValue();
			}
			if (missing.TryGetValue(DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_BirthCanalVFolds1, out value))
			{
				value.SetRandomValue(0.333f);
			}
			if (missing.TryGetValue(DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_BirthCanalHFolds1, out value))
			{
				value.SetRandomValue(0.333f);
			}
			if (missing.TryGetValue(DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_BirthCanalVFolds2, out value))
			{
				value.SetRandomValue(0.333f);
			}
			if (missing.TryGetValue(DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_BirthCanalHFolds2, out value))
			{
				value.SetRandomValue(0.333f);
			}
			if (missing.TryGetValue(DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_BirthCanalCama, out value))
			{
				value.SetRandomValue();
			}
			if (missing.TryGetValue(DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_BirthCanal000Thickness, out value))
			{
				value.SetRandomValue();
			}
			if (missing.TryGetValue(DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_BirthCanal000Rotation, out value))
			{
				value.SetRandomValue();
			}
			if (missing.TryGetValue(DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_BirthCanal001Thickness, out value))
			{
				value.SetRandomValue();
			}
			if (missing.TryGetValue(DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_BirthCanal001Rotation, out value))
			{
				value.SetRandomValue();
			}
			if (missing.TryGetValue(DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_BirthCanal002Thickness, out value))
			{
				value.SetRandomValue();
			}
			if (missing.TryGetValue(DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_BirthCanal002Rotation, out value))
			{
				value.SetRandomValue();
			}
			if (missing.TryGetValue(DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_BirthCanal003Thickness, out value))
			{
				value.SetRandomValue();
			}
			if (missing.TryGetValue(DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_BirthCanal003Rotation, out value))
			{
				value.SetRandomValue();
			}
			if (missing.TryGetValue(DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_BirthCanal004Thickness, out value))
			{
				value.SetRandomValue();
			}
			if (missing.TryGetValue(DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_BirthCanal004Rotation, out value))
			{
				value.SetRandomValue();
			}
			if (missing.TryGetValue(DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_BirthCanal005Thickness, out value))
			{
				value.SetRandomValue();
			}
			if (missing.TryGetValue(DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_BirthCanal005Rotation, out value))
			{
				value.SetRandomValue();
			}
			if (missing.TryGetValue(DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_CapsulaPliegue1, out value))
			{
				value.SetRandomValue();
			}
			if (missing.TryGetValue(DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_CapsulaPliegue2, out value))
			{
				value.SetRandomValue();
			}
			if (missing.TryGetValue(DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_CapsulaPliegue3, out value))
			{
				value.SetRandomValue();
			}
			if (missing.TryGetValue(DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_CapsulaPliegue4, out value))
			{
				value.SetRandomValue();
			}
			if (missing.TryGetValue(DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_CapsulaPliegue5, out value))
			{
				value.SetRandomValue();
			}
			if (missing.TryGetValue(DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_CapsulaVar1, out value))
			{
				value.SetRandomValue();
			}
			if (missing.TryGetValue(DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_CapsulaVar2, out value))
			{
				value.SetRandomValue();
			}
			if (missing.TryGetValue(DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_CapsulaVar3, out value))
			{
				value.SetRandomValue();
			}
			if (missing.TryGetValue(DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_CapsulaAper, out value))
			{
				value.SetRandomValue();
			}
			if (missing.TryGetValue(DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_CervixVar1, out value))
			{
				value.SetRandomValue();
			}
			if (missing.TryGetValue(DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_CervixVar2, out value))
			{
				value.SetRandomValue();
			}
			if (missing.TryGetValue(DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_CervixVar3, out value))
			{
				value.SetRandomValue();
			}
			if (missing.TryGetValue(DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_CervixVar4, out value))
			{
				value.SetRandomValue();
			}
			if (missing.TryGetValue(DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_BirthCanalRugaeA, out value))
			{
				value.SetRandomValue();
			}
			if (missing.TryGetValue(DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_BirthCanalRugaeB, out value))
			{
				value.SetRandomValue();
			}
		}

		private static void AddInternalsModsToResutlado(string shape, string alterName, ControlladorDeShapeDeVagInternals controller, HolderDeAlteradores holder, List<AlteradorGenericoDirectoSingle> resultado)
		{
			ControllerGenericoDeShapesKey.ShapeKeyValores mod = controller.GetModificablesDeShape(shape);
			AlteradorGenericoDirectoSingle item = new AlteradorGenericoDirectoSingle(alterName, holder, delegate(float v)
			{
				mod.ForceNewValue(v, normalizar: false);
			}, 0f, 100f);
			resultado.Add(item);
		}

		private static void AddInternalsModsToResutlado(string shapeP, string shapeN, string alterName, ControlladorDeShapeDeVagInternals controller, HolderDeAlteradores holder, List<AlteradorGenericoSingle> resultado)
		{
			ControllerGenericoDeShapesKey.ShapeKeyValores mod = controller.GetModificablesDeShape(shapeP, shapeN);
			AlteradorGenericoSingle item = new AlteradorGenericoSingle(alterName, holder, delegate(float v)
			{
				mod.ForceNewValue(v, normalizar: false);
			}, () => 0f, -100f, 100f);
			resultado.Add(item);
		}
	}
}

using System;
using System.Collections.Generic;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.CuchiCuchi.Characters.Alteradores.Holders.Extenciones;
using Assets._ReusableScripts.CuchiCuchi.Chars.Controladores.Holes;
using Assets._ReusableScripts.CuchiCuchi.PhysicsAndBonesScripts.Vags;
using Assets._ReusableScripts.Globales.Mapas;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Holders
{
	[LabelLocalizado("<i>Mesh:</i> Vagina 1", "US")]
	public sealed class AlteracionesDeMeshDeVagGeneral : HolderPentaDeAlteradores<AlteradorDeScalaDeBoneEnDobleAxis, AlteradorDeScalaDeBone, AlteradorGenericoSingle, AlteradorDeRotacionLocalEnAxisDeBone, AlteradorGenericoDirectoSingle>
	{
		[Serializable]
		public class Medidas
		{
			public float vagLabiaXScaleMin = 0.7f;

			public float vagLabiaXScaleMax = 1.15f;

			public float vagLabiaZScaleMinV2 = 0.975f;

			public float vagLabiaZScaleMax = 1.1f;

			public Vector3 vagHoleMaxScale = Vector3.one * 1.2f;

			public Vector3 vagHoleMinScale = Vector3.one * 0.7f;

			public Vector3 clitorisBaseMaxScale = Vector3.one * 1.2f;

			public Vector3 clitorisBaseMinScale = Vector3.one * 0.2f;

			public Vector3 clitorisPuntaMaxScale = Vector3.one * 2f;

			public Vector3 clitorisPuntaMinScale = Vector3.one * 0.5f;

			public Vector3 uretraMaxScale = Vector3.one * 2f;

			public Vector3 uretraMinScale = Vector3.one * 0.5f;

			public float vagNegativeRotation = 4.5f;

			public float vagPositiveRotation = 6f;

			[NonSerialized]
			[Obsolete("", true)]
			public float maxVagDesgasteBasicoPorcentajeV2 = 40f;

			public float vagLabiaMinMod = 0.5f;

			public float vagLabiaMaxMod = 2f;

			public float vagMinProfundidadMod = 5f / 6f;

			public float vagMaxProfundidadMod = 1.2f;

			public float vagMinAnchuraMod = 0.9090909f;

			public float vagMaxAnchuraMod = 1.1f;
		}

		public Medidas medidas = new Medidas();

		[Obsolete("", true)]
		private ModificadorDeFloat m_modifcadorDeProfundidadVirtual;

		private ModificadorDeFloat m_modifcadorDeAnchuraVirtual;

		private Character m_character;

		protected override GlobalUpdater.UpdateType updateType => GlobalUpdater.UpdateType.onAI3;

		protected override GlobalUpdater.UpdateType? updateTypeE => null;

		protected override GlobalUpdater.UpdateType? updateTypeD => null;

		protected override GlobalUpdater.UpdateType? updateTypeC => null;

		protected override GlobalUpdater.UpdateType? updateTypeB => null;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_character = GetComponentInParent<Character>();
			if (m_character == null)
			{
				throw new ArgumentNullException("m_character", "m_character null reference.");
			}
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			m_modifcadorDeAnchuraVirtual?.TryRemoverDeOwner();
		}

		protected override void InstanciarAlteradores(List<AlteradorDeScalaDeBoneEnDobleAxis> resultado)
		{
			Animator componentInChildren = m_character.GetComponentInChildren<Animator>();
			resultado.Add(EXTHolderDeAlteradoresEXT.ProducirScalaEnDobleAxis(this, componentInChildren, DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_VagLabia, Singleton<MapasDeHuesos>.instance.mapas.vagLabiaBonesMap.vagLabiaRoot, Axis.x, Axis.z, medidas.vagLabiaXScaleMin, medidas.vagLabiaXScaleMax, medidas.vagLabiaZScaleMinV2, medidas.vagLabiaZScaleMax, applyOnEveryUpdate: false));
		}

		protected override void InstanciarAlteradoresB(List<AlteradorDeScalaDeBone> resultado)
		{
			Animator componentInChildren = m_character.GetComponentInChildren<Animator>();
			MapaSingletonDeFemaleBones instance = MapaSingleton<MapaSingletonDeFemaleBones>.instance;
			resultado.Add(EXTHolderDeAlteradoresEXT.ProducirScala(this, componentInChildren, DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_VagHole, Singleton<MapasDeHuesos>.instance.mapas.vagHoleMap.grupoDeRootsDeDeformacion.root, medidas.vagHoleMinScale, medidas.vagHoleMaxScale, applyOnEveryUpdate: false));
			resultado.Add(EXTHolderDeAlteradoresEXT.ProducirScala(this, componentInChildren, DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_BaseClitoris, instance.VagClitBase, medidas.clitorisBaseMinScale, medidas.clitorisBaseMaxScale, applyOnEveryUpdate: false));
			resultado.Add(EXTHolderDeAlteradoresEXT.ProducirScala(this, componentInChildren, DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_PuntaClitoris, instance.DEFVagClit, medidas.clitorisPuntaMinScale, medidas.clitorisPuntaMaxScale, applyOnEveryUpdate: false));
			resultado.Add(EXTHolderDeAlteradoresEXT.ProducirScala(this, componentInChildren, DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_Uretra, Singleton<MapasDeHuesos>.instance.mapas.clitAndMiddleBoneMap.VagMiddle01Uretra, medidas.uretraMinScale, medidas.uretraMaxScale, applyOnEveryUpdate: false));
		}

		protected override void InstanciarAlteradoresC(List<AlteradorGenericoSingle> resultado)
		{
			VagLabia labia = this.GetComponentEnCharacter<VagLabia>();
			if (labia != null)
			{
				resultado.Add(EXTHolderDeAlteradoresEXT.ProducirGenerico(this, DiccionarioDeNombresDeAlteradoresFemeninos.Controller_VagLabiaFirmesaR, delegate(float v)
				{
					labia.r.suavizadorGeneralDeSide.SetAllToNotAngular(v, 1f, silence: true);
					labia.r.FixPointToPointJoints();
				}, () => 1f, medidas.vagLabiaMinMod, medidas.vagLabiaMaxMod, applyOnEveryUpdate: false));
				resultado.Add(EXTHolderDeAlteradoresEXT.ProducirGenerico(this, DiccionarioDeNombresDeAlteradoresFemeninos.Controller_VagLabiaFirmesaL, delegate(float v)
				{
					labia.l.suavizadorGeneralDeSide.SetAllToNotAngular(v, 1f, silence: true);
					labia.l.FixPointToPointJoints();
				}, () => 1f, medidas.vagLabiaMinMod, medidas.vagLabiaMaxMod, applyOnEveryUpdate: false));
			}
			ControlladorDeAperturaYProfundidadVirtualDeVag componentEnCharacter = this.GetComponentEnCharacter<ControlladorDeAperturaYProfundidadVirtualDeVag>();
			if (componentEnCharacter != null)
			{
				m_modifcadorDeAnchuraVirtual = componentEnCharacter.modificableDeAnchura.ObtenerModificadorNotNull(this);
				AlteradorGenericoSingle item = EXTHolderDeAlteradoresEXT.ProducirGenerico(this, DiccionarioDeNombresDeAlteradoresFemeninos.Controller_VagProfundidadVirtual, delegate
				{
				}, () => 1f, medidas.vagMinProfundidadMod, medidas.vagMaxProfundidadMod, applyOnEveryUpdate: false);
				AlteradorGenericoSingle item2 = EXTHolderDeAlteradoresEXT.ProducirGenerico(this, DiccionarioDeNombresDeAlteradoresFemeninos.Controller_VagAperturaVirtual, delegate(float v)
				{
					m_modifcadorDeAnchuraVirtual.valor.valor = v;
				}, () => 1f, medidas.vagMinAnchuraMod, medidas.vagMaxAnchuraMod, applyOnEveryUpdate: false);
				resultado.Add(item);
				resultado.Add(item2);
			}
		}

		protected override void InstanciarAlteradoresD(List<AlteradorDeRotacionLocalEnAxisDeBone> resultado)
		{
			Animator componentInChildren = m_character.GetComponentInChildren<Animator>();
			resultado.Add(EXTHolderDeAlteradoresEXT.ProducirRotaLocalAxis(this, componentInChildren, DiccionarioDeNombresDeAlteradoresFemeninos.Rotador_Vag, Singleton<MapasDeHuesos>.instance.mapas.vagHoleMap.vagRoot, AxisPolarizado.xPositive, medidas.vagPositiveRotation, medidas.vagNegativeRotation, applyOnEveryUpdate: false, invertAxis: false));
		}

		protected override void InstanciarAlteradoresE(List<AlteradorGenericoDirectoSingle> resultado)
		{
		}
	}
}

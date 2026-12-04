using System;
using System.Collections.Generic;
using Assets.Base.BeachGirl.Controladores.Materiales.Runtime.Shapes;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.CuchiCuchi.Characters.Alteradores.Holders.Extenciones;
using Assets._ReusableScripts.CuchiCuchi.Chars.Controladores.Holes;
using Assets._ReusableScripts.CuchiCuchi.Skins;
using Assets._ReusableScripts.Globales.Mapas;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Holders
{
	[LabelLocalizado("<i>Mesh:</i> Anus", "US")]
	public sealed class AlteracionesDeMeshDeAnusGeneral : HolderHexaDeAlteradores<AlteradorDeScalaDeBone, AlteradorDePosicionLocalEnDosAxisDeBone, AlteradorDeRotacionLocalEnAxisDeBone, AlteradorDirectoDeShapeKey, AlteradorGenericoDirectoSingle, AlteradorGenericoSingle>
	{
		[Serializable]
		public class Medidas
		{
			[NonSerialized]
			[Obsolete("", true)]
			public float maxAnusDesgasteBasico = 30f;

			public float anusYNegativeDisplacement = 0.0005f;

			public float anusYPositiveDisplacement = 0.0133f;

			public float anusZNegativeDisplacement = 0.0018f;

			public float anusZPositiveDisplacement = 0.00075f;

			public float anusNegativeRotation = 8f;

			public float anusPositiveRotation = 5f;

			public Vector3 anusMinScala = new Vector3(0.4f, 0.4f, 0.4f);

			public Vector3 anusMaxScala = new Vector3(1.2f, 1.2f, 1.2f);

			public float anusMinProfundidadMod = 5f / 6f;

			public float anusMaxProfundidadMod = 1.2f;

			public float anusMinAperturaMod = 5f / 6f;

			public float anusMaxAperturaMod = 1.2f;
		}

		public Medidas medidas = new Medidas();

		[Obsolete("", true)]
		private ModificadorDeFloat m_modifcadorDeProfundidadVirtual;

		private ModificadorDeFloat m_modifcadorDeAperturaVirtual;

		private ModificadorDeFloat m_modifcadorDeInternalScale;

		private Character m_character;

		private ControlladorDeShapeDeVagAndAnusHoles m_ControlladorDeShapeDeVagAndAnusHoles;

		protected override GlobalUpdater.UpdateType updateType => GlobalUpdater.UpdateType.onAI3;

		protected override GlobalUpdater.UpdateType? updateTypeF => null;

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
			m_ControlladorDeShapeDeVagAndAnusHoles = this.GetComponentEnRoot<ControlladorDeShapeDeVagAndAnusHoles>();
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			m_modifcadorDeInternalScale?.TryRemoverDeOwner();
			m_modifcadorDeAperturaVirtual?.TryRemoverDeOwner();
		}

		protected override void InstanciarAlteradores(List<AlteradorDeScalaDeBone> resultado)
		{
			Animator componentInChildren = m_character.GetComponentInChildren<Animator>();
			resultado.Add(EXTHolderDeAlteradoresEXT.ProducirScala(this, componentInChildren, DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_Anus, Singleton<MapasDeHuesos>.instance.mapas.anusHoleMap.root, medidas.anusMinScala, medidas.anusMaxScala, applyOnEveryUpdate: false));
		}

		protected override void InstanciarAlteradoresB(List<AlteradorDePosicionLocalEnDosAxisDeBone> resultado)
		{
			Animator componentInChildren = m_character.GetComponentInChildren<Animator>();
			resultado.Add(EXTHolderDeAlteradoresEXT.ProducirPosicionLocalDosAxis(this, componentInChildren, DiccionarioDeNombresDeAlteradoresFemeninos.Desplazador_Anus, Singleton<MapasDeHuesos>.instance.mapas.anusHoleMap.root, Axis.y, Axis.z, medidas.anusYPositiveDisplacement, medidas.anusYNegativeDisplacement, medidas.anusZPositiveDisplacement, medidas.anusZNegativeDisplacement, applyOnEveryUpdate: false));
		}

		protected override void InstanciarAlteradoresC(List<AlteradorDeRotacionLocalEnAxisDeBone> resultado)
		{
			Animator componentInChildren = m_character.GetComponentInChildren<Animator>();
			resultado.Add(EXTHolderDeAlteradoresEXT.ProducirRotaLocalAxis(this, componentInChildren, DiccionarioDeNombresDeAlteradoresFemeninos.Rotador_Anus, Singleton<MapasDeHuesos>.instance.mapas.anusHoleMap.root, AxisPolarizado.xPositive, medidas.anusPositiveRotation, medidas.anusNegativeRotation, applyOnEveryUpdate: false, invertAxis: false));
		}

		protected override void InstanciarAlteradoresD(List<AlteradorDirectoDeShapeKey> resultado)
		{
			IList<Skin> mainSkins = this.GetComponentEnCharacter<FemaleSkins>().mainSkins;
			SkinnedMeshRenderer[] array = new SkinnedMeshRenderer[mainSkins.Count];
			for (int i = 0; i < mainSkins.Count; i++)
			{
				array[i] = mainSkins[i].skinnedMeshRenderer;
			}
			resultado.Add(EXTHolderDeAlteradoresEXT.ProducirShapeKeyDirecto(this, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_AnusConeccion, MapaSingleton<MapaDeFemaleBlendShapes>.instance.BODY_Vag_Anus_Coneccion, applyOnEveryUpdate: false, array));
		}

		protected override void InstanciarAlteradoresE(List<AlteradorGenericoDirectoSingle> resultado)
		{
			if (m_ControlladorDeShapeDeVagAndAnusHoles != null)
			{
				resultado.Add(EXTHolderDeAlteradoresEXT.ProducirGenericoDirecto(this, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_AnusIrregularidadA, delegate(float v)
				{
					m_ControlladorDeShapeDeVagAndAnusHoles.GetModificablesDeShape(MapaSingleton<MapaDeFemaleBlendShapes>.instance.BODY_AnusHole_Irregularidad_a).ForceNewValue(v, normalizar: false);
				}, 0f, 100f, applyOnEveryUpdate: false));
				resultado.Add(EXTHolderDeAlteradoresEXT.ProducirGenericoDirecto(this, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_AnusIrregularidadB, delegate(float v)
				{
					m_ControlladorDeShapeDeVagAndAnusHoles.GetModificablesDeShape(MapaSingleton<MapaDeFemaleBlendShapes>.instance.BODY_AnusHole_Irregularidad_b).ForceNewValue(v, normalizar: false);
				}, 0f, 100f, applyOnEveryUpdate: false));
				resultado.Add(EXTHolderDeAlteradoresEXT.ProducirGenericoDirecto(this, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_AnusIrregularidadC, delegate(float v)
				{
					m_ControlladorDeShapeDeVagAndAnusHoles.GetModificablesDeShape(MapaSingleton<MapaDeFemaleBlendShapes>.instance.BODY_AnusHole_Irregularidad_c).ForceNewValue(v, normalizar: false);
				}, 0f, 100f, applyOnEveryUpdate: false));
				resultado.Add(EXTHolderDeAlteradoresEXT.ProducirGenericoDirecto(this, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_AnusIrregularidadD, delegate(float v)
				{
					m_ControlladorDeShapeDeVagAndAnusHoles.GetModificablesDeShape(MapaSingleton<MapaDeFemaleBlendShapes>.instance.BODY_AnusHole_Irregularidad_d).ForceNewValue(v, normalizar: false);
				}, 0f, 100f, applyOnEveryUpdate: false));
				resultado.Add(EXTHolderDeAlteradoresEXT.ProducirGenericoDirecto(this, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_AnusArrugasA, delegate(float v)
				{
					m_ControlladorDeShapeDeVagAndAnusHoles.GetModificablesDeShape(MapaSingleton<MapaDeFemaleBlendShapes>.instance.BODY_AnusHole_Arrugas).ForceNewValue(v, normalizar: false);
				}, 0f, 100f, applyOnEveryUpdate: false));
				resultado.Add(EXTHolderDeAlteradoresEXT.ProducirGenericoDirecto(this, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_AnusProfundidad, delegate(float v)
				{
					m_ControlladorDeShapeDeVagAndAnusHoles.GetModificablesDeShape(MapaSingleton<MapaDeFemaleBlendShapes>.instance.BODY_AnusHole_Profundidad).ForceNewValue(v, normalizar: false);
				}, 0f, 100f, applyOnEveryUpdate: false));
			}
		}

		protected override void InstanciarAlteradoresF(List<AlteradorGenericoSingle> resultado)
		{
			ControlladorDeAperturaYProfundidadVirtualDeAnus componentEnCharacter = this.GetComponentEnCharacter<ControlladorDeAperturaYProfundidadVirtualDeAnus>();
			if (componentEnCharacter != null)
			{
				m_modifcadorDeAperturaVirtual = componentEnCharacter.modificableDeAnchura.ObtenerModificadorNotNull(this);
				AlteradorGenericoSingle item = EXTHolderDeAlteradoresEXT.ProducirGenerico(this, DiccionarioDeNombresDeAlteradoresFemeninos.Controller_AnusProfundidadVirtual, delegate
				{
				}, () => 1f, medidas.anusMinProfundidadMod, medidas.anusMaxProfundidadMod, applyOnEveryUpdate: false);
				AlteradorGenericoSingle item2 = EXTHolderDeAlteradoresEXT.ProducirGenerico(this, DiccionarioDeNombresDeAlteradoresFemeninos.Controller_AnusAperturaVirtual, delegate(float v)
				{
					m_modifcadorDeAperturaVirtual.valor.valor = v;
				}, () => 1f, medidas.anusMinAperturaMod, medidas.anusMaxAperturaMod, applyOnEveryUpdate: false);
				resultado.Add(item);
				resultado.Add(item2);
			}
		}
	}
}

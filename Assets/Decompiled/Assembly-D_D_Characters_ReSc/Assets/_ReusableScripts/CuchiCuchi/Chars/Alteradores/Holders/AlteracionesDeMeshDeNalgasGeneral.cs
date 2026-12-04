using System;
using System.Collections.Generic;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.CuchiCuchi.Characters.Alteradores.Holders.Extenciones;
using Assets._ReusableScripts.CuchiCuchi.Chars.Controladores;
using Assets._ReusableScripts.CuchiCuchi.Skins;
using Assets._ReusableScripts.Globales.Updater;
using Assets._ReusableScripts.PhysicsScripts;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Holders
{
	[LabelLocalizado("<i>Mesh:</i> Ass 1", "US")]
	public sealed class AlteracionesDeMeshDeNalgasGeneral : HolderTetraDeAlteradores<AlteradorDeScalaDeBoneIndividual, AlteradorDePosicionLocalDeBone, AlteradorGenericoSingle, AlteradorGenericoDirectoSingle>
	{
		[Serializable]
		public class Medidas
		{
			public Vector3 nalgasMinScala = new Vector3(0.8f, 0.7f, 0.6f);

			public Vector3 nalgasMaxScala = new Vector3(1.25f, 1.3f, 1.4f);

			public Vector3 nalgasNegativeDisplacement = new Vector3(0.02f, 0.03f, 0.005f);

			public Vector3 nalgasPositiveDisplacement = new Vector3(0.03f, 0.02f, 0.0125f);

			public float suavidadMaxMod = 1.5f;

			public float suavidadMinMod = 0.85f;
		}

		public Medidas medidas = new Medidas();

		private ModificadorDeDriversDeJoint suavizableModL;

		private ModificadorDeDriversDeJoint suavizableModR;

		private ControlladorDeRotacionDeNalgas m_ControlladorDeRotacionDeNalgas;

		[SerializeField]
		private ModificadorDeFloat m_rotWR;

		[SerializeField]
		private ModificadorDeFloat m_rotWL;

		protected Character m_character;

		protected override GlobalUpdater.UpdateType updateType => GlobalUpdater.UpdateType.onAI3;

		protected override GlobalUpdater.UpdateType? updateTypeB => null;

		protected override GlobalUpdater.UpdateType? updateTypeC => null;

		protected override GlobalUpdater.UpdateType? updateTypeD => null;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_character = GetComponentInParent<Character>();
			if (m_character == null)
			{
				throw new ArgumentNullException("m_character", "m_character null reference.");
			}
			m_ControlladorDeRotacionDeNalgas = this.GetComponentEnRoot<ControlladorDeRotacionDeNalgas>();
			if (m_ControlladorDeRotacionDeNalgas == null)
			{
				throw new ArgumentNullException("m_ControlladorDeRotacionDeNalgas", "m_ControlladorDeRotacionDeNalgas null reference.");
			}
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			m_rotWR?.TryRemoverDeOwner();
			m_rotWL?.TryRemoverDeOwner();
			FemaleSkins componentEnCharacter = this.GetComponentEnCharacter<FemaleSkins>();
			DriversDeJointModificable driversDeJointModificable = componentEnCharacter?.hitSkins?.partes?.nalgas?.ObtenerParDeSide(Side.R)?.joint?.suavizaciones?.suavisable;
			DriversDeJointModificable driversDeJointModificable2 = componentEnCharacter?.hitSkins?.partes?.nalgas?.ObtenerParDeSide(Side.L)?.joint?.suavizaciones?.suavisable;
			driversDeJointModificable?.TryRemoverModificadorAndSetNull(ref suavizableModR);
			driversDeJointModificable2?.TryRemoverModificadorAndSetNull(ref suavizableModL);
		}

		protected override void InstanciarAlteradores(List<AlteradorDeScalaDeBoneIndividual> resultado)
		{
			Animator componentInChildren = m_character.GetComponentInChildren<Animator>();
			resultado.Add(EXTHolderDeAlteradoresEXT.ProducirScalerIndividual(this, componentInChildren, Side.L, DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_Nalga_L, Singleton<MapasDeHuesos>.instance.mapas.nalgasBonesMap.scaler.Get_FullName, medidas.nalgasMinScala, medidas.nalgasMaxScala));
			resultado.Add(EXTHolderDeAlteradoresEXT.ProducirScalerIndividual(this, componentInChildren, Side.R, DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_Nalga_R, Singleton<MapasDeHuesos>.instance.mapas.nalgasBonesMap.scaler.Get_FullName, medidas.nalgasMinScala, medidas.nalgasMaxScala));
		}

		protected override void InstanciarAlteradoresB(List<AlteradorDePosicionLocalDeBone> resultado)
		{
			Animator componentInChildren = m_character.GetComponentInChildren<Animator>();
			resultado.Add(EXTHolderDeAlteradoresEXT.ProducirPositionLocal(this, componentInChildren, Side.L, DiccionarioDeNombresDeAlteradoresFemeninos.Desplazador_Nalga_L, Singleton<MapasDeHuesos>.instance.mapas.nalgasBonesMap.legRotationConstraint.Get_FullName, medidas.nalgasPositiveDisplacement, medidas.nalgasNegativeDisplacement, applyOnEveryUpdate: false, invertirModX: false));
			resultado.Add(EXTHolderDeAlteradoresEXT.ProducirPositionLocal(this, componentInChildren, Side.R, DiccionarioDeNombresDeAlteradoresFemeninos.Desplazador_Nalga_R, Singleton<MapasDeHuesos>.instance.mapas.nalgasBonesMap.legRotationConstraint.Get_FullName, medidas.nalgasPositiveDisplacement, medidas.nalgasNegativeDisplacement, applyOnEveryUpdate: false, invertirModX: true));
		}

		protected override void InstanciarAlteradoresC(List<AlteradorGenericoSingle> resultado)
		{
			FemaleSkins.HitSkins.ParNalgas nalgas = this.GetComponentEnCharacter<FemaleSkins>().hitSkins.partes.nalgas;
			if (nalgas?.l != null)
			{
				suavizableModL = nalgas.ObtenerParDeSide(Side.L).joint.suavizaciones.suavisable.ObtenerModificadorNotNull(DiccionarioDeNombresDeAlteradoresFemeninos.Suavizador_Nalga_L);
				AlteradorGenericoSingle item = EXTHolderDeAlteradoresEXT.ProducirGenerico(this, DiccionarioDeNombresDeAlteradoresFemeninos.Suavizador_Nalga_L, delegate(float v)
				{
					suavizableModL.SetAllTo(v, Mathf.Lerp(1f, v, 0.333f));
				}, () => 1f, medidas.suavidadMinMod, medidas.suavidadMaxMod, applyOnEveryUpdate: false);
				resultado.Add(item);
			}
			if (nalgas?.r != null)
			{
				suavizableModR = nalgas.ObtenerParDeSide(Side.R).joint.suavizaciones.suavisable.ObtenerModificadorNotNull(DiccionarioDeNombresDeAlteradoresFemeninos.Suavizador_Nalga_R);
				AlteradorGenericoSingle item2 = EXTHolderDeAlteradoresEXT.ProducirGenerico(this, DiccionarioDeNombresDeAlteradoresFemeninos.Suavizador_Nalga_R, delegate(float v)
				{
					suavizableModR.SetAllTo(v, Mathf.Lerp(1f, v, 0.333f));
				}, () => 1f, medidas.suavidadMinMod, medidas.suavidadMaxMod, applyOnEveryUpdate: false);
				resultado.Add(item2);
			}
		}

		protected override void InstanciarAlteradoresD(List<AlteradorGenericoDirectoSingle> resultado)
		{
			m_rotWR = m_ControlladorDeRotacionDeNalgas.modificableDeWeightR.ObtenerModificadorNotNull(this);
			m_rotWL = m_ControlladorDeRotacionDeNalgas.modificableDeWeightL.ObtenerModificadorNotNull(this);
			AlteradorGenericoDirectoSingle alteradorGenericoDirectoSingle = new AlteradorGenericoDirectoSingle(DiccionarioDeNombresDeAlteradoresFemeninos.Disminuyente_RotacionNalga_R, this, delegate(float v)
			{
				m_rotWR.valor.valor = v;
				m_ControlladorDeRotacionDeNalgas.flagToUpdate = true;
			}, 1f, 0.75f);
			alteradorGenericoDirectoSingle.outPower = 0.25f;
			resultado.Add(alteradorGenericoDirectoSingle);
			AlteradorGenericoDirectoSingle alteradorGenericoDirectoSingle2 = new AlteradorGenericoDirectoSingle(DiccionarioDeNombresDeAlteradoresFemeninos.Disminuyente_RotacionNalga_L, this, delegate(float v)
			{
				m_rotWL.valor.valor = v;
				m_ControlladorDeRotacionDeNalgas.flagToUpdate = true;
			}, 1f, 0.75f);
			alteradorGenericoDirectoSingle2.outPower = 0.25f;
			resultado.Add(alteradorGenericoDirectoSingle2);
		}
	}
}

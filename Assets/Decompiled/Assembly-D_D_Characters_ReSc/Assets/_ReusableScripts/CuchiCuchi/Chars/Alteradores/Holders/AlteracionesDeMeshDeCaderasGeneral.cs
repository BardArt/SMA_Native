using System;
using System.Collections.Generic;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.CuchiCuchi.Characters.Alteradores.Holders.Extenciones;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Holders
{
	[LabelLocalizado("<i>Mesh:</i> Hips", "US")]
	public sealed class AlteracionesDeMeshDeCaderasGeneral : HolderDualDeAlteradores<AlteradorDeScalaDeBone, AlteradorDePosicionLocalDeBone>
	{
		[Serializable]
		public class Medidas
		{
			public Vector3 pelvisLatMinScala = new Vector3(0.6f, 0.6f, 0.6f);

			public Vector3 pelvisLatMaxScala = new Vector3(1.25f, 1.15f, 1.15f);

			public Vector3 pelvisLatNegativeDespla = new Vector3(0.015f, 0.01f, 0.015f);

			public Vector3 pelvisLatPositiveDespla = new Vector3(0.015f, 0.01f, 0.015f);
		}

		public Medidas medidas = new Medidas();

		protected Character m_character;

		protected override GlobalUpdater.UpdateType updateType => GlobalUpdater.UpdateType.onAI3;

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

		protected override void InstanciarAlteradores(List<AlteradorDeScalaDeBone> resultado)
		{
			Animator componentInChildren = m_character.GetComponentInChildren<Animator>();
			resultado.Add(EXTHolderDeAlteradoresEXT.ProducirScala(this, componentInChildren, Side.L, DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_PelvisLat_L, Singleton<MapasDeHuesos>.instance.mapas.femaleBonesMap.pelvisLateral_DEF.Get_FullName, medidas.pelvisLatMinScala, medidas.pelvisLatMaxScala, ignorarScalaDeParent: false));
			resultado.Add(EXTHolderDeAlteradoresEXT.ProducirScala(this, componentInChildren, Side.R, DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_PelvisLat_R, Singleton<MapasDeHuesos>.instance.mapas.femaleBonesMap.pelvisLateral_DEF.Get_FullName, medidas.pelvisLatMinScala, medidas.pelvisLatMaxScala, ignorarScalaDeParent: false));
		}

		protected override void InstanciarAlteradoresB(List<AlteradorDePosicionLocalDeBone> resultado)
		{
			Animator componentInChildren = m_character.GetComponentInChildren<Animator>();
			resultado.Add(EXTHolderDeAlteradoresEXT.ProducirPositionLocal(this, componentInChildren, Side.L, DiccionarioDeNombresDeAlteradoresFemeninos.Desplazador_PelvisLat_L, Singleton<MapasDeHuesos>.instance.mapas.femaleBonesMap.pelvisLateral_DEF.Get_FullName, medidas.pelvisLatPositiveDespla, medidas.pelvisLatNegativeDespla, applyOnEveryUpdate: false, invertirModX: false));
			resultado.Add(EXTHolderDeAlteradoresEXT.ProducirPositionLocal(this, componentInChildren, Side.R, DiccionarioDeNombresDeAlteradoresFemeninos.Desplazador_PelvisLat_R, Singleton<MapasDeHuesos>.instance.mapas.femaleBonesMap.pelvisLateral_DEF.Get_FullName, medidas.pelvisLatPositiveDespla, medidas.pelvisLatNegativeDespla, applyOnEveryUpdate: false, invertirModX: true));
		}
	}
}

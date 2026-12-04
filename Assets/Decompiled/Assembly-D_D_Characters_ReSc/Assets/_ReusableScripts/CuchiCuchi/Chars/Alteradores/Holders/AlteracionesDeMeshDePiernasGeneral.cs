using System;
using System.Collections.Generic;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.CuchiCuchi.Characters.Alteradores.Holders.Extenciones;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Delegados;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Holders
{
	[LabelLocalizado("<i>Mesh:</i> Legs 2", "US")]
	public sealed class AlteracionesDeMeshDePiernasGeneral : HolderDualDeAlteradores<AlteradorGenericoDual, AlteradorDeScalaDeBone>
	{
		[Serializable]
		public class Medidas
		{
			public Vector3 piernasMinScala = new Vector3(0.75f, 0.75f, 1f);

			public Vector3 piernasMaxScala = new Vector3(1.2f, 1.2f, 1f);

			public float maxXPivotDePiernas = 0.0275f;

			public float minXPivotDePiernas = -0.02f;

			public float maxYPivotDePiernas = 0.0075f;

			public float minYPivotDePiernas = -0.02f;
		}

		public Medidas medidas = new Medidas();

		private AlteradorDelegadoDePivotDePiernas m_AlteradorDelegadoDePivotDePiernas;

		protected Character m_character;

		protected override GlobalUpdater.UpdateType updateType => GlobalUpdater.UpdateType.onAI3;

		protected override GlobalUpdater.UpdateType? updateTypeB => GlobalUpdater.UpdateType.lateUpdate3;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_character = GetComponentInParent<Character>();
			if (m_character == null)
			{
				throw new ArgumentNullException("m_character", "m_character null reference.");
			}
			m_AlteradorDelegadoDePivotDePiernas = this.GetComponentEnRoot<AlteradorDelegadoDePivotDePiernas>();
			if (m_AlteradorDelegadoDePivotDePiernas == null)
			{
				throw new ArgumentNullException("m_AlteradorDelegadoDePivotDePiernas", "m_AlteradorDelegadoDePivotDePiernas null reference.");
			}
		}

		protected override void InstanciarAlteradores(List<AlteradorGenericoDual> resultado)
		{
			AlteradorGenericoDual alteradorGenericoDual = EXTHolderDeAlteradoresEXT.ProducirGenericoDual(this, DiccionarioDeNombresDeAlteradoresFemeninos.Desplazador_DePivotDePiernas_L, delegate(float x, float y)
			{
				m_AlteradorDelegadoDePivotDePiernas.offsetLocalDesdeLegL.x = x;
				m_AlteradorDelegadoDePivotDePiernas.offsetLocalDesdeLegL.y = y;
			}, 0f, medidas.minXPivotDePiernas, medidas.maxXPivotDePiernas, 0f, medidas.minYPivotDePiernas, medidas.maxYPivotDePiernas, applyOnEveryUpdate: true);
			alteradorGenericoDual.invertirValoresB = true;
			AlteradorGenericoDual alteradorGenericoDual2 = EXTHolderDeAlteradoresEXT.ProducirGenericoDual(this, DiccionarioDeNombresDeAlteradoresFemeninos.Desplazador_DePivotDePiernas_R, delegate(float x, float y)
			{
				m_AlteradorDelegadoDePivotDePiernas.offsetLocalDesdeLegR.x = x;
				m_AlteradorDelegadoDePivotDePiernas.offsetLocalDesdeLegR.y = y;
			}, 0f, medidas.minXPivotDePiernas, medidas.maxXPivotDePiernas, 0f, medidas.minYPivotDePiernas, medidas.maxYPivotDePiernas, applyOnEveryUpdate: true);
			alteradorGenericoDual2.invertirValoresB = (alteradorGenericoDual2.invertirValoresA = true);
			resultado.Add(alteradorGenericoDual);
			resultado.Add(alteradorGenericoDual2);
		}

		protected override void InstanciarAlteradoresB(List<AlteradorDeScalaDeBone> resultado)
		{
			Animator componentInChildren = m_character.GetComponentInChildren<Animator>();
			resultado.Add(EXTHolderDeAlteradoresEXT.ProducirScala(this, componentInChildren, Side.L, DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_PiernaInferior_L, Singleton<MapasDeHuesos>.instance.mapas.femaleBodyConstaintsBonesNamesMap.thighTwist02.Get_FullName, medidas.piernasMinScala, medidas.piernasMaxScala, ignorarScalaDeParent: true));
			resultado.Add(EXTHolderDeAlteradoresEXT.ProducirScala(this, componentInChildren, Side.R, DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_PiernaInferior_R, Singleton<MapasDeHuesos>.instance.mapas.femaleBodyConstaintsBonesNamesMap.thighTwist02.Get_FullName, medidas.piernasMinScala, medidas.piernasMaxScala, ignorarScalaDeParent: true));
			resultado.Add(EXTHolderDeAlteradoresEXT.ProducirScala(this, componentInChildren, Side.L, DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_CanillaInferior_L, Singleton<MapasDeHuesos>.instance.mapas.femaleBodyConstaintsBonesNamesMap.calfTwist02.Get_FullName, medidas.piernasMinScala, medidas.piernasMaxScala, ignorarScalaDeParent: true));
			resultado.Add(EXTHolderDeAlteradoresEXT.ProducirScala(this, componentInChildren, Side.R, DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_CanillaInferior_R, Singleton<MapasDeHuesos>.instance.mapas.femaleBodyConstaintsBonesNamesMap.calfTwist02.Get_FullName, medidas.piernasMinScala, medidas.piernasMaxScala, ignorarScalaDeParent: true));
		}
	}
}

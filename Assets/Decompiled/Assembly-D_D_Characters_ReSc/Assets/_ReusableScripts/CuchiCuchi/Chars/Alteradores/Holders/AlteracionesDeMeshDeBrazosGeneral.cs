using System;
using System.Collections.Generic;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.CuchiCuchi.Characters.Alteradores.Holders.Extenciones;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Holders
{
	[LabelLocalizado("<i>Mesh:</i> Arms 2", "US")]
	public sealed class AlteracionesDeMeshDeBrazosGeneral : HolderDeAlteradores<AlteradorDeScalaDeBone>
	{
		[Serializable]
		public class Escalas
		{
			public Vector3 brazosMinScala = new Vector3(0.7f, 0.7f, 1f);

			public Vector3 brazosMaxScala = new Vector3(1.175f, 1.175f, 1f);
		}

		public Escalas escalas = new Escalas();

		protected Character m_character;

		protected override GlobalUpdater.UpdateType updateType => GlobalUpdater.UpdateType.lateUpdate3;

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
			resultado.Add(EXTHolderDeAlteradoresEXT.ProducirScala(this, componentInChildren, Side.L, DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_BrazoInferior_L, Singleton<MapasDeHuesos>.instance.mapas.femaleBodyConstaintsBonesNamesMap.upperarmTwist02.Get_FullName, escalas.brazosMinScala, escalas.brazosMaxScala, ignorarScalaDeParent: true));
			resultado.Add(EXTHolderDeAlteradoresEXT.ProducirScala(this, componentInChildren, Side.R, DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_BrazoInferior_R, Singleton<MapasDeHuesos>.instance.mapas.femaleBodyConstaintsBonesNamesMap.upperarmTwist02.Get_FullName, escalas.brazosMinScala, escalas.brazosMaxScala, ignorarScalaDeParent: true));
			resultado.Add(EXTHolderDeAlteradoresEXT.ProducirScala(this, componentInChildren, Side.L, DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_AnteBrazoInferior_L, Singleton<MapasDeHuesos>.instance.mapas.femaleBodyConstaintsBonesNamesMap.forearmTwist02.Get_FullName, escalas.brazosMinScala, escalas.brazosMaxScala, ignorarScalaDeParent: true));
			resultado.Add(EXTHolderDeAlteradoresEXT.ProducirScala(this, componentInChildren, Side.R, DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_AnteBrazoInferior_R, Singleton<MapasDeHuesos>.instance.mapas.femaleBodyConstaintsBonesNamesMap.forearmTwist02.Get_FullName, escalas.brazosMinScala, escalas.brazosMaxScala, ignorarScalaDeParent: true));
		}
	}
}

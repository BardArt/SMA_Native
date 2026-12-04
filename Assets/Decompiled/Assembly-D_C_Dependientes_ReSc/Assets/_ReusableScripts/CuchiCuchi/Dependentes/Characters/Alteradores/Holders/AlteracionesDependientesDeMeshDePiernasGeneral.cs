using System;
using System.Collections.Generic;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Puppet.Alteradores;
using Assets._ReusableScripts.Globales.Updater;
using RootMotion.Dynamics;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Characters.Alteradores.Holders
{
	[LabelLocalizado("<i>Mesh:</i> Legs 1", "US")]
	public sealed class AlteracionesDependientesDeMeshDePiernasGeneral : HolderDeAlteradores<AlteradorDeScalaDeBoneDeParte>
	{
		[Serializable]
		public class Medidas
		{
			public Vector3 piernasMinScala = new Vector3(0.75f, 0.75f, 1f);

			public Vector3 piernasMaxScala = new Vector3(1.2f, 1.2f, 1f);

			public Vector3 piesManosMinScala = new Vector3(0.88f, 0.88f, 0.88f);

			public Vector3 piesManosMaxScala = new Vector3(1.1f, 1.1f, 1.1f);
		}

		public Medidas medidas = new Medidas();

		private PuppetMaster m_puppet;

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
			m_puppet = m_character.GetComponentInChildren<PuppetMaster>();
		}

		protected override void InstanciarAlteradores(List<AlteradorDeScalaDeBoneDeParte> resultado)
		{
			Animator componentInChildren = m_character.GetComponentInChildren<Animator>();
			resultado.Add(this.ProducirParte(m_puppet, componentInChildren, Side.L, DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_PiernaSuperior_L, Singleton<MapasDeHuesos>.instance.mapas.femaleBodyConstaintsBonesNamesMap.thighTwist01.Get_FullName, medidas.piernasMinScala, medidas.piernasMaxScala, HumanBodyBones.LeftUpperLeg));
			resultado.Add(this.ProducirParte(m_puppet, componentInChildren, Side.R, DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_PiernaSuperior_R, Singleton<MapasDeHuesos>.instance.mapas.femaleBodyConstaintsBonesNamesMap.thighTwist01.Get_FullName, medidas.piernasMinScala, medidas.piernasMaxScala, HumanBodyBones.RightUpperLeg));
			resultado.Add(this.ProducirParte(m_puppet, componentInChildren, Side.L, DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_CanillaSuperior_L, Singleton<MapasDeHuesos>.instance.mapas.femaleBodyConstaintsBonesNamesMap.calfTwist01.Get_FullName, medidas.piernasMinScala, medidas.piernasMaxScala, HumanBodyBones.LeftLowerLeg));
			resultado.Add(this.ProducirParte(m_puppet, componentInChildren, Side.R, DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_CanillaSuperior_R, Singleton<MapasDeHuesos>.instance.mapas.femaleBodyConstaintsBonesNamesMap.calfTwist01.Get_FullName, medidas.piernasMinScala, medidas.piernasMaxScala, HumanBodyBones.RightLowerLeg));
			resultado.Add(this.ProducirParte(m_puppet, componentInChildren, Side.L, DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_Pie_L, medidas.piesManosMinScala, medidas.piesManosMaxScala, HumanBodyBones.LeftFoot));
			resultado.Add(this.ProducirParte(m_puppet, componentInChildren, Side.R, DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_Pie_R, medidas.piesManosMinScala, medidas.piesManosMaxScala, HumanBodyBones.RightFoot));
		}
	}
}

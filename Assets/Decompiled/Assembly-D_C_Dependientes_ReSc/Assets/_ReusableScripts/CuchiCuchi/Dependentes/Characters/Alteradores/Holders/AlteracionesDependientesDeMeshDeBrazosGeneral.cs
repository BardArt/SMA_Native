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
	[LabelLocalizado("<i>Mesh:</i> Arms 1", "US")]
	public sealed class AlteracionesDependientesDeMeshDeBrazosGeneral : HolderDualDeAlteradores<AlteradorDeScalaDeBoneDualDeParte, AlteradorDeScalaDeBoneDeParte>
	{
		[Serializable]
		public class Escalas
		{
			public Vector3 brazosMinScala = new Vector3(0.7f, 0.7f, 1f);

			public Vector3 brazosMaxScala = new Vector3(1.175f, 1.175f, 1f);
		}

		public Escalas escalas = new Escalas();

		private PuppetMaster m_puppet;

		protected Character m_character;

		protected override GlobalUpdater.UpdateType updateType => GlobalUpdater.UpdateType.lateUpdate3;

		protected override GlobalUpdater.UpdateType? updateTypeB => null;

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

		protected override void InstanciarAlteradores(List<AlteradorDeScalaDeBoneDualDeParte> resultado)
		{
			Animator componentInChildren = m_character.GetComponentInChildren<Animator>();
			resultado.Add(this.ProducirDualParte(m_puppet, componentInChildren, Side.L, DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_BrazoSuperior_L, Singleton<MapasDeHuesos>.instance.mapas.femaleBodyConstaintsBonesNamesMap.upperarmTwist01.Get_FullName, Singleton<MapasDeHuesos>.instance.mapas.femaleBonesMap.clavicleDEF.Get_FullName, escalas.brazosMinScala, escalas.brazosMaxScala, Vector3.right, HumanBodyBones.LeftUpperArm));
			resultado.Add(this.ProducirDualParte(m_puppet, componentInChildren, Side.R, DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_BrazoSuperior_R, Singleton<MapasDeHuesos>.instance.mapas.femaleBodyConstaintsBonesNamesMap.upperarmTwist01.Get_FullName, Singleton<MapasDeHuesos>.instance.mapas.femaleBonesMap.clavicleDEF.Get_FullName, escalas.brazosMinScala, escalas.brazosMaxScala, Vector3.right, HumanBodyBones.RightUpperArm));
		}

		protected override void InstanciarAlteradoresB(List<AlteradorDeScalaDeBoneDeParte> resultado)
		{
			Animator componentInChildren = m_character.GetComponentInChildren<Animator>();
			resultado.Add(this.ProducirParte(m_puppet, componentInChildren, Side.L, DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_AnteBrazoSuperior_L, Singleton<MapasDeHuesos>.instance.mapas.femaleBodyConstaintsBonesNamesMap.forearmTwist01.Get_FullName, escalas.brazosMinScala, escalas.brazosMaxScala, HumanBodyBones.LeftLowerArm));
			resultado.Add(this.ProducirParte(m_puppet, componentInChildren, Side.R, DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_AnteBrazoSuperior_R, Singleton<MapasDeHuesos>.instance.mapas.femaleBodyConstaintsBonesNamesMap.forearmTwist01.Get_FullName, escalas.brazosMinScala, escalas.brazosMaxScala, HumanBodyBones.RightLowerArm));
		}
	}
}

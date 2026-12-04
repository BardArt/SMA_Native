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
	[LabelLocalizado("<i>Mesh:</i> Torzo", "US")]
	public sealed class AlteracionesDependientesDeMeshDeTorzoGeneral : HolderDeAlteradores<AlteradorDeScalaDeBoneDeParte>
	{
		[Serializable]
		public class Medidas
		{
			public Vector3 spine02MinScala = new Vector3(0.9f, 0.99f, 0.95f);

			public Vector3 spine02MaxScala = new Vector3(1.03f, 1.01f, 1.05f);

			public Vector3 spine01MinScala = new Vector3(0.7f, 0.99f, 0.95f);

			public Vector3 spine01MaxScala = new Vector3(1.2f, 1.01f, 1.05f);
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
			resultado.Add(this.ProducirParte(m_puppet, componentInChildren, Side.none, DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_Spine02, Singleton<MapasDeHuesos>.instance.mapas.femaleBonesMap.spine02_DEF.Get_FullName, medidas.spine02MinScala, medidas.spine02MaxScala, HumanBodyBones.Chest, 0.33f));
			resultado.Add(this.ProducirParte(m_puppet, componentInChildren, Side.none, DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_Spine01, Singleton<MapasDeHuesos>.instance.mapas.femaleBonesMap.spine01_DEF.Get_FullName, medidas.spine01MinScala, medidas.spine01MaxScala, HumanBodyBones.Spine, 0.25f));
		}
	}
}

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
	[LabelLocalizado("<i>Mesh:</i> Head 2", "US")]
	public sealed class AlteracionesDependientesDeMeshDeCabezaGeneral : HolderDeAlteradores<AlteradorDeScalaDeBoneDeParte>
	{
		[Serializable]
		public class Escalas
		{
			public Vector3 headMinScala = new Vector3(0.9f, 0.9f, 0.9f);

			public Vector3 headMaxScala = new Vector3(1.07f, 1.07f, 1.07f);

			public float headMuscleMod = 0.5f;
		}

		public Escalas escalas = new Escalas();

		private PuppetMaster m_puppet;

		protected Character m_character;

		protected override GlobalUpdater.UpdateType updateType => GlobalUpdater.UpdateType.onAI3;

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
			resultado.Add(this.ProducirParte(m_puppet, componentInChildren, Side.none, DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_Cabeza, Singleton<MapasDeHuesos>.instance.mapas.femaleBonesMap.neck01.Get_FullName, escalas.headMinScala, escalas.headMaxScala, HumanBodyBones.Head, escalas.headMuscleMod, cambiarAlturaDeCollider: true));
		}
	}
}

using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Puppet.Alteradores;
using Assets._ReusableScripts.Globales.Updater;
using RootMotion.Dynamics;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Characters.Alteradores.Holders
{
	[LabelLocalizado("<i>Mesh:</i> Hands", "US")]
	public sealed class AlteracionesDependientesDeMeshDeManosGeneral : HolderDeAlteradores<AlteradorDeScalaDeBoneDeParte>
	{
		[Serializable]
		public class Escalas
		{
			public Vector3 piesManosMinScala = new Vector3(0.88f, 0.88f, 0.88f);

			public Vector3 piesManosMaxScala = new Vector3(1.1f, 1.1f, 1.1f);
		}

		public Escalas escalas = new Escalas();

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
			resultado.Add(this.ProducirParte(m_puppet, componentInChildren, Side.L, DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_Mano_L, escalas.piesManosMinScala, escalas.piesManosMaxScala, HumanBodyBones.LeftHand));
			resultado.Add(this.ProducirParte(m_puppet, componentInChildren, Side.R, DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_Mano_R, escalas.piesManosMinScala, escalas.piesManosMaxScala, HumanBodyBones.RightHand));
		}
	}
}

using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores;
using Assets._ReusableScripts.Globales.Updater;
using RootMotion.Dynamics;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Characters.Alteradores.Holders
{
	[LabelLocalizado("<i>Mesh:</i> Body 2", "US")]
	public sealed class AlteracionesDependientesDeMeshGeneral : HolderDeAlteradores<AlteradorDeScalaDeBoneDual>
	{
		[Serializable]
		public class Escalas
		{
			public Vector3 minScalaPuppet = Vector3.one * (7f / 9f);

			public Vector3 maxScalaPuppet = Vector3.one * 1.2f;
		}

		public Escalas escalas = new Escalas();

		private PuppetMaster m_puppet;

		private Character m_character;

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

		protected override void InstanciarAlteradores(List<AlteradorDeScalaDeBoneDual> resultado)
		{
			Transform rootBoneTransform = m_character.rootBoneTransform;
			AlteradorDeScalaDeBoneDual item = new AlteradorDeScalaDeBoneDual(DiccionarioDeNombresDeAlteradoresFemeninos.Scala_Puppet, this, rootBoneTransform, m_puppet?.transform, escalas.minScalaPuppet, escalas.maxScalaPuppet, Vector3.one);
			resultado.Add(item);
		}
	}
}

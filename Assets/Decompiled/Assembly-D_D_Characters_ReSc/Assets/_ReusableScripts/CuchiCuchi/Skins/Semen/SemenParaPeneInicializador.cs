using System.Collections;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.BeachGirl.Males;
using Assets.TValle.BeachGirl.Runtime.Semens;
using Assets._ReusableScripts.CuchiCuchi.Particulas;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Skins.Semen
{
	[RequireComponent(typeof(SemenParaPene))]
	public class SemenParaPeneInicializador : CustomMonobehaviour
	{
		[SerializeField]
		private CharacterPenisAdder m_adder;

		private SemenParaPene m_SemenParaPene;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_SemenParaPene = GetComponent<SemenParaPene>();
			if (!m_adder.wasAdded)
			{
				m_adder.added += M_adder_added;
			}
			else
			{
				M_adder_added(m_adder);
			}
		}

		private void M_adder_added(BehaviourAdder obj)
		{
			StartCoroutine(WaitPorPenisCorutine(m_adder.penis));
		}

		private IEnumerator WaitPorPenisCorutine(Penis pene)
		{
			while (!pene.isStared)
			{
				yield return null;
			}
			EmisorDeSemenChain emisor = Object.Instantiate(Singleton<ColleccionDeParticulas>.instance.emisorParaPenePrefab, pene.tipPhysics.position, pene.tipPhysics.rotation * Quaternion.AngleAxis(180f, Vector3.up), pene.tipPhysics);
			m_SemenParaPene.Init(pene, emisor);
			Object.Destroy(this);
		}
	}
}

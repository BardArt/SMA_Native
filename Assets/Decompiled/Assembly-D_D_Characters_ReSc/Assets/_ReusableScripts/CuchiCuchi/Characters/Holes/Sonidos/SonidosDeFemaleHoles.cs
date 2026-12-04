using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.CuchiCuchi.Holes.Sonidos;
using Assets._ReusableScripts.CuchiCuchi.PhysicsAndBonesScripts;
using Assets._ReusableScripts.Sonidos;
using Assets._ReusableScripts.Succion.Sonidos;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Characters.Holes.Sonidos
{
	public class SonidosDeFemaleHoles : CustomUpdatedMonobehaviourBase
	{
		[SerializeField]
		private Transform m_succionBocaRoot;

		private FemaleChar m_FemaleChar;

		[ReadOnlyUI]
		[SerializeField]
		private ReporductorDeSonidosConstantesDeHolePenetracion m_vag;

		[ReadOnlyUI]
		[SerializeField]
		private ReporductorDeSonidosConstantesDeHolePenetracion m_anus;

		[ReadOnlyUI]
		[SerializeField]
		private ReporductorDeSonidosConstantesDeHolePenetracion m_boca;

		[ReadOnlyUI]
		[SerializeField]
		private SonidosGenericosSegunInputTrial m_anusSemenOut;

		[ReadOnlyUI]
		[SerializeField]
		private SonidosGenericosSegunInputSingle m_vagSemenOut;

		[ReadOnlyUI]
		[SerializeField]
		private SonidosDeLiberacionDeSuccionDeBoca m_bocaSuccionLiberada;

		[ReadOnlyUI]
		[SerializeField]
		private SonidosDeLiberacionDeSuccionDeBoca m_bocaSuccionLiberadaPerdidaDeSello;

		[ReadOnlyUI]
		[SerializeField]
		private SonidosDeLiberacionDeSuccionDeBoca m_bocaSuccionLiberadaPerdidaDePiston;

		[ReadOnlyUI]
		[SerializeField]
		private SonidosDeLiberacionDeExplosionDeGarganta m_gargantaExplosionLiberada;

		public SonidosDeLiberacionDeExplosionDeGarganta gargantaExplosionLiberada => m_gargantaExplosionLiberada;

		public SonidosGenericosSegunInputTrial anusSemenOut => m_anusSemenOut;

		public SonidosGenericosSegunInputSingle vagSemenOut => m_vagSemenOut;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_FemaleChar = this.GetComponentEnRoot<FemaleChar>();
			if (m_FemaleChar == null)
			{
				throw new ArgumentNullException("m_FemaleChar", "m_FemaleChar null reference.");
			}
			if (!m_FemaleChar.apareienciaFisicaLoaded)
			{
				m_FemaleChar.loadingApareienciaFisica += M_FemaleChar_stared;
			}
			else
			{
				M_FemaleChar_stared(m_FemaleChar);
			}
		}

		private void M_FemaleChar_stared(ICharacter sender)
		{
			ColleccionDeReproductoresDeSonidoParaHoles instance = Singleton<ColleccionDeReproductoresDeSonidoParaHoles>.instance;
			if (m_FemaleChar.vagHole != null)
			{
				m_vag = UnityEngine.Object.Instantiate(instance.holePenetracion);
				ConfigTrans(m_vag, m_FemaleChar.vagHole);
				ConfigInstance(m_vag, m_FemaleChar.vagHole);
				ConfigLayer(m_vag, m_FemaleChar.vagHole);
				SonidoProductor componentNotNull = m_FemaleChar.vagHole.entrada.GetComponentNotNull<SonidoProductor>();
				componentNotNull.textura = TexturaDeObjetoSonoro.skin;
				componentNotNull.forma = FormaDeObjetoSonoro.concava;
				m_vagSemenOut = UnityEngine.Object.Instantiate(instance.semenLiberadoPorVag);
				m_vagSemenOut.productor = componentNotNull;
				ConfigTrans(m_vagSemenOut, m_FemaleChar.vagHole);
				ConfigInstance(m_vagSemenOut, m_FemaleChar.vagHole);
				ConfigLayer(m_vagSemenOut, m_FemaleChar.vagHole);
			}
			if (m_FemaleChar.anusHole != null)
			{
				m_anus = UnityEngine.Object.Instantiate(instance.holePenetracion);
				ConfigTrans(m_anus, m_FemaleChar.anusHole);
				ConfigInstance(m_anus, m_FemaleChar.anusHole);
				ConfigLayer(m_anus, m_FemaleChar.anusHole);
				SonidoProductor componentNotNull2 = m_FemaleChar.anusHole.entrada.GetComponentNotNull<SonidoProductor>();
				componentNotNull2.textura = TexturaDeObjetoSonoro.skin;
				componentNotNull2.forma = FormaDeObjetoSonoro.concava;
				m_anusSemenOut = UnityEngine.Object.Instantiate(instance.semenLiberadoPorAno);
				m_anusSemenOut.productor = componentNotNull2;
				ConfigTrans(m_anusSemenOut, m_FemaleChar.anusHole);
				ConfigInstance(m_anusSemenOut, m_FemaleChar.anusHole);
				ConfigLayer(m_anusSemenOut, m_FemaleChar.anusHole);
			}
			if (m_FemaleChar.bocaHole != null)
			{
				m_boca = UnityEngine.Object.Instantiate(instance.bocaPenetracion);
				ConfigTrans(m_boca, m_FemaleChar.bocaHole);
				ConfigInstance(m_boca, m_FemaleChar.bocaHole);
				ConfigLayer(m_boca, m_FemaleChar.bocaHole);
			}
			if (m_FemaleChar.bocaHole != null)
			{
				CollecionDeSonidosDeLiberacionDeSuccionDeBoca instance2 = Singleton<CollecionDeSonidosDeLiberacionDeSuccionDeBoca>.instance;
				CollecionDeSonidosDeLiberacionDePresionDeGarganta instance3 = Singleton<CollecionDeSonidosDeLiberacionDePresionDeGarganta>.instance;
				m_bocaSuccionLiberada = UnityEngine.Object.Instantiate(instance2.liberacion);
				ConfigTrans(m_bocaSuccionLiberada, m_succionBocaRoot);
				ConfigInstance(m_bocaSuccionLiberada, m_FemaleChar.bocaHole);
				ConfigLayer(m_bocaSuccionLiberada, m_FemaleChar.bocaHole);
				m_bocaSuccionLiberadaPerdidaDeSello = UnityEngine.Object.Instantiate(instance2.liberacionConPiston);
				ConfigTrans(m_bocaSuccionLiberadaPerdidaDeSello, m_succionBocaRoot);
				ConfigInstance(m_bocaSuccionLiberadaPerdidaDeSello, m_FemaleChar.bocaHole);
				ConfigLayer(m_bocaSuccionLiberadaPerdidaDeSello, m_FemaleChar.bocaHole);
				m_bocaSuccionLiberadaPerdidaDePiston = UnityEngine.Object.Instantiate(instance2.liberacionSinPiston);
				ConfigTrans(m_bocaSuccionLiberadaPerdidaDePiston, m_succionBocaRoot);
				ConfigInstance(m_bocaSuccionLiberadaPerdidaDePiston, m_FemaleChar.bocaHole);
				ConfigLayer(m_bocaSuccionLiberadaPerdidaDePiston, m_FemaleChar.bocaHole);
				m_gargantaExplosionLiberada = UnityEngine.Object.Instantiate(instance3.liberacion);
				ConfigTrans(m_gargantaExplosionLiberada, m_succionBocaRoot);
				ConfigInstance(m_gargantaExplosionLiberada, m_FemaleChar.bocaHole);
				ConfigLayer(m_gargantaExplosionLiberada, m_FemaleChar.bocaHole);
			}
		}

		private static void ConfigTrans(Component instancia, BoneStretchedChain hole)
		{
			instancia.transform.parent = hole.transform;
			instancia.transform.localPosition = Vector3.zero;
			instancia.transform.localScale = Vector3.one;
			instancia.transform.localRotation = Quaternion.identity;
		}

		private static void ConfigTrans(Component instancia, Transform parent)
		{
			instancia.transform.parent = parent.transform;
			instancia.transform.localPosition = Vector3.zero;
			instancia.transform.localScale = Vector3.one;
			instancia.transform.localRotation = Quaternion.identity;
		}

		private static void ConfigInstance(CustomMonobehaviourBase instancia, BoneStretchedChain hole)
		{
			if (instancia.isStared || instancia.isAwaken)
			{
				throw new NotSupportedException();
			}
			instancia.gameObject.layer = hole.gameObject.layer;
			instancia.enabled = true;
			instancia.gameObject.SetActive(value: false);
			instancia.gameObject.SetActive(value: true);
		}

		private static void ConfigLayer(Component instancia, BoneStretchedChain hole)
		{
			instancia.transform.ExecDeepChild(delegate(Transform t)
			{
				t.gameObject.layer = hole.gameObject.layer;
			});
		}
	}
}

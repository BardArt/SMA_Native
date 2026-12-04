using System;
using System.Linq;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.CuchiCuchi.Skins;
using Assets._ReusableScripts.CuchiCuchi.Skins.Estimulos.Sonidos;
using Assets._ReusableScripts.CuchiCuchi.Skins.Estimulos.Sonidos.Inicializadores;
using Assets._ReusableScripts.Sonidos;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Characters.Skins.Sonidos
{
	public class SonidosDeFemaleHitSkins : CustomUpdatedMonobehaviourBase
	{
		[Serializable]
		public class Reproductores
		{
			public RerpoductorConstanteOnSkinTouch skinCaricia;

			public RerpoductorUnaVezOnSkinTouch skinPadPlana;

			public RerpoductorBlendingUnaVezOnManyHitSkinsTouch skinPadConcava;

			public RerpoductorUnaVezOnSkinTouch skinHitPlana;
		}

		private FemaleSkins m_FemaleSkins;

		[SerializeField]
		private Reproductores m_TorzoYHead = new Reproductores();

		[SerializeField]
		private Reproductores m_BrazoL = new Reproductores();

		[SerializeField]
		private Reproductores m_BrazoR = new Reproductores();

		[SerializeField]
		private Reproductores m_PiernaL = new Reproductores();

		[SerializeField]
		private Reproductores m_PiernaR = new Reproductores();

		[SerializeField]
		private Reproductores m_Senos = new Reproductores();

		[SerializeField]
		private Reproductores m_Nalgas = new Reproductores();

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_FemaleSkins = this.GetComponentEnRoot<FemaleSkins>();
			if (m_FemaleSkins == null)
			{
				throw new ArgumentNullException("m_FemaleSkins", "m_FemaleSkins null reference.");
			}
			if (!m_FemaleSkins.isStared)
			{
				m_FemaleSkins.stared += M_FemaleSkins_stared;
			}
			else
			{
				M_FemaleSkins_stared(m_FemaleSkins);
			}
		}

		private void M_FemaleSkins_stared(object sender)
		{
			if (m_FemaleSkins.hitSkins.useSkins)
			{
				TorzoYHead();
				AddTo(base.transform, "BrazoL", m_BrazoL, HitPartEnum.brazo_L, HitPartEnum.anteBrazo_L, HitPartEnum.mano_L);
				AddTo(base.transform, "BrazoR", m_BrazoR, HitPartEnum.brazo_R, HitPartEnum.anteBrazo_R, HitPartEnum.mano_R);
				AddTo(base.transform, "PiernaL", m_PiernaL, HitPartEnum.pierna_L, HitPartEnum.canilla_L, HitPartEnum.pie_L);
				AddTo(base.transform, "PiernaR", m_PiernaR, HitPartEnum.pierna_R, HitPartEnum.canilla_R, HitPartEnum.pie_R);
				AddTo(base.transform, "Senos", m_Senos, HitPartEnum.seno000_L, HitPartEnum.seno001_L, HitPartEnum.seno000_R, HitPartEnum.seno001_R);
				AddTo(base.transform, "Nalgas", m_Nalgas, HitPartEnum.nalga_L, HitPartEnum.nalga_R);
			}
		}

		private void TorzoYHead()
		{
			ColleccionDeReproductoresDeSonidoParaHitSkins instance = Singleton<ColleccionDeReproductoresDeSonidoParaHitSkins>.instance;
			Transform parent = base.transform.CreateChild("TorzoYHead");
			m_TorzoYHead.skinCaricia = UnityEngine.Object.Instantiate(instance.skinCaricia, parent, worldPositionStays: false);
			m_TorzoYHead.skinPadPlana = UnityEngine.Object.Instantiate(instance.skinPadPlana, parent, worldPositionStays: false);
			m_TorzoYHead.skinPadConcava = UnityEngine.Object.Instantiate(instance.skinPadConcava, parent, worldPositionStays: false);
			m_TorzoYHead.skinHitPlana = UnityEngine.Object.Instantiate(instance.skinHitPlana, parent, worldPositionStays: false);
			FindConfigInit(m_TorzoYHead.skinCaricia, HitPartEnum.cabeza, HitPartEnum.torzo, HitPartEnum.lengua);
			FindConfigInit(m_TorzoYHead.skinPadPlana, HitPartEnum.cabeza, HitPartEnum.torzo, HitPartEnum.lengua);
			FindConfigInit(m_TorzoYHead.skinPadConcava, HitPartEnum.cabeza, HitPartEnum.torzo, HitPartEnum.lengua);
			FindConfigInit(m_TorzoYHead.skinHitPlana, HitPartEnum.cabeza, HitPartEnum.torzo, HitPartEnum.lengua);
		}

		private static void AddTo(Transform parent, string rootName, Reproductores holder, params HitPartEnum[] paraHitSkins)
		{
			ColleccionDeReproductoresDeSonidoParaHitSkins instance = Singleton<ColleccionDeReproductoresDeSonidoParaHitSkins>.instance;
			Transform parent2 = parent.CreateChild(rootName);
			holder.skinCaricia = UnityEngine.Object.Instantiate(instance.skinCaricia, parent2, worldPositionStays: false);
			holder.skinPadPlana = UnityEngine.Object.Instantiate(instance.skinPadPlana, parent2, worldPositionStays: false);
			holder.skinPadConcava = UnityEngine.Object.Instantiate(instance.skinPadConcava, parent2, worldPositionStays: false);
			holder.skinHitPlana = UnityEngine.Object.Instantiate(instance.skinHitPlana, parent2, worldPositionStays: false);
			FindConfigInit(holder.skinCaricia, paraHitSkins);
			FindConfigInit(holder.skinPadPlana, paraHitSkins);
			FindConfigInit(holder.skinPadConcava, paraHitSkins);
			FindConfigInit(holder.skinHitPlana, paraHitSkins);
		}

		private static void FindConfigInit(ReproductorDeSonidos instancia, params HitPartEnum[] paraHitSkins)
		{
			if (instancia.isStared || instancia.isAwaken)
			{
				throw new NotSupportedException();
			}
			InicializadorDeHitSkinReproductor component = instancia.GetComponent<InicializadorDeHitSkinReproductor>();
			component.paraPadre = false;
			component.paraHitSkins = paraHitSkins.ToList();
			component.paraEmulatedHitSkins.Clear();
			instancia.enabled = true;
			instancia.gameObject.SetActive(value: false);
			instancia.gameObject.SetActive(value: true);
		}
	}
}

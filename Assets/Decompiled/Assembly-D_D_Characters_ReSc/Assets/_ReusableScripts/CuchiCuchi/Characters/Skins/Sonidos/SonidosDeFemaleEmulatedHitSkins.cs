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
	public class SonidosDeFemaleEmulatedHitSkins : CustomUpdatedMonobehaviourBase
	{
		[Serializable]
		public class Reproductores
		{
			public RerpoductorConstanteOnSkinTouch skinCaricia;
		}

		private FemaleSkins m_FemaleSkins;

		[SerializeField]
		private Reproductores m_Clit = new Reproductores();

		[SerializeField]
		private Reproductores m_VagLabia = new Reproductores();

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
				AddTo(base.transform, "Clit", m_Clit, BodyPartEnum.clitoris);
				AddTo(base.transform, "VagLabia", m_VagLabia, BodyPartEnum.labiosVaginales);
			}
		}

		private static void AddTo(Transform parent, string rootName, Reproductores holder, params BodyPartEnum[] paraEmuHitSkins)
		{
			ColleccionDeReproductoresDeSonidoParaHitSkins instance = Singleton<ColleccionDeReproductoresDeSonidoParaHitSkins>.instance;
			Transform parent2 = parent.CreateChild(rootName);
			holder.skinCaricia = UnityEngine.Object.Instantiate(instance.emulatedHitSkinCaricia, parent2, worldPositionStays: false);
			FindConfigInit(holder.skinCaricia, paraEmuHitSkins);
		}

		private static void FindConfigInit(ReproductorDeSonidos instancia, params BodyPartEnum[] paraEmuHitSkins)
		{
			if (instancia.isStared || instancia.isAwaken)
			{
				throw new NotSupportedException();
			}
			InicializadorDeHitSkinReproductor component = instancia.GetComponent<InicializadorDeHitSkinReproductor>();
			component.paraPadre = false;
			component.paraHitSkins.Clear();
			component.paraEmulatedHitSkins = paraEmuHitSkins.ToList();
			instancia.enabled = true;
			instancia.gameObject.SetActive(value: false);
			instancia.gameObject.SetActive(value: true);
		}
	}
}

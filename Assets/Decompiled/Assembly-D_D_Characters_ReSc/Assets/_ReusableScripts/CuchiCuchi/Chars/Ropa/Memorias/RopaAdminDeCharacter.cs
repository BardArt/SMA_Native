using System;
using System.Collections;
using System.Collections.Generic;
using Assets.Base.Plugins.Runtime;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.CuchiCuchi.Ropa;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Ropa.Memorias
{
	[RequireComponent(typeof(IRopaManager))]
	public class RopaAdminDeCharacter : AplicableBehaviour, IRopaDeCharacterAdmin
	{
		[Serializable]
		public class GeneracionConfig
		{
			public bool incluirShoes = true;

			public bool incluirsuperiorExterior;
		}

		public bool generar = true;

		[ReadOnlyUI]
		[SerializeField]
		private bool m_estaGenerando;

		public GeneracionConfig generacionConfig = new GeneracionConfig();

		private IRopaManager m_IRopaManager;

		private ICharacterRoot m_ICharacterRoot;

		bool IRopaDeCharacterAdmin.generar
		{
			get
			{
				return generar;
			}
			set
			{
				generar = value;
			}
		}

		public bool estaGenerando => m_estaGenerando;

		public ICharacterRoot characterRoot => m_ICharacterRoot;

		public IRopaManager manager => m_IRopaManager;

		public event Action<RopaAdminDeCharacter> generated;

		public event Action<IRopaDeCharacterAdmin> onGenerated;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_ICharacterRoot = this.GetRoot();
			if (m_ICharacterRoot == null)
			{
				throw new ArgumentNullException("m_ICharacterRoot", "m_ICharacterRoot null reference.");
			}
			m_IRopaManager = GetComponent<IRopaManager>();
			if (m_IRopaManager == null)
			{
				throw new ArgumentNullException("m_IRopaManager", "m_IRopaManager null reference.");
			}
			SetYieldStart();
		}

		protected override IEnumerator YieldStartUnityEvent()
		{
			yield return new WaitUntil(() => m_IRopaManager.isStared);
			yield return new WaitUntil(() => !m_IRopaManager.isLoadingConjunto);
			if (generar && m_IRopaManager.loadedConjunto == null)
			{
				yield return Generar(ItemQuality.Defective, 10f);
			}
			else
			{
				yield return null;
			}
		}

		public IEnumerator Generar(Action ended = null)
		{
			return Generar(ItemQuality.Common, 10f, ended);
		}

		public IEnumerator Generar(ItemQuality lookingFor, float lookingForPrecisionPercentage, Action ended = null)
		{
			if (m_estaGenerando)
			{
				yield return new WaitUntil(() => !m_estaGenerando);
			}
			m_estaGenerando = true;
			List<Pieza> list = new List<Pieza>();
			Singleton<GeneradorDeConjuntosDeRopaAleatoriosFemeninos>.instance.GenerarRandom(list, generacionConfig.incluirShoes, lookingFor, lookingForPrecisionPercentage);
			base.transform.DestroyChild("MapaUnico_Multiple:TODO");
			MapaLocalConjuntoDeRopa mapaLocalConjuntoDeRopa = base.transform.CreateChild("MapaUnico_Multiple:TODO", heredarLayer: true).gameObject.AddComponent<MapaLocalConjuntoDeRopa>();
			mapaLocalConjuntoDeRopa.piezas = list;
			m_IRopaManager.conjuntoToLoad = mapaLocalConjuntoDeRopa;
			yield return StartCoroutine(m_IRopaManager.LoadConjunto());
			m_estaGenerando = false;
			ended?.Invoke();
			try
			{
				this.generated?.Invoke(this);
				this.onGenerated?.Invoke(this);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception);
			}
		}

		protected override CustomMonobehaviourBotonConfig Boton2()
		{
			return new CustomMonobehaviourBotonConfig
			{
				text = "Generar",
				editorTimeVisible = false
			};
		}

		protected override void OnAplicar2()
		{
			base.OnAplicar2();
			if (m_IRopaManager?.isStared == true)
			{
				StartCoroutine(Generar());
			}
		}

		protected override CustomMonobehaviourBotonConfig Boton3()
		{
			return new CustomMonobehaviourBotonConfig
			{
				text = "Generar Cheap",
				editorTimeVisible = false
			};
		}

		protected override void OnAplicar3()
		{
			base.OnAplicar3();
			if (m_IRopaManager?.isStared == true)
			{
				StartCoroutine(Generar(ItemQuality.Defective, 50f));
			}
		}

		protected override CustomMonobehaviourBotonConfig Boton4()
		{
			return new CustomMonobehaviourBotonConfig
			{
				text = "Generar Expe",
				editorTimeVisible = false
			};
		}

		protected override void OnAplicar4()
		{
			base.OnAplicar4();
			if (m_IRopaManager?.isStared == true)
			{
				StartCoroutine(Generar(ItemQuality.Legendary, 50f));
			}
		}
	}
}

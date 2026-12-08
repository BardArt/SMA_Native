using System;
using System.Collections;
using System.Collections.Generic;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.BeachGirl.Characters.Male.Runtime.Memoria;
using Assets.TValle.Pro.Entrevista.Runtime.Actividades;
using Assets.TValle.Pro.Entrevista.Runtime.Actividades.Loaders;
using Assets.TValle.Pro.Entrevista.Runtime.Actividades.Loaders.Abstracts;
using Assets.TValle.Pro.Entrevista.Runtime.Economia;
using Assets.TValle.Pro.Entrevista.Runtime.General.Globales;
using Assets.TValle.Pro.Entrevista.Runtime.General.Memoria;
using Assets.TValle.Pro.Entrevista.Runtime.General.UI.Modelos;
using Assets._ReusableScripts;
using Assets._ReusableScripts.CuchiCuchi;
using Assets._ReusableScripts.CuchiCuchi.Characters.Alteradores;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Mapas.Genetica.NPCs.Handlers;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Characters.Alteradores.Holders.Masculinos;
using Assets._ReusableScripts.CuchiCuchi.Ropa;
using Assets._ReusableScripts.Globales;
using Assets._ReusableScripts.Globales.Mapas;
using Assets._ReusableScripts.Memorias.JsonMemorias;
using Assets._ReusableScripts.Scenes;
using Assets._ReusableScripts.UI.Drawing;
using Assets._ReusableScripts.UI.Drawing.Elementos.Abstracts;
using Assets._ReusableScripts.UI.Modales.Globales;
using UnityEngine;

namespace Assets.TValle.Pro.Entrevista.Runtime.General.UI
{
	public class PanelNewGameMenu : PanelBaseSingleModel<NewGameModel>
	{
		[SerializeField]
		private MaleChar m_MaleCharSelector;

		private AlteradoresDeMasculinos m_AlteradoresDeMasculinos;

		private AlteradoresDeCharacterMasculino m_alteradores;

		private AlteracionesDependientesDeMaleDeMeshGeneral m_alteradoresDependientes;

		private IRopaManager m_IRopaManager;

		private HashSet<IConjuntoDeRopa> m_changingTo = new HashSet<IConjuntoDeRopa>();

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			if (m_MaleCharSelector == null)
			{
				throw new ArgumentNullException("m_MaleCharSelector", "m_MaleCharSelector null reference.");
			}
			m_AlteradoresDeMasculinos = m_MaleCharSelector.GetComponentEnRoot<AlteradoresDeMasculinos>();
			m_alteradores = m_MaleCharSelector.GetComponentEnRoot<AlteradoresDeCharacterMasculino>();
			m_alteradoresDependientes = m_MaleCharSelector.GetComponentEnRoot<AlteracionesDependientesDeMaleDeMeshGeneral>();
			m_IRopaManager = m_MaleCharSelector.GetComponentEnRoot<IRopaManager>();
			if (m_IRopaManager == null)
			{
				throw new ArgumentNullException("m_IRopaManager", "m_IRopaManager null reference.");
			}
			if (m_AlteradoresDeMasculinos == null)
			{
				throw new ArgumentNullException("m_AlteradoresDeMasculinos", "m_AlteradoresDeMasculinos null reference.");
			}
			if (m_alteradores == null)
			{
				throw new ArgumentNullException("m_alteradores", "m_alteradores null reference.");
			}
			if (m_alteradoresDependientes == null)
			{
				throw new ArgumentNullException("m_alteradoresDependientes", "m_alteradoresDependientes null reference.");
			}
			SetYieldStart();
		}

		protected override IEnumerator YieldStartUnityEvent()
		{
			m_MaleCharSelector.gameObject.SetActive(value: false);
			while (!m_AlteradoresDeMasculinos.instanciado || !m_alteradores.isControlladorDeMalePielStared)
			{
				yield return null;
			}
			M_model_onAttreibutoAlturaChanged();
			M_model_onAttreibutoMoneyChanged();
			M_model_onAttreibutoPenisChanged();
			M_model_onAttreibutoShapeChanged();
			M_model_onSkinChanged();
			m_model.onAttreibutoAlturaChanged += M_model_onAttreibutoAlturaChanged;
			m_model.onAttreibutoMoneyChanged += M_model_onAttreibutoMoneyChanged;
			m_model.canChangeAttreibutoMoney += M_model_canChangeAttreibutoMoney;
			m_model.onAttreibutoPenisChanged += M_model_onAttreibutoPenisChanged;
			m_model.onAttreibutoShapeChanged += M_model_onAttreibutoShapeChanged;
			m_model.onSkinChanged += M_model_onSkinChanged;
			m_model.onPanelValuesChanged += M_model_onPanelValuesChanged;
			m_model.onCancel += M_model_onCancel;
			m_model.onStart += M_model_onStart;
			if (m_dibujarOnStart)
			{
				CrearYDibujar();
			}
		}

		protected override void OnShowed()
		{
			base.OnShowed();
			m_model.isValid = false;
			m_MaleCharSelector.gameObject.SetActive(value: true);
		}

		protected override void OnHided()
		{
			base.OnHided();
			m_MaleCharSelector.gameObject.SetActive(value: false);
		}

		private void M_model_onStart()
		{
			ActualizarValoresDeModelo();
			m_model.isValid = false;
			m_model.RefreshStartButton();
			Singleton<ActividadesManager>.instance.SetUIInputsActive(active: false);
			StartCoroutine(WaitConjuntosToEndLoad());
		}

		private void M_model_onCancel()
		{
			Clear();
		}

		private void M_model_onAttreibutoShapeChanged()
		{
			m_alteradores.alteradorDeFatValor = GetFatValue(m_model.slimness);
			m_alteradores.alteradorDeThinValor = GetThinValue(m_model.slimness);
			m_alteradores.alteradorDeMuscleValor = GetMuscleValue(m_model.musculos);
			m_alteradores.alteradorDeOldValor = GetOldValue(m_model.youngness);
		}

		private void M_model_onSkinChanged()
		{
			float saturationValue = GetSaturationValue(m_model.skinColor);
			float valueValue = GetValueValue(m_model.skinColor);
			float hueValue = GetHueValue(m_model.skinColor);
			m_alteradores.canBeTransparent = false;
			m_alteradores.skinSaturationMod = saturationValue;
			m_alteradores.skinValueMod = valueValue;
			m_alteradores.skinHueMod = hueValue;
		}

		private void M_model_onAttreibutoAlturaChanged()
		{
			m_alteradoresDependientes.alteradorDeEscalaValor = GetHeightValue(m_model.altura);
		}

		private void M_model_onAttreibutoPenisChanged()
		{
			m_alteradores.alteradorDePackageValor = GetPackageValue(m_model.dickSize);
		}

		private void M_model_onAttreibutoMoneyChanged()
		{
			IConjuntoDeRopa conjunto = GetConjunto(m_model.money + 1);
			if (conjunto != m_IRopaManager.loadedConjunto)
			{
				StartCoroutine(ChangeConjuntoDeRopa(conjunto));
			}
		}

		private static float GetFatValue(float slimness)
		{
			return LoaderDeNpcMasculinos.GetFatValue(MathfExtension.InverseLerpConMedio(-1f, 0f, 1f, slimness));
		}

		private static float GetThinValue(float slimness)
		{
			return LoaderDeNpcMasculinos.GetThinValue(MathfExtension.InverseLerpConMedio(1f, 2f, 3f, slimness));
		}

		private static float GetMuscleValue(float musculos)
		{
			return LoaderDeNpcMasculinos.GetMuscleValue(MathfExtension.InverseLerpConMedio(-1f, 1f, 3f, musculos));
		}

		private static float GetOldValue(float youngness)
		{
			return LoaderDeNpcMasculinos.GetOldValue(MathfExtension.InverseLerpConMedio(-1f, 1f, 3f, youngness));
		}

		// Maps UI skin tone [0..100] to effective normalized range [0..0.9] (max 90)
		private static float GetMappedSkinColorNormalized(float skinColor)
		{
			return Mathf.Lerp(0f, 90f, Mathf.InverseLerp(0f, 100f, skinColor)) / 100f;
		}

		private static float GetSaturationValue(float skinColor)
		{
			return LoaderDeNpcMasculinos.GetSaturationValue(GetMappedSkinColorNormalized(skinColor));
		}

		private static float GetValueValue(float skinColor)
		{
			return LoaderDeNpcMasculinos.GetValueValue(GetMappedSkinColorNormalized(skinColor));
		}

		private static float GetHueValue(float skinColor)
		{
			return LoaderDeNpcMasculinos.GetHueValue(GetMappedSkinColorNormalized(skinColor));
		}

		private static float GetHeightValue(float altura)
		{
			return LoaderDeNpcMasculinos.GetHeightValue(MathfExtension.InverseLerpConMedio(-1f, 0f, 3f, altura));
		}

		private static float GetPackageValue(float dickSize)
		{
			return LoaderDeNpcMasculinos.GetPackageValue(MathfExtension.InverseLerpConMedio(-1f, 1f, 3f, dickSize));
		}

		private static float GetDickSizeValue(float dickSize)
		{
			return LoaderDeNpcMasculinos.GetDickSizeValue(MathfExtension.InverseLerpConMedio(-1f, 1f, 3f, dickSize));
		}

		private static float GetDickGirthValue(float dickSize)
		{
			return LoaderDeNpcMasculinos.GetDickGirthValue(MathfExtension.InverseLerpConMedio(-1f, 1f, 3f, dickSize));
		}

		private static int GetStartingOfficeLvl(int money, bool officeByFunds)
		{
			if (money < -1 || money > 3)
			{
				throw new ArgumentOutOfRangeException(nameof(money), money.ToString());
			}
			if (officeByFunds)
			{
				return money + 1;
			}
			return (money <= 0) ? 0 : 1;
		}

		private static float GetMoneyValue(float money)
		{
			return LoaderDeNpcMasculinos.GetMoneyValue(MathfExtension.InverseLerpConMedio(-1f, 1f, 3f, money));
		}

		public static IConjuntoDeRopa GetConjunto(float officeLvl)
		{
			SMAGameController instance = Singleton<SMAGameController>.instance;
			if (officeLvl <= 1f)
			{
				if (officeLvl == 0f)
				{
					return instance.conjuntosDeRopaIniciales.minusOne;
				}
				if (officeLvl == 1f)
				{
					return instance.conjuntosDeRopaIniciales.zero;
				}
			}
			else
			{
				if (officeLvl == 2f)
				{
					return instance.conjuntosDeRopaIniciales.one;
				}
				if (officeLvl == 3f)
				{
					return instance.conjuntosDeRopaIniciales.two;
				}
				if (officeLvl == 4f)
				{
					return instance.conjuntosDeRopaIniciales.three;
				}
			}
			throw new ArgumentOutOfRangeException(officeLvl.ToString());
		}

		private bool M_model_canChangeAttreibutoMoney(int newConjuntoValue)
		{
			if (m_model.pointsLeft <= 0 && newConjuntoValue > m_model.money)
			{
				return false;
			}
			SMAGameController instance = Singleton<SMAGameController>.instance;
			return newConjuntoValue switch
			{
				-1 => !m_changingTo.Contains(instance.conjuntosDeRopaIniciales.minusOne), 
				0 => !m_changingTo.Contains(instance.conjuntosDeRopaIniciales.zero), 
				1 => !m_changingTo.Contains(instance.conjuntosDeRopaIniciales.one), 
				2 => !m_changingTo.Contains(instance.conjuntosDeRopaIniciales.two), 
				3 => !m_changingTo.Contains(instance.conjuntosDeRopaIniciales.three), 
				_ => throw new ArgumentOutOfRangeException(m_model.money.ToString()), 
			};
		}

		private IEnumerator ChangeConjuntoDeRopa(IConjuntoDeRopa conjunto)
		{
			m_changingTo.Add(conjunto);
			if (m_IRopaManager != null)
			{
				yield return m_IRopaManager.LoadConjuntoAsset(conjunto, removerExistentes: true, null, showLoadingScreen: false);
			}
			m_changingTo.Remove(conjunto);
		}

		private void M_model_onPanelValuesChanged(IUIElementoConValor nameInputField)
		{
			m_model.isValid = !string.IsNullOrWhiteSpace(nameInputField.GetValor().ToString());
		}

		private IEnumerator WaitConjuntosToEndLoad()
		{
			while (m_IRopaManager.isLoadingConjunto)
			{
				yield return null;
			}
			LoadStart();
		}

		private void LoadStart()
		{
			UnloadMainLoadEmptyEntrevista(null, delegate
			{
				string mainCharName = m_model.mainCharName;
				Singleton<ModalWindow>.instance.ClearAll();
				if (string.IsNullOrWhiteSpace(mainCharName))
				{
					throw new InvalidOperationException("nombre de jugador invalido");
				}
				Singleton<ConfiguracionGeneralUsuario>.instance.playerName = mainCharName;
				string text = Singleton<CollecionDeCharacteresIDs>.instance.mainID.ToGuid().ToString();
				GlobalSingletonV2<MemoriaJson>.instance.LeerDeep("UserName", crear: true).AddData("UserName", mainCharName);
				MemoriaDeNpc.SetNombres(GlobalSingletonV2<MemoriaJson>.instance, text, mainCharName, string.Empty);
				IJsonMemoryNode node = GlobalSingletonV2<MemoriaJson>.instance.LeerDeep("root/NPC/MainPlayer/InitialStats", crear: true);
				float fatValue = GetFatValue(m_model.slimness);
				float thinValue = GetThinValue(m_model.slimness);
				float muscleValue = GetMuscleValue(m_model.musculos);
				float oldValue = GetOldValue(m_model.youngness);
				float saturationValue = GetSaturationValue(m_model.skinColor);
				float valueValue = GetValueValue(m_model.skinColor);
				float hueValue = GetHueValue(m_model.skinColor);
				float heightValue = GetHeightValue(m_model.altura);
				float packageValue = GetPackageValue(m_model.dickSize);
				float num = GetDickSizeValue(m_model.dickSize) * MathfExtension.LerpConMedio(0.92f, 1f, 1.1f, MathfExtension.InverseLerpConMedio(-1f, 1f, 3f, m_model.altura));
				float dickGirthValue = GetDickGirthValue(m_model.dickSize);
				float moneyValue = GetMoneyValue(m_model.money);
				IConjuntoDeRopa conjunto = GetConjunto(m_model.money + 1);
				MemoriaDeSMAGamePlay.SetCurrentOfficeLvl(GetStartingOfficeLvl(m_model.money, m_model.officeByFunds));
				MapaDeMaleBlendShapes instance = MapaSingleton<MapaDeMaleBlendShapes>.instance;
				node.AddData(instance.fat, fatValue);
				node.AddData(instance.thin, thinValue);
				node.AddData(instance.muscle, muscleValue);
				node.AddData(instance.old, oldValue);
				node.AddData("S", saturationValue);
				node.AddData("V", valueValue);
				node.AddData("H", hueValue);
				node.AddData("Height", heightValue);
				node.AddData(instance.package, packageValue);
				node.AddData("DickSize", num);
				node.AddData("DickGirth", dickGirthValue);
				node.AddData("Conjunto", m_model.money + 1);
				node.AddData("Fiat", moneyValue);
				MaleCharAparienciaMemory.Registrar(text, fatValue, thinValue, muscleValue, oldValue, saturationValue, valueValue, hueValue, heightValue, packageValue, num, dickGirthValue, 50f);
				MaleCharAparienciaMemory.RegistrarBuildInOutfit(text, m_model.money + 1);
				CharacterWallet.Registrar(text, moneyValue);
				MaleCharRopaMemory.Registrar(text, conjunto);
			});
		}

		private void UnloadMainLoadEmptyEntrevista(Action extraFunction, Action extraFunction2)
		{
			SceneLoader.Pedido pedido = SceneLoader.Pedido.@default;
			pedido.scene.index = 2;
			pedido.doLoadOrDoUnload = false;
			Singleton<SceneLoader>.instance.AddPedido(pedido);
			SceneLoader.Pedido pedido2 = SceneLoader.Pedido.@default;
			pedido2.scene.index = 1;
			pedido2.doLoadOrDoUnload = false;
			pedido2.onPedidoFinalizado += delegate
			{
				extraFunction?.Invoke();
				extraFunction2?.Invoke();
				Type loaderType = GetLoaderDeNivelDeOficina.Empty(MemoriaDeSMAGamePlay.GetCurrentOfficeLvl());
				Singleton<ActividadesManager>.instance.StartActividad("ComenzarATrabajar", loaderType, delegate(IActividadLoader loaderInstance)
				{
					((ITValleActividadEnNuevoHorarioLoader)loaderInstance).flagDontChangeTime = true;
				});
			};
			Singleton<SceneLoader>.instance.AddPedido(pedido2);
		}
	}
}

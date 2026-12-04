using System;
using System.Collections.Generic;
using Assets._ReusableScripts.Controllers;
using Assets._ReusableScripts.CuchiCuchi.Skins.ArmaduresSkins;
using Assets._ReusableScripts.CuchiCuchi._CharactersBasics;
using Assets._ReusableScripts.Globales.Mapas;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Controladores
{
	public sealed class ControladorDeCCAnimationBlendShapes : ControllerMultipleDirectoModificableDeUnSoloFloat, IControladorDeAnimationBlendShapes, IControladorDirecto, IComponentStartable
	{
		private IIKUpdater m_updater;

		private AnimatorCharacter m_character;

		private BlendShapeTransfer m_ToBody;

		private BlendShapeTransfer m_ToLengua;

		private Func<int, float> valueDeIndex;

		private Func<int, float> defValueDeIndex;

		protected override int cantidadDeTipos => MapaSingleton<MapaDeCCAnimationBlendShapes>.instance.valores.Count;

		protected override TipoDeValor valorActualSeModificaComo => TipoDeValor.bajaPrioridad;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_character = this.GetComponentEnRoot<AnimatorCharacter>();
			if (m_character == null)
			{
				throw new ArgumentNullException("m_character", "m_character null reference.");
			}
			m_updater = this.GetComponentEnRoot<IIKUpdater>();
			if (m_updater == null)
			{
				throw new ArgumentNullException("m_updater", "m_updater null reference.");
			}
			m_character.loadedApareienciaFisica += M_character_loadedApareienciaFisica;
			valueDeIndex = ValueDeIndex;
			defValueDeIndex = DefaultsValueDeIndex;
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			m_updater.onAllIKsUpdated += M_updater_iKsUpdated;
			m_updater.onFixingTransforms += M_updater_iKsFixedTransforms;
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			if (m_updater != null)
			{
				m_updater.onAllIKsUpdated -= M_updater_iKsUpdated;
				m_updater.onFixingTransforms -= M_updater_iKsFixedTransforms;
			}
		}

		private void M_character_loadedApareienciaFisica(ICharacter obj)
		{
			Dictionary<string, int> dictionary = new Dictionary<string, int>(MapaSingleton<MapaDeCCAnimationBlendShapes>.instance.valores.Count);
			for (int i = 0; i < MapaSingleton<MapaDeCCAnimationBlendShapes>.instance.valores.Count; i++)
			{
				dictionary.Add(MapaSingleton<MapaDeCCAnimationBlendShapes>.instance.valores[i], i);
			}
			ArmatureSkinsClasificada componentEnRoot = this.GetComponentEnRoot<ArmatureSkinsClasificada>();
			if (componentEnRoot == null)
			{
				throw new ArgumentNullException("amadure", "amadure null reference.");
			}
			m_ToBody = new BlendShapeTransfer(dictionary, componentEnRoot.skinPartes.body.skinnedMeshRenderer, -100f, 200f);
			m_ToLengua = new BlendShapeTransfer(dictionary, componentEnRoot.skinPartes.lengua.skinnedMeshRenderer, -250f, 250f);
			DoStart();
		}

		private void M_updater_iKsFixedTransforms(IIKUpdater obj)
		{
			FixValues();
		}

		private void M_updater_iKsUpdated(IIKUpdater obj)
		{
			DoUpdate();
		}

		protected override void ActualizarValor(int index, Valor valor)
		{
			if (m_ToBody.ContieneShape(valor.id))
			{
				valor.valor = m_ToBody.CurrentValue(valor.id);
			}
			else if (m_ToLengua.ContieneShape(valor.id))
			{
				valor.valor = m_ToLengua.CurrentValue(valor.id);
			}
		}

		public override string KeyDeIndex(int index)
		{
			return MapaSingleton<MapaDeCCAnimationBlendShapes>.instance.valores[index];
		}

		public override int IndexDeKey(string key)
		{
			return MapaSingleton<MapaDeCCAnimationBlendShapes>.instance.ObtenerIndexDeValor(key);
		}

		protected override float ValorPorDefectoDeIndex(int index)
		{
			return 0f;
		}

		protected override void SetValues(Dictionary<int, Resultado> diccResultados, List<Resultado> resultados)
		{
			m_ToBody.TransferShapes(valueDeIndex);
			m_ToLengua.TransferShapes(valueDeIndex);
		}

		protected override void SetDefaultValues()
		{
			m_ToBody.TransferShapes(defValueDeIndex);
			m_ToLengua.TransferShapes(defValueDeIndex);
		}

		private float ValueDeIndex(int index)
		{
			try
			{
				return m_resultados[index].valor;
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return 0f;
			}
		}

		private float DefaultsValueDeIndex(int index)
		{
			return 0f;
		}

		protected override void Updating()
		{
		}

		protected override void Updated()
		{
		}
	}
}

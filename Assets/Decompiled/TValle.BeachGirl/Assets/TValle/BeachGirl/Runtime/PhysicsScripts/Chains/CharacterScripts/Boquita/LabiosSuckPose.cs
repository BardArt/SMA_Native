using System;
using Assets.Base.BeachGirl.Mapas.Runtime;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.SystemasConstraints.RunTime.ChildOfConstraints.Implementation;
using Assets._ReusableScripts.CuchiCuchi;
using Assets._ReusableScripts.Globales.Mapas;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Runtime.PhysicsScripts.Chains.CharacterScripts.Boquita
{
	public sealed class LabiosSuckPose : CustomUpdatedMonobehaviourBase
	{
		[Obsolete("Reempalzado por check de physcis Boca.presionEstaAislada", true)]
		public const float thresholdToSuck = 0.333f;

		[SerializeField]
		private ModificableDeFloat m_minValorModificable = new ModificableDeFloat(0f);

		[SerializeField]
		private ModificableDeFloat m_valorModificable = new ModificableDeFloat(1f);

		[SerializeField]
		[Range(0f, 1f)]
		private float m_weight;

		[ReadOnlyUI]
		[SerializeField]
		private float m_currentWeight;

		public float zOffset = 0.01f;

		[Range(0.005f, 0.025f)]
		public float openning = 0.008f;

		private Transform m_entrada;

		private Transform m_in_Up;

		private Transform m_in_Down;

		private Transform m_in_Up_L;

		private Transform m_in_Up_R;

		private Transform m_in_Down_L;

		private Transform m_in_Down_R;

		private Transform m_in_L;

		private Transform m_in_R;

		private Quaternion m_in_Up_initialRotation;

		private Quaternion m_in_Down_initialRotation;

		private Quaternion m_in_Up_L_initialRotation;

		private Quaternion m_in_Up_R_initialRotation;

		private Quaternion m_in_Down_L_initialRotation;

		private Quaternion m_in_Down_R_initialRotation;

		private Quaternion m_in_L_initialRotation;

		private Quaternion m_in_R_initialRotation;

		private Vector3 m_in_Up_posePosition;

		private Vector3 m_in_Down_posePosition;

		private Vector3 m_in_Up_L_posePosition;

		private Vector3 m_in_Up_R_posePosition;

		private Vector3 m_in_Down_L_posePosition;

		private Vector3 m_in_Down_R_posePosition;

		private Vector3 m_in_L_posePosition;

		private Vector3 m_in_R_posePosition;

		private Matrix4x4 m_currentEntradaPose;

		public ModificableDeFloat minValorModificable => m_minValorModificable;

		public ModificableDeFloat valorModificable => m_valorModificable;

		public float currentWeight => m_currentWeight;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			MapaSingletonDeFemaleBones instance = MapaSingleton<MapaSingletonDeFemaleBones>.instance;
			m_entrada = base.transform.FindDeepChild(instance.LabiosEntrada);
			m_in_Up = base.transform.FindDeepChild(instance.LabioInUp);
			m_in_Down = base.transform.FindDeepChild(instance.LabioInDown);
			m_in_Up_L = base.transform.FindDeepChild(instance.LabioInUp_L);
			m_in_Up_R = base.transform.FindDeepChild(instance.LabioInUp_R);
			m_in_Down_L = base.transform.FindDeepChild(instance.LabioInDown_L);
			m_in_Down_R = base.transform.FindDeepChild(instance.LabioInDown_R);
			m_in_L = base.transform.FindDeepChild(instance.LabioInSide_L);
			m_in_R = base.transform.FindDeepChild(instance.LabioInSide_R);
			Quaternion quaternion = Quaternion.Inverse(m_entrada.rotation);
			m_in_Up_initialRotation = quaternion * m_in_Up.rotation;
			m_in_Down_initialRotation = quaternion * m_in_Down.rotation;
			m_in_Up_L_initialRotation = quaternion * m_in_Up_L.rotation;
			m_in_Up_R_initialRotation = quaternion * m_in_Up_R.rotation;
			m_in_Down_L_initialRotation = quaternion * m_in_Down_L.rotation;
			m_in_Down_R_initialRotation = quaternion * m_in_Down_R.rotation;
			m_in_L_initialRotation = quaternion * m_in_L.rotation;
			m_in_R_initialRotation = quaternion * m_in_R.rotation;
			Singleton<SystemaMainChildOf>.instance.completedCalled += Instance_completedCalled;
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			Singleton<MapasDeHuesos>.instance.otros.MapaDeContraccionDeLabios.Normalize();
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			if (Singleton<SystemaMainChildOf>.IsInScene)
			{
				Singleton<SystemaMainChildOf>.instance.completedCalled -= Instance_completedCalled;
			}
		}

		private void Instance_completedCalled(SystemaMainChildOf obj)
		{
			float valor = m_minValorModificable.MaximoValorIncluyendo(m_weight);
			valor = m_valorModificable.ModificarValor(valor);
			valor = Mathf.Clamp01(valor);
			m_currentWeight = Mathf.MoveTowards(m_currentWeight, valor, Time.deltaTime);
			if (m_currentWeight > 0f)
			{
				UpdatePoses();
				LoadPose();
			}
		}

		public void UpdatePoses()
		{
			m_currentEntradaPose = default(Matrix4x4);
			Vector3 lossyScale = m_entrada.lossyScale;
			float num = lossyScale.Escala();
			m_currentEntradaPose.SetTRS(m_entrada.position + m_entrada.forward * (zOffset * num), m_entrada.rotation, lossyScale);
			MapaDeContraccionDeHole8 mapaDeContraccionDeLabios = Singleton<MapasDeHuesos>.instance.otros.MapaDeContraccionDeLabios;
			m_in_Up_posePosition = mapaDeContraccionDeLabios._12.direction.SetMagnitud(openning * mapaDeContraccionDeLabios._12.contraccionDistanceMod);
			m_in_Down_posePosition = mapaDeContraccionDeLabios._6.direction.SetMagnitud(openning * mapaDeContraccionDeLabios._6.contraccionDistanceMod);
			m_in_Up_L_posePosition = mapaDeContraccionDeLabios._1030.direction.SetMagnitud(openning * mapaDeContraccionDeLabios._1030.contraccionDistanceMod);
			m_in_Up_R_posePosition = mapaDeContraccionDeLabios._130.direction.SetMagnitud(openning * mapaDeContraccionDeLabios._130.contraccionDistanceMod);
			m_in_Down_L_posePosition = mapaDeContraccionDeLabios._730.direction.SetMagnitud(openning * mapaDeContraccionDeLabios._730.contraccionDistanceMod);
			m_in_Down_R_posePosition = mapaDeContraccionDeLabios._430.direction.SetMagnitud(openning * mapaDeContraccionDeLabios._430.contraccionDistanceMod);
			m_in_L_posePosition = mapaDeContraccionDeLabios._9.direction.SetMagnitud(openning * mapaDeContraccionDeLabios._9.contraccionDistanceMod);
			m_in_R_posePosition = mapaDeContraccionDeLabios._3.direction.SetMagnitud(openning * mapaDeContraccionDeLabios._3.contraccionDistanceMod);
		}

		public void LoadPose()
		{
			m_in_Up.rotation = Quaternion.Lerp(m_in_Up.rotation, m_entrada.rotation * m_in_Up_initialRotation, m_currentWeight);
			m_in_Down.rotation = Quaternion.Lerp(m_in_Down.rotation, m_entrada.rotation * m_in_Down_initialRotation, m_currentWeight);
			m_in_Up_L.rotation = Quaternion.Lerp(m_in_Up_L.rotation, m_entrada.rotation * m_in_Up_L_initialRotation, m_currentWeight);
			m_in_Up_R.rotation = Quaternion.Lerp(m_in_Up_R.rotation, m_entrada.rotation * m_in_Up_R_initialRotation, m_currentWeight);
			m_in_Down_L.rotation = Quaternion.Lerp(m_in_Down_L.rotation, m_entrada.rotation * m_in_Down_L_initialRotation, m_currentWeight);
			m_in_Down_R.rotation = Quaternion.Lerp(m_in_Down_R.rotation, m_entrada.rotation * m_in_Down_R_initialRotation, m_currentWeight);
			m_in_L.rotation = Quaternion.Lerp(m_in_L.rotation, m_entrada.rotation * m_in_L_initialRotation, m_currentWeight);
			m_in_R.rotation = Quaternion.Lerp(m_in_R.rotation, m_entrada.rotation * m_in_R_initialRotation, m_currentWeight);
			m_in_Up.position = Vector3.Lerp(m_in_Up.position, m_currentEntradaPose.MultiplyPoint3x4(m_in_Up_posePosition), m_currentWeight);
			m_in_Down.position = Vector3.Lerp(m_in_Down.position, m_currentEntradaPose.MultiplyPoint3x4(m_in_Down_posePosition), m_currentWeight);
			m_in_Up_L.position = Vector3.Lerp(m_in_Up_L.position, m_currentEntradaPose.MultiplyPoint3x4(m_in_Up_L_posePosition), m_currentWeight);
			m_in_Up_R.position = Vector3.Lerp(m_in_Up_R.position, m_currentEntradaPose.MultiplyPoint3x4(m_in_Up_R_posePosition), m_currentWeight);
			m_in_Down_L.position = Vector3.Lerp(m_in_Down_L.position, m_currentEntradaPose.MultiplyPoint3x4(m_in_Down_L_posePosition), m_currentWeight);
			m_in_Down_R.position = Vector3.Lerp(m_in_Down_R.position, m_currentEntradaPose.MultiplyPoint3x4(m_in_Down_R_posePosition), m_currentWeight);
			m_in_L.position = Vector3.Lerp(m_in_L.position, m_currentEntradaPose.MultiplyPoint3x4(m_in_L_posePosition), m_currentWeight);
			m_in_R.position = Vector3.Lerp(m_in_R.position, m_currentEntradaPose.MultiplyPoint3x4(m_in_R_posePosition), m_currentWeight);
		}

		private void OnDrawGizmosSelected()
		{
		}
	}
}

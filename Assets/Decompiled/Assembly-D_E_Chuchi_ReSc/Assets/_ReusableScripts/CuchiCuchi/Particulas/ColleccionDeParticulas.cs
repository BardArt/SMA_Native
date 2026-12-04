using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.BeachGirl.Runtime.Semens;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Particulas
{
	public sealed class ColleccionDeParticulas : Singleton<ColleccionDeParticulas>
	{
		[Obsolete("", true)]
		private ParticleSystem m_semenParaPene;

		[Obsolete("", true)]
		private ParticleSystem m_semenParaSkin;

		[SerializeField]
		private Material m_semenParticulaMaterial;

		[SerializeField]
		private Material m_semenSkinMaterial;

		[SerializeField]
		private GameObject m_semenParticulaPrefab;

		[SerializeField]
		private EmisorDeSemenChain m_emisorParaPenePrefab;

		[SerializeField]
		private EmisorDeSemenChain m_emisorParaBocaPrefab;

		[SerializeField]
		private EmisorDeSemenChain m_emisorParaHolePrefab;

		[SerializeField]
		private EmisorDeSemenChain m_emisorParaHoleWaterPrefab;

		[Obsolete("", true)]
		public ParticleSystem semenParaPene => m_semenParaPene;

		[Obsolete("", true)]
		public ParticleSystem semenParaSkin => m_semenParaSkin;

		public Material semenParticulaMaterial => m_semenParticulaMaterial;

		public Material semenSkinMaterial => m_semenSkinMaterial;

		public GameObject semenParticulaPrefab => m_semenParticulaPrefab;

		public EmisorDeSemenChain emisorParaPenePrefab => m_emisorParaPenePrefab;

		public EmisorDeSemenChain emisorParaBocaPrefab => m_emisorParaBocaPrefab;

		public EmisorDeSemenChain emisorParaHolePrefab => m_emisorParaHolePrefab;

		public EmisorDeSemenChain emisorParaHoleWaterPrefab => m_emisorParaHoleWaterPrefab;

		protected override void InitData(bool esEditorTime)
		{
			if (m_semenParticulaMaterial == null)
			{
				throw new ArgumentNullException("m_semenParticulaMaterial", "m_semenParticulaMaterial null reference.");
			}
			if (m_semenSkinMaterial == null)
			{
				throw new ArgumentNullException("m_semenSkinMaterial", "m_semenSkinMaterial null reference.");
			}
			if (m_semenParticulaPrefab == null)
			{
				throw new ArgumentNullException("m_semenParticulaPrefab", "m_semenParticulaPrefab null reference.");
			}
			if (m_emisorParaPenePrefab == null)
			{
				throw new ArgumentNullException("m_emisorParaPenePrefab", "m_emisorParaPenePrefab null reference.");
			}
			if (m_emisorParaBocaPrefab == null)
			{
				throw new ArgumentNullException("m_emisorParaBocaPrefab", "m_emisorParaBocaPrefab null reference.");
			}
			if (m_emisorParaHolePrefab == null)
			{
				throw new ArgumentNullException("m_emisorParaHolePrefab", "m_emisorParaHolePrefab null reference.");
			}
			if (m_emisorParaHoleWaterPrefab == null)
			{
				throw new ArgumentNullException("m_emisorParaHoleWaterPrefab", "m_emisorParaHoleWaterPrefab null reference.");
			}
		}

		protected override void DoAwake()
		{
			base.DoAwake();
		}
	}
}

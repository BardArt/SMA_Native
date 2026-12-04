using System;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk.Interacciones;
using Assets._ReusableScripts.CuchiCuchi.PhysicsAndBonesScripts.Penises;
using Assets._ReusableScripts.Globales.Updater;
using Assets._ReusableScripts.Miscellaneous;
using Assets._ReusableScripts.Miscellaneous.Transforms;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones.Especificas
{
	public sealed class PeneAgarrarPuntaInvertido : DatosDeInteraccionDynamicaGenerica
	{
		[Header("la parte del pene a seguir")]
		[SerializeField]
		private Transform m_peneUltimaParteBonePrefab;

		[SerializeField]
		private Transform m_Pivot;

		[SerializeField]
		private InteractionObjectV2Base m_interObj;

		public MatrixFollower follower;

		private CopyCharacterTransfromAtribute m_copyScale;

		private InteractionObjectV2EnableScripts m_EnableScripts;

		private Vector3 m_localPostionFromPene;

		private Quaternion m_localRotationFromPene;

		public MatrixFollowerBase.AtributeConfig positionFollowerConfig = new MatrixFollowerBase.AtributeConfig();

		public MatrixFollowerBase.AtributeConfig rotationFollowerConfig = new MatrixFollowerBase.AtributeConfig();

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			if (m_Pivot == null)
			{
				throw new ArgumentNullException("m_Pivot", "m_Pivot null reference.");
			}
			if (m_peneUltimaParteBonePrefab == null)
			{
				throw new ArgumentNullException("m_peneUltimaPartePrefab", "m_peneUltimaPartePrefab null reference.");
			}
			if (m_interObj == null)
			{
				throw new ArgumentNullException("m_interObj", "m_interObj null reference.");
			}
			if (m_Pivot.parent != m_interObj.transform)
			{
				throw new InvalidOperationException();
			}
			m_EnableScripts = m_interObj.GetComponentNotNull<InteractionObjectV2EnableScripts>();
			m_interObj.transform.position = m_Pivot.position;
			m_interObj.transform.rotation = m_Pivot.rotation;
			m_Pivot.localPosition = Vector3.zero;
			m_Pivot.localRotation = Quaternion.identity;
			m_localPostionFromPene = m_peneUltimaParteBonePrefab.InverseTransformPoint(m_interObj.transform.position);
			m_localRotationFromPene = Quaternion.Inverse(m_peneUltimaParteBonePrefab.rotation) * m_interObj.transform.rotation;
		}

		protected override void OnAdded(Interaccion arg1, IInteraccionesDeCharacter arg2)
		{
			if ((bool)follower)
			{
				UnityEngine.Object.Destroy(follower);
			}
			if ((bool)m_copyScale)
			{
				UnityEngine.Object.Destroy(m_copyScale);
			}
			if (MainChar.current == null)
			{
				throw new ArgumentNullException("MainChar.current", "MainChar.current null reference.");
			}
			MaleChar obj = MainChar.current as MaleChar;
			if (obj == null)
			{
				throw new ArgumentNullException("maleCharacter", "maleCharacter null reference.");
			}
			PenisPoint penisPoint = obj.pene.penisLinearChain.FindByNamePoint(m_peneUltimaParteBonePrefab.name);
			if (penisPoint == null)
			{
				throw new ArgumentNullException("puntoDePene", "puntoDePene null reference.");
			}
			PenisPart penisPart = obj.pene.ObtenerParte(penisPoint);
			if (penisPart == null)
			{
				throw new ArgumentNullException("ultimaParteDePene", "ultimaParteDePene null reference.");
			}
			Transform charBone = penisPart.charBone;
			if (charBone == null)
			{
				throw new ArgumentNullException("peneUltimaParteBone", "peneUltimaParteBone null reference.");
			}
			Matrix4x4 identity = Matrix4x4.identity;
			identity.SetTRS(charBone.position, charBone.rotation, charBone.parent.lossyScale);
			m_interObj.transform.position = identity.MultiplyPoint3x4(m_localPostionFromPene);
			m_interObj.transform.rotation = charBone.rotation * m_localRotationFromPene;
			follower = m_interObj.GetComponentNotNull<MatrixFollower>();
			follower.scaleMod = MatrixFollower.ScaleMod.ignoreLocal;
			follower.initType = MatrixFollowerBase.InitType.custom;
			follower.target = charBone;
			follower.updateEvent = GlobalUpdater.UpdateType.afterAnimationConstraints;
			follower.followOnEnable = true;
			follower.positionConfig = positionFollowerConfig;
			follower.rotationConfig = rotationFollowerConfig;
			follower.Init();
			m_EnableScripts.Add(follower);
			m_copyScale = m_Pivot.GetComponentNotNull<CopyCharacterTransfromAtribute>();
			m_copyScale.copyOnEnable = true;
			m_copyScale.copyScale = true;
			m_copyScale.Init(HumanBodyBones.RightHand);
			m_EnableScripts.Add(m_copyScale);
			base.OnAdded(arg1, arg2);
		}

		protected override void OnRemoved(Interaccion arg1, IInteraccionesDeCharacter arg2)
		{
			if ((bool)follower)
			{
				m_EnableScripts.Remove(follower);
				UnityEngine.Object.Destroy(follower);
			}
			if ((bool)m_copyScale)
			{
				m_EnableScripts.Remove(m_copyScale);
				UnityEngine.Object.Destroy(m_copyScale);
			}
			base.OnRemoved(arg1, arg2);
		}
	}
}

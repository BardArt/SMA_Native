using System;
using System.Collections;
using System.Collections.Generic;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Unity.Profiling;
using UnityEngine;

namespace Assets._ReusableScripts.Globales.Updater
{
	public sealed class GlobalUpdater : MonoBehaviour
	{
		[Serializable]
		public sealed class Corrutina<TEstado> : Corrutina
		{
			public delegate void OnEndedHandlerConEstado(TEstado estado, MonoBehaviour owner, ManualCorrutina ended, Exception error);

			private TEstado m_estado;

			private OnEndedHandlerConEstado m_onEndedCallback;

			public TEstado estado => m_estado;

			internal Corrutina(UpdateType updateType, IEnumerator routine, TEstado estado, MonoBehaviour owner, OnEndedHandlerConEstado onEndedCallback, GlobalUpdater updater)
				: base(updateType, routine, owner, updater)
			{
				m_estado = estado;
				m_onEndedCallback = onEndedCallback;
			}

			protected override void OnStoppedCallback(MonoBehaviour owner, ManualCorrutina ended, Exception error)
			{
				base.OnStoppedCallback(owner, ended, error);
				m_onEndedCallback?.Invoke(m_estado, owner, ended, error);
			}
		}

		[Serializable]
		public class Corrutina : ManualCorrutina
		{
			[ReadOnlyUI]
			[SerializeField]
			private UpdateType m_UpdateType;

			private GlobalUpdater m_updater;

			internal Corrutina(UpdateType updateType, IEnumerator routine, MonoBehaviour owner, GlobalUpdater updater)
				: base(routine, owner)
			{
				if (updater == null)
				{
					throw new ArgumentNullException("updater", "updater null reference.");
				}
				m_UpdateType = updateType;
				m_updater = updater;
			}

			internal Corrutina(UpdateType updateType, IEnumerator routine, MonoBehaviour owner, OnEndedHandler onEndedCallback, GlobalUpdater updater)
				: base(routine, owner, onEndedCallback)
			{
				if (updater == null)
				{
					throw new ArgumentNullException("updater", "updater null reference.");
				}
				m_UpdateType = updateType;
				m_updater = updater;
			}

			protected override void OnStopped()
			{
				base.OnStopped();
				m_updater.OnCorrutinaEnded(m_UpdateType, base.owner, this, null);
			}

			protected override void Clear()
			{
				base.Clear();
				m_updater = null;
			}
		}

		public class UpdateSlotsIndex
		{
			private bool m_binded;

			private int m_UpdateType1 = -1;

			private int m_UpdateType2 = -1;

			private int m_UpdateType3 = -1;

			private int m_UpdateType4 = -1;

			private int m_UpdateType5 = -1;

			private int m_UpdateType6 = -1;

			private int m_UpdateType1ExtraCalls;

			private int m_UpdateType2ExtraCalls;

			private int m_UpdateType3ExtraCalls;

			private int m_UpdateType4ExtraCalls;

			private int m_UpdateType5ExtraCalls;

			private int m_UpdateType6ExtraCalls;

			public int UpdateType1
			{
				get
				{
					return m_UpdateType1;
				}
				set
				{
					if (!m_binded)
					{
						m_UpdateType1 = value;
					}
				}
			}

			public int UpdateType2
			{
				get
				{
					return m_UpdateType2;
				}
				set
				{
					if (!m_binded)
					{
						m_UpdateType2 = value;
					}
				}
			}

			public int UpdateType3
			{
				get
				{
					return m_UpdateType3;
				}
				set
				{
					if (!m_binded)
					{
						m_UpdateType3 = value;
					}
				}
			}

			public int UpdateType4
			{
				get
				{
					return m_UpdateType4;
				}
				set
				{
					if (!m_binded)
					{
						m_UpdateType4 = value;
					}
				}
			}

			public int UpdateType5
			{
				get
				{
					return m_UpdateType5;
				}
				set
				{
					if (!m_binded)
					{
						m_UpdateType5 = value;
					}
				}
			}

			public int UpdateType6
			{
				get
				{
					return m_UpdateType6;
				}
				set
				{
					if (!m_binded)
					{
						m_UpdateType6 = value;
					}
				}
			}

			public int UpdateType1ExtraCalls
			{
				get
				{
					return m_UpdateType1ExtraCalls;
				}
				set
				{
					if (!m_binded)
					{
						m_UpdateType1ExtraCalls = value;
					}
				}
			}

			public int UpdateType2ExtraCalls
			{
				get
				{
					return m_UpdateType2ExtraCalls;
				}
				set
				{
					if (!m_binded)
					{
						m_UpdateType2ExtraCalls = value;
					}
				}
			}

			public int UpdateType3ExtraCalls
			{
				get
				{
					return m_UpdateType3ExtraCalls;
				}
				set
				{
					if (!m_binded)
					{
						m_UpdateType3ExtraCalls = value;
					}
				}
			}

			public int UpdateType4ExtraCalls
			{
				get
				{
					return m_UpdateType4ExtraCalls;
				}
				set
				{
					if (!m_binded)
					{
						m_UpdateType4ExtraCalls = value;
					}
				}
			}

			public int UpdateType5ExtraCalls
			{
				get
				{
					return m_UpdateType5ExtraCalls;
				}
				set
				{
					if (!m_binded)
					{
						m_UpdateType5ExtraCalls = value;
					}
				}
			}

			public int UpdateType6ExtraCalls
			{
				get
				{
					return m_UpdateType6ExtraCalls;
				}
				set
				{
					if (!m_binded)
					{
						m_UpdateType6ExtraCalls = value;
					}
				}
			}

			public bool containsIndex
			{
				get
				{
					if (UpdateType1 < 0 && UpdateType2 < 0 && UpdateType3 < 0 && UpdateType4 < 0 && UpdateType5 < 0)
					{
						return UpdateType6 >= 0;
					}
					return true;
				}
			}

			public void Bind()
			{
				m_binded = true;
			}

			public void RemoveDoubles()
			{
				if (m_UpdateType1 == m_UpdateType2)
				{
					m_UpdateType2 = -1;
				}
				if (m_UpdateType1 == m_UpdateType3)
				{
					m_UpdateType3 = -1;
				}
				if (m_UpdateType1 == m_UpdateType4)
				{
					m_UpdateType4 = -1;
				}
				if (m_UpdateType1 == m_UpdateType5)
				{
					m_UpdateType5 = -1;
				}
				if (m_UpdateType1 == m_UpdateType6)
				{
					m_UpdateType6 = -1;
				}
				if (m_UpdateType2 == m_UpdateType3)
				{
					m_UpdateType3 = -1;
				}
				if (m_UpdateType2 == m_UpdateType4)
				{
					m_UpdateType4 = -1;
				}
				if (m_UpdateType2 == m_UpdateType5)
				{
					m_UpdateType5 = -1;
				}
				if (m_UpdateType2 == m_UpdateType6)
				{
					m_UpdateType6 = -1;
				}
				CheckEqual(ref m_UpdateType3, ref m_UpdateType4);
				CheckEqual(ref m_UpdateType3, ref m_UpdateType5);
				CheckEqual(ref m_UpdateType3, ref m_UpdateType6);
				CheckEqual(ref m_UpdateType4, ref m_UpdateType5);
				CheckEqual(ref m_UpdateType4, ref m_UpdateType6);
				CheckEqual(ref m_UpdateType5, ref m_UpdateType6);
			}

			private void CheckEqual(ref int a, ref int b)
			{
				if (a == b)
				{
					b = -1;
				}
			}

			public int GetSlotOfUpdateType(UpdateType ut)
			{
				if (UpdateType1 == (int)ut)
				{
					return 1;
				}
				if (UpdateType2 == (int)ut)
				{
					return 2;
				}
				if (UpdateType3 == (int)ut)
				{
					return 3;
				}
				if (UpdateType4 == (int)ut)
				{
					return 4;
				}
				if (UpdateType5 == (int)ut)
				{
					return 5;
				}
				if (UpdateType6 == (int)ut)
				{
					return 6;
				}
				return -1;
			}

			public int GetExtraCallsOfSlot(int slot)
			{
				return slot switch
				{
					1 => m_UpdateType1ExtraCalls, 
					2 => m_UpdateType2ExtraCalls, 
					3 => m_UpdateType3ExtraCalls, 
					4 => m_UpdateType4ExtraCalls, 
					5 => m_UpdateType5ExtraCalls, 
					6 => m_UpdateType6ExtraCalls, 
					_ => throw new ArgumentOutOfRangeException(slot.ToString()), 
				};
			}
		}

		public class User
		{
			private readonly CustomUpdatedMono m_mono;

			public UnityEngine.Object unityObj => m_mono;

			public bool profilePerformance
			{
				get
				{
					if (isDebugRun)
					{
						return m_mono.profilePerformance;
					}
					return false;
				}
			}

			public bool initPendiente => m_mono.initPendiente;

			public bool habilitado => m_mono.habilitado;

			public bool isAwaken => m_mono.isAwaken;

			public bool isStared => m_mono.isStared;

			public string name => m_mono.name;

			public UpdateSlotsIndex updateSlotsIndex => m_mono.updateSlotsIndex;

			public User(CustomUpdatedMono mono)
			{
				m_mono = mono;
			}

			public void OnUpdateEvent1()
			{
				m_mono.OnUpdateEvent1();
			}

			public void OnUpdateEvent2()
			{
				m_mono.OnUpdateEvent2();
			}

			public void OnUpdateEvent3()
			{
				m_mono.OnUpdateEvent3();
			}

			public void OnUpdateEvent4()
			{
				m_mono.OnUpdateEvent4();
			}

			public void OnUpdateEvent5()
			{
				m_mono.OnUpdateEvent5();
			}

			public void OnUpdateEvent6()
			{
				m_mono.OnUpdateEvent6();
			}
		}

		[Obsolete("Lento en il2cpp", true)]
		public interface IUser
		{
			UnityEngine.Object unityObj { get; }

			bool profilePerformance { get; }

			bool initPendiente { get; }

			bool habilitado { get; }

			[Obsolete("", true)]
			bool enabled { get; }

			bool isAwaken { get; }

			bool isStared { get; }

			string name { get; }

			UpdateSlotsIndex updateSlotsIndex { get; }

			void OnUpdateEvent1();

			void OnUpdateEvent2();

			void OnUpdateEvent3();

			void OnUpdateEvent4();

			void OnUpdateEvent5();

			void OnUpdateEvent6();
		}

		private class Users
		{
			public Dictionary<int, HashSet<User>> usuariosDeEvento = new Dictionary<int, HashSet<User>>();

			public HashSet<User> update1 = new HashSet<User>();

			public HashSet<User> update2 = new HashSet<User>();

			public HashSet<User> update3 = new HashSet<User>();

			public HashSet<User> yielUpdate1 = new HashSet<User>();

			public HashSet<User> yielUpdate2 = new HashSet<User>();

			public HashSet<User> yielUpdate3 = new HashSet<User>();

			public HashSet<User> lateUpdate1 = new HashSet<User>();

			public HashSet<User> lateUpdate2 = new HashSet<User>();

			public HashSet<User> lateUpdate3 = new HashSet<User>();

			public HashSet<User> yieldEndOfFrame1 = new HashSet<User>();

			public HashSet<User> yieldEndOfFrame2 = new HashSet<User>();

			public HashSet<User> yieldEndOfFrame3 = new HashSet<User>();

			public HashSet<User> fixedUpdateConstraints = new HashSet<User>();

			public HashSet<User> fixedUpdate1 = new HashSet<User>();

			public HashSet<User> fixedUpdate2 = new HashSet<User>();

			public HashSet<User> fixedUpdate3 = new HashSet<User>();

			public HashSet<User> yieldFixedUpdate1 = new HashSet<User>();

			public HashSet<User> yieldFixedUpdate2 = new HashSet<User>();

			public HashSet<User> yieldFixedUpdate3 = new HashSet<User>();

			public HashSet<User> lateUpdateOnFinalIK = new HashSet<User>();

			public HashSet<User> lateUpdateAfterFinalIK = new HashSet<User>();

			public HashSet<User> lateUpdateOnPupetMaster = new HashSet<User>();

			public HashSet<User> lateUpdateAfterPupetMaster = new HashSet<User>();

			public HashSet<User> yieldFixedOnUpdateEmulacionDeEventosDeColision = new HashSet<User>();

			public HashSet<User> yieldFixedAfterUpdateEmulacionDeEventosDeColision = new HashSet<User>();

			public HashSet<User> fixedUpdateBeforeCollisions = new HashSet<User>();

			public HashSet<User> yieldFixedUpdateAfterCollisions = new HashSet<User>();

			public HashSet<User> updateOnPupetMaster = new HashSet<User>();

			public HashSet<User> updateAfterPupetMaster = new HashSet<User>();

			public HashSet<User> fixedUpdateOnPupetMaster = new HashSet<User>();

			public HashSet<User> fixedUpdateAfterPupetMaster = new HashSet<User>();

			public HashSet<User> updateActor = new HashSet<User>();

			public HashSet<User> lateUpdateActor = new HashSet<User>();

			public HashSet<User> lateUpdateCameraController = new HashSet<User>();

			public HashSet<User> lateUpdateBeforePupetMaster = new HashSet<User>();

			public HashSet<User> lateUpdateOnMalePupetMaster = new HashSet<User>();

			public HashSet<User> lateUpdateAfterMalePupetMaster = new HashSet<User>();

			public HashSet<User> lateUpdateBeforeIKs = new HashSet<User>();

			public HashSet<User> lateUpdateAfterCameraController = new HashSet<User>();

			public HashSet<User> fixedUpdateOnFinalIK = new HashSet<User>();

			public HashSet<User> fixedUpdateAfterFinalIK = new HashSet<User>();

			public HashSet<User> fixBonesTransforms = new HashSet<User>();

			public HashSet<User> fixedFixBonesTransforms = new HashSet<User>();

			public HashSet<User> beforeFixedUpdates1 = new HashSet<User>();

			public HashSet<User> beforeFixedUpdates2 = new HashSet<User>();

			public HashSet<User> beforeFixedUpdates3 = new HashSet<User>();

			public HashSet<User> afterFixedUpdates1 = new HashSet<User>();

			public HashSet<User> afterFixedUpdates2 = new HashSet<User>();

			public HashSet<User> afterFixedUpdates3 = new HashSet<User>();

			public HashSet<User> beforePhyscisConstraints = new HashSet<User>();

			public HashSet<User> onPhyscisConstraints = new HashSet<User>();

			public HashSet<User> afterPhyscisConstraints = new HashSet<User>();

			public HashSet<User> beforeAnimationConstraints = new HashSet<User>();

			public HashSet<User> onAnimationConstraints = new HashSet<User>();

			public HashSet<User> afterAnimationConstraints = new HashSet<User>();

			public HashSet<User> meshGeneralModsUpdate1 = new HashSet<User>();

			public HashSet<User> meshVertexGroupModsUpdate1 = new HashSet<User>();

			public HashSet<User> meshGeneralModsUpdate2 = new HashSet<User>();

			public HashSet<User> meshVertexGroupModsUpdate2 = new HashSet<User>();

			public HashSet<User> meshGeneralModsUpdate3 = new HashSet<User>();

			public HashSet<User> meshVertexGroupModsUpdate3 = new HashSet<User>();

			public HashSet<User> meshUpdate1 = new HashSet<User>();

			public HashSet<User> meshUpdate2 = new HashSet<User>();

			public HashSet<User> meshUpdate3 = new HashSet<User>();

			public HashSet<User> beforeDynamicColliders = new HashSet<User>();

			public HashSet<User> onDynamicColliders = new HashSet<User>();

			public HashSet<User> afterDynamicColliders = new HashSet<User>();

			public HashSet<User> onAI0 = new HashSet<User>();

			public HashSet<User> onAI1 = new HashSet<User>();

			public HashSet<User> onAI2 = new HashSet<User>();

			public HashSet<User> onAI3 = new HashSet<User>();

			public HashSet<User> onAI4 = new HashSet<User>();

			public HashSet<User> onLookAtIK = new HashSet<User>();

			public HashSet<User> afterLookAtIK = new HashSet<User>();

			public HashSet<User> onLookAtPupet = new HashSet<User>();

			public HashSet<User> afterLookAtPupet = new HashSet<User>();

			public HashSet<User> onLookAtEyes = new HashSet<User>();

			public HashSet<User> afterLookAtEyes = new HashSet<User>();

			public HashSet<User> beforeOralAt = new HashSet<User>();

			public HashSet<User> onOralAt = new HashSet<User>();

			public HashSet<User> afterOralAt = new HashSet<User>();

			public HashSet<User> beforeOralAtPupet = new HashSet<User>();

			public HashSet<User> onOralAtPupet = new HashSet<User>();

			public HashSet<User> afterOralAtPupet = new HashSet<User>();

			public Users()
			{
				usuariosDeEvento.Add(0, update1);
				usuariosDeEvento.Add(1, update2);
				usuariosDeEvento.Add(2, update3);
				usuariosDeEvento.Add(3, yielUpdate1);
				usuariosDeEvento.Add(4, yielUpdate2);
				usuariosDeEvento.Add(5, yielUpdate3);
				usuariosDeEvento.Add(6, lateUpdate1);
				usuariosDeEvento.Add(7, lateUpdate2);
				usuariosDeEvento.Add(8, lateUpdate3);
				usuariosDeEvento.Add(9, yieldEndOfFrame1);
				usuariosDeEvento.Add(10, yieldEndOfFrame2);
				usuariosDeEvento.Add(11, yieldEndOfFrame3);
				usuariosDeEvento.Add(90, fixedUpdateConstraints);
				usuariosDeEvento.Add(12, fixedUpdate1);
				usuariosDeEvento.Add(13, fixedUpdate2);
				usuariosDeEvento.Add(14, fixedUpdate3);
				usuariosDeEvento.Add(15, yieldFixedUpdate1);
				usuariosDeEvento.Add(16, yieldFixedUpdate2);
				usuariosDeEvento.Add(17, yieldFixedUpdate3);
				usuariosDeEvento.Add(18, lateUpdateOnFinalIK);
				usuariosDeEvento.Add(19, lateUpdateAfterFinalIK);
				usuariosDeEvento.Add(20, lateUpdateOnPupetMaster);
				usuariosDeEvento.Add(21, lateUpdateAfterPupetMaster);
				usuariosDeEvento.Add(28, yieldFixedOnUpdateEmulacionDeEventosDeColision);
				usuariosDeEvento.Add(29, yieldFixedAfterUpdateEmulacionDeEventosDeColision);
				usuariosDeEvento.Add(30, fixedUpdateBeforeCollisions);
				usuariosDeEvento.Add(31, yieldFixedUpdateAfterCollisions);
				usuariosDeEvento.Add(32, updateOnPupetMaster);
				usuariosDeEvento.Add(34, updateAfterPupetMaster);
				usuariosDeEvento.Add(33, fixedUpdateOnPupetMaster);
				usuariosDeEvento.Add(35, fixedUpdateAfterPupetMaster);
				usuariosDeEvento.Add(36, updateActor);
				usuariosDeEvento.Add(37, lateUpdateActor);
				usuariosDeEvento.Add(38, lateUpdateCameraController);
				usuariosDeEvento.Add(80, lateUpdateBeforePupetMaster);
				usuariosDeEvento.Add(39, lateUpdateOnMalePupetMaster);
				usuariosDeEvento.Add(40, lateUpdateAfterMalePupetMaster);
				usuariosDeEvento.Add(41, lateUpdateBeforeIKs);
				usuariosDeEvento.Add(42, lateUpdateAfterCameraController);
				usuariosDeEvento.Add(44, fixedUpdateOnFinalIK);
				usuariosDeEvento.Add(45, fixedUpdateAfterFinalIK);
				usuariosDeEvento.Add(46, fixBonesTransforms);
				usuariosDeEvento.Add(47, fixedFixBonesTransforms);
				usuariosDeEvento.Add(81, beforeFixedUpdates1);
				usuariosDeEvento.Add(82, beforeFixedUpdates2);
				usuariosDeEvento.Add(83, beforeFixedUpdates3);
				usuariosDeEvento.Add(48, afterFixedUpdates1);
				usuariosDeEvento.Add(49, afterFixedUpdates2);
				usuariosDeEvento.Add(50, afterFixedUpdates3);
				usuariosDeEvento.Add(54, beforePhyscisConstraints);
				usuariosDeEvento.Add(55, onPhyscisConstraints);
				usuariosDeEvento.Add(56, afterPhyscisConstraints);
				usuariosDeEvento.Add(51, beforeAnimationConstraints);
				usuariosDeEvento.Add(52, onAnimationConstraints);
				usuariosDeEvento.Add(53, afterAnimationConstraints);
				usuariosDeEvento.Add(57, meshGeneralModsUpdate1);
				usuariosDeEvento.Add(58, meshVertexGroupModsUpdate1);
				usuariosDeEvento.Add(59, meshGeneralModsUpdate2);
				usuariosDeEvento.Add(60, meshVertexGroupModsUpdate2);
				usuariosDeEvento.Add(61, meshGeneralModsUpdate3);
				usuariosDeEvento.Add(62, meshVertexGroupModsUpdate3);
				usuariosDeEvento.Add(63, meshUpdate1);
				usuariosDeEvento.Add(64, meshUpdate2);
				usuariosDeEvento.Add(65, meshUpdate3);
				usuariosDeEvento.Add(66, beforeDynamicColliders);
				usuariosDeEvento.Add(67, onDynamicColliders);
				usuariosDeEvento.Add(68, afterDynamicColliders);
				usuariosDeEvento.Add(79, onAI0);
				usuariosDeEvento.Add(69, onAI1);
				usuariosDeEvento.Add(70, onAI2);
				usuariosDeEvento.Add(71, onAI3);
				usuariosDeEvento.Add(72, onAI4);
				usuariosDeEvento.Add(73, onLookAtIK);
				usuariosDeEvento.Add(74, afterLookAtIK);
				usuariosDeEvento.Add(75, onLookAtPupet);
				usuariosDeEvento.Add(76, afterLookAtPupet);
				usuariosDeEvento.Add(77, onLookAtEyes);
				usuariosDeEvento.Add(78, afterLookAtEyes);
				usuariosDeEvento.Add(84, beforeOralAt);
				usuariosDeEvento.Add(85, onOralAt);
				usuariosDeEvento.Add(86, afterOralAt);
				usuariosDeEvento.Add(87, beforeOralAtPupet);
				usuariosDeEvento.Add(88, onOralAtPupet);
				usuariosDeEvento.Add(89, afterOralAtPupet);
			}

			public void Clean()
			{
				update1 = null;
				update2 = null;
				update3 = null;
				yielUpdate1 = null;
				yielUpdate2 = null;
				yielUpdate3 = null;
				lateUpdate1 = null;
				lateUpdate2 = null;
				lateUpdate3 = null;
				yieldEndOfFrame1 = null;
				yieldEndOfFrame2 = null;
				yieldEndOfFrame3 = null;
				fixedUpdateConstraints = null;
				fixedUpdate1 = null;
				fixedUpdate2 = null;
				fixedUpdate3 = null;
				yieldFixedUpdate1 = null;
				yieldFixedUpdate2 = null;
				yieldFixedUpdate3 = null;
				lateUpdateOnFinalIK = null;
				lateUpdateAfterFinalIK = null;
				lateUpdateOnPupetMaster = null;
				lateUpdateAfterPupetMaster = null;
				yieldFixedOnUpdateEmulacionDeEventosDeColision = null;
				yieldFixedAfterUpdateEmulacionDeEventosDeColision = null;
				fixedUpdateBeforeCollisions = null;
				yieldFixedUpdateAfterCollisions = null;
				updateOnPupetMaster = null;
				updateAfterPupetMaster = null;
				fixedUpdateOnPupetMaster = null;
				fixedUpdateAfterPupetMaster = null;
				updateActor = null;
				lateUpdateActor = null;
				lateUpdateCameraController = null;
				lateUpdateBeforePupetMaster = null;
				lateUpdateOnMalePupetMaster = null;
				lateUpdateAfterMalePupetMaster = null;
				lateUpdateBeforeIKs = null;
				lateUpdateAfterCameraController = null;
				usuariosDeEvento = null;
				fixedUpdateOnFinalIK = null;
				fixedUpdateAfterFinalIK = null;
				fixBonesTransforms = null;
				fixedFixBonesTransforms = null;
				beforeFixedUpdates1 = null;
				beforeFixedUpdates2 = null;
				beforeFixedUpdates3 = null;
				afterFixedUpdates1 = null;
				afterFixedUpdates2 = null;
				afterFixedUpdates3 = null;
				beforePhyscisConstraints = null;
				onPhyscisConstraints = null;
				afterPhyscisConstraints = null;
				beforeAnimationConstraints = null;
				onAnimationConstraints = null;
				afterAnimationConstraints = null;
				meshGeneralModsUpdate1 = null;
				meshVertexGroupModsUpdate1 = null;
				meshGeneralModsUpdate2 = null;
				meshVertexGroupModsUpdate2 = null;
				meshGeneralModsUpdate3 = null;
				meshVertexGroupModsUpdate3 = null;
				meshUpdate1 = null;
				meshUpdate2 = null;
				meshUpdate3 = null;
				beforeDynamicColliders = null;
				onDynamicColliders = null;
				afterDynamicColliders = null;
				onAI0 = null;
				onAI1 = null;
				onAI2 = null;
				onAI3 = null;
				onAI4 = null;
				onLookAtIK = null;
				afterLookAtIK = null;
				onLookAtPupet = null;
				afterLookAtPupet = null;
				onLookAtEyes = null;
				afterLookAtEyes = null;
				beforeOralAt = null;
				onOralAt = null;
				afterOralAt = null;
				beforeOralAtPupet = null;
				onOralAtPupet = null;
				afterOralAtPupet = null;
			}
		}

		public enum TipoDeFixedUpdate
		{
			normal,
			alFinal,
			despuesDeIKs
		}

		public class Reporting
		{
			private Dictionary<(UpdateType, int), ProfilerMarker> m_markersDeUpdateTypesConSlots = new Dictionary<(UpdateType, int), ProfilerMarker>();

			private Dictionary<string, ProfilerMarker> m_markersDeGenericos = new Dictionary<string, ProfilerMarker>();

			private Dictionary<UpdateType, ProfilerMarker> m_markersDeUpdateTypes = new Dictionary<UpdateType, ProfilerMarker>();

			public void StartReport(string name, UnityEngine.Object contextUnityObject)
			{
				if (!m_markersDeGenericos.TryGetValue(name, out var value))
				{
					value = new ProfilerMarker(name);
					m_markersDeGenericos.Add(name, value);
				}
			}

			public void EndReport(string name)
			{
			}

			public void StartReport(UpdateType ut, int slot, User user)
			{
				(UpdateType, int) key = (ut, slot);
				if (!m_markersDeUpdateTypesConSlots.TryGetValue(key, out var value))
				{
					value = new ProfilerMarker("Call: " + ut.ToString() + "Slot: " + slot);
					m_markersDeUpdateTypesConSlots.Add(key, value);
				}
			}

			public void EndReport(UpdateType ut, int slot)
			{
			}

			public void StartReport(UpdateType ut, UnityEngine.Object @object)
			{
				if (!m_markersDeUpdateTypes.TryGetValue(ut, out var value))
				{
					value = new ProfilerMarker("Call: " + ut);
					m_markersDeUpdateTypes.Add(ut, value);
				}
			}

			public void EndReport(UpdateType ut)
			{
			}
		}

		public enum EventType
		{
			update,
			[Tooltip("after all update (including unity Update), before animation ")]
			yielUpdate,
			lateUpdate,
			[Tooltip("after all  unity LateUpdate and all rendering events")]
			yieldEndOfFrame,
			[Tooltip("before physics calcule, and collisions events")]
			fixedUpdate,
			[Tooltip("after unity FixedUpdate  and all collisions events")]
			yieldFixedUpdate
		}

		public enum EventTypeOrder
		{
			order1,
			order2,
			order3
		}

		public enum UpdateType
		{
			updateActor = 36,
			update1 = 0,
			update2 = 1,
			update3 = 2,
			[Tooltip("en el update=, despues de updates 1 2 3 ")]
			fixBonesTransforms = 46,
			updateOnPupetMaster = 32,
			updateAfterPupetMaster = 34,
			[Tooltip("after all update (including unity Update)=, before animation ")]
			yielUpdate1 = 3,
			[Tooltip("after all update (including unity Update)=, before animation ")]
			yielUpdate2 = 4,
			[Tooltip("after all update (including unity Update)=, before animation ")]
			yielUpdate3 = 5,
			lateUpdateActor = 37,
			lateUpdate1 = 6,
			lateUpdate2 = 7,
			lateUpdate3 = 8,
			lateUpdateBeforeIKs = 41,
			lateUpdateOnFinalIK = 18,
			lateUpdateAfterFinalIK = 19,
			onLookAtIK = 73,
			afterLookAtIK = 74,
			beforeOralAt = 84,
			onOralAt = 85,
			afterOralAt = 86,
			lateUpdateBeforePupetMaster = 80,
			lateUpdateOnMalePupetMaster = 39,
			lateUpdateAfterMalePupetMaster = 40,
			lateUpdateOnPupetMaster = 20,
			lateUpdateAfterPupetMaster = 21,
			onLookAtPupet = 75,
			afterLookAtPupet = 76,
			beforeOralAtPupet = 87,
			onOralAtPupet = 88,
			afterOralAtPupet = 89,
			onLookAtEyes = 77,
			afterLookAtEyes = 78,
			beforeAnimationConstraints = 51,
			onAnimationConstraints = 52,
			afterAnimationConstraints = 53,
			beforeDynamicColliders = 66,
			onDynamicColliders = 67,
			afterDynamicColliders = 68,
			meshGeneralModsUpdate1 = 57,
			meshVertexGroupModsUpdate1 = 58,
			onAI0 = 79,
			meshGeneralModsUpdate2 = 59,
			meshVertexGroupModsUpdate2 = 60,
			onAI1 = 69,
			meshGeneralModsUpdate3 = 61,
			meshVertexGroupModsUpdate3 = 62,
			onAI2 = 70,
			meshUpdate1 = 63,
			meshUpdate2 = 64,
			meshUpdate3 = 65,
			onAI3 = 71,
			onAI4 = 72,
			lateUpdateCameraController = 38,
			lateUpdateAfterCameraController = 42,
			[Tooltip("after all  unity LateUpdate and all rendering events")]
			yieldEndOfFrame1 = 9,
			[Tooltip("after all  unity LateUpdate and all rendering events")]
			yieldEndOfFrame2 = 10,
			[Tooltip("after all  unity LateUpdate and all rendering events")]
			yieldEndOfFrame3 = 11,
			[Tooltip("before physics calcule=, and collisions events")]
			fixedUpdate1 = 12,
			[Tooltip("before physics calcule=, and collisions events")]
			fixedUpdate2 = 13,
			[Tooltip("before physics calcule=, and collisions events")]
			fixedUpdate3 = 14,
			[Tooltip("en el fixedUpdate=, despues de updates 1 2 3 ")]
			fixedFixBonesTransforms = 47,
			fixedUpdateOnFinalIK = 44,
			fixedUpdateAfterFinalIK = 45,
			fixedUpdateOnPupetMaster = 33,
			fixedUpdateAfterPupetMaster = 35,
			fixedUpdateBeforeCollisions = 30,
			yieldFixedUpdateAfterCollisions = 31,
			yieldFixedOnUpdateEmulacionDeEventosDeColision = 28,
			yieldFixedAfterUpdateEmulacionDeEventosDeColision = 29,
			[Tooltip("after unity FixedUpdate  and all collisions events")]
			yieldFixedUpdate1 = 15,
			[Tooltip("after unity FixedUpdate  and all collisions events")]
			yieldFixedUpdate2 = 16,
			[Tooltip("after unity FixedUpdate  and all collisions events")]
			yieldFixedUpdate3 = 17,
			beforeFixedUpdates1 = 81,
			beforeFixedUpdates2 = 82,
			beforeFixedUpdates3 = 83,
			afterFixedUpdates1 = 48,
			afterFixedUpdates2 = 49,
			afterFixedUpdates3 = 50,
			beforePhyscisConstraints = 54,
			onPhyscisConstraints = 55,
			afterPhyscisConstraints = 56,
			fixedUpdateConstraints = 90
		}

		public class Invokacion<Targ1, Targ2> : BaseInvokacion
		{
			private Action<Targ1, Targ2> m_Action;

			private Targ1 m_argumento1;

			private Targ2 m_argumento2;

			public Invokacion(GlobalUpdater updater, float tiempo, Action<Targ1, Targ2> action, Targ1 argumento1, Targ2 argumento2)
				: base(updater, tiempo, action)
			{
				if (action == null)
				{
					throw new ArgumentNullException("action", "action null reference.");
				}
				m_Action = action;
				m_argumento1 = argumento1;
				m_argumento2 = argumento2;
			}

			protected override void OnTime()
			{
				m_Action(m_argumento1, m_argumento2);
			}
		}

		public class Invokacion<Targ> : BaseInvokacion
		{
			private Action<Targ> m_Action;

			private Targ m_argumento;

			public Invokacion(GlobalUpdater updater, float tiempo, Action<Targ> action, Targ argumento)
				: base(updater, tiempo, action)
			{
				if (action == null)
				{
					throw new ArgumentNullException("action", "action null reference.");
				}
				m_Action = action;
				m_argumento = argumento;
			}

			protected override void OnTime()
			{
				m_Action(m_argumento);
			}
		}

		public class Invokacion : BaseInvokacion
		{
			private Action m_Action;

			public Invokacion(GlobalUpdater updater, float tiempo, Action action)
				: base(updater, tiempo, action)
			{
				if (action == null)
				{
					throw new ArgumentNullException("action", "action null reference.");
				}
				m_Action = action;
			}

			protected override void OnTime()
			{
				m_Action();
			}
		}

		public abstract class BaseInvokacion
		{
			private Delegate m_del;

			private Coroutine m_Coroutine;

			private float m_tiempo;

			public bool invocarSiEstaDesactivado;

			private YieldInstruction yield;

			private MonoBehaviour m_mono;

			private GlobalUpdater m_updater;

			public Delegate delegado => m_del;

			public BaseInvokacion(GlobalUpdater updater, float tiempo, Delegate del)
			{
				if (updater == null)
				{
					throw new ArgumentNullException("updater", "updater null reference.");
				}
				m_tiempo = tiempo;
				if (m_tiempo < 0f)
				{
					m_tiempo = 0f;
				}
				m_del = del;
				m_Coroutine = updater.StartCoroutine(InvokacionIEnumerator());
				m_updater = updater;
				m_mono = updater;
				invocarSiEstaDesactivado = m_del.Target == null;
			}

			public bool Cancelar()
			{
				m_updater.OnInvokacionTermino(this);
				if (m_Coroutine != null && m_mono != null)
				{
					m_mono.StopCoroutine(m_Coroutine);
					return true;
				}
				return false;
			}

			private IEnumerator InvokacionIEnumerator()
			{
				yield return new WaitForSeconds(m_tiempo);
				InvocarDeInmediato(desdeCorouteine: true);
			}

			public void InvocarDeInmediato()
			{
				InvocarDeInmediato(desdeCorouteine: false);
			}

			private void InvocarDeInmediato(bool desdeCorouteine)
			{
				if (!desdeCorouteine && m_Coroutine != null)
				{
					m_mono.StopCoroutine(m_Coroutine);
				}
				Invokar();
				m_Coroutine = null;
			}

			private void Invokar()
			{
				if (invocarSiEstaDesactivado)
				{
					OnTime();
				}
				else
				{
					MonoBehaviour monoBehaviour = m_del.Target as MonoBehaviour;
					if (monoBehaviour != null)
					{
						if (monoBehaviour.isActiveAndEnabled)
						{
							OnTime();
						}
					}
					else if (m_del.Target != null)
					{
						OnTime();
					}
				}
				m_updater.OnInvokacionTermino(this);
			}

			protected abstract void OnTime();
		}

		[Serializable]
		public class PhysicsConfig
		{
			internal bool customPhysicsSimulation => true;

			internal bool simulationDespuesDeIKs => true;
		}

		private List<(UpdateType, MonoBehaviour, Corrutina, Exception)> m_endedEnEvento = new List<(UpdateType, MonoBehaviour, Corrutina, Exception)>();

		private HashSet<Corrutina> m_endedEnEventoWating = new HashSet<Corrutina>();

		private static Corrutina[] m_UpdatingCorrutinaTEMP;

		private DiccionaryEnum<UpdateType, HashSet<Corrutina>> m_CorrutinasDeUpdate = new DiccionaryEnum<UpdateType, HashSet<Corrutina>>((UpdateType x) => (int)x);

		[SerializeField]
		private double m_medidaActualMsDebug;

		[SerializeField]
		private long m_cantidadDeMedidas;

		[NonSerialized]
		private double m_medidaActualDebug;

		[NonSerialized]
		private double m_medidaActualDebugTemp;

		public static bool isDebugRun;

		private static HashSet<int> m_eventosObsoletos;

		private static bool m_checkObsoletos;

		private static bool ApplicationQuit;

		private static bool init;

		private static GlobalUpdater m_Singleton;

		public int currentFixedUpdateIndex = -1;

		[SerializeField]
		private bool m_reportPerformanceToProfiler;

		[SerializeField]
		private bool m_reportSyncPerformance;

		[SerializeField]
		public float m_currentUpdateStartTime;

		[SerializeField]
		private EventType m_currentEventType;

		public PhysicsConfig physicsConfig = new PhysicsConfig();

		public bool estaEnFixedUpdate;

		public bool debugPrint;

		public bool debugPrintEvents;

		public int cantidadDeInvocaciones;

		private UpdateType? m_actualizandoTipo;

		[Obsolete("", true)]
		private List<Tuple<User, bool>> m_encolaParaProcesar = new List<Tuple<User, bool>>();

		private Dictionary<int, List<(User, bool)>> m_enColaDeProcesarDeUpdateType = new Dictionary<int, List<(User, bool)>>();

		private int m_queuedSlotChangesCount;

		private Users users;

		private Dictionary<Delegate, BaseInvokacion> m_invokacionDeDelegado = new Dictionary<Delegate, BaseInvokacion>();

		private User currenUser;

		private int currenUserCallCount = -1;

		private bool destroyingCopy;

		private bool m_destroyed;

		private Queue<User> m_extraCallsUsers = new Queue<User>();

		private Queue<int> m_extraCallsUsersCalls = new Queue<int>();

		private Reporting reporting = new Reporting();

		public static GlobalUpdater instancia
		{
			get
			{
				if (!init)
				{
					m_Singleton = UnityEngine.Object.FindObjectOfType<GlobalUpdater>(includeInactive: true);
					if (!(m_Singleton != null))
					{
						throw new InvalidOperationException("singleton de tipo: " + typeof(GlobalUpdater).Name + ", no esta en la scena.");
					}
					m_Singleton.Init();
				}
				return m_Singleton;
			}
		}

		public static GlobalUpdater singleton => instancia;

		public static bool IsInScene => init;

		public bool isReportingPerformance
		{
			get
			{
				if (m_reportPerformanceToProfiler)
				{
					if (!Application.isEditor)
					{
						return Debug.isDebugBuild;
					}
					return true;
				}
				return false;
			}
		}

		public float currentUpdateStartTime => m_currentUpdateStartTime;

		public UpdateType? currentEvent => m_actualizandoTipo;

		public EventType currentEventType => m_currentEventType;

		public TipoDeFixedUpdate tipoDeFixedUpdate
		{
			get
			{
				if (!physicsConfig.customPhysicsSimulation)
				{
					return TipoDeFixedUpdate.normal;
				}
				if (!physicsConfig.simulationDespuesDeIKs)
				{
					return TipoDeFixedUpdate.alFinal;
				}
				return TipoDeFixedUpdate.despuesDeIKs;
			}
		}

		public bool isFixedUpdate
		{
			get
			{
				if (m_currentEventType != EventType.fixedUpdate)
				{
					return m_currentEventType == EventType.yieldFixedUpdate;
				}
				return true;
			}
		}

		public event Action beforeUpdate;

		public event Action afterUpdate;

		public event Action<UpdateType> updatingType;

		public event Action<UpdateType> updatedType;

		public event Action updatingIKs;

		public event Action updatedIKs;

		public event Action beforePhysics;

		public event Action afterPhysics;

		private void OnCorrutinaEnded(UpdateType updateType, MonoBehaviour owner, Corrutina ended, Exception error)
		{
			if (m_endedEnEventoWating.Add(ended))
			{
				m_endedEnEvento.Add((updateType, owner, ended, error));
			}
		}

		private void CheckCorrutinaEnded()
		{
			for (int i = 0; i < m_endedEnEvento.Count; i++)
			{
				var (key, context, item, _) = m_endedEnEvento[i];
				if (!m_CorrutinasDeUpdate.TryGetValue(key, out var value))
				{
					Debug.LogError("Corrutina de evento: " + key.ToString() + " termino pero no estaba registrada", context);
				}
				else if (value == null)
				{
					Debug.LogError("Corrutinas de evento: " + key.ToString() + " esta vacio", context);
				}
				else if (!value.Remove(item))
				{
					Debug.LogError("Corrutina de evento: " + key.ToString() + " termino pero no estaba registrada", context);
				}
			}
			m_endedEnEventoWating.Clear();
			m_endedEnEvento.Clear();
		}

		private void UpdateCorrutinas(UpdateType updateType)
		{
			if (!m_CorrutinasDeUpdate.TryGetValue(updateType, out var value) || value == null || value.Count == 0)
			{
				return;
			}
			int count = value.Count;
			try
			{
				if (count > m_UpdatingCorrutinaTEMP.Length)
				{
					m_UpdatingCorrutinaTEMP = new Corrutina[count * 2];
				}
				value.CopyTo(m_UpdatingCorrutinaTEMP, 0, count);
				for (int i = 0; i < count; i++)
				{
					Corrutina corrutina = m_UpdatingCorrutinaTEMP[i];
					if (corrutina.finalizada && m_endedEnEventoWating.Contains(corrutina))
					{
						continue;
					}
					if (corrutina.finalizada)
					{
						Debug.LogError("Corrutina ya ha sido finalizada pero esta intentando actualizarce", this);
						OnCorrutinaEnded(updateType, corrutina.owner, corrutina, null);
						continue;
					}
					try
					{
						corrutina.Update();
					}
					catch (Exception ex)
					{
						Debug.LogError("Error en Corrutina de owner " + ((corrutina?.owner != null) ? corrutina.owner.name : " ERROR "), corrutina?.owner);
						Debug.LogException(ex, corrutina.owner);
						OnCorrutinaEnded(updateType, corrutina.owner, corrutina, ex);
					}
				}
				for (int j = 0; j < m_endedEnEvento.Count; j++)
				{
					(UpdateType, MonoBehaviour, Corrutina, Exception) tuple = m_endedEnEvento[j];
					tuple.Item3.Stop(tuple.Item4);
				}
			}
			finally
			{
				Array.Clear(m_UpdatingCorrutinaTEMP, 0, count);
			}
			CheckCorrutinaEnded();
		}

		public Corrutina<TEstado> StartCorrutinaOnEvent<TEstado>(UpdateType eventType, TEstado estado, MonoBehaviour owner, IEnumerator rutina, Corrutina<TEstado>.OnEndedHandlerConEstado onEndedCallback = null)
		{
			if (!m_CorrutinasDeUpdate.TryGetValue(eventType, out var value))
			{
				value = new HashSet<Corrutina>();
				m_CorrutinasDeUpdate.Add(eventType, value);
			}
			Corrutina<TEstado> corrutina = new Corrutina<TEstado>(eventType, rutina, estado, owner, onEndedCallback, this);
			value.Add(corrutina);
			return corrutina;
		}

		public Corrutina StartCorrutinaOnEvent(UpdateType eventType, MonoBehaviour owner, IEnumerator rutina, ManualCorrutina.OnEndedHandler onEndedCallback = null)
		{
			if (!m_CorrutinasDeUpdate.TryGetValue(eventType, out var value))
			{
				value = new HashSet<Corrutina>();
				m_CorrutinasDeUpdate.Add(eventType, value);
			}
			Corrutina corrutina = new Corrutina(eventType, rutina, owner, onEndedCallback, this);
			value.Add(corrutina);
			return corrutina;
		}

		public void StopCorrutina(Corrutina corrutina)
		{
			corrutina?.Stop();
		}

		public static void StartMedida()
		{
			m_Singleton.m_medidaActualDebugTemp = Time.realtimeSinceStartupAsDouble;
		}

		public static void EndMedida()
		{
			m_Singleton.m_medidaActualDebug += Time.realtimeSinceStartupAsDouble - m_Singleton.m_medidaActualDebugTemp;
			m_Singleton.m_medidaActualMsDebug = m_Singleton.m_medidaActualDebug * 1000.0;
			m_Singleton.m_cantidadDeMedidas++;
		}

		public static void ResetMedida()
		{
			m_Singleton.m_cantidadDeMedidas = 0L;
			m_Singleton.m_medidaActualMsDebug = 0.0;
			m_Singleton.m_medidaActualDebug = 0.0;
		}

		static GlobalUpdater()
		{
			m_UpdatingCorrutinaTEMP = new Corrutina[10];
			isDebugRun = Application.isEditor || Debug.isDebugBuild;
			m_eventosObsoletos = new HashSet<int>();
			Type typeFromHandle = typeof(UpdateType);
			Type typeFromHandle2 = typeof(ObsoleteAttribute);
			foreach (object item in typeFromHandle.GetEnumValoresObject())
			{
				string text = Enum.GetName(typeFromHandle, item);
				if (Attribute.IsDefined(typeFromHandle.GetField(text), typeFromHandle2))
				{
					m_eventosObsoletos.Add(Convert.ToInt32(item));
				}
			}
			m_checkObsoletos = m_eventosObsoletos.Count > 0;
		}

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void BeforeJuegoLanzado()
		{
			ApplicationQuit = false;
			init = false;
			m_Singleton = null;
		}

		public static int CurrentUserCallCount(User user)
		{
			if (user != m_Singleton.currenUser)
			{
				return -1;
			}
			return m_Singleton.currenUserCallCount;
		}

		public static void Add(User user)
		{
			if (ApplicationQuit || user == null)
			{
				return;
			}
			if (!IsInScene && singleton == null)
			{
				Debug.LogWarning("trying to add user but GlobalUpdater not in scene.");
				return;
			}
			if (singleton.debugPrint)
			{
				Debug.Log("subscribiendo: " + user.name, user.unityObj);
			}
			singleton.ProcesUser(user, add: true);
		}

		public static void Remove(User user)
		{
			if (!ApplicationQuit && user != null && IsInScene)
			{
				if (singleton.debugPrint)
				{
					Debug.Log("unsubscribiendo: " + user.name, user.unityObj);
				}
				singleton.ProcesUser(user, add: false);
			}
		}

		private void Awake()
		{
			if (IsInScene)
			{
				destroyingCopy = true;
				base.enabled = false;
				UnityEngine.Object.Destroy(this);
				return;
			}
			if (m_checkObsoletos && !Application.isEditor)
			{
				Debug.LogError("No deberian haber updateTypes Obsoletos en build.");
			}
			if (base.transform.parent != null)
			{
				base.transform.SetParent(null, worldPositionStays: false);
			}
			UnityEngine.Object.DontDestroyOnLoad(this);
			CustomPhysicsUpdate instance = Singleton<CustomPhysicsUpdate>.instance;
			instance.fixedUpdating += OnCustomFixedUpdate;
			instance.fixedUpdated += OnCustomYieldFixedUpdate;
			Init();
		}

		private void Init()
		{
			if (!init)
			{
				if (!base.gameObject.activeSelf)
				{
					base.gameObject.SetActive(value: true);
				}
				users = new Users();
				m_Singleton = this;
				init = true;
				StartCoroutine(YieldUpdate());
				StartCoroutine(YieldFixedUpdate());
				StartCoroutine(YieldEndOfFrame());
			}
		}

		private void OnApplicationQuit()
		{
			ApplicationQuit = true;
		}

		private void OnDestroy()
		{
			m_destroyed = true;
			if (!destroyingCopy && !ApplicationQuit)
			{
				if (debugPrint)
				{
					Debug.LogWarning("Singleton " + base.name + " se ha destruido.");
				}
				init = false;
				m_Singleton = null;
				NullAllCollections();
				if (Singleton<CustomPhysicsUpdate>.IsInScene)
				{
					CustomPhysicsUpdate instance = Singleton<CustomPhysicsUpdate>.instance;
					instance.fixedUpdating -= OnCustomFixedUpdate;
					instance.fixedUpdated -= OnCustomYieldFixedUpdate;
				}
			}
		}

		private void NullAllCollections()
		{
			users.Clean();
			users = null;
		}

		public bool Invokar<Targ>(Action<Targ> action, float tiempo, Targ argumento)
		{
			if (tiempo <= 0f)
			{
				action(argumento);
				return true;
			}
			Invokacion<Targ> value = new Invokacion<Targ>(this, tiempo, action, argumento);
			if (m_invokacionDeDelegado.ContainsKey(action))
			{
				Debug.LogError("ya se esta invokando este mismo delegado: " + action.Method.Name, this);
				return false;
			}
			m_invokacionDeDelegado.Add(action, value);
			return true;
		}

		public bool Invokar<Targ1, Targ2>(Action<Targ1, Targ2> action, float tiempo, Targ1 argumento1, Targ2 argumento2)
		{
			if (tiempo <= 0f)
			{
				action(argumento1, argumento2);
				return true;
			}
			Invokacion<Targ1, Targ2> value = new Invokacion<Targ1, Targ2>(this, tiempo, action, argumento1, argumento2);
			if (m_invokacionDeDelegado.ContainsKey(action))
			{
				Debug.LogError("ya se esta invokando este mismo delegado: " + action.Method.Name, this);
				return false;
			}
			m_invokacionDeDelegado.Add(action, value);
			return true;
		}

		public bool Invokar(Action action, float tiempo)
		{
			if (m_destroyed)
			{
				return false;
			}
			if (tiempo <= 0f)
			{
				action();
				return true;
			}
			Invokacion value = new Invokacion(this, tiempo, action);
			if (m_invokacionDeDelegado.ContainsKey(action))
			{
				Debug.LogError("ya se esta invokando este mismo delegado: " + action.Method.Name, this);
				return false;
			}
			m_invokacionDeDelegado.Add(action, value);
			return true;
		}

		public bool CancelarInvocacionPorDelegado(Delegate delegado)
		{
			if (!m_invokacionDeDelegado.TryGetValue(delegado, out var value))
			{
				return false;
			}
			OnInvokacionTermino(value);
			return value.Cancelar();
		}

		public bool InvokarDeInmediato(Delegate delegado)
		{
			if (!m_invokacionDeDelegado.TryGetValue(delegado, out var value))
			{
				return false;
			}
			value.InvocarDeInmediato();
			return true;
		}

		private void OnInvokacionTermino(BaseInvokacion invok)
		{
			m_invokacionDeDelegado.Remove(invok.delegado);
		}

		private void ProcesUserSlot(User user, bool add, int UpdateTypeIndex)
		{
			if (UpdateTypeIndex < 0 || user.unityObj == null)
			{
				return;
			}
			if (m_actualizandoTipo.HasValue)
			{
				if (debugPrint)
				{
					string[] obj = new string[5] { "user ", user.name, " was trying subcribing, pero el update; ", null, null };
					UpdateType updateType = (UpdateType)UpdateTypeIndex;
					obj[3] = updateType.ToString();
					obj[4] = ", se esta acualizando";
					MonoBehaviour.print(string.Concat(obj));
				}
				if (!m_enColaDeProcesarDeUpdateType.TryGetValue(UpdateTypeIndex, out var value))
				{
					value = new List<(User, bool)>();
					m_enColaDeProcesarDeUpdateType.Add(UpdateTypeIndex, value);
				}
				value.Add((user, add));
				m_queuedSlotChangesCount++;
				return;
			}
			HashSet<User> hashSet = users.usuariosDeEvento[UpdateTypeIndex];
			if (add)
			{
				if (!hashSet.Add(user) && debugPrint)
				{
					MonoBehaviour.print("user " + user.name + " was trying subcribing but it was already subcribed");
				}
			}
			else if (!hashSet.Remove(user) && debugPrint)
			{
				MonoBehaviour.print("user " + user.name + " was trying unsubcribing but it was already unsubcribed");
			}
		}

		private void ProcesUser(User user, bool add)
		{
			UpdateSlotsIndex updateSlotsIndex = user.updateSlotsIndex;
			if (updateSlotsIndex != null && updateSlotsIndex.containsIndex)
			{
				updateSlotsIndex.RemoveDoubles();
				ProcesUserSlot(user, add, updateSlotsIndex.UpdateType1);
				ProcesUserSlot(user, add, updateSlotsIndex.UpdateType2);
				ProcesUserSlot(user, add, updateSlotsIndex.UpdateType3);
				ProcesUserSlot(user, add, updateSlotsIndex.UpdateType4);
				ProcesUserSlot(user, add, updateSlotsIndex.UpdateType5);
				ProcesUserSlot(user, add, updateSlotsIndex.UpdateType6);
			}
		}

		private void CallOnUpdateEvent(HashSet<User> targetCollection, int updateTypeIndex, int eventTypeIndex, int eventTypeOrderIndex)
		{
			this.updatingType?.Invoke((UpdateType)updateTypeIndex);
			try
			{
				ProcesarEnCola(updateTypeIndex);
				m_actualizandoTipo = (UpdateType)updateTypeIndex;
				if (targetCollection.Count > 0)
				{
					_ = targetCollection.Count;
					foreach (User item in targetCollection)
					{
						User user = (currenUser = item);
						currenUserCallCount = 1;
						if (ActualizarUserTipoDeUpdate(user, (UpdateType)updateTypeIndex, updateTypeIndex, eventTypeIndex, eventTypeOrderIndex, currenUserCallCount))
						{
							m_extraCallsUsersCalls.Enqueue(1);
							m_extraCallsUsers.Enqueue(user);
						}
					}
					while (m_extraCallsUsers.Count > 0)
					{
						User user2 = m_extraCallsUsers.Dequeue();
						int num = m_extraCallsUsersCalls.Dequeue();
						num++;
						currenUser = user2;
						currenUserCallCount = num;
						if (ActualizarUserTipoDeUpdate(user2, (UpdateType)updateTypeIndex, updateTypeIndex, eventTypeIndex, eventTypeOrderIndex, num))
						{
							m_extraCallsUsersCalls.Enqueue(num);
							m_extraCallsUsers.Enqueue(user2);
						}
					}
				}
				UpdateCorrutinas((UpdateType)updateTypeIndex);
				CheckCorrutinaEnded();
			}
			catch (InvalidOperationException ex)
			{
				if (currenUser != null && ex.Message.Contains("Collection was modified"))
				{
					Debug.Log("Error en User: " + currenUser.name + ", lo mas probable es que se unsubcribio al updater. actualizando:" + m_actualizandoTipo.ToString(), currenUser.unityObj);
				}
				Debug.LogException(ex);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception);
			}
			finally
			{
				m_actualizandoTipo = null;
				try
				{
					ProcesarEnCola(updateTypeIndex);
				}
				catch (Exception)
				{
					throw;
				}
				this.updatedType?.Invoke((UpdateType)updateTypeIndex);
				currenUser = null;
				currenUserCallCount = -1;
			}
		}

		private void ProcesarEnCola(int updateType)
		{
			if (m_queuedSlotChangesCount == 0)
			{
				return;
			}
			if (m_actualizandoTipo.HasValue)
			{
				throw new InvalidOperationException("no se puede estar actualizando nada");
			}
			if (m_enColaDeProcesarDeUpdateType.TryGetValue(updateType, out var value) && value.Count > 0)
			{
				int count = value.Count;
				m_queuedSlotChangesCount -= count;
				if (m_queuedSlotChangesCount < 0)
				{
					m_queuedSlotChangesCount = 0;
				}
				for (int i = 0; i < count; i++)
				{
					(User, bool) tuple = value[i];
					ProcesUserSlot(tuple.Item1, tuple.Item2, updateType);
				}
				value.Clear();
			}
		}

		private bool ActualizarUserTipoDeUpdate(User User, UpdateType UT, int updateTypeIndex, int eventTypeIndex, int eventTypeOrderIndex, int callCount)
		{
			if (!User.isStared || !User.habilitado)
			{
				return false;
			}
			if (User.initPendiente)
			{
				return false;
			}
			UpdateSlotsIndex updateSlotsIndex = User.updateSlotsIndex;
			int slotOfUpdateType = updateSlotsIndex.GetSlotOfUpdateType(UT);
			if (slotOfUpdateType < 0)
			{
				return false;
			}
			int num = updateSlotsIndex.GetExtraCallsOfSlot(slotOfUpdateType) + 1;
			switch (slotOfUpdateType)
			{
			case 1:
				User.OnUpdateEvent1();
				break;
			case 2:
				User.OnUpdateEvent2();
				break;
			case 3:
				User.OnUpdateEvent3();
				break;
			case 4:
				User.OnUpdateEvent4();
				break;
			case 5:
				User.OnUpdateEvent5();
				break;
			case 6:
				User.OnUpdateEvent6();
				break;
			default:
				throw new ArgumentOutOfRangeException();
			}
			return num > callCount;
		}

		private void FixedUpdate()
		{
			if (!Singleton<CustomPhysicsUpdate>.instance.enabled)
			{
				OnFixedUpdate();
			}
		}

		private IEnumerator YieldFixedUpdate()
		{
			WaitForFixedUpdate y = new WaitForFixedUpdate();
			while (true)
			{
				yield return y;
				if (!Singleton<CustomPhysicsUpdate>.instance.enabled)
				{
					OnYieldFixedUpdate();
				}
			}
		}

		private void OnCustomFixedUpdate(int fixedUpdateIndex, int fixedUpdateCount, int fixedUpdateRestantes)
		{
			OnFixedUpdate();
		}

		private void OnCustomYieldFixedUpdate(int fixedUpdateIndex, int fixedUpdateCount, int fixedUpdateRestantes)
		{
			OnYieldFixedUpdate();
		}

		private void OnFixedUpdate()
		{
			m_currentEventType = EventType.fixedUpdate;
			estaEnFixedUpdate = true;
			if (isReportingPerformance)
			{
				reporting.StartReport("GlobalUpdater->FixedUpdate", this);
			}
			if (debugPrintEvents)
			{
				MonoBehaviour.print("FixedUpdate");
			}
			if (currentFixedUpdateIndex < 0 && !physicsConfig.customPhysicsSimulation)
			{
				DoBeforePhysicsSimulationCalls();
			}
			currentFixedUpdateIndex++;
			CallOnUpdateEvent(users.fixedUpdate1, 12, 4, 0);
			CallOnUpdateEvent(users.fixedUpdate2, 13, 4, 1);
			CallOnUpdateEvent(users.fixedUpdateConstraints, 90, 4, 0);
			CallOnUpdateEvent(users.fixedUpdate3, 14, 4, 2);
			CallOnUpdateEvent(users.fixedFixBonesTransforms, 47, 4, -1);
			CallOnUpdateEvent(users.fixedUpdateOnFinalIK, 44, 4, -1);
			CallOnUpdateEvent(users.fixedUpdateAfterFinalIK, 45, 4, -1);
			CallOnUpdateEvent(users.fixedUpdateOnPupetMaster, 33, 4, -1);
			CallOnUpdateEvent(users.fixedUpdateAfterPupetMaster, 35, 4, -1);
			CallOnUpdateEvent(users.fixedUpdateBeforeCollisions, 30, 4, -1);
			if (isReportingPerformance)
			{
				reporting.EndReport("GlobalUpdater->FixedUpdate");
			}
		}

		private void OnYieldFixedUpdate()
		{
			m_currentEventType = EventType.yieldFixedUpdate;
			estaEnFixedUpdate = true;
			if (isReportingPerformance)
			{
				reporting.StartReport("GlobalUpdater->YieldFixedUpdate", this);
			}
			if (debugPrintEvents)
			{
				MonoBehaviour.print("YieldFixedUpdate");
			}
			CallOnUpdateEvent(users.yieldFixedUpdateAfterCollisions, 31, 5, -1);
			CallOnUpdateEvent(users.yieldFixedOnUpdateEmulacionDeEventosDeColision, 28, 5, -1);
			CallOnUpdateEvent(users.yieldFixedAfterUpdateEmulacionDeEventosDeColision, 29, 5, -1);
			CallOnUpdateEvent(users.yieldFixedUpdate1, 15, 5, 0);
			CallOnUpdateEvent(users.yieldFixedUpdate2, 16, 5, 1);
			CallOnUpdateEvent(users.yieldFixedUpdate3, 17, 5, 2);
			if (isReportingPerformance)
			{
				reporting.EndReport("GlobalUpdater->YieldFixedUpdate");
			}
		}

		private void Update()
		{
			m_currentEventType = EventType.update;
			if (!physicsConfig.customPhysicsSimulation)
			{
				m_currentEventType = EventType.update;
				DoAfterPhysicsSimulationCalls();
			}
			estaEnFixedUpdate = false;
			if (isReportingPerformance)
			{
				reporting.StartReport("GlobalUpdater->Update", this);
			}
			if (debugPrintEvents)
			{
				MonoBehaviour.print("Update");
			}
			currentFixedUpdateIndex = -1;
			cantidadDeInvocaciones = m_invokacionDeDelegado.Count;
			this.beforeUpdate?.Invoke();
			m_currentUpdateStartTime = Time.time;
			CallOnUpdateEvent(users.updateActor, 36, 0, -1);
			CallOnUpdateEvent(users.update1, 0, 0, 0);
			CallOnUpdateEvent(users.update2, 1, 0, 1);
			CallOnUpdateEvent(users.update3, 2, 0, 2);
			CallOnUpdateEvent(users.fixBonesTransforms, 46, 0, -1);
			CallOnUpdateEvent(users.updateOnPupetMaster, 32, 0, -1);
			CallOnUpdateEvent(users.updateAfterPupetMaster, 34, 0, -1);
			this.afterUpdate?.Invoke();
			if (isReportingPerformance)
			{
				reporting.EndReport("GlobalUpdater->Update");
			}
		}

		private IEnumerator YieldUpdate()
		{
			while (true)
			{
				yield return null;
				m_currentEventType = EventType.yielUpdate;
				estaEnFixedUpdate = false;
				if (isReportingPerformance)
				{
					reporting.StartReport("GlobalUpdater->YieldUpdate", this);
				}
				if (debugPrintEvents)
				{
					MonoBehaviour.print("YieldUpdate");
				}
				CallOnUpdateEvent(users.yielUpdate1, 3, 1, 0);
				CallOnUpdateEvent(users.yielUpdate2, 4, 1, 1);
				CallOnUpdateEvent(users.yielUpdate3, 5, 1, 2);
				if (isReportingPerformance)
				{
					reporting.EndReport("GlobalUpdater->YieldUpdate");
				}
			}
		}

		private void LateUpdate()
		{
			m_currentEventType = EventType.lateUpdate;
			estaEnFixedUpdate = false;
			if (isReportingPerformance)
			{
				reporting.StartReport("GlobalUpdater->LateUpdate", this);
			}
			if (debugPrintEvents)
			{
				MonoBehaviour.print("LateUpdate");
			}
			if (m_reportSyncPerformance && !Application.isEditor)
			{
				_ = Debug.isDebugBuild;
			}
			Physics.SyncTransforms();
			if (m_reportSyncPerformance && !Application.isEditor)
			{
				_ = Debug.isDebugBuild;
			}
			CallOnUpdateEvent(users.lateUpdateActor, 37, 2, -1);
			CallOnUpdateEvent(users.lateUpdate1, 6, 2, 0);
			CallOnUpdateEvent(users.lateUpdate2, 7, 2, 1);
			CallOnUpdateEvent(users.lateUpdate3, 8, 2, 2);
			this.updatingIKs?.Invoke();
			CallOnUpdateEvent(users.lateUpdateBeforeIKs, 41, 2, -1);
			CallOnUpdateEvent(users.lateUpdateOnFinalIK, 18, 2, 4);
			CallOnUpdateEvent(users.lateUpdateAfterFinalIK, 19, 2, 5);
			CallOnUpdateEvent(users.onLookAtIK, 73, -1, -1);
			CallOnUpdateEvent(users.afterLookAtIK, 74, -1, -1);
			CallOnUpdateEvent(users.beforeOralAt, 84, -1, -1);
			CallOnUpdateEvent(users.onOralAt, 85, -1, -1);
			CallOnUpdateEvent(users.afterOralAt, 86, -1, -1);
			this.updatedIKs?.Invoke();
			CustomPhysicsUpdate instance = Singleton<CustomPhysicsUpdate>.instance;
			if (!instance.enabled != physicsConfig.customPhysicsSimulation)
			{
				instance.enabled = physicsConfig.customPhysicsSimulation;
			}
			if (debugPrintEvents)
			{
				MonoBehaviour.print("LateUpdate->PupetMaster");
			}
			CallOnUpdateEvent(users.lateUpdateBeforePupetMaster, 80, -1, -1);
			CallOnUpdateEvent(users.lateUpdateOnMalePupetMaster, 39, 2, 6);
			CallOnUpdateEvent(users.lateUpdateAfterMalePupetMaster, 40, 2, 7);
			CallOnUpdateEvent(users.lateUpdateOnPupetMaster, 20, 2, 8);
			CallOnUpdateEvent(users.lateUpdateAfterPupetMaster, 21, 2, 9);
			CallOnUpdateEvent(users.onLookAtPupet, 75, -1, -1);
			CallOnUpdateEvent(users.afterLookAtPupet, 76, -1, -1);
			CallOnUpdateEvent(users.beforeOralAtPupet, 87, -1, -1);
			CallOnUpdateEvent(users.onOralAtPupet, 88, -1, -1);
			CallOnUpdateEvent(users.afterOralAtPupet, 89, -1, -1);
			CallOnUpdateEvent(users.onLookAtEyes, 77, -1, -1);
			CallOnUpdateEvent(users.afterLookAtEyes, 78, -1, -1);
			if (debugPrintEvents)
			{
				MonoBehaviour.print("LateUpdate->Constraints");
			}
			CallOnUpdateEvent(users.beforeAnimationConstraints, 51, -1, -1);
			CallOnUpdateEvent(users.onAnimationConstraints, 52, -1, -1);
			CallOnUpdateEvent(users.afterAnimationConstraints, 53, -1, -1);
			if (debugPrintEvents)
			{
				MonoBehaviour.print("LateUpdate->DynamicColliders");
			}
			CallOnUpdateEvent(users.beforeDynamicColliders, 66, -1, -1);
			CallOnUpdateEvent(users.onDynamicColliders, 67, -1, -1);
			CallOnUpdateEvent(users.afterDynamicColliders, 68, -1, -1);
			if (physicsConfig.customPhysicsSimulation && physicsConfig.simulationDespuesDeIKs)
			{
				DoBeforePhysicsSimulationCalls();
				instance.Simulate();
				m_currentEventType = EventType.lateUpdate;
				DoAfterPhysicsSimulationCalls();
			}
			CallOnUpdateEvent(users.meshGeneralModsUpdate1, 57, -1, -1);
			CallOnUpdateEvent(users.meshVertexGroupModsUpdate1, 58, -1, -1);
			CallOnUpdateEvent(users.onAI0, 79, -1, -1);
			CallOnUpdateEvent(users.meshGeneralModsUpdate2, 59, -1, -1);
			CallOnUpdateEvent(users.meshVertexGroupModsUpdate2, 60, -1, -1);
			CallOnUpdateEvent(users.onAI1, 69, -1, -1);
			CallOnUpdateEvent(users.meshGeneralModsUpdate3, 61, -1, -1);
			CallOnUpdateEvent(users.meshVertexGroupModsUpdate3, 62, -1, -1);
			CallOnUpdateEvent(users.onAI2, 70, -1, -1);
			CallOnUpdateEvent(users.meshUpdate1, 63, -1, -1);
			CallOnUpdateEvent(users.onAI3, 71, -1, -1);
			CallOnUpdateEvent(users.meshUpdate2, 64, -1, -1);
			CallOnUpdateEvent(users.onAI4, 72, -1, -1);
			CallOnUpdateEvent(users.meshUpdate3, 65, -1, -1);
			CallOnUpdateEvent(users.lateUpdateCameraController, 38, 2, 16);
			CallOnUpdateEvent(users.lateUpdateAfterCameraController, 42, 2, 17);
			if (physicsConfig.customPhysicsSimulation && !physicsConfig.simulationDespuesDeIKs)
			{
				DoBeforePhysicsSimulationCalls();
				instance.Simulate();
				m_currentEventType = EventType.lateUpdate;
				DoAfterPhysicsSimulationCalls();
				throw new NotSupportedException("el engine ya funciona solo para un fixed update en el medio");
			}
			if (isReportingPerformance)
			{
				reporting.EndReport("GlobalUpdater->LateUpdate");
			}
		}

		private IEnumerator YieldEndOfFrame()
		{
			WaitForEndOfFrame y = new WaitForEndOfFrame();
			while (true)
			{
				yield return y;
				m_currentEventType = EventType.yieldEndOfFrame;
				estaEnFixedUpdate = false;
				if (isReportingPerformance)
				{
					reporting.StartReport("GlobalUpdater->YieldEndOfFrame", this);
				}
				if (debugPrintEvents)
				{
					MonoBehaviour.print("YieldEndOfFrame");
				}
				CallOnUpdateEvent(users.yieldEndOfFrame1, 9, 3, 0);
				CallOnUpdateEvent(users.yieldEndOfFrame2, 10, 3, 1);
				CallOnUpdateEvent(users.yieldEndOfFrame3, 11, 3, 2);
				if (isReportingPerformance)
				{
					reporting.EndReport("GlobalUpdater->YieldEndOfFrame");
				}
			}
		}

		private void DoBeforePhysicsSimulationCalls()
		{
			this.beforePhysics?.Invoke();
			CallOnUpdateEvent(users.beforeFixedUpdates1, 81, -1, -1);
			CallOnUpdateEvent(users.beforeFixedUpdates2, 82, -1, -1);
			CallOnUpdateEvent(users.beforeFixedUpdates3, 83, -1, -1);
		}

		private void DoAfterPhysicsSimulationCalls()
		{
			this.afterPhysics?.Invoke();
			CallOnUpdateEvent(users.afterFixedUpdates1, 48, -1, -1);
			CallOnUpdateEvent(users.afterFixedUpdates2, 49, -1, -1);
			CallOnUpdateEvent(users.afterFixedUpdates3, 50, -1, -1);
			CallOnUpdateEvent(users.beforePhyscisConstraints, 54, -1, -1);
			CallOnUpdateEvent(users.onPhyscisConstraints, 55, -1, -1);
			CallOnUpdateEvent(users.afterPhyscisConstraints, 56, -1, -1);
		}

		[Obsolete]
		public static UpdateType ToUpdateType(EventType eventType, EventTypeOrder eventTypeOrder)
		{
			int num = int.MinValue;
			switch (eventType)
			{
			case EventType.update:
				num = 0;
				break;
			case EventType.yielUpdate:
				num = 3;
				break;
			case EventType.lateUpdate:
				num = 6;
				break;
			case EventType.yieldEndOfFrame:
				num = 9;
				break;
			case EventType.fixedUpdate:
				num = 12;
				break;
			case EventType.yieldFixedUpdate:
				num = 15;
				break;
			}
			return (UpdateType)(num + eventTypeOrder);
		}
	}
}

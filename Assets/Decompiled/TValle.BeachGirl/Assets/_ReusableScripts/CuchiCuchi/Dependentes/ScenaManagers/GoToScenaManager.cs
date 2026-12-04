using System;
using System.Collections.Generic;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using InterfaceFields;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.ScenaManagers
{
	public class GoToScenaManager : Singleton<GoToScenaManager>
	{
		public enum Orientacion
		{
			@default,
			turnedAround,
			lookingLeft,
			lookingRight
		}

		[Serializable]
		public class GoTo
		{
			public delegate void OnUsingHandler(ICharacterNavegable navegable, ICharacterTeleportable teleportable, ICharacter character, GoTo sender);

			[SerializeField]
			private string m_id;

			[SerializeField]
			private bool m_canTurnAround;

			[SerializeField]
			private bool m_esDefault;

			[SerializeField]
			private bool m_hidden;

			[SerializeField]
			private bool m_alwaysPresice;

			[SerializeField]
			private Transform m_transform;

			[ConstraintType(typeof(INombrableLocalizado))]
			[SerializeField]
			private UnityEngine.Object m_nombrableObj;

			public bool isValid
			{
				get
				{
					if (!string.IsNullOrWhiteSpace(m_id) && m_transform != null)
					{
						return nombrable != null;
					}
					return false;
				}
			}

			public Transform transform => m_transform;

			public INombrableLocalizado nombrable => m_nombrableObj as INombrableLocalizado;

			public string Id => m_id;

			public string Type => m_id;

			public bool esDefault => m_esDefault;

			public bool canTurnAround => m_canTurnAround;

			public bool hidden => m_hidden;

			public bool alwaysPresice => m_alwaysPresice;

			public event OnUsingHandler onUsing;

			public GoTo(string Id, Transform trans, INombrableLocalizado nom, bool CanTurnAround, OnUsingHandler OnUsing)
			{
				if (nom == null)
				{
					throw new ArgumentNullException("nom", "nom null reference.");
				}
				if (trans == null)
				{
					throw new ArgumentNullException("trans", "trans null reference.");
				}
				onUsing -= OnUsing;
				onUsing += OnUsing;
				m_transform = trans;
				m_nombrableObj = (UnityEngine.Object)nom;
				m_id = Id;
				m_canTurnAround = CanTurnAround;
			}

			internal void CallOnUsing(ICharacterNavegable navegable, ICharacterTeleportable teleportable, ICharacter character)
			{
				this.onUsing?.Invoke(navegable, teleportable, character, this);
			}

			public void SetTrasform(Transform trans)
			{
				m_transform = trans;
			}
		}

		[ConstraintType(typeof(INombrableLocalizado))]
		[SerializeField]
		private UnityEngine.Object m_turnAroundNombrable;

		[CoolArrayItem]
		[SerializeField]
		private List<GoTo> m_paraRegistrarEditorTime = new List<GoTo>();

		private Dictionary<string, GoTo> m_porID;

		private Dictionary<Transform, GoTo> m_porTransform;

		[ReadOnlyUI]
		[SerializeField]
		private List<GoTo> m_Registrados;

		public const float defaultPositionPrecision = 0.4f;

		public const float defaultAnglePrecision = 45f;

		public INombrableLocalizado turnAroundNombrable => m_turnAroundNombrable as INombrableLocalizado;

		public IReadOnlyList<GoTo> registrados => m_Registrados;

		protected override void DoAwake()
		{
			base.DoAwake();
			if (turnAroundNombrable == null)
			{
				throw new ArgumentNullException("turnAroundNombrable", "turnAroundNombrable null reference.");
			}
		}

		protected override void InitData(bool esEditorTime)
		{
			if (!esEditorTime)
			{
				Init();
			}
		}

		protected override void OnDestroyed(bool wasInitiated)
		{
			base.OnDestroyed(wasInitiated);
			Clear();
		}

		public bool IsOn(string gotoID, Vector3 onPosition, Quaternion onOrientation, bool? isTurnedAround, float positionPrecision = 0.4f, float anglePrecision = 45f, bool ignorarAltura = false)
		{
			GoTo goTo = Obtener(gotoID);
			if (goTo == null)
			{
				return false;
			}
			Transform transform = goTo.transform;
			if (transform == null)
			{
				return false;
			}
			Vector3 position = transform.position;
			if (ignorarAltura)
			{
				position.y = 0f;
				onPosition.y = 0f;
			}
			if (!ExtendedMonoBehaviour.AlmostEqual(position, onPosition, positionPrecision))
			{
				return false;
			}
			if (isTurnedAround.HasValue)
			{
				Quaternion rotation = transform.rotation;
				float num = (isTurnedAround.Value ? Quaternion.Angle(TurnedAroundRotation(rotation), onOrientation) : Quaternion.Angle(rotation, onOrientation));
				if (num > anglePrecision)
				{
					return false;
				}
			}
			return true;
		}

		public bool IsOn(GoTo gotoTarget, Vector3 onPosition, Quaternion onOrientation, bool? isTurnedAround, float positionPrecision = 0.4f, float anglePrecision = 45f)
		{
			if (gotoTarget == null)
			{
				return false;
			}
			Transform transform = gotoTarget.transform;
			if (transform == null)
			{
				return false;
			}
			if (!ExtendedMonoBehaviour.AlmostEqual(transform.position, onPosition, positionPrecision))
			{
				return false;
			}
			if (isTurnedAround.HasValue)
			{
				Quaternion rotation = transform.rotation;
				float num = (isTurnedAround.Value ? Quaternion.Angle(TurnedAroundRotation(rotation), onOrientation) : Quaternion.Angle(rotation, onOrientation));
				if (num > anglePrecision)
				{
					return false;
				}
			}
			return true;
		}

		public GoTo CurrentGoTo(Transform target, out bool isTurnedAround, float positionPrecision = 0.4f, float anglePrecision = 45f)
		{
			for (int i = 0; i < m_Registrados.Count; i++)
			{
				isTurnedAround = false;
				GoTo goTo = m_Registrados[i];
				Transform transform = goTo?.transform;
				if (transform == null || !ExtendedMonoBehaviour.AlmostEqual(transform.position, target.position, positionPrecision))
				{
					continue;
				}
				Quaternion rotation = transform.rotation;
				float num = Quaternion.Angle(rotation, target.rotation);
				bool canTurnAround = goTo.canTurnAround;
				if (num <= anglePrecision)
				{
					return goTo;
				}
				if (canTurnAround)
				{
					isTurnedAround = true;
					if (Quaternion.Angle(TurnedAroundRotation(rotation), target.rotation) <= anglePrecision)
					{
						return goTo;
					}
				}
			}
			isTurnedAround = false;
			return null;
		}

		[Obsolete]
		public void Apply(Transform target, bool isTurnedAround, GoTo goTo)
		{
			isTurnedAround = isTurnedAround && goTo.canTurnAround;
			if (!isTurnedAround)
			{
				target.SetPositionAndRotation(goTo.transform.position, goTo.transform.rotation);
			}
			else
			{
				target.SetPositionAndRotation(goTo.transform.position, TurnedAroundRotation(goTo.transform.rotation));
			}
		}

		[Obsolete]
		public void Apply(Action<Vector3, Quaternion> targetDelegate, bool isTurnedAround, GoTo goTo)
		{
			isTurnedAround = isTurnedAround && goTo.canTurnAround;
			if (!isTurnedAround)
			{
				targetDelegate(goTo.transform.position, goTo.transform.rotation);
			}
			else
			{
				targetDelegate(goTo.transform.position, TurnedAroundRotation(goTo.transform.rotation));
			}
		}

		public void Apply(ICharacterTeleportable character, bool isTurnedAround, GoTo goTo)
		{
			goTo?.CallOnUsing(null, character, character.self);
			isTurnedAround = isTurnedAround && goTo.canTurnAround;
			if (!isTurnedAround)
			{
				character.SetPositionAndRotation(goTo.transform.position, goTo.transform.rotation);
			}
			else
			{
				character.SetPositionAndRotation(goTo.transform.position, TurnedAroundRotation(goTo.transform.rotation));
			}
		}

		public void NavTo(ICharacterNavegable character, bool isTurnedAround, GoTo goTo, float maxMagnitude, float cornerDistanceMod, bool OnlyStrafe)
		{
			goTo?.CallOnUsing(character, null, character.self);
			Quaternion quaternion = ((!isTurnedAround) ? goTo.transform.rotation : TurnedAroundRotation(goTo.transform.rotation));
			if (goTo.alwaysPresice)
			{
				cornerDistanceMod = Mathf.Min(0.4f, cornerDistanceMod);
				float t = Mathf.InverseLerp(0.777f, 1.2f, character.self.escala);
				t = Mathf.Lerp(0.9f, 0.5f, t);
				maxMagnitude = Mathf.Min(t, maxMagnitude);
			}
			character.NavToTarget(goTo.transform, interrupt: true, maxMagnitude, cornerDistanceMod, OnlyStrafe, quaternion * Vector3.forward);
		}

		private static Quaternion TurnedAroundRotation(Quaternion original)
		{
			return original * Quaternion.AngleAxis(180f, Vector3.up);
		}

		private void add(GoTo item)
		{
			m_porID.Add(item.Id, item);
			m_porTransform.Add(item.transform, item);
			m_Registrados.Add(item);
		}

		public void Add(GoTo item)
		{
			if (item == null)
			{
				throw new ArgumentNullException("item", "item null reference.");
			}
			if (!item.isValid)
			{
				throw new InvalidOperationException();
			}
			if (m_porID.ContainsKey(item.Id))
			{
				throw new InvalidOperationException();
			}
			if (m_porTransform.ContainsKey(item.transform))
			{
				throw new InvalidOperationException();
			}
			add(item);
		}

		public bool TryAdd(GoTo item)
		{
			if (item == null)
			{
				return false;
			}
			if (!item.isValid)
			{
				return false;
			}
			if (m_porID.ContainsKey(item.Id))
			{
				return true;
			}
			if (m_porTransform.ContainsKey(item.transform))
			{
				return false;
			}
			add(item);
			return true;
		}

		public bool Remove(GoTo item)
		{
			if (item == null)
			{
				throw new ArgumentNullException("item", "item null reference.");
			}
			m_Registrados.Remove(item);
			if (!m_porID.Remove(item.Id))
			{
				return m_porTransform.Remove(item.transform);
			}
			return true;
		}

		public bool Remove(Transform item)
		{
			if (item == null)
			{
				throw new ArgumentNullException("item", "item null reference.");
			}
			GoTo goTo = Obtener(item);
			if (goTo == null)
			{
				return false;
			}
			return Remove(goTo);
		}

		public bool Remove(string id)
		{
			GoTo goTo = Obtener(id);
			if (goTo == null)
			{
				return false;
			}
			return Remove(goTo);
		}

		public bool Contiene(string id)
		{
			return Obtener(id) != null;
		}

		public bool Contiene(Transform trans)
		{
			return Obtener(trans) != null;
		}

		public GoTo Obtener(string id)
		{
			if (!m_porID.TryGetValue(id, out var value))
			{
				return null;
			}
			return value;
		}

		public GoTo Obtener(Transform trans)
		{
			if (!m_porTransform.TryGetValue(trans, out var value))
			{
				return null;
			}
			return value;
		}

		private void Init()
		{
			m_porID = new Dictionary<string, GoTo>();
			m_porTransform = new Dictionary<Transform, GoTo>();
			m_Registrados = new List<GoTo>();
			foreach (GoTo item in m_paraRegistrarEditorTime)
			{
				if (!item.isValid)
				{
					Debug.LogError("Item no es valido, se ignorara.", this);
				}
				else if (m_porID.ContainsKey(item.Id))
				{
					Debug.LogError("ID " + item.Id + " esta duplicada, se ignorara item.", this);
				}
				else if (m_porTransform.ContainsKey(item.transform))
				{
					Debug.LogError("Transform " + item.transform.name + " esta duplicado, se ignorara item.", this);
				}
				else
				{
					add(item);
				}
			}
		}

		private void Clear()
		{
			m_porID?.Clear();
			m_porTransform?.Clear();
			m_Registrados?.Clear();
		}
	}
}

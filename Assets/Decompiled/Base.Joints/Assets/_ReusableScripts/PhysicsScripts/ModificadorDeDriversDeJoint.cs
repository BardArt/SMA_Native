using System;
using UnityEngine;

namespace Assets._ReusableScripts.PhysicsScripts
{
	[Serializable]
	public class ModificadorDeDriversDeJoint : IValuable<ModificadorDeDriversDeJoint.Data>
	{
		[Serializable]
		public struct Data : IValorModificable<Data>
		{
			public float xS;

			public float yS;

			public float zS;

			public float xAngularS;

			public float YZAngularS;

			public float xD;

			public float yD;

			public float zD;

			public float xAngularD;

			public float yZAngularD;

			public static Data @default => new Data
			{
				xS = 1f,
				yS = 1f,
				zS = 1f,
				xAngularS = 1f,
				YZAngularS = 1f,
				xD = 1f,
				yD = 1f,
				zD = 1f,
				xAngularD = 1f,
				yZAngularD = 1f
			};

			public static Data TodoAValor(float valor)
			{
				return new Data
				{
					xS = valor,
					yS = valor,
					zS = valor,
					xAngularS = valor,
					YZAngularS = valor,
					xD = valor,
					yD = valor,
					zD = valor,
					xAngularD = valor,
					yZAngularD = valor
				};
			}

			public void Modificar(ref Data other)
			{
				xS *= other.xS;
				yS *= other.yS;
				zS *= other.zS;
				xAngularS *= other.xAngularS;
				YZAngularS *= other.YZAngularS;
				xD *= other.xD;
				yD *= other.yD;
				zD *= other.zD;
				xAngularD *= other.xAngularD;
				yZAngularD *= other.yZAngularD;
			}

			public void Adicionar(ref Data other)
			{
				xS += other.xS;
				yS += other.yS;
				zS += other.zS;
				xAngularS += other.xAngularS;
				YZAngularS += other.YZAngularS;
				xD += other.xD;
				yD += other.yD;
				zD += other.zD;
				xAngularD += other.xAngularD;
				yZAngularD += other.yZAngularD;
			}

			public void DividorPor(float dividendo)
			{
				xS /= dividendo;
				yS /= dividendo;
				zS /= dividendo;
				xAngularS /= dividendo;
				YZAngularS /= dividendo;
				xD /= dividendo;
				yD /= dividendo;
				zD /= dividendo;
				xAngularD /= dividendo;
				yZAngularD /= dividendo;
			}

			public void DividorPor(ref Data dividendo)
			{
				xS /= dividendo.xS;
				yS /= dividendo.yS;
				zS /= dividendo.zS;
				xAngularS /= dividendo.xAngularS;
				YZAngularS /= dividendo.YZAngularS;
				xD /= dividendo.xD;
				yD /= dividendo.yD;
				zD /= dividendo.zD;
				xAngularD /= dividendo.xAngularD;
				yZAngularD /= dividendo.yZAngularD;
			}

			public void Max(ref Data other)
			{
				xS = Mathf.Max(xS, other.xS);
				yS = Mathf.Max(yS, other.yS);
				zS = Mathf.Max(zS, other.zS);
				xAngularS = Mathf.Max(xAngularS, other.xAngularS);
				YZAngularS = Mathf.Max(YZAngularS, other.YZAngularS);
				xD = Mathf.Max(xD, other.xD);
				yD = Mathf.Max(yD, other.yD);
				zD = Mathf.Max(zD, other.zD);
				xAngularD = Mathf.Max(xAngularD, other.xAngularD);
				yZAngularD = Mathf.Max(yZAngularD, other.yZAngularD);
			}

			public void Min(ref Data other)
			{
				xS = Mathf.Min(xS, other.xS);
				yS = Mathf.Min(yS, other.yS);
				zS = Mathf.Min(zS, other.zS);
				xAngularS = Mathf.Min(xAngularS, other.xAngularS);
				YZAngularS = Mathf.Min(YZAngularS, other.YZAngularS);
				xD = Mathf.Min(xD, other.xD);
				yD = Mathf.Min(yD, other.yD);
				zD = Mathf.Min(zD, other.zD);
				xAngularD = Mathf.Min(xAngularD, other.xAngularD);
				yZAngularD = Mathf.Min(yZAngularD, other.yZAngularD);
			}

			public void MaxAbs(ref Data other)
			{
				if (Mathf.Abs(xS) < Mathf.Abs(other.xS))
				{
					xS = other.xS;
				}
				if (Mathf.Abs(yS) < Mathf.Abs(other.yS))
				{
					yS = other.yS;
				}
				if (Mathf.Abs(zS) < Mathf.Abs(other.zS))
				{
					zS = other.zS;
				}
				if (Mathf.Abs(xAngularS) < Mathf.Abs(other.xAngularS))
				{
					xAngularS = other.xAngularS;
				}
				if (Mathf.Abs(YZAngularS) < Mathf.Abs(other.YZAngularS))
				{
					YZAngularS = other.YZAngularS;
				}
				if (Mathf.Abs(xD) < Mathf.Abs(other.xD))
				{
					xD = other.xD;
				}
				if (Mathf.Abs(yD) < Mathf.Abs(other.yD))
				{
					yD = other.yD;
				}
				if (Mathf.Abs(zD) < Mathf.Abs(other.zD))
				{
					zD = other.zD;
				}
				if (Mathf.Abs(xAngularD) < Mathf.Abs(other.xAngularD))
				{
					xAngularD = other.xAngularD;
				}
				if (Mathf.Abs(yZAngularD) < Mathf.Abs(other.yZAngularD))
				{
					yZAngularD = other.yZAngularD;
				}
			}

			public bool IgualA(Data other)
			{
				if (Mathf.Approximately(xS, other.xS) && Mathf.Approximately(yS, other.yS) && Mathf.Approximately(zS, other.zS) && Mathf.Approximately(xAngularS, other.xAngularS) && Mathf.Approximately(YZAngularS, other.YZAngularS) && Mathf.Approximately(xD, other.xD) && Mathf.Approximately(yD, other.yD) && Mathf.Approximately(zD, other.zD) && Mathf.Approximately(xAngularD, other.xAngularD))
				{
					return Mathf.Approximately(yZAngularD, other.yZAngularD);
				}
				return false;
			}

			public bool IgualA(ModificadorDeDriversDeJoint otherOwner)
			{
				return IgualA(otherOwner.m_data);
			}
		}

		public class Both
		{
			public ModificadorDeDriversDeJoint owner { get; private set; }

			public float x
			{
				set
				{
					owner.m_data.xS = (owner.m_data.xD = value);
					owner.FixOwner();
				}
			}

			public float y
			{
				set
				{
					owner.m_data.yS = (owner.m_data.yD = value);
					owner.FixOwner();
				}
			}

			public float z
			{
				set
				{
					owner.m_data.zS = (owner.m_data.zD = value);
					owner.FixOwner();
				}
			}

			public float xAngular
			{
				set
				{
					owner.m_data.xAngularS = (owner.m_data.xAngularD = value);
					owner.FixOwner();
				}
			}

			public float YZAngular
			{
				set
				{
					owner.m_data.YZAngularS = (owner.m_data.yZAngularD = value);
					owner.FixOwner();
				}
			}

			public Both(ModificadorDeDriversDeJoint owner)
			{
				this.owner = owner;
			}
		}

		public class Damper
		{
			public ModificadorDeDriversDeJoint owner { get; private set; }

			public float x
			{
				get
				{
					return owner.m_data.xD;
				}
				set
				{
					owner.m_data.xD = value;
					owner.FixOwner();
				}
			}

			public float y
			{
				get
				{
					return owner.m_data.yD;
				}
				set
				{
					owner.m_data.yD = value;
					owner.FixOwner();
				}
			}

			public float z
			{
				get
				{
					return owner.m_data.zD;
				}
				set
				{
					owner.m_data.zD = value;
					owner.FixOwner();
				}
			}

			public float xAngular
			{
				get
				{
					return owner.m_data.xAngularD;
				}
				set
				{
					owner.m_data.xAngularD = value;
					owner.FixOwner();
				}
			}

			public float YZAngular
			{
				get
				{
					return owner.m_data.yZAngularD;
				}
				set
				{
					owner.m_data.yZAngularD = value;
					owner.FixOwner();
				}
			}

			public Damper(ModificadorDeDriversDeJoint owner)
			{
				this.owner = owner;
			}
		}

		public class Spring
		{
			public ModificadorDeDriversDeJoint owner { get; private set; }

			public float x
			{
				get
				{
					return owner.m_data.xS;
				}
				set
				{
					owner.m_data.xS = value;
					owner.FixOwner();
				}
			}

			public float y
			{
				get
				{
					return owner.m_data.yS;
				}
				set
				{
					owner.m_data.yS = value;
					owner.FixOwner();
				}
			}

			public float z
			{
				get
				{
					return owner.m_data.zS;
				}
				set
				{
					owner.m_data.zS = value;
					owner.FixOwner();
				}
			}

			public float xAngular
			{
				get
				{
					return owner.m_data.xAngularS;
				}
				set
				{
					owner.m_data.xAngularS = value;
					owner.FixOwner();
				}
			}

			public float YZAngular
			{
				get
				{
					return owner.m_data.YZAngularS;
				}
				set
				{
					owner.m_data.YZAngularS = value;
					owner.FixOwner();
				}
			}

			public Spring(ModificadorDeDriversDeJoint owner)
			{
				this.owner = owner;
			}
		}

		[ReadOnlyUI]
		[SerializeField]
		private int m_id;

		[SerializeField]
		private Data m_data = Data.@default;

		public int id => m_id;

		public IFixableSuavisableJointAdmin admin { get; private set; }

		public Both both { get; private set; }

		public Spring spring { get; private set; }

		public Damper damper { get; private set; }

		public Data valor
		{
			get
			{
				return m_data;
			}
			set
			{
				m_data = value;
			}
		}

		void IValuable<Data>.EditorOverrideKey(int overridingKey)
		{
			if (!Application.isEditor)
			{
				throw new NotSupportedException();
			}
			m_id = overridingKey;
		}

		public ModificadorDeDriversDeJoint(string id)
		{
			both = new Both(this);
			damper = new Damper(this);
			spring = new Spring(this);
			m_id = id.GetHashCode();
		}

		public ModificadorDeDriversDeJoint(int id)
		{
			both = new Both(this);
			damper = new Damper(this);
			spring = new Spring(this);
			m_id = id;
		}

		public ModificadorDeDriversDeJoint(IFixableSuavisableJointAdmin admin, int id)
		{
			if (admin == null)
			{
				throw new ArgumentNullException("admin", "admin null reference.");
			}
			this.admin = admin;
			both = new Both(this);
			damper = new Damper(this);
			spring = new Spring(this);
			m_id = id;
		}

		public void Override(ref Data other, bool silence = false)
		{
			m_data = other;
			if (!silence)
			{
				FixOwner();
			}
		}

		public void SetAllAngularTo(float value, bool silence = false)
		{
			m_data.xAngularS = (m_data.xAngularD = value);
			m_data.YZAngularS = (m_data.yZAngularD = value);
			if (!silence)
			{
				FixOwner();
			}
		}

		public void SetZTo(float value, bool silence = false)
		{
			m_data.zS = (m_data.zD = value);
			if (!silence)
			{
				FixOwner();
			}
		}

		public void SetAllTo(float value, bool silence = false)
		{
			m_data.xS = (m_data.xD = value);
			m_data.yS = (m_data.yD = value);
			m_data.zS = (m_data.zD = value);
			m_data.xAngularS = (m_data.xAngularD = value);
			m_data.YZAngularS = (m_data.yZAngularD = value);
			if (!silence)
			{
				FixOwner();
			}
		}

		public void SetAllTo(float springVal, float damperVal, bool silence = false)
		{
			m_data.xS = springVal;
			m_data.yS = springVal;
			m_data.zS = springVal;
			m_data.xAngularS = springVal;
			m_data.YZAngularS = springVal;
			m_data.xD = damperVal;
			m_data.yD = damperVal;
			m_data.zD = damperVal;
			m_data.xAngularD = damperVal;
			m_data.yZAngularD = damperVal;
			if (!silence)
			{
				FixOwner();
			}
		}

		public void SetAllToNotAngular(float springVal, float damperVal, bool silence = false)
		{
			m_data.xS = springVal;
			m_data.yS = springVal;
			m_data.zS = springVal;
			m_data.xD = damperVal;
			m_data.yD = damperVal;
			m_data.zD = damperVal;
			if (!silence)
			{
				FixOwner();
			}
		}

		private void FixOwner()
		{
			if (admin != null)
			{
				admin.FixSuavizacion();
			}
		}

		public void ForceFixOwner()
		{
			FixOwner();
		}
	}
}

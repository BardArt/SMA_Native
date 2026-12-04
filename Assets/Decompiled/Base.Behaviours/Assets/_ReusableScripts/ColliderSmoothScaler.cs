using UnityEngine;

namespace Assets._ReusableScripts
{
	public abstract class ColliderSmoothScaler : CustomUpdatedMonobehaviourBase
	{
		public bool flagToFrezee;

		public bool flagToDecrease;

		public float flagReduccionPorSegundoMod = 1f;

		public float flagMinScalePosible = 1f;

		public float flagMinScalePosibleMod = 1f;

		public float forcedMaxScalePosible = float.MaxValue;

		public bool invert;

		[Range(0f, 1f)]
		public float currentScale = 1f;

		[Range(0f, 10f)]
		public float reducionPorSegundo = 0.3f;

		[Range(0f, 10f)]
		public float aumentoPorSegundo = 2.4f;

		private float m_lastScale;

		protected float reducionPorFU => Time.fixedDeltaTime * reducionPorSegundo;

		protected float aumentoPorFU => Time.fixedDeltaTime * aumentoPorSegundo;

		public override int updateEvent1Index => 17;

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
		}

		public override void OnUpdateEvent1()
		{
			try
			{
				if (flagToFrezee)
				{
					return;
				}
				currentScale = Mathf.Clamp01(currentScale);
				if (currentScale != 1f || flagToDecrease)
				{
					float num;
					if (flagToDecrease)
					{
						currentScale -= reducionPorFU * flagReduccionPorSegundoMod * (float)((!invert) ? 1 : (-1));
						num = Mathf.Clamp01(flagMinScalePosible * flagMinScalePosibleMod);
					}
					else
					{
						currentScale += aumentoPorFU * (float)((!invert) ? 1 : (-1));
						num = 1f;
					}
					if (currentScale > 1f)
					{
						currentScale = 1f;
					}
					else if (currentScale < num)
					{
						currentScale = Mathf.MoveTowards(currentScale, num, Time.fixedDeltaTime);
					}
					CurrentScaleCalculed();
				}
			}
			finally
			{
				if (currentScale > forcedMaxScalePosible)
				{
					currentScale = Mathf.MoveTowards(currentScale, forcedMaxScalePosible, Time.fixedDeltaTime * 5f);
				}
				forcedMaxScalePosible = float.MaxValue;
				flagMinScalePosibleMod = 1f;
				flagReduccionPorSegundoMod = 1f;
				flagMinScalePosible = 1f;
				flagToFrezee = false;
				flagToDecrease = false;
				ActualizarScala(m_lastScale != currentScale);
				m_lastScale = currentScale;
				ResertFlags();
			}
		}

		protected abstract void CurrentScaleCalculed();

		protected abstract void ActualizarScala(bool scaleChanged);

		protected abstract void ResertFlags();
	}
}

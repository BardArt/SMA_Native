using Assets._ReusableScripts.Globales.Updater;

namespace Assets._ReusableScripts.Sonidos.Blends
{
	public class SonidoConstanteBlendingConFlag : SonidoBlending<ISonidoConstanteConFlag>, ISonidoConstanteBlendingConFlag, ISonidoConstanteConFlag, ISonido, ISonidoBlending
	{
		public bool continuarFlag;

		public override GlobalUpdater.UpdateType? updateEvent => GlobalUpdater.UpdateType.update3;

		public override bool soloUnSonido => false;

		bool ISonidoConstanteConFlag.continuarFlag
		{
			get
			{
				return continuarFlag;
			}
			set
			{
				continuarFlag = value;
			}
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			continuarFlag = false;
			base.OnDisableUnityEvent(quitting);
		}

		public override void Actualizar(float volMod = 1f, float pitchMod = 1f)
		{
			try
			{
				SetConfigToSlaves(volMod, pitchMod);
				if (continuarFlag)
				{
					SetWeightsToSlaves();
				}
			}
			finally
			{
				continuarFlag = false;
				ActualizarSlaves(force: false);
			}
		}

		protected override void OnSettedConfigToSlave(ISonidoConstanteConFlag slave)
		{
			base.OnSettedConfigToSlave(slave);
			slave.continuarFlag = continuarFlag;
		}

		protected override void OnSlaveWeightedZero(ISonidoConstanteConFlag slave)
		{
			base.OnSlaveWeightedZero(slave);
			slave.continuarFlag = false;
		}

		bool ISonido.enabled
		{
			get
			{
				return base.enabled;
			}

			set
			{
				base.enabled = value;
			}
		}

	}
}

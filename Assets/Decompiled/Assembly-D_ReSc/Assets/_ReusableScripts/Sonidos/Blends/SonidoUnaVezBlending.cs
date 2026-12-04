using Assets._ReusableScripts.Globales.Updater;

namespace Assets._ReusableScripts.Sonidos.Blends
{
	public class SonidoUnaVezBlending : SonidoBlending<ISonidoUnaVez>, ISonidoUnaVez, ISonido, ISonidoUnaVezBlending, ISonidoBlending
	{
		public bool playing;

		public bool soloUnSonidoALaVez = true;

		public override bool soloUnSonido => soloUnSonidoALaVez;

		public override GlobalUpdater.UpdateType? updateEvent => GlobalUpdater.UpdateType.update3;

		public bool sonando => playing;

		protected override void OnDisableUnityEvent(bool quitting)
		{
			playing = false;
			base.OnDisableUnityEvent(quitting);
		}

		public override void Actualizar(float volMod = 1f, float pitchMod = 1f)
		{
			try
			{
				SetConfigToSlaves(volMod, pitchMod);
				if (playing)
				{
					SetWeightsToSlaves();
				}
			}
			finally
			{
				ActualizarSlaves(force: false);
				playing = false;
				for (int i = 0; i < base.blends.Count; i++)
				{
					if (base.blends[i]?.sonando == true)
					{
						playing = true;
						break;
					}
				}
			}
		}

		protected override void OnSettedConfigToSlave(ISonidoUnaVez slave)
		{
			base.OnSettedConfigToSlave(slave);
			if (sonando)
			{
				slave.Play();
			}
		}

		protected override void OnSlaveWeightedZero(ISonidoUnaVez slave)
		{
			base.OnSlaveWeightedZero(slave);
			slave.Stop();
		}

		public void Stop()
		{
			playing = false;
		}

		public void StopImmediate()
		{
			Stop();
			for (int i = 0; i < base.blends.Count; i++)
			{
				base.blends[i]?.StopImmediate();
			}
		}

		public void Play()
		{
			playing = true;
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

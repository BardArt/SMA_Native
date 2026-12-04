namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk.Interacciones
{
	public abstract class InteraccionObjectCallBacksPauseOnHalfTime : InteraccionObjectCallBacks
	{
		public abstract void OnPause();

		public abstract void OnResume();

		protected override void SetCallBacks()
		{
			float num = CurrentInteractionObjectDuracion() * 0.5f;
			SetCallBack(OnPause, num).pause = true;
			SetCallBack(OnResume, num * 1.01f).pause = false;
		}
	}
}

namespace Assets.TValle.MeshCalcules.BeachGirl.Runtime.ColliderBaker
{
	public interface IColliderBakerUserListiner
	{
		void Scheduling(bool firstSchedulingForUser, out int meshID, out bool convex, out bool doBake);

		void Completed(bool didBake);
	}
}

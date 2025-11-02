using DAL.EF;

namespace DAL.Repos
{
    public class Repo
    {
        protected TravelContext db;

        public Repo()
        {
            db = new TravelContext();
        }
    }
}

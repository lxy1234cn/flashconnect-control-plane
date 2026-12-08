using FlashConnect.Entities;
using FlashConnect.IRepositories;

namespace FlashConnect.Repositories
{
    public class TopUpOrderRecordsRepository : RepositoryBase<TopUpOrderRecords>, ITopUpOrderRecordsRepository
    {
        public TopUpOrderRecordsRepository(Datacontext context) : base(context) { }
    }
}

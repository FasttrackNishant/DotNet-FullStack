using HangFireWebAPI.Models;

namespace HangFireWebAPI.Services
{
    public interface IServiceManagement
    {
        void SendEmail();
        void UpdateDatabase();
        void GenerateMerchadiseReport();
        void SyncData();
    }
}

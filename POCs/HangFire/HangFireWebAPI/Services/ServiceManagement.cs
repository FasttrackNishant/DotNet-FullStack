namespace HangFireWebAPI.Services
{
    public class ServiceManagement : IServiceManagement
    {
        public void SendEmail()
        {
            // Logic to send email
            Console.WriteLine("Sent email : Short running task" + DateTime.Now.ToString("yyyy-MM-dd-HH:mm:ss"));
        }
        public void UpdateDatabase()
        {
            // Logic to update database
            Console.WriteLine("Update Data : Long Running task " + DateTime.Now.ToString("yyyy-MM-dd-HH:mm:ss"));
        }
        public void GenerateMerchadiseReport()
        {
            // Logic to generate merchandise report
            Console.WriteLine("Generate Merchadise Long Running task " + DateTime.Now.ToString("yyyy-MM-dd-HH:mm:ss"));
        }

        public void SyncData()
        {
            Console.WriteLine("Sync Data : Short Running task " + DateTime.Now.ToString("yyyy-MM-dd-HH:mm:ss"));
        }
    }
}

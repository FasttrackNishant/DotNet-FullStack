using Azure.Storage.Blobs;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AzureBlobResponse
{
    class EmailJobStatus
    {
        public string JobId { get; set; }
        public int TotalEmails { get; set; }
        public int ProcessedCount { get; set; }
        public int SuccessCount { get; set; }
        public int FailedCount { get; set; }
        public string Status { get; set; } // "Queued", "Processing", "Completed", "Failed"
        public DateTime LastUpdated { get; set; }
        // You can add a list of failed emails with reasons if needed
        // public List<FailedEmail> FailedEmails { get; set; } = new List<FailedEmail>();
    }
    public class Program
    {
        private static readonly string _connectionString = ""
        private static readonly string _containerName = "cont-api-res";

        private static readonly string _blobName = "response.json";

        static async Task Main(string[] args)
        {
            var emailJobStatus = new EmailJobStatus
            {
                JobId = Guid.NewGuid().ToString(),
                TotalEmails = 100,
                ProcessedCount = 50,
                SuccessCount = 45,
                FailedCount = 5,
                Status = "Processing",
                LastUpdated = DateTime.UtcNow
            };

            BlobServiceClient blobServiceClient = new BlobServiceClient(_connectionString);
            
            BlobContainerClient containerClient = blobServiceClient.GetBlobContainerClient(_containerName);

            await containerClient.CreateIfNotExistsAsync();

            BlobClient blobClient = containerClient.GetBlobClient(_blobName);

            Console.WriteLine("Uploading email job status to Azure Blob Storage...");

            // save to blob
            await SaveStatusToBlob(blobClient, emailJobStatus);

            for (int i = 0; i < 10; i++)
            {
                await Task.Delay(1000);
                emailJobStatus.ProcessedCount += 100;
                emailJobStatus.SuccessCount += 95;
                emailJobStatus.FailedCount += 5;
                emailJobStatus.LastUpdated = DateTime.UtcNow;

                await SaveStatusToBlob(blobClient, emailJobStatus);


                Console.WriteLine($"Progress: {emailJobStatus.ProcessedCount}/{emailJobStatus.TotalEmails} " +
                                 $"(Success: {emailJobStatus.SuccessCount}, Failed: {emailJobStatus.FailedCount})");
            }

            await Task.Delay(10000);

            emailJobStatus.Status = "Completed";

            await SaveStatusToBlob(blobClient, emailJobStatus);

            Console.WriteLine("Final status saved to Azure Blob Storage.");

            var finalStatus = await GetStatusFromBlob(blobClient);

            Console.WriteLine($"Final Status: {finalStatus.Status}");
            Console.WriteLine($"Total Emails: {finalStatus.TotalEmails}");
            Console.WriteLine($"Processed Count: {finalStatus.ProcessedCount}");
            Console.WriteLine($"Success Count: {finalStatus.SuccessCount}");
            Console.WriteLine($"Failed Count: {finalStatus.FailedCount}");
            Console.WriteLine($"Last Updated: {finalStatus.LastUpdated}");
            Console.WriteLine("Press any key to exit...");

           _= await DeleteCreatedBlob(blobClient);


        }

        private static async Task SaveStatusToBlob(BlobClient blobClient, EmailJobStatus emailJobStatus)
        {
            string jsonStatus = JsonConvert.SerializeObject(emailJobStatus);
            using var upstream = new MemoryStream(Encoding.UTF8.GetBytes(jsonStatus));
            await blobClient.UploadAsync(upstream, true);

        }

        private async static Task<EmailJobStatus> GetStatusFromBlob(BlobClient blobClient)
        {
            var response = await blobClient.DownloadContentAsync();
            using var streamReader = new StreamReader(response.Value.Content.ToStream());
            var jsonStatus = await streamReader.ReadToEndAsync();
            return JsonConvert.DeserializeObject<EmailJobStatus>(jsonStatus);

        }

        private async static Task<Task> DeleteCreatedBlob(BlobClient blobClient)
        {
            await blobClient.DeleteIfExistsAsync();
            Console.WriteLine("Blob deleted successfully.");
            return Task.CompletedTask;
        }
    }
}

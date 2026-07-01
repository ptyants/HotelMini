//using Amazon;
//using Amazon.S3;
//using Amazon.S3.Transfer;

//namespace HotelMini.Services
//{
//    public class S3Service
//    {
//        private readonly AmazonS3Client _client;

//        public S3Service(IConfiguration configuration)
//        {
//            _client = new AmazonS3Client(
//                configuration["AWS:AccessKey"],
//                configuration["AWS:SecretKey"],
//                RegionEndpoint.APSoutheast1
//            );
//        }

//        public async Task<string> UploadFileAsync(
//            IFormFile file,
//            string bucket
//        )
//        {
//            string key =
//                Guid.NewGuid() + Path.GetExtension(file.FileName);

//            using var stream = file.OpenReadStream();

//            var request = new TransferUtilityUploadRequest
//            {
//                InputStream = stream,
//                Key = key,
//                BucketName = bucket,
//                ContentType = file.ContentType
//            };

//            var transfer =
//                new TransferUtility(_client);

//            await transfer.UploadAsync(request);

//            return $"https://{bucket}.s3.amazonaws.com/{key}";
//        }
//    }
//}
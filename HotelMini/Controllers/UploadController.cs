//using HotelMini.Services;

//using Microsoft.AspNetCore.Authorization;
//using Microsoft.AspNetCore.Mvc;

//namespace HotelMini.Controllers
//{
//    [ApiController]
//    [Authorize]
//    [Route("api/upload")]
//    public class UploadController : ControllerBase
//    {
//        private readonly S3Service _s3;
//        private readonly IConfiguration _configuration;

//        public UploadController(
//            IConfiguration configuration
//        )
//        {
//            _configuration = configuration;
//            _s3 = new S3Service(configuration);
//        }

//        [HttpPost("image")]
//        public async Task<IActionResult> Upload(IFormFile file)
//        {
//            string bucket =
//                _configuration["AWS:BucketName"];

//            string url =
//                await _s3.UploadFileAsync(
//                    file,
//                    bucket
//                );

//            return Ok(new { url });
//        }
//    }
//}
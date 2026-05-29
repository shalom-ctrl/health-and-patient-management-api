using healthcare_and_patient_management_api.Models;
using Microsoft.AspNetCore.Mvc;

namespace healthcare_and_patient_management_api.Controllers
{
    [ApiController]
    [Route("api/logistics")]
    public class LogisticsController : ControllerBase
    {
        private readonly DistanceHelper _helper = new();

        [HttpGet("nearest")]
        public IActionResult GetNearest(float userLat, float userLon)
        {
            var branches = new List<ClinicBranch>
            {
                new ClinicBranch
                {
                    BranchId = 1,
                    BranchName = "Central",
                    Location = new ClinicBranch.GeoLocation { Latitude = 10, Longitude = 10 }
                },
                new ClinicBranch
                {
                    BranchId = 2,
                    BranchName = "North",
                    Location = new ClinicBranch.GeoLocation { Latitude = 20, Longitude = 20 }
                },
                new ClinicBranch
                {
                    BranchId = 3,
                    BranchName = "South",
                    Location = new ClinicBranch.GeoLocation { Latitude = 5, Longitude = 5 }
                }
            };

            var nearest = branches
                .OrderBy(b => _helper.CalculateDistance(
                    userLat,
                    userLon,
                    b.Location.Latitude,
                    b.Location.Longitude))
                .First();

            return Ok(nearest);
        }
    }
}
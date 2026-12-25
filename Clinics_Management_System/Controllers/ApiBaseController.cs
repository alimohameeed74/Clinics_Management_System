using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace Clinics_Management_System.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public class ApiBaseController : ControllerBase
    {

             /*

            {
            "title" : "One or more validation errors occured" , 
            "status" : 400,
            "errors" :{
           "PatientId" : ["Patient is required"],
           "StartTime": [
           "Start time must be in the future",
           "Doctor is already booked at this time"
           ]
           }

            }

            */



        [NonAction]
        public ModelStateDictionary ToModelState(FluentValidation.Results.ValidationResult result)
        {
            var modelStateDictionary = new ModelStateDictionary();
            foreach (var error in result.Errors)
                modelStateDictionary.AddModelError(error.PropertyName, error.ErrorMessage);

            return modelStateDictionary;
        }
    }
}

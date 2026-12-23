namespace Clinics_Management_System.Exceptions
{
    public class ConflictException:AppException
    {
        public ConflictException(string message) : base(message, StatusCodes.Status409Conflict)
        {

        }
    }
}

namespace Clinics_Management_System.Exceptions
{
    public class NotFoundException:AppException
    {
        public NotFoundException(string message) : base(message, StatusCodes.Status404NotFound)
        {

        }
    }
}

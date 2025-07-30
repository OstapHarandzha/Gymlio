namespace GymlioAPI.Exceptions;

public class RegisterFailedException : Exception
{
    public RegisterFailedException(string error) 
        : base(error)
    {
        
    }
}
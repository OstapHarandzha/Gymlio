namespace Battleship.Exceptions;

public class SignInFailedException : Exception
{
    public SignInFailedException(string errorMessage) 
        : base(errorMessage)
    {
        
    }
}
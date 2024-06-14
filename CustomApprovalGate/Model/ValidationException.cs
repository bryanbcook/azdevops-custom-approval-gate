namespace DurableFunction1.Model
{
  public class ValidationException : Exception
  {
    public ValidationException(string? message) : base(message)
    {
    }
  }
}

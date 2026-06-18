namespace Polly.Specs.Scenarios;

public class ExecutionRejectedExceptionTests
{
    public void Ctor_Ok()
    {
        new CustomException().Message.ShouldBe("Exception of type 'Polly.Specs.Scenarios.ExecutionRejectedExceptionTests+CustomException' was thrown.");
        new CustomException("Dummy").Message.ShouldBe("Dummy");
    }

    private class CustomException : ExecutionRejectedException
    {
        public CustomException()
        {
        }

        public CustomException(string message)
            : base(message)
        {
        }
    }
}

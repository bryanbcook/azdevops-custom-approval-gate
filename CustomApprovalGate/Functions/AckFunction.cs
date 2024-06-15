using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Logging;

namespace CustomApprovalCheck.Functions
{
    public class AckFunction
    {
        private readonly ILogger<AckFunction> _logger;

        public AckFunction(ILogger<AckFunction> logger)
        {
            _logger = logger;
        }

        [Function("Ack")]
        public HttpResponseData Run([HttpTrigger(AuthorizationLevel.Function, "get", "post")] HttpRequestData req)
        {
            _logger.LogInformation("C# HTTP trigger function processed a request.");

            return req.CreateResponse(System.Net.HttpStatusCode.OK);
        }


    }
}

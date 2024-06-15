using Microsoft.AspNetCore.Http;
using Microsoft.Azure.Functions.Worker.Http;
using System.Net;

namespace CustomApprovalCheck.Extensions
{
  public static class HttpResponseExtensions
  {
    public static async Task<HttpResponseData> CreateErrorResponse(this HttpRequestData request, string message)
    {
      return await request.CreateResponse(HttpStatusCode.InternalServerError, message);
    }

    public static async Task<HttpResponseData> CreateBadRequestResponse(this HttpRequestData request, string message)
    {
      return await request.CreateResponse(HttpStatusCode.BadRequest, message);
    }

    public static async Task<HttpResponseData> CreateResponse(this HttpRequestData request, HttpStatusCode code, string responseMessage)
    {
      var response = request.CreateResponse(code);
      await response.WriteAsJsonAsync(new { message = responseMessage }).ConfigureAwait(false);
      return response;
    }

    
  }
}

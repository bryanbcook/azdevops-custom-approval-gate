using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace CustomApprovalGate.TestUtil
{
  public class HttpRequestDataMock
  {
    public HttpRequestData HttpRequestData { get; }

    public FunctionContext FunctionContext { get; }

    HttpHeadersCollection HttpHeaders { get; }

    public HttpRequestDataMock()
    {
      FunctionContext = Mock.Of<FunctionContext>(MockBehavior.Default);

      HttpRequestData = new Mock<HttpRequestData>(FunctionContext).Object;
      
      HttpHeaders = new HttpHeadersCollection(new Dictionary<string, string>());
      Mock.Get(HttpRequestData)
        .Setup(r => r.Headers).Returns(HttpHeaders);
    }

    public void SetupHeader(string key, string value)
    {
      HttpHeaders.Add(key, value);
    }

    public void SetupMethod(string method)
    {
      Mock.Get(HttpRequestData)
        .Setup(r => r.Method).Returns(method);
    }

    public void SetupUrl(Uri url)
    {
      Mock.Get(HttpRequestData)
        .Setup(r => r.Url).Returns(url);
    }

    public void SetupBody(string body)
    {
      var stream = new System.IO.MemoryStream(Encoding.UTF8.GetBytes(body));
      Mock.Get(HttpRequestData)
        .Setup(r => r.Body).Returns(stream);
    }

    public void SetupResponse(HttpStatusCode code, string? body)
    {
      var responseMock = new Mock<HttpResponseData>(FunctionContext);

      if (body != null)
      {
        responseMock.Setup(r => r.Body).Returns(new MemoryStream(Encoding.UTF8.GetBytes(body)));
      }
      responseMock.Setup(r => r.StatusCode).Returns(code);
      
      //Mock.Get(HttpRequestData)
      //  .Setup(r => r.CreateResponse(code)).Returns(responseMock.Object);

      Mock.Get(HttpRequestData)
        .Setup(r => r.CreateResponse()).Returns(responseMock.Object);
    }
    
  }
}

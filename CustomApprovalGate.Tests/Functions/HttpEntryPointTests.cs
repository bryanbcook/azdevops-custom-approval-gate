using Castle.Core.Logging;
using CustomApprovalCheck.Functions;
using CustomApprovalCheck.Services;
using CustomApprovalGate.TestUtil;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Logging;
using Moq;
using Shouldly;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace CustomApprovalGate.Functions
{
  public class HttpEntryPointTests
  {
    DemoCheck subject;
    ILogger<DemoCheck> logger;
    ITaskLoggerFactory taskLoggerFactory;
    ITaskReporterFactory taskReporterFactory;

    DurableClientMock clientMock;
    OrchestrationMock orchestrationMock;

    public HttpEntryPointTests()
    {
      logger = Mock.Of<ILogger<DemoCheck>>();
      taskLoggerFactory = Mock.Of<ITaskLoggerFactory>();
      taskReporterFactory = Mock.Of<ITaskReporterFactory>();

      subject = new DemoCheck(logger, taskLoggerFactory, taskReporterFactory);

      clientMock = new DurableClientMock();
      orchestrationMock = new OrchestrationMock();
    }

    [Fact]
    public async Task WhenTriggeringPipeline_WithoutValidHeaders_ShouldReturnErrorResponse()
    {
      // Arrange
      var reqMock = new HttpRequestDataMock();
      reqMock.SetupResponse(System.Net.HttpStatusCode.BadRequest, null);


      // act
      var response = await subject.StartCheck(reqMock.HttpRequestData, clientMock.DurableTaskClient);

      // assert
      response.StatusCode.ShouldBe(System.Net.HttpStatusCode.BadRequest);
    }
  }
}

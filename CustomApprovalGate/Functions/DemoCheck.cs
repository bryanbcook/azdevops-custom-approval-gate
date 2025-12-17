using CustomApprovalCheck.Model;
using CustomApprovalCheck.Services;
using CustomApprovalCheck.Extensions;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.DurableTask;
using Microsoft.DurableTask.Client;
using Microsoft.Extensions.Logging;
using Microsoft.TeamFoundation.DistributedTask.WebApi;

namespace CustomApprovalCheck.Functions
{
  public class DemoCheck
  {
    private readonly ILogger<DemoCheck> _logger;
    private readonly ITaskLoggerFactory _taskLoggerFactory;
    private readonly ITaskReporterFactory _taskReporterFactory;

    public DemoCheck(ILogger<DemoCheck> logger, ITaskLoggerFactory taskLoggerFactory, ITaskReporterFactory taskReporterFactory)
    {
      _logger = logger;
      _taskLoggerFactory = taskLoggerFactory;
      _taskReporterFactory = taskReporterFactory;
    }


    [Function("Check")]
    public async Task<HttpResponseData> StartCheck(
      [HttpTrigger(AuthorizationLevel.Function, "get", "post")] HttpRequestData req,
      [DurableClient] DurableTaskClient client)
    {
      _logger.LogInformation("Received HTTP Trigger");

      try
      {
        // read the task properties from the request headers
        // then schedule our long-running orchestration task
        TaskProperties taskProperties = GetTaskProperties(req.Headers);
        string instanceId = await client.ScheduleNewOrchestrationInstanceAsync("Check_Orchestrator", input: taskProperties);

        _logger.LogInformation($"Started orchestration with ID = '{instanceId}'.");

        // send a 200 status response back to the client to indicate that the
        // request was acknowleged. The response contains callback urls that can
        // optionally be used to monitor status using the Async Http pattern, however
        // Azure DevOps only processes the 200 response and ignores the callback urls.
        //return await client.CreateCheckStatusResponseAsync(req, instanceId).ConfigureAwait(false);
        return req.CreateResponse(System.Net.HttpStatusCode.OK);
      }
      catch (ValidationException vex)
      {
        // handle scenario where headers are malformed or missing
        string message = $"Bad request: {vex.Message}";
        _logger.LogError(vex, message);
        return await req.CreateBadRequestResponse(message).ConfigureAwait(false);
      }
      catch (Exception ex)
      {
        // send meaningful error message to the client
        string message = $"Error starting orchestration ({ex.GetType().Name}): {ex.Message}";
        _logger.LogError(ex, message);
        return await req.CreateErrorResponse(message).ConfigureAwait(false);
      }
    }

    //// Note: Orchestrated functions must be single-threaded and deterministic as the durable function
    //// framework will checkpoint and persist the orchestration across timers and host restarts.
    //// As a result, all awaited Tasks must be Activities on the orchestration context.
    [Function("Check_Orchestrator")]
    public async Task Run([OrchestrationTrigger] TaskOrchestrationContext orchestrationContext)
    {
      _logger.LogInformation($"Starting orchestration method. (Replay={orchestrationContext.IsReplaying})");
      TaskProperties taskProperties = orchestrationContext.GetInput<TaskProperties>()!;

      try
      {
        // Report that the task has started
        await orchestrationContext.CallActivityAsync(nameof(ReportTaskStarted), input: taskProperties);

        // Loop until the Change is Approved or the Task Timeout is reached
        while (orchestrationContext.CurrentUtcDateTime < taskProperties.TaskTimeout)
        {
          // check approval state
          if (await orchestrationContext.CallActivityAsync<bool>(nameof(IsChangeApproved), input: taskProperties))
          {
            // report success
            await orchestrationContext.CallActivityAsync(nameof(ReportTaskCompleted), input: taskProperties);
            return; // exit
          }
          else
          {
            // wait for next check
            var nextCheck = orchestrationContext.CurrentUtcDateTime.AddMinutes(1);
            await orchestrationContext.CreateTimer(nextCheck, CancellationToken.None);
          }
        }

        // assume if not approved before timeout, then it is rejected
        await orchestrationContext.CallActivityAsync(nameof(ReportTaskFailed), input: taskProperties);
      }
      catch (Exception ex)
      {
        _logger.LogError(ex, "Error occurred during custom check");
        await orchestrationContext.CallActivityAsync(nameof(ReportTaskFailed), input: taskProperties);
        throw;
      }
    }

    //// Note: Orchestrated functions must be single-threaded and deterministic as the durable function
    //// framework will checkpoint and persist the orchestration across timers and host restarts.
    //// As a result, all awaited Tasks must be Activities on the orchestration context.
    //[Function("Check_Orchestrator")]
    //public async Task Run([OrchestrationTrigger] TaskOrchestrationContext orchestrationContext)
    //{
    //  TaskProperties taskProperties = orchestrationContext.GetInput<TaskProperties>()!;

    //  try
    //  {
    //    await orchestrationContext.CallActivityAsync(nameof(ReportTaskStarted), input: taskProperties);
    //    await orchestrationContext.CallActivityAsync(nameof(ReportTaskCompleted), input: taskProperties);
    //  }
    //  catch (Exception ex)
    //  {
    //    _logger.LogError(ex, "Error occurred during custom check");
    //    await orchestrationContext.CallActivityAsync(nameof(ReportTaskFailed), input: taskProperties);
    //    throw;
    //  }
    //}

    // original method: works, but violates the single-threaded rule
    //[Function("Check_Orchestrator")]
    //public async Task Run2([OrchestrationTrigger] TaskOrchestrationContext context)
    //{
    //  TaskProperties taskProperties = context.GetInput<TaskProperties>()!;

    //  // setup azure devops logging + task reporting
    //  ITaskLogger taskLogger = _taskLoggerFactory.CreateTaskLogger(taskProperties);
    //  ITaskReporter taskReporter = _taskReporterFactory.CreateTaskReporter(taskProperties);

    //  TaskResult result = TaskResult.Failed;

    //  try
    //  {
    //    await taskLogger.CreateTaskTimelineRecordIfRequired();
    //    await taskReporter.ReportTaskStarted();

    //    result = TaskResult.Succeeded;
    //    await taskReporter.ReportTaskCompleted(result);
    //  }
    //  catch (Exception ex)
    //  {
    //    result = TaskResult.Failed;
    //    _logger.LogError(ex, "Error occurred during custom check");
    //    await taskReporter.ReportTaskCompleted(result);
    //    throw;
    //  }
    //  finally
    //  {
    //    await taskLogger.Log($"Custom check completed ({result})");
    //  }
    //}


    [Function(nameof(ReportTaskStarted))]
    public async Task ReportTaskStarted([ActivityTrigger] TaskProperties properties)
    {
      _logger.LogInformation("Reporting task started event");

      var taskLogger = _taskLoggerFactory.CreateTaskLogger(properties);
      var taskReporter = _taskReporterFactory.CreateTaskReporter(properties);

      await taskLogger.CreateTaskTimelineRecordIfRequired();
      await taskLogger.LogImmediately("Starting custom check...");
      await taskReporter.ReportTaskStarted();
    }

    [Function(nameof(ReportTaskCompleted))]
    public async Task ReportTaskCompleted([ActivityTrigger] TaskProperties properties)
    {
      _logger.LogInformation("Reporting task completed successfully event");
      await ReportTaskResult(properties, TaskResult.Succeeded);
    }

    [Function(nameof(ReportTaskFailed))]
    public async Task ReportTaskFailed([ActivityTrigger] TaskProperties properties)
    {
      _logger.LogInformation("Reporting task failed event.");
      await ReportTaskResult(properties, TaskResult.Failed);
    }

    private async Task ReportTaskResult(TaskProperties properties, TaskResult result)
    {
      var taskLogger = _taskLoggerFactory.CreateTaskLogger(properties);
      var taskReporter = _taskReporterFactory.CreateTaskReporter(properties);

      _logger.LogInformation($"Reporting task completed event ({result})");
      await taskLogger.CreateTaskTimelineRecordIfRequired();
      await taskLogger.LogImmediately($"Custom check completed ({result})");
      await taskReporter.ReportTaskCompleted(result);
    }

    [Function(nameof(IsChangeApproved))]
    public async Task<bool> IsChangeApproved([ActivityTrigger] TaskProperties properties)
    {
      _logger.LogInformation("Checking if change is approved...");

      var taskLogger = _taskLoggerFactory.CreateTaskLogger(properties);

      // TODO: Query external system to fetch the Change Ticket
      // TODO: Evaluate basic business rules based on workflow state, change ticket type, realm and time.
      bool result = true;

      await taskLogger.LogImmediately(string.Format("Change ticket is {0}", result ? "approved" : "not yet approved"));
      return result;
    }

    private static TaskProperties GetTaskProperties(HttpHeadersCollection requestHeaders)
    {
      IDictionary<string, string> taskProperties = new Dictionary<string, string>();

      foreach (var requestHeader in requestHeaders)
      {
        taskProperties.Add(requestHeader.Key, requestHeader.Value.First());
      }

      return new TaskProperties(taskProperties);
    }
  }
}

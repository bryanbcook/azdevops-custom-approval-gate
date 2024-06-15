using CustomApprovalCheck.Model;
using Microsoft.TeamFoundation.DistributedTask.WebApi;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace CustomApprovalCheck.Services
{
  internal class TaskReporter : ITaskReporter
  {
    private readonly TaskHttpClient taskClient;
    private readonly TaskProperties properties;

    public TaskReporter(TaskHttpClient taskClient, TaskProperties properties)
    {
      this.taskClient = taskClient;
      this.properties = properties;
    }

    public async Task ReportTaskStarted()
    {
      var startedEvent = new TaskStartedEvent(properties.JobId, properties.TaskInstanceId);
      await taskClient.RaisePlanEventAsync(properties.ProjectId, properties.HubName, properties.PlanId, startedEvent).ConfigureAwait(false);
    }

    public async Task ReportTaskProgress()
    {
      var records = await taskClient.GetRecordsAsync(properties.ProjectId, properties.HubName, properties.PlanId, properties.TimelineId, userState: null).ConfigureAwait(false);
      var taskRecord = records.FirstOrDefault(r => r.Id == properties.TaskInstanceId);
      if (taskRecord != null)
      {
        taskRecord.State = TimelineRecordState.InProgress;

        await taskClient.UpdateTimelineRecordsAsync(properties.ProjectId, properties.HubName, properties.PlanId, properties.TimelineId, new List<TimelineRecord> { taskRecord }).ConfigureAwait(false);
      }
      else
      {
        throw new Exception("Could not update task progress because task record was not found.");
      }
    }

    public async Task ReportTaskCompleted(TaskResult result)
    {
      var completedEvent = new TaskCompletedEvent(properties.JobId, properties.TaskInstanceId, result);
      await taskClient.RaisePlanEventAsync(properties.ProjectId, properties.HubName, properties.PlanId, completedEvent).ConfigureAwait(false);
    }
  }

}

using CustomApprovalCheck.Model;
using Microsoft.TeamFoundation.DistributedTask.WebApi;

namespace CustomApprovalCheck.Extensions
{
  internal static class TaskClientExtensions
  {
    public static async Task<TaskLog> CreateLogAsync(
          this TaskHttpClient taskClient,
          TaskLog log, 
          TaskProperties properties)
    {
      return await taskClient.CreateLogAsync(
        properties.ProjectId, 
        properties.HubName, 
        properties.PlanId, 
        log).ConfigureAwait(false);
    }

    public static async Task<TaskLog> AppendLogContentAsync(
      this TaskHttpClient taskClient,
      int logId, 
      Stream uploadStream,
      TaskProperties properties)
    {
      return await taskClient.AppendLogContentAsync(
        properties.ProjectId, 
        properties.HubName,
        properties.PlanId, 
        logId, 
        uploadStream).ConfigureAwait(false);
    }

    public static async Task UpdateTimelineRecordsAsync(
           this TaskHttpClient taskClient,
                TimelineRecord timelineRecord,
                TaskProperties properties)
    {
      await taskClient.UpdateTimelineRecordsAsync(
              properties.ProjectId,
              properties.HubName,
              properties.PlanId,
              properties.TimelineId,
              new List<TimelineRecord> { timelineRecord },
              default(CancellationToken)).ConfigureAwait(false);
    }
  }
}

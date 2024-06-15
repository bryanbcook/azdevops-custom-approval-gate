using CustomApprovalCheck.Model;
using Microsoft.TeamFoundation.DistributedTask.WebApi;
using Microsoft.VisualStudio.Services.Common;
using Microsoft.VisualStudio.Services.WebApi;

namespace CustomApprovalCheck.Services
{
  internal class TaskReporterFactory : ITaskReporterFactory
  {
    public ITaskReporter CreateTaskReporter(TaskProperties properties)
    {
      // use properties to obtain project url, access token, etc
      // create azure devops TaskClient
      // return an initialized TaskReporter that can report progress to the timeline
      var connection = new VssConnection(properties.PlanUri, new VssBasicCredential(string.Empty, properties.AuthToken));
      var taskClient = connection.GetClient<TaskHttpClient>();

      return new TaskReporter(taskClient, properties);
    }
  }
}

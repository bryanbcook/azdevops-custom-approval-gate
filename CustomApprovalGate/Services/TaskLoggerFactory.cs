using CustomApprovalCheck.Model;
using Microsoft.TeamFoundation.DistributedTask.WebApi;
using Microsoft.VisualStudio.Services.Common;
using Microsoft.VisualStudio.Services.WebApi;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CustomApprovalCheck.Services
{
  internal class TaskLoggerFactory : ITaskLoggerFactory
  {
    public ITaskLogger CreateTaskLogger(TaskProperties properties)
    {
      // use properties to obtain project url, access token, etc
      // create azure devops TaskClient
      // return an initialized TaskLogger that can log messages to the timeline
      var connection = new VssConnection(properties.PlanUri, new VssBasicCredential(string.Empty, properties.AuthToken));
      var taskClient = connection.GetClient<TaskHttpClient>();

      return new TaskLogger(taskClient, properties);
    }
  }
}

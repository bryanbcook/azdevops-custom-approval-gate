using Microsoft.TeamFoundation.DistributedTask.WebApi;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DurableFunction1.Services
{
  public interface ITaskReporter
  {
    Task ReportTaskStarted();
    Task ReportTaskProgress();
    Task ReportTaskCompleted(TaskResult result);
  }
}

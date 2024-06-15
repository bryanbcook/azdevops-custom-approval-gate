using CustomApprovalCheck.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CustomApprovalCheck.Services
{
  public interface ITaskReporterFactory
  {
    ITaskReporter CreateTaskReporter(TaskProperties properties);
  }
}

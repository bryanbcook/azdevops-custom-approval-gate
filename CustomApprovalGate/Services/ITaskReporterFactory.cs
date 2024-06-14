using DurableFunction1.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DurableFunction1.Services
{
  public interface ITaskReporterFactory
  {
    ITaskReporter CreateTaskReporter(TaskProperties properties);
  }
}

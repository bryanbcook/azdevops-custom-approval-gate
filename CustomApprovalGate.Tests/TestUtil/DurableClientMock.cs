using Microsoft.DurableTask;
using Microsoft.DurableTask.Client;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CustomApprovalGate.TestUtil
{
  public class DurableClientMock
  {
    public DurableTaskClient DurableTaskClient { get; }

    public DurableClientMock()
    {
      DurableTaskClient = new Mock<DurableTaskClient>("dummy").Object;
    }

    internal void VerifyOrchestrationWasScheduled()
    {
      var taskName = new TaskName("Check_Orchestrator");
      Mock.Get(DurableTaskClient)
        .Verify(c => 
          c.ScheduleNewOrchestrationInstanceAsync(taskName, It.IsAny<object>(), It.IsAny<StartOrchestrationOptions>(), It.IsAny<CancellationToken>())
          );
    }
  }
}

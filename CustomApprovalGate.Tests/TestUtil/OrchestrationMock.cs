using Microsoft.DurableTask;
using Moq;

namespace CustomApprovalGate.TestUtil
{
  internal class OrchestrationMock
  {
    public TaskOrchestrationContext TaskOrchestrationContext { get; }

    public OrchestrationMock()
    {
      TaskOrchestrationContext = Mock.Of<TaskOrchestrationContext>();
    }

    public void SetupInput<T>(T input)
    {
      Mock.Get(TaskOrchestrationContext)
        .Setup(c => c.GetInput<T>())
        .Returns(input);
    }
  }
}

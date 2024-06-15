using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CustomApprovalCheck.Services
{
  public interface ITaskLogger
  {
    Task CreateTaskTimelineRecordIfRequired();

    Task Log(string message);

    Task LogImmediately(string message);

    Task End();
  }
}

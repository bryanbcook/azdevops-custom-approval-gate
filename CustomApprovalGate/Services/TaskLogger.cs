using CustomApprovalCheck.Extensions;
using CustomApprovalCheck.Model;
using Microsoft.TeamFoundation.DistributedTask.WebApi;
using System.Text;

namespace CustomApprovalCheck.Services
{
  internal class TaskLogger : ITaskLogger
  {
    private readonly TaskProperties properties;
    private readonly TaskHttpClient taskClient;
    private readonly string pagesFolder;
    private readonly string pageId;

    private int byteCount;
    private int pageCount;
    private string dataFileName;
    private FileStream? pageData;
    private StreamWriter? pageWriter;

    private const int PageSize = 8 * 1024 * 1024; // 8 MB

    public TaskLogger(TaskHttpClient taskClient, TaskProperties properties)
    {
      this.taskClient = taskClient;
      this.properties = properties;

      pageId = Guid.NewGuid().ToString();
      pagesFolder = Path.Combine(Path.GetTempPath(), "pages");
      Directory.CreateDirectory(pagesFolder);
      dataFileName = "default";
    }

    public async Task CreateTaskTimelineRecordIfRequired()
    {
      if (properties.TaskInstanceId.Equals(Guid.Empty))
      {
        properties.TaskInstanceId = Guid.NewGuid();
      }

      var timelineRecord = new TimelineRecord
      {
        Id = properties.TaskInstanceId,
        RecordType = "Task",
        StartTime = DateTime.UtcNow,
        ParentId = properties.JobId
      };

      if (!string.IsNullOrEmpty(properties.TaskInstanceName))
      {
        timelineRecord.Name = properties.TaskInstanceName;
      }

      // upsert
      await taskClient.UpdateTimelineRecordsAsync(timelineRecord, properties).ConfigureAwait(false);
    }

    public async Task Log(string message)
    {
      if (!string.IsNullOrEmpty(message) && message.Length > 1024)
      {
        Console.WriteLine("Web console line is more than 1024 chars, truncate to first 1024 chars");
        message = $"{message.Substring(0, 1024)}...";
      }

      var line = $"{DateTime.UtcNow:O} {message}";
      await LogPage(line).ConfigureAwait(false);
    }

    public async Task LogImmediately(string message)
    {
      await Log(message);
      await End();
    }

    public async Task End()
    {
      await EndPage().ConfigureAwait(false);
    }

    // Write a metadata file with id etc, point to pages on disk.
    // Each page is a guid_#.  As a page rolls over, it events it's done
    // and the consumer queues it for upload
    // Ensure this is lazy.  Create a page on first write
    private async Task LogPage(string message)
    {
      // lazy creation on write
      if (pageWriter == null)
      {
        pageWriter = await NewPage().ConfigureAwait(false);
      }

      pageWriter.WriteLine(message);
      byteCount += Encoding.UTF8.GetByteCount(message);
      if (byteCount >= PageSize)
      {
        await NewPage().ConfigureAwait(false);
      }
    }

    private async Task<StreamWriter> NewPage()
    {
      await EndPage().ConfigureAwait(false);
      byteCount = 0;
      dataFileName = Path.Combine(pagesFolder, $"{pageId}_{++pageCount}.log");
      pageData = new FileStream(dataFileName, FileMode.CreateNew);
      pageWriter = new StreamWriter(pageData, Encoding.UTF8);

      return pageWriter;
    }

    private async Task EndPage()
    {
      if (pageWriter != null && pageData != null)
      {
        pageWriter.Flush();
        pageData.Flush();
        pageWriter.Dispose();
        pageWriter = null;
        pageData = null;
        var log = new TaskLog(string.Format(@"logs\{0:D}", properties.TaskInstanceId));
        var taskLog = await taskClient.CreateLogAsync(log, properties).ConfigureAwait(false);

        // Upload the contents
        using (var fs = File.Open(dataFileName, FileMode.Open, FileAccess.Read, FileShare.Read))
        {
          await taskClient.AppendLogContentAsync(taskLog.Id, fs, properties).ConfigureAwait(false);
        }

        // Create a new record and only set the Log field
        var attachmentUpdataRecord = new TimelineRecord { Id = properties.TaskInstanceId, Log = taskLog };
        await taskClient.UpdateTimelineRecordsAsync(attachmentUpdataRecord, properties).ConfigureAwait(false);
      }
    }
  }
}

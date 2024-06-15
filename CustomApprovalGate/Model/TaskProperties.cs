using Microsoft.Azure.Functions.Worker.Http;
using System.Text.Json.Serialization;

namespace CustomApprovalCheck.Model
{
  public class TaskProperties
  {
    public Uri PlanUri { get; set; }
    public Guid ProjectId { get; set; }
    public string HubName { get; set; }
    public Guid PlanId { get; set; }
    public Guid JobId { get; set; }
    public Guid TimelineId { get; set; }
    public Guid TaskInstanceId { get; set; }
    public string TaskInstanceName { get; set; }
    public string AuthToken { get; set; }
    public string BuildId { get; set; }

    public string ChgNumber { get; set; }
    public string RealmName { get; set; }
    public DateTime TaskTimeout { get; set; }

    public IDictionary<string, string> MessageProperties { get; }

    [JsonConstructor]
    public TaskProperties(Uri planUri, Guid projectId, string hubName, Guid planId, Guid jobId, Guid timelineId, Guid taskInstanceId, string taskInstanceName, string authToken, string buildId, string chgNumber, string realmName, DateTime taskTimeout)
    {
      PlanUri = planUri;
      ProjectId = projectId;
      HubName = hubName;
      PlanId = planId;
      JobId = jobId;
      TimelineId = timelineId;
      TaskInstanceId = taskInstanceId;
      TaskInstanceName = taskInstanceName;
      AuthToken = authToken;
      BuildId = buildId;
      ChgNumber = chgNumber;
      RealmName = realmName;
      TaskTimeout = taskTimeout;

      MessageProperties = new Dictionary<string, string>();
    }

    public TaskProperties(IDictionary<string,string> messageProperties)
    {
      MessageProperties = messageProperties;

      PlanUri = ParseUriProperty(PlanUrlKey);
      ProjectId = ParseGuid(ProjectIdKey, true);
      HubName = ParseMessageProperty(HubNameKey) ?? "Release";
      PlanId = ParseGuid(PlanIdKey, true);
      JobId = ParseGuid(JobIdKey, true);      
      TimelineId = ParseGuid(TimelineIdKey, true);
      TaskInstanceId = MessageProperties.ContainsKey(TaskInstanceIdKey) ? ParseGuid(TaskInstanceIdKey, true) : Guid.NewGuid();
      TaskInstanceName = ParseMessageProperty(TaskInstanceNameKey);
      AuthToken = ParseMessageProperty(AuthTokenKey, true);
      BuildId = ParseMessageProperty(BuildIdKey);
      TaskTimeout = DateTime.UtcNow.AddMinutes(int.Parse(ParseMessageProperty(TaskTimeoutKey) ?? TimeoutInMinutesDefault));

      ChgNumber = ParseMessageProperty(ChgNumberKey);
      RealmName = ParseMessageProperty(RealmNameKey) ?? "Production";
    }

    protected Guid ParseGuid(string propertyName, bool required = false)
    {
      if (MessageProperties.ContainsKey(propertyName))
      {
        if (MessageProperties.TryGetValue(propertyName, out var messagePropertyValue))
        {
          if (!Guid.TryParse(messagePropertyValue, out var guidValue))
          {
            throw new ValidationException($"Invalid Guid value for {propertyName}");
          }

          MessageProperties.Remove(propertyName);

          return guidValue;
        }
      }
      else if (required)
      {
        throw new ValidationException($"Missing required property {propertyName}");
      }

      return Guid.Empty;
    }

    protected string ParseMessageProperty(string propertyName, bool required = false)
    {
      if (MessageProperties.TryGetValue(propertyName, out var messagePropertyValue))
      {
        MessageProperties.Remove(propertyName);
      }
      if (required && messagePropertyValue == null)
      {
        throw new ValidationException($"Missing required property {propertyName}");
      }

#pragma warning disable CS8603 // Possible null reference return.
      return messagePropertyValue;
#pragma warning restore CS8603 // Possible null reference return.
    }

    protected Uri ParseUriProperty(string propertyName)
    {
      // required property will handle missing argument
      string? propertyValue = ParseMessageProperty(propertyName, true);
      if (propertyValue != null)
      {
        if (!Uri.TryCreate(propertyValue, UriKind.Absolute, out var uriValue))
        {
          throw new ArgumentException($"Invalid Uri value for {propertyName}");
        }

        return uriValue;
      }

      throw new ArgumentException($"Missing required property {propertyName}");
    }

    private const string PlanUrlKey = "PlanUrl";
    private const string ProjectIdKey = "ProjectId";
    private const string HubNameKey = "HubName";
    private const string PlanIdKey = "PlanId";
    private const string JobIdKey = "JobId";
    private const string TimelineIdKey = "TimelineId";
    private const string TaskInstanceIdKey = "TaskInstanceId";
    private const string AuthTokenKey = "AuthToken";
    private const string TaskInstanceNameKey = "TaskInstanceName";
    private const string TaskTimeoutKey = "TaskTimeout";
    private const string BuildIdKey = "BuildId";

    private const string ChgNumberKey = "ChgNumber";
    private const string RealmNameKey = "RealmName";

    private const string TimeoutInMinutesDefault = "2";
  }
}

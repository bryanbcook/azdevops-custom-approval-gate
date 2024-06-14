using DurableFunction1.Model;
using Shouldly;
using System.Text.Json;

namespace TestProject1.Model
{
  public class TaskPropertiesTests
  {
    [Fact]
    public void WhenSerializing_WithDefaultValues_ShouldHydrateAllValues()
    {
      // arrange
      var dictionary = CreateDefaultRequestHeaders();
      var subject = new TaskProperties(dictionary);

      // act
      var json = JsonSerializer.Serialize(subject);
      var result = JsonSerializer.Deserialize<TaskProperties>(json)!;

      // assert
      result.ShouldNotBeNull();
      result.PlanUri.ShouldNotBeNull();
      result.PlanUri.ShouldBe(new Uri("https://dev.azure.com/ava-bcook/"));
      result.AuthToken.ShouldNotBeNull();
      result.ProjectId.ShouldNotBe(Guid.Empty);
      result.PlanId.ShouldNotBe(Guid.Empty);
      result.JobId.ShouldNotBe(Guid.Empty);
      result.TimelineId.ShouldNotBe(Guid.Empty);
      result.TaskInstanceId.ShouldNotBe(Guid.Empty);
    }

    [Theory(DisplayName = "WhenSerializing_AndPropertyIsRemoved_ShouldThrowValidationException")]
    [InlineData("PlanUrl")]
    [InlineData("AuthToken")]
    [InlineData("PlanId")]
    [InlineData("JobId")]
    [InlineData("TimelineId")]
    public void WhenSerializing_AndAuthTokenIsNotProvided_ShouldThrowValidationException(string propertyName)
    {
      // arrange
      var dictionary = CreateDefaultRequestHeaders();
      dictionary.Remove(propertyName);
      
      // act / assert
      Should.Throw<ValidationException>(() =>  new TaskProperties(dictionary));
    }

    [Fact]
    public void WhenSerializing_AndTaskTimeoutIsNotProvided_ShouldAutomaticallyCreateDefaultTimeout()
    {
      // arrange
      var dictionary = CreateDefaultRequestHeaders();
      var subject = new TaskProperties(dictionary);

      // act
      var json = JsonSerializer.Serialize(subject);
      var result = JsonSerializer.Deserialize<TaskProperties>(json)!;

      result.TaskTimeout.ShouldNotBe(DateTime.MinValue);
    }

    private Dictionary<string,string> CreateDefaultRequestHeaders()
    {
      return new Dictionary<string, string>
      {
        { "PlanUrl", "https://dev.azure.com/ava-bcook/" }, // key PlanUrl in headers, but PlanUri in code
        { "AuthToken", "authToken" },
        { "ProjectId", "FB620652-FF31-40B5-9090-E44DA97821EA" },
        { "HubName", "checks" },
        { "PlanId", "FB620652-FF31-40B5-9090-000000000000" },
        { "JobId", "6EF84FEC-E1BF-4807-AAC8-C02542E361F3" },
        { "TimelineId", "B97D1FD2-1597-4A07-9B3F-1BF38B5D4D14" },
        { "TaskInstanceId", "B97D1FD2-1597-4A07-9B3F-1BF38B5D4D14" },
        //{ "TaskInstanceName", null },
        //{ "BuildId", null },
        //{ "ChgNumber", "1" },
        //{ "RealmName", "Production" },
        

      };
    }
  }
}
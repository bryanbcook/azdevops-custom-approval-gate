# Azure Pipeline Custom Approval Gate

This Azure Function App is an example of how to create a custom approval gate for Azure DevOps Pipelines.

## Setup

### Azure Deployment

This project does not currently include any Infrastructure as Code (IaC) templates. You can deploy this project manually by following the steps below:

1. Create an App Service Plan, Storage Account and Function App in Azure. You may also want to configure Log Analytics Workspace and Application Insights for monitoring and logging.
1. Setup a publishing profile in Visual Studio to publish to the existing Function App.

Post deployment, navigate to the App Keys in the Function App and create a new master key. This key will be used in the Azure DevOps Pipeline.

## Azure DevOps Configuration

To configure a Azure Pipeline Environment to leverage our custom approval gate:

1. Create a new Azure Pipeline Environment.
1. In the Checks and Approvals, add a new "Function App" approval.
1. Configure the Function App URL and the key created in the section above.
1. The Headers section is automatically prepopulated, however you may want to add additional headers:

     ```json
		 {
        "Content-Type":"application/json", 
        "PlanUrl": "$(system.CollectionUri)", 
        "ProjectId": "$(system.TeamProjectId)", 
        "HubName": "$(system.HostType)", 
        "PlanId": "$(system.PlanId)", 
        "JobId": "$(system.JobId)", 
        "TimelineId": "$(system.TimelineId)", 
        "TaskInstanceId": "$(system.TaskInstanceId)", 
        "AuthToken": "$(system.AccessToken)",

        "ChgNumber": "$(chgNumber)",
        "Realm": "Production",
        "TaskTimeout": "14400"
     }
		 ```

     The additional headers ChgNumber, Realm and TaskTimeout are custom values that can be passed into this sample.

  1. Save the approval and run the pipeline.


An example pipeline that uses a pipeline environment:

```yaml
trigger:
- none

parameters:
- name: chgNumber
  displayName: Change Ticket Number
  type: string
  default: none

variables:
- name: chgNumber
	value: ${{ parameters.chgNumber }}

stages:

- stage: build
  jobs:
  - job: build
		steps:
		- checkout: none

- stage: production
  jobs:
  - deployment: deploy_prod
    environment: 'Production'
    strategy:
      runOnce:
        deploy:
          steps:
          - script: echo "Deploying to Production"
```

## Debugging

To debug the function app, the best approach is to create a temporary Azure Pipeline Environment and pipeline for testing. 

### Debugging in Azure

There are several tools to assist with debugging in Azure:

- **Log Stream**: To review the logs in Azure, navigate to the Function App and select the "Log Stream" option. This will display the logs in real-time.  The FileStream may provide additional details that aren't shown in the Application Insights view.
- -**Orchestration / Invocations**: Navigate to the Overview section of the Function App and select the "Check_Orchestration" function. This will display the orchestration history and individual function invocations.
- -**Storage Explorer**: The `deploymentcheckHistory` table in the Storage Account will list all the step by step invocations in the orchestration. The framework uses an event-sourcing approach to built up state over-time, you can see which methods were executed and their results in this table.

### Local Debugging

To troubleshoot the Function App locally:

1. Change the Function App Custom Check to use the `/ack` endpoint. 
1. Trigger the pipeline that contains the custom approval gate. The `/ack` endpoint will return a 200 OK, but will not actually approve the gate.
1. Using the Storage Explorer, navigate to either the `deploymentcheckHistory` table or the `deploymentcheckInstances` table. These tables contain a "Input" column that contains the JSON payload that was sent to the Function App.
1. Copy the JSON payload and save it to a file.
1. Set your breakpoints and run the Function App locally.
1. Run the following powershell command to read the headers and execute the check:

   ```powershell
   $json = Get-Content -Raw -Path .\payload.json | ConvertFrom-Json
   $headers = @{}
   $json.PSObject.Properties | ForEach-Object { $headers[$_.Name] = $_.Value }

   Invoke-RestMethod -Uri "http://localhost:7071/api/check" -Method POST -Headers $headers
	 ```


## Additional Resources

- Custom Approval Gates:
  - Invoke Azure Function / REST API Checks: https://learn.microsoft.com/en-us/azure/devops/pipelines/process/invoke-checks
  - Reference Examples: https://github.com/microsoft/azure-pipelines-extensions/tree/master/ServerTaskHelper

- Azure Function Apps:
  - MS Learn "Create serverless applications": https://learn.microsoft.com/en-us/training/paths/create-serverless-applications/
  - Durable Functions Documentation: https://learn.microsoft.com/en-us/azure/azure-functions/durable/
  - Durable Orchestration Constraints: https://learn.microsoft.com/en-us/azure/azure-functions/durable/durable-functions-code-constraints?tabs=csharp
  - Durable Functions Isolated: https://learn.microsoft.com/en-us/azure/azure-functions/durable/durable-functions-dotnet-isolated-overview

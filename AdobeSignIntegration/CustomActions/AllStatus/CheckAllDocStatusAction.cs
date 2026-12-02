using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using WebCon.BpsExt.Signing.AdobeSign.CustomActions.Helpers;
using WebCon.BpsExt.Signing.AdobeSign.CustomActions.Models;
using WebCon.WorkFlow.SDK.ActionPlugins;
using WebCon.WorkFlow.SDK.ActionPlugins.Model;
using WebCon.WorkFlow.SDK.Documents;
using WebCon.WorkFlow.SDK.Documents.Model;
using WebCon.WorkFlow.SDK.Tools.Data;

namespace WebCon.BpsExt.Signing.AdobeSign.CustomActions.AllStatus
{
    public class CheckAllDocStatusAction : CustomAction<CheckAllDocStatusActionConfig>
    {
        private const int DefaultExecutionTimeInSeconds = 100;

        private readonly StringBuilder _log = new StringBuilder();
        private readonly Stopwatch _timer = new Stopwatch();

        public override ExecutionType ActionExecutionType => ExecutionType.AfterTransaction;

        public override async Task RunWithoutDocumentContextAsync(RunCustomActionWithoutContextParams args)
        {
            try
            {
                _timer.Start();
                var elements = await GetWaitingElementsAsync(args.Context);
                var statuses = await GetAgreementStatusesAsync(elements, args.Context);
                var failedCount = await MoveElementsByAgreementStatusAsync(elements, statuses, args.Context);
                ReportFailedElements(failedCount, args);
            }
            catch (Exception e)
            {
                args.HasErrors = true;
                args.Message = e.Message;
                _log.AppendLine(e.ToString());
            }
            finally
            {
                args.LogMessage = _log.ToString();
                args.Context.PluginLogger?.AppendInfo(_log.ToString());
            }
        }

        private async Task<List<WaitingElement>> GetWaitingElementsAsync(ActionWithoutDocumentContext context)
        {
            var query = $"SELECT WFD_ID, {GetValidatedAgreementIdColumnName()} AS AgreementId " +
                        $"FROM WFElements WHERE WFD_STPID = {Configuration.Workflow.StepId}";

            var dt = await new SqlExecutionHelper(context).GetDataTableForSqlCommandOutsideTransactionAsync(query);
            var elements = dt.AsEnumerable()
                .Select(row => new WaitingElement(Convert.ToInt32(row["WFD_ID"]), row["AgreementId"].ToString()))
                .Where(element => !string.IsNullOrWhiteSpace(element.AgreementId))
                .ToList();

            _log.AppendLine($"Instances waiting for signature: {elements.Count}");
            return elements;
        }

        // The column name is put into the SQL query, so only names of WFElements columns are accepted.
        private string GetValidatedAgreementIdColumnName()
        {
            var columnName = Configuration.Workflow.OperationFieldName?.Trim().Trim('[', ']');
            if (columnName == null || !Regex.IsMatch(columnName, @"^WFD_\w+$"))
                throw new Exception($"Invalid document ID field name: '{Configuration.Workflow.OperationFieldName}'. Enter the database column name of the form field, for example WFD_AttText1.");

            return columnName;
        }

        private async Task<Dictionary<string, string>> GetAgreementStatusesAsync(List<WaitingElement> elements, ActionWithoutDocumentContext context)
        {
            if (elements.Count == 0)
                return new Dictionary<string, string>();

            using var api = AdobeSignHelper.Create(_log, context, Configuration);
            return await api.GetStatusesAsync(elements.Select(element => element.AgreementId), IsExecutionTimeExceeded);
        }

        private async Task<int> MoveElementsByAgreementStatusAsync(List<WaitingElement> elements, Dictionary<string, string> statuses, ActionWithoutDocumentContext context)
        {
            var manager = new DocumentsManager(context);
            var failedCount = 0;
            foreach (var element in elements)
            {
                if (IsExecutionTimeExceeded())
                {
                    _log.AppendLine("Maximum execution time is exceeded, the remaining instances will be checked in the next run");
                    break;
                }

                if (!statuses.TryGetValue(element.AgreementId, out var status))
                {
                    _log.AppendLine($"Instance {element.WfdId}: agreement {element.AgreementId} was not found on the list of agreements");
                    continue;
                }

                var pathId = GetPathIdForAgreementStatus(status);
                if (pathId != null && !await TryMoveElementAsync(manager, element, status, pathId.Value))
                    failedCount++;
            }

            return failedCount;
        }

        private bool IsExecutionTimeExceeded()
        {
            var executionTime = Configuration.Workflow.ExecutionTime > 0 ? Configuration.Workflow.ExecutionTime : DefaultExecutionTimeInSeconds;
            return _timer.Elapsed > TimeSpan.FromSeconds(executionTime);
        }

        private int? GetPathIdForAgreementStatus(string status)
        {
            return status switch
            {
                Statuses.Signed => Configuration.Workflow.SuccessPathId,
                Statuses.Cancelled or Statuses.Expired => Configuration.Workflow.ErrorPathId,
                _ => null
            };
        }

        private async Task<bool> TryMoveElementAsync(DocumentsManager manager, WaitingElement element, string status, int pathId)
        {
            try
            {
                _log.AppendLine($"Instance {element.WfdId}: agreement status {status}, moving along path {pathId}");
                var document = await manager.GetDocumentByIdWithAdminPrivilegesAsync(element.WfdId);
                await manager.MoveDocumentToNextStepAsync(new MoveDocumentToNextStepParams(document, pathId)
                {
                    ForceCheckout = true,
                    SkipPermissionsCheck = true
                });
                return true;
            }
            catch (Exception e)
            {
                _log.AppendLine($"Instance {element.WfdId} could not be moved: {e}");
                return false;
            }
        }

        private static void ReportFailedElements(int failedCount, RunCustomActionWithoutContextParams args)
        {
            if (failedCount == 0)
                return;

            args.HasErrors = true;
            args.Message = $"{failedCount} instance(s) could not be moved. See the log for details.";
        }

        private sealed record WaitingElement(int WfdId, string AgreementId);
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using WebCon.WorkFlow.SDK.ActionPlugins;
using WebCon.WorkFlow.SDK.ActionPlugins.Model;
using WebCon.BpsExt.Signing.AdobeSign.CustomActions.Helpers;
using WebCon.BpsExt.Signing.AdobeSign.CustomActions.Models;
using System.Threading.Tasks;

namespace WebCon.BpsExt.Signing.AdobeSign.CustomActions.Reminders
{
    public class SendReminderAction : CustomAction<SendReminderActionConfig>
    {
        private readonly StringBuilder _log = new StringBuilder();

        public override async Task RunAsync(RunCustomActionParams args)
        {
            try
            {
                EnsureDocumentIsNotSigned(args.Context);
                var agreementId = FormHelper.GetRequiredFieldValue(args.Context, Configuration.ApiConfig.OperationFildId);
                using var api = AdobeSignHelper.Create(_log, args.Context, Configuration.ApiConfig);
                var participantSets = await api.GetParticipantSetsAsync(agreementId);
                var participantIds = GetParticipantIdsToRemind(participantSets, GetSignerEmails(args.Context));
                _log.AppendLine($"Sending a reminder to {participantIds.Count} participant(s) of agreement: {agreementId}");
                await api.SendReminderAsync(agreementId, participantIds);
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

        private void EnsureDocumentIsNotSigned(ActionContextInfo context)
        {
            var status = context.CurrentDocument.GetFieldValue(Configuration.ApiConfig.StatusFildId)?.ToString();
            if (string.IsNullOrEmpty(status))
                throw new Exception("The document status is unknown. Check the document status before sending a reminder.");

            if (status.Equals(Statuses.Signed, StringComparison.OrdinalIgnoreCase))
                throw new Exception("The document has already been signed");
        }

        private HashSet<string> GetSignerEmails(ActionContextInfo context)
        {
            var signersList = Configuration.Users.SignersList;
            return context.CurrentDocument.ItemsLists.GetByID(signersList.ItemListId).Rows
                .Select(row => row.GetCellValue(signersList.SignerMailColumnID)?.ToString()?.Trim())
                .Where(email => !string.IsNullOrEmpty(email))
                .ToHashSet(StringComparer.OrdinalIgnoreCase);
        }

        private static List<string> GetParticipantIdsToRemind(List<ParticipantSetDetails> participantSets, HashSet<string> signerEmails)
        {
            var participantIds = participantSets
                .Where(participantSet => participantSet.IsWaitingForAction())
                .SelectMany(participantSet => participantSet.MemberInfos ?? new List<ParticipantDetails>())
                .Where(participant => participant.Email != null && signerEmails.Contains(participant.Email))
                .Select(participant => participant.Id)
                .ToList();

            if (participantIds.Count == 0)
                throw new Exception("The document is not currently waiting for the signature of any person from the signers item list.");

            return participantIds;
        }
    }
}

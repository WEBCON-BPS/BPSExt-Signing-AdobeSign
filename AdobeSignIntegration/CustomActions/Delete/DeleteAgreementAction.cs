using System;
using System.Text;
using WebCon.WorkFlow.SDK.ActionPlugins;
using WebCon.WorkFlow.SDK.ActionPlugins.Model;
using WebCon.BpsExt.Signing.AdobeSign.CustomActions.Helpers;
using System.Threading.Tasks;

namespace WebCon.BpsExt.Signing.AdobeSign.CustomActions.Delete
{
    public class DeleteAgreementAction : CustomAction<DeleteAgreementActionConfig>
    {
        private readonly StringBuilder _log = new StringBuilder();

        public override async Task RunAsync(RunCustomActionParams args)
        {
            try
            {
                var agreementId = FormHelper.GetRequiredFieldValue(args.Context, Configuration.OperationFildId);
                using var api = AdobeSignHelper.Create(_log, args.Context, Configuration);
                if (Configuration.Operation == DeleteOperation.CancelSigning)
                    await CancelSigningAsync(api, agreementId);
                else
                    await DeleteDocumentsAsync(api, agreementId);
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

        private async Task CancelSigningAsync(AdobeSignHelper api, string agreementId)
        {
            _log.AppendLine($"Cancelling agreement: {agreementId}");
            await api.CancelAgreementAsync(agreementId, Configuration.NotifyRecipients);
        }

        private async Task DeleteDocumentsAsync(AdobeSignHelper api, string agreementId)
        {
            _log.AppendLine($"Deleting documents of agreement: {agreementId}");
            await api.DeleteDocumentsAsync(agreementId);
        }
    }
}

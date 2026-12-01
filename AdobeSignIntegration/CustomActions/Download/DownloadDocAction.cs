using System;
using System.IO;
using System.Text;
using WebCon.WorkFlow.SDK.ActionPlugins;
using WebCon.WorkFlow.SDK.ActionPlugins.Model;
using WebCon.WorkFlow.SDK.Documents;
using WebCon.WorkFlow.SDK.Documents.Model.Attachments;
using WebCon.BpsExt.Signing.AdobeSign.CustomActions.Helpers;
using WebCon.BpsExt.Signing.AdobeSign.CustomActions.Models;
using System.Threading.Tasks;
using WebCon.WorkFlow.SDK.Tools.Other;

namespace WebCon.BpsExt.Signing.AdobeSign.CustomActions.Download
{
    public class DownloadDocAction : CustomAction<DownloadDocActionConfig>
    {
        private readonly StringBuilder _log = new StringBuilder();

        public override async Task RunAsync(RunCustomActionParams args)
        {
            try
            {
                EnsureDocumentIsSigned(args.Context);
                var agreementId = FormHelper.GetRequiredFieldValue(args.Context, Configuration.InputParams.OperationFieldId);
                var content = await DownloadSignedDocumentAsync(agreementId, args.Context);
                await ReplaceSourceAttachmentAsync(args.Context, content);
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

        private void EnsureDocumentIsSigned(ActionContextInfo context)
        {
            var status = context.CurrentDocument.GetFieldValue(Configuration.InputParams.StatusFieldId)?.ToString();
            if (!Statuses.Signed.Equals(status, StringComparison.OrdinalIgnoreCase))
                throw new Exception("The document cannot be saved because it is not signed.");
        }

        private async Task<byte[]> DownloadSignedDocumentAsync(string agreementId, ActionContextInfo context)
        {
            _log.AppendLine($"Downloading the signed document of agreement: {agreementId}");
            using var api = AdobeSignHelper.Create(_log, context, Configuration.ApiConfig);
            return await api.GetSignedDocumentAsync(agreementId);
        }

        private async Task ReplaceSourceAttachmentAsync(ActionContextInfo context, byte[] signedContent)
        {
            var sourceAttachmentId = FormHelper.GetRequiredFieldValue(context, Configuration.AttConfig.AttTechnicalFieldID);
            var attachment = await context.CurrentDocument.Attachments.GetByIDAsync(Convert.ToInt32(sourceAttachmentId));
            attachment.SetContent(signedContent);
            // Acrobat Sign always returns the signed document as PDF
            attachment.FileName = $"{Path.GetFileNameWithoutExtension(attachment.FileName)}{Configuration.AttConfig.AttSufix}.pdf";
            await SetConfiguredCategoryAsync(attachment);

            await new DocumentAttachmentsManager(context).UpdateAttachmentAsync(new UpdateAttachmentParams()
            {
                Attachment = attachment
            });
        }

        private async Task SetConfiguredCategoryAsync(NewAttachmentData attachment)
        {
            var category = Configuration.AttConfig.SaveCategory;
            if (string.IsNullOrEmpty(category))
                return;

            if (category.Contains("#"))
            {
                attachment.FileGroup = new AttachmentsGroup(TextHelper.GetPairId(category), TextHelper.GetPairName(category));
                return;
            }

            var fileGroup = await attachment.ResolveAsync(category);
            attachment.FileGroup = fileGroup ?? new AttachmentsGroup(category);
        }
    }
}

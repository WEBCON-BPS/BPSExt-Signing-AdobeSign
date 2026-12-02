using System;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using WebCon.BpsExt.Signing.AdobeSign.CustomActions.Models.Configuration;
using WebCon.WorkFlow.SDK.ActionPlugins.Model;
using WebCon.WorkFlow.SDK.Documents;
using WebCon.WorkFlow.SDK.Documents.Model.Attachments;
using WebCon.WorkFlow.SDK.Tools.Data;

namespace WebCon.BpsExt.Signing.AdobeSign.CustomActions.Helpers
{
    internal static class AttachmentHelper
    {
        internal static async Task<AttachmentData> GetAttachmentToSignAsync(ActionContextInfo context, InputAttConfig config, StringBuilder log)
        {
            var attachment = config.InputAttType == InputType.Category
                ? GetAttachmentByCategory(context, config, log)
                : await GetAttachmentBySqlQueryAsync(context, config, log);

            return attachment ?? throw new Exception("No attachment to sign was found.");
        }

        internal static async Task SaveAgreementInfoOnFormAsync(ActionContextInfo context, InputAttConfig config, string agreementId, AttachmentData attachment)
        {
            await context.CurrentDocument.SetFieldValueAsync(config.AgreementsIdFild, agreementId);
            if (config.AttTechnicalFieldID > 0)
                await context.CurrentDocument.SetFieldValueAsync(config.AttTechnicalFieldID, attachment.ID);
        }

        private static AttachmentData GetAttachmentByCategory(ActionContextInfo context, InputAttConfig config, StringBuilder log)
        {
            log.AppendLine("Selecting the attachment by category");
            return context.CurrentDocument.Attachments.FirstOrDefault(attachment => MatchesCategory(attachment, config));
        }

        private static bool MatchesCategory(AttachmentData attachment, InputAttConfig config)
        {
            return config.CatType switch
            {
                // The file name filter has never been applied in the "All" mode.
                CategoryType.All => true,
                CategoryType.None => attachment.FileGroup == null && MatchesFileNameFilter(attachment, config),
                _ => attachment.FileGroup?.ID == config.InputCategoryId.ToString() && MatchesFileNameFilter(attachment, config)
            };
        }

        private static bool MatchesFileNameFilter(AttachmentData attachment, InputAttConfig config)
        {
            return string.IsNullOrEmpty(config.AttRegularExpression) || Regex.IsMatch(attachment.FileName, config.AttRegularExpression);
        }

        private static async Task<AttachmentData> GetAttachmentBySqlQueryAsync(ActionContextInfo context, InputAttConfig config, StringBuilder log)
        {
            log.AppendLine("Selecting the attachment by SQL query");
            var attachmentId = await new SqlExecutionHelper(context).ExecSqlCommandScalarAsync(config.AttQuery);
            if (attachmentId == null || attachmentId == DBNull.Value)
                throw new Exception("The SQL query returned no attachment ID.");

            return await new DocumentAttachmentsManager(context).GetAttachmentAsync(Convert.ToInt32(attachmentId));
        }
    }
}

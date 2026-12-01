using System;
using System.Text;
using WebCon.WorkFlow.SDK.ActionPlugins;
using WebCon.WorkFlow.SDK.ActionPlugins.Model;
using System.Collections.Generic;
using System.Linq;
using WebCon.WorkFlow.SDK.Documents.Model.ItemLists;
using WebCon.BpsExt.Signing.AdobeSign.CustomActions.Helpers;
using WebCon.BpsExt.Signing.AdobeSign.CustomActions.Models;
using System.Threading.Tasks;

namespace WebCon.BpsExt.Signing.AdobeSign.CustomActions.SendEnvelope
{
    public class SendEnvelopeAction : CustomAction<SendEnvelopeActionConfig>
    {
        private readonly StringBuilder _log = new StringBuilder();

        public override async Task RunAsync(RunCustomActionParams args)
        {
            try
            {
                var attachment = await AttachmentHelper.GetAttachmentToSignAsync(args.Context, Configuration.AttConfig, _log);
                var signers = GetSigners(args.Context.CurrentDocument.ItemsLists.GetByID(Configuration.Users.SignersList.ItemListId));

                using var api = AdobeSignHelper.Create(_log, args.Context, Configuration.ApiConfig);
                var transientDocumentId = await api.UploadDocumentAsync(await attachment.GetContentAsync(), attachment.FileName);
                var agreementId = await api.SendForSignatureAsync(transientDocumentId, Configuration.MessageContent.MailSubject, Configuration.MessageContent.MailBody, signers);

                await AttachmentHelper.SaveAgreementInfoOnFormAsync(args.Context, Configuration.AttConfig, agreementId, attachment);
            }
            catch (Exception e)
            {
                _log.AppendLine(e.ToString());
                args.HasErrors = true;
                args.Message = e.Message;
            }
            finally
            {
                args.LogMessage = _log.ToString();
                args.Context.PluginLogger?.AppendInfo(_log.ToString());
            }
        }

        private List<ParticipantSet> GetSigners(ItemsList itemsList)
        {
            if (itemsList.Rows.Count == 0)
                throw new Exception("Empty signers list");

            return itemsList.Rows.Select((row, index) => CreateSigner(row, index + 1)).ToList();
        }

        private ParticipantSet CreateSigner(ItemRowData row, int order)
        {
            var signersList = Configuration.Users.SignersList;
            var name = row.GetCellValue(signersList.SignerNameColumnID)?.ToString();
            var email = row.GetCellValue(signersList.SignerMailColumnID)?.ToString();
            return AdobeSignHelper.CreateSigner(order, name, email, GetPhoneAuthentication(row));
        }

        private PhoneInfo GetPhoneAuthentication(ItemRowData row)
        {
            if (!Configuration.Users.PhoneAutorization)
                return null;

            var phoneColumnId = Configuration.Users.SignersList.SignerPhoneNumberColumnID;
            return new PhoneInfo
            {
                Phone = phoneColumnId > 0 ? row.GetCellValue(phoneColumnId)?.ToString() : null,
                CountryCode = Configuration.Users.CountryCode ?? "",
                CountryIsoCode = Configuration.Users.IsoCountryCode ?? ""
            };
        }
    }
}

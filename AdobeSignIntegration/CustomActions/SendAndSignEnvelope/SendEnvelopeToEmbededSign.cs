using System;
using System.Collections.Generic;
using System.Text;
using WebCon.WorkFlow.SDK.ActionPlugins;
using WebCon.WorkFlow.SDK.ActionPlugins.Model;
using WebCon.BpsExt.Signing.AdobeSign.CustomActions.Helpers;
using WebCon.BpsExt.Signing.AdobeSign.CustomActions.Models;
using WebCon.WorkFlow.SDK.Documents.Model.Attachments;
using System.Threading.Tasks;

namespace WebCon.BpsExt.Signing.AdobeSign.CustomActions.SendAndSignEnvelope
{
    public class SendEnvelopeToEmbededSign : CustomAction<SendEnvelopeToEmbededSignConfig>
    {
        private readonly StringBuilder _log = new StringBuilder();

        public override async Task RunAsync(RunCustomActionParams args)
        {
            try
            {
                if (args.TransitionInfo == null)
                    throw new Exception("This action can only be used on a path");

                var attachment = await AttachmentHelper.GetAttachmentToSignAsync(args.Context, Configuration.AttConfig, _log);
                var signingUrl = await SendForEmbeddedSigningAsync(attachment, args.Context);
                args.TransitionInfo.RedirectUrl(signingUrl);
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

        private async Task<string> SendForEmbeddedSigningAsync(AttachmentData attachment, ActionContextInfo context)
        {
            using var api = AdobeSignHelper.Create(_log, context, Configuration.ApiConfig);
            var transientDocumentId = await api.UploadDocumentAsync(await attachment.GetContentAsync(), attachment.FileName);
            var agreementId = await api.SendForSignatureAsync(transientDocumentId, Configuration.MessageContent.MailSubject, Configuration.MessageContent.MailBody,
                new List<ParticipantSet> { CreateSigner() }, Configuration.RedirectUrl ?? "");

            await AttachmentHelper.SaveAgreementInfoOnFormAsync(context, Configuration.AttConfig, agreementId, attachment);

            // The signing URL gives access to the document without signing in, so it is not written to the log.
            return await api.GetSigningUrlAsync(agreementId);
        }

        private ParticipantSet CreateSigner()
        {
            var signer = Configuration.Users;
            var phoneAuthentication = signer.PhoneAutorization
                ? new PhoneInfo
                {
                    Phone = signer.SignerPhoneNumber,
                    CountryCode = signer.CountryCode ?? "",
                    CountryIsoCode = signer.IsoCountryCode ?? ""
                }
                : null;

            return AdobeSignHelper.CreateSigner(1, signer.SignerName, signer.SignerMail, phoneAuthentication);
        }
    }
}

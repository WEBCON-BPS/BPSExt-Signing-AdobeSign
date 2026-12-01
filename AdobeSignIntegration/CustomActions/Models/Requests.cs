using System.Collections.Generic;

namespace WebCon.BpsExt.Signing.AdobeSign.CustomActions.Models
{
    // Request bodies of the Acrobat Sign REST API v6. Only the properties sent by the plugin are declared.

    public class AgreementRequest
    {
        public List<AgreementFile> FileInfos { get; set; }
        public string Name { get; set; }
        public string Message { get; set; }
        public List<ParticipantSet> ParticipantSetsInfo { get; set; }
        public string SignatureType { get; set; }
        public string State { get; set; }
        public EmailOption EmailOption { get; set; }
        public PostSignOption PostSignOption { get; set; }
    }

    public class AgreementFile
    {
        public string TransientDocumentId { get; set; }
    }

    public class ParticipantSet
    {
        public List<Participant> MemberInfos { get; set; }
        public int Order { get; set; }
        public string Role { get; set; }
        public string Name { get; set; }
    }

    public class Participant
    {
        public string Email { get; set; }
        public ParticipantSecurityOption SecurityOption { get; set; }
    }

    public class ParticipantSecurityOption
    {
        public string AuthenticationMethod { get; set; }
        public PhoneInfo PhoneInfo { get; set; }
    }

    public class PhoneInfo
    {
        public string Phone { get; set; }
        public string CountryCode { get; set; }
        public string CountryIsoCode { get; set; }
    }

    public class EmailOption
    {
        public SendOptions SendOptions { get; set; }
    }

    public class SendOptions
    {
        public string InitEmails { get; set; }
        public string InFlightEmails { get; set; }
        public string CompletionEmails { get; set; }
    }

    public class PostSignOption
    {
        public int RedirectDelay { get; set; }
        public string RedirectUrl { get; set; }
    }

    public class ReminderRequest
    {
        public List<string> RecipientParticipantIds { get; set; }
        public string Status { get; set; }
    }

    public class AgreementStateRequest
    {
        public string State { get; set; }
        public AgreementCancellationInfo AgreementCancellationInfo { get; set; }
    }

    public class AgreementCancellationInfo
    {
        public bool NotifyOthers { get; set; }
    }
}

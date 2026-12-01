using System;
using System.Collections.Generic;

namespace WebCon.BpsExt.Signing.AdobeSign.CustomActions.Models
{
    // Responses of the Acrobat Sign REST API v6. Only the properties read by the plugin are declared.

    public class BaseUris
    {
        public string ApiAccessPoint { get; set; }
    }

    public class TransientDocumentResponse
    {
        public string TransientDocumentId { get; set; }
    }

    public class AgreementInfo
    {
        public string Id { get; set; }
        public string Status { get; set; }
    }

    public class AgreementsPage
    {
        public List<AgreementInfo> UserAgreementList { get; set; }
        public PageInfo Page { get; set; }
    }

    public class PageInfo
    {
        public string NextCursor { get; set; }
    }

    public class SigningUrlResponse
    {
        public List<SigningUrlSet> SigningUrlSetInfos { get; set; }
    }

    public class SigningUrlSet
    {
        public List<SigningUrl> SigningUrls { get; set; }
    }

    public class SigningUrl
    {
        public string EsignUrl { get; set; }
    }

    public class MembersResponse
    {
        public List<ParticipantSetDetails> ParticipantSets { get; set; }
    }

    public class ParticipantSetDetails
    {
        public List<ParticipantDetails> MemberInfos { get; set; }
        public string Status { get; set; }

        // WAITING_FOR_MY_SIGNATURE, WAITING_FOR_MY_APPROVAL etc. Acrobat Sign rejects an immediate reminder
        // for participants who have already acted or whose turn has not come yet.
        public bool IsWaitingForAction()
        {
            return Status?.StartsWith("WAITING_FOR_MY_", StringComparison.OrdinalIgnoreCase) == true;
        }
    }

    public class ParticipantDetails
    {
        public string Id { get; set; }
        public string Email { get; set; }
    }
}

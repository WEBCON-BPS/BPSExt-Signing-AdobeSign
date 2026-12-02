using WebCon.WorkFlow.SDK.Common;
using WebCon.WorkFlow.SDK.ConfigAttributes;

namespace WebCon.BpsExt.Signing.AdobeSign.CustomActions.Models.Configuration
{
    public class BaseConfiguration : PluginConfiguration
    {
        [ConfigStudioTranslation("Połączenie z Acrobat Sign", "Połączenie z usługą REST, w którego polu „Client secret” zapisano klucz integracji Acrobat Sign.", TranslationCulture.plPL)]
        [ConfigEditableConnectionID("Connection to Acrobat Sign", "REST web service connection whose 'Client secret' field holds the Acrobat Sign integration key.", true, ConnectionsType = DataConnectionType.WebServiceREST)]
        public int? ConnectionId { get; set; }

        [ConfigStudioTranslation("Użyj serwera proxy", TranslationCulture.plPL)]
        [ConfigEditableBool("Use proxy")]
        public bool UseProxy { get; set; }
    }
}

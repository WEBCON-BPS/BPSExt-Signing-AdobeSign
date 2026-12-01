using WebCon.BpsExt.Signing.AdobeSign.CustomActions.Models.Configuration;
using WebCon.WorkFlow.SDK.ConfigAttributes;

namespace WebCon.BpsExt.Signing.AdobeSign.CustomActions.Status
{
    public class CheckDocStatusActionConfig : BaseConfiguration
    {
        [ConfigStudioTranslation("Identyfikator dokumentu", "Wybierz atrybut tekstowy, w którym zapisano identyfikator dokumentu", TranslationCulture.plPL)]
        [ConfigEditableFormFieldID(DisplayName = "Document ID", Description = "Select the text field where the Document ID was saved")]
        public int DokFildId { get; set; }

        [ConfigStudioTranslation("Zapisz status w atrybucie", "Wskaż atrybut tekstowy formularza, w którym zostanie zapisany status dokumentu z Acrobat Sign", TranslationCulture.plPL)]
        [ConfigEditableFormFieldID(DisplayName = "Copy Status to field", Description = "Specify a text field on the form where external documents status will be saved")]
        public int StatusFildId { get; set; }
    }
}

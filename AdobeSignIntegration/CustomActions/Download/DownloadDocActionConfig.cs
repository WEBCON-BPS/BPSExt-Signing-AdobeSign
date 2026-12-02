using WebCon.BpsExt.Signing.AdobeSign.CustomActions.Models.Configuration;
using WebCon.WorkFlow.SDK.Common;
using WebCon.WorkFlow.SDK.ConfigAttributes;

namespace WebCon.BpsExt.Signing.AdobeSign.CustomActions.Download
{
    public class DownloadDocActionConfig : PluginConfiguration
    {
        [ConfigStudioTranslation("Ustawienia API Adobe Acrobat Sign", TranslationCulture.plPL)]
        [ConfigGroupBox(DisplayName = "Adobe Acrobat Sign API settings")]
        public BaseConfiguration ApiConfig { get; set; }

        [ConfigStudioTranslation("Ustawienia załącznika", TranslationCulture.plPL)]
        [ConfigGroupBox(DisplayName = "Attachment settings")]
        public AttConfig AttConfig { get; set; }

        [ConfigStudioTranslation("Parametry wejściowe", TranslationCulture.plPL)]
        [ConfigGroupBox(DisplayName = "Input parameters")]
        public InputParameters InputParams { get; set; }
    }

    public class AttConfig
    {
        [ConfigStudioTranslation("Sufiks", "Sufiks dodawany do nazwy podpisanego pliku, np. agreement.pdf → agreement_sign.pdf. Podpisany plik PDF zawsze zastępuje zawartość załącznika źródłowego.", TranslationCulture.plPL)]
        [ConfigEditableText(DisplayName = "Suffix", Description = "Suffix added to the name of the signed file, for example agreement.pdf → agreement_sign.pdf. The signed PDF always replaces the content of the source attachment.", DefaultText = "_sign")]
        public string AttSufix { get; set; }

        [ConfigStudioTranslation("Kategoria", "Kategoria załączników ustawiana dla podpisanego dokumentu. Podaj nazwę kategorii albo wartość w formacie ID#Nazwa.", TranslationCulture.plPL)]
        [ConfigEditableText(DisplayName = "Category", Description = "Attachment category set for the signed document. Enter the category name or a value in the ID#Name format.")]
        public string SaveCategory { get; set; }

        [ConfigStudioTranslation("Identyfikator załącznika źródłowego", "Wybierz atrybut techniczny, w którym zapisano identyfikator załącznika źródłowego.", TranslationCulture.plPL)]
        [ConfigEditableFormFieldID(DisplayName = "Source attachment ID", Description = "Select the technical field where the source attachment ID was saved.")]
        public int AttTechnicalFieldID { get; set; }
    }

    public class InputParameters
    {
        [ConfigStudioTranslation("Identyfikator dokumentu", "Wybierz atrybut tekstowy, w którym zapisano identyfikator dokumentu.", TranslationCulture.plPL)]
        [ConfigEditableFormFieldID(DisplayName = "Document ID", Description = "Select the text field where the Document ID was saved.")]
        public int OperationFieldId { get; set; }

        [ConfigStudioTranslation("Status", "Wybierz atrybut tekstowy, w którym zapisano status dokumentu.", TranslationCulture.plPL)]
        [ConfigEditableFormFieldID(DisplayName = "Status", Description = "Select the text field where the Document status was saved.")]
        public int StatusFieldId { get; set; }
    }
}

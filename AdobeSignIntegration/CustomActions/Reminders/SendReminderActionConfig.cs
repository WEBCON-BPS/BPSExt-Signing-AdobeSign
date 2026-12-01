using WebCon.BpsExt.Signing.AdobeSign.CustomActions.Models.Configuration;
using WebCon.WorkFlow.SDK.Common;
using WebCon.WorkFlow.SDK.ConfigAttributes;

namespace WebCon.BpsExt.Signing.AdobeSign.CustomActions.Reminders
{
    public class SendReminderActionConfig : PluginConfiguration
    {
        [ConfigStudioTranslation("Ustawienia API Adobe Acrobat Sign", TranslationCulture.plPL)]
        [ConfigGroupBox(DisplayName = "Adobe Acrobat Sign API settings")]
        public ApiConfiguration ApiConfig { get; set; }

        [ConfigStudioTranslation("Wybór odbiorców", TranslationCulture.plPL)]
        [ConfigGroupBox(DisplayName = "Recipients selection")]
        public ItemListConfig Users { get; set; }
    }

    public class ApiConfiguration : BaseConfiguration
    {
        [ConfigStudioTranslation("Identyfikator dokumentu", "Wybierz atrybut tekstowy, w którym zapisano identyfikator dokumentu.", TranslationCulture.plPL)]
        [ConfigEditableFormFieldID(DisplayName = "Document ID", Description = "Select the text field where the Document ID was saved.")]
        public int OperationFildId { get; set; }

        [ConfigStudioTranslation("Status", "Wybierz atrybut tekstowy, w którym zapisano status dokumentu.", TranslationCulture.plPL)]
        [ConfigEditableFormFieldID(DisplayName = "Status", Description = "Select the text field where the Document status was saved.")]
        public int StatusFildId { get; set; }
    }

    public class ItemListConfig
    {
        [ConfigStudioTranslation("Lista pozycji z podpisującymi", "Przypomnienie otrzymują osoby z listy, na których podpis dokument obecnie czeka", TranslationCulture.plPL)]
        [ConfigEditableItemList(DisplayName = "Signers Item List", Description = "The reminder is sent to the people on the list whose signature the document is currently waiting for")]
        public SignersList SignersList { get; set; }
    }

    public class SignersList : IConfigEditableItemList
    {
        public int ItemListId { get; set; }

        [ConfigStudioTranslation("E-mail", TranslationCulture.plPL)]
        [ConfigEditableItemListColumnID(DisplayName = "E-mail", IsRequired = true)]
        public int SignerMailColumnID { get; set; }
    }
}

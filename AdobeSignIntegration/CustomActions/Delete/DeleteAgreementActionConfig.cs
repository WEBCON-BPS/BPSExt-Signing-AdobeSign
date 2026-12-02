using WebCon.BpsExt.Signing.AdobeSign.CustomActions.Models.Configuration;
using WebCon.WorkFlow.SDK.ConfigAttributes;

namespace WebCon.BpsExt.Signing.AdobeSign.CustomActions.Delete
{
    public class DeleteAgreementActionConfig : BaseConfiguration
    {
        [ConfigStudioTranslation("Identyfikator dokumentu", "Wybierz atrybut tekstowy, w którym zapisano identyfikator dokumentu", TranslationCulture.plPL)]
        [ConfigEditableFormFieldID(DisplayName = "Document ID", Description = "Select the text field where the Document ID was saved")]
        public int OperationFildId { get; set; }

        [ConfigStudioTranslation("Operacja", "„Usuń dokumenty” usuwa z Acrobat Sign dokumenty wysłane do podpisu (wymaga uprawnienia do retencji dokumentów na koncie Acrobat Sign). „Anuluj podpisywanie” anuluje podpisywanie dokumentu.", TranslationCulture.plPL)]
        [ConfigEditableEnum(DisplayName = "Operation", Description = "'Delete documents' removes the documents sent for signing from Acrobat Sign (requires the document retention permission on the Acrobat Sign account). 'Cancel signing' cancels the signing of the document.", DefaultValue = 0)]
        public DeleteOperation Operation { get; set; }

        [ConfigStudioTranslation("Powiadom odbiorców", "Dotyczy operacji „Anuluj podpisywanie”. Zaznacz, aby Acrobat Sign powiadomił odbiorców o anulowaniu podpisywania.", TranslationCulture.plPL)]
        [ConfigEditableBool(DisplayName = "Notify recipients", Description = "Applies to the 'Cancel signing' operation. Select it to have Acrobat Sign notify the recipients that the signing was cancelled.")]
        public bool NotifyRecipients { get; set; }
    }

    public enum DeleteOperation
    {
        // The default value: the behavior of the action before the 'Cancel signing' operation was added.
        [ConfigStudioTranslation("Usuń dokumenty", TranslationCulture.plPL)]
        [ConfigStudioTranslation("Delete documents", TranslationCulture.enUS)]
        DeleteDocuments = 0,

        [ConfigStudioTranslation("Anuluj podpisywanie", TranslationCulture.plPL)]
        [ConfigStudioTranslation("Cancel signing", TranslationCulture.enUS)]
        CancelSigning = 1
    }
}

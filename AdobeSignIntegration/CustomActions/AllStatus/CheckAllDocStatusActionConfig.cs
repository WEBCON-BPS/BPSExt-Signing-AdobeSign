using WebCon.BpsExt.Signing.AdobeSign.CustomActions.Models.Configuration;
using WebCon.WorkFlow.SDK.ConfigAttributes;

namespace WebCon.BpsExt.Signing.AdobeSign.CustomActions.AllStatus
{
    public class CheckAllDocStatusActionConfig : BaseConfiguration
    {
        [ConfigStudioTranslation("Sekcja obiegu", TranslationCulture.plPL)]
        [ConfigGroupBox(DisplayName = "Workflow section")]
        public WorkflowConfig Workflow { get; set; }
    }

    public class WorkflowConfig
    {
        [ConfigStudioTranslation("Identyfikator kroku", "Identyfikator kroku, w którym elementy czekają na podpis", TranslationCulture.plPL)]
        [ConfigEditableText(DisplayName = "Step ID", Description = "ID of the step in which the instances wait for the signature", IsRequired = true)]
        public int StepId { get; set; }

        [ConfigStudioTranslation("Identyfikator ścieżki sukcesu", "Identyfikator ścieżki używanej, gdy dokument zostanie podpisany", TranslationCulture.plPL)]
        [ConfigEditableText(DisplayName = "Success path ID", Description = "ID of the path used when the document is signed", IsRequired = true)]
        public int SuccessPathId { get; set; }

        [ConfigStudioTranslation("Identyfikator ścieżki błędu", "Identyfikator ścieżki używanej, gdy podpisywanie zostanie anulowane lub wygaśnie", TranslationCulture.plPL)]
        [ConfigEditableText(DisplayName = "Error path ID", Description = "ID of the path used when the signing is cancelled or expires", IsRequired = true)]
        public int ErrorPathId { get; set; }

        [ConfigStudioTranslation("Nazwa atrybutu z identyfikatorem dokumentu", "Nazwa kolumny w bazie danych dla atrybutu formularza, w którym zapisano identyfikator dokumentu, np. WFD_AttText1", TranslationCulture.plPL)]
        [ConfigEditableText(DisplayName = "Document ID field name", Description = "Database column name of the form field where the document ID is saved, for example WFD_AttText1", IsRequired = true)]
        public string OperationFieldName { get; set; }

        [ConfigStudioTranslation("Czas wykonania", "Maksymalny czas wykonania w sekundach", TranslationCulture.plPL)]
        [ConfigEditableInteger(DisplayName = "Execution Time", Description = "The maximum execution time, in seconds", DefaultValue = 100)]
        public int ExecutionTime { get; set; }
    }
}

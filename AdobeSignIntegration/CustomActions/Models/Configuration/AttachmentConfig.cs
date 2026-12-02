using WebCon.WorkFlow.SDK.ConfigAttributes;

namespace WebCon.BpsExt.Signing.AdobeSign.CustomActions.Models.Configuration
{
    public class InputAttConfig
    {
        [ConfigStudioTranslation("Tryb wyboru", "Załącznik do podpisu można wybrać według kategorii i opcjonalnego wyrażenia regularnego albo za pomocą zapytania SQL. Wysyłany jest tylko pierwszy pasujący załącznik.", TranslationCulture.plPL)]
        [ConfigEditableEnum(DisplayName = "Selection mode", Description = "The attachment to sign can be selected by category and an optional regular expression, or by an SQL query. Only the first matching attachment is sent.", DefaultValue = 0)]
        public InputType InputAttType { get; set; }

        [ConfigStudioTranslation("Tryb kategorii", "Wybierz „ID”, aby wskazać jedną kategorię, „Brak”, aby wybrać załącznik bez kategorii, lub „Wszystkie”, aby wybrać pierwszy załącznik elementu (wyrażenie regularne jest wtedy pomijane).", TranslationCulture.plPL)]
        [ConfigEditableEnum(DisplayName = "Category mode", Description = "Select 'ID' for one category, 'None' for an attachment without a category, or 'All' for the first attachment of the instance (the regular expression is then ignored).", DefaultValue = 0)]
        public CategoryType CatType { get; set; }

        [ConfigStudioTranslation("Identyfikator kategorii", "Identyfikator kategorii załącznika do podpisu. Używany, gdy „Tryb kategorii” ma wartość „ID”.", TranslationCulture.plPL)]
        [ConfigEditableText(DisplayName = "Category ID", Description = "ID of the category of the attachment to sign. Used when 'Category mode' is set to 'ID'.")]
        public int InputCategoryId { get; set; }

        [ConfigStudioTranslation("Wyrażenie regularne", "Wyrażenie regularne może służyć jako dodatkowy filtr nazw załączników z wybranej kategorii.", TranslationCulture.plPL)]
        [ConfigEditableText(DisplayName = "Regex expression", Description = "Regular expression can be used as an additional filter for attachments from the selected category.", DefaultText = ".*[.]pdf")]
        public string AttRegularExpression { get; set; }

        [ConfigStudioTranslation("Zapytanie SQL", @"Zapytanie powinno zwracać identyfikator załącznika z tabeli WFDataAttachmets.
Przykład: Select [ATT_ID] from [WFDataAttachmets] Where [ATT_Name] = 'agreement.pdf'", TranslationCulture.plPL)]
        [ConfigEditableText(DisplayName = "SQL query", Description = @"Query should return the ID of an attachment from the WFDataAttachmets table.
Example: Select [ATT_ID] from [WFDataAttachmets] Where [ATT_Name] = 'agreement.pdf'", Multiline = true, TagEvaluationMode = EvaluationMode.SQL, Lines = 4)]
        public string AttQuery { get; set; }

        [ConfigStudioTranslation("Zapisz identyfikator załącznika źródłowego w atrybucie", "Wskaż atrybut tekstowy formularza, w którym zostanie zapisany identyfikator załącznika źródłowego", TranslationCulture.plPL)]
        [ConfigEditableFormFieldID(DisplayName = "Copy source attachment ID", Description = "Specify a text field on the form where source attachment ID will be saved")]
        public int AttTechnicalFieldID { get; set; }

        [ConfigStudioTranslation("Zapisz identyfikator wysłanego dokumentu w atrybucie", "Wskaż atrybut tekstowy formularza, w którym zostanie zapisany identyfikator dokumentu z Acrobat Sign", TranslationCulture.plPL)]
        [ConfigEditableFormFieldID(DisplayName = "Copy sent document ID to field", Description = "Specify a text field on the form where external documents ID will be saved", IsRequired = true)]
        public int AgreementsIdFild { get; set; }
    }

    public enum InputType
    {
        [ConfigStudioTranslation("Kategoria", TranslationCulture.plPL)]
        Category,

        [ConfigStudioTranslation("Zapytanie SQL", TranslationCulture.plPL)]
        [ConfigStudioTranslation("SQL query", TranslationCulture.enUS)]
        SQL
    }

    public enum CategoryType
    {
        [ConfigStudioTranslation("ID", TranslationCulture.plPL)]
        ID,

        [ConfigStudioTranslation("Wszystkie", TranslationCulture.plPL)]
        All,

        [ConfigStudioTranslation("Brak", TranslationCulture.plPL)]
        None
    }
}

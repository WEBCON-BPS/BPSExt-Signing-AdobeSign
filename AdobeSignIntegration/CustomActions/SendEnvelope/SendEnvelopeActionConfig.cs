using WebCon.BpsExt.Signing.AdobeSign.CustomActions.Models.Configuration;
using WebCon.WorkFlow.SDK.Common;
using WebCon.WorkFlow.SDK.ConfigAttributes;

namespace WebCon.BpsExt.Signing.AdobeSign.CustomActions.SendEnvelope
{
    public class SendEnvelopeActionConfig : PluginConfiguration
    {
        [ConfigStudioTranslation("Ustawienia API Adobe Acrobat Sign", TranslationCulture.plPL)]
        [ConfigGroupBox(DisplayName = "Adobe Acrobat Sign API settings")]
        public BaseConfiguration ApiConfig { get; set; }

        [ConfigStudioTranslation("Wybór załącznika", TranslationCulture.plPL)]
        [ConfigGroupBox(DisplayName = "Attachment selection")]
        public InputAttConfig AttConfig { get; set; }

        [ConfigStudioTranslation("Wybór odbiorców", TranslationCulture.plPL)]
        [ConfigGroupBox(DisplayName = "Recipients selection")]
        public ItemListConfig Users { get; set; }

        [ConfigStudioTranslation("Treść wiadomości", TranslationCulture.plPL)]
        [ConfigGroupBox(DisplayName = "Message content")]
        public MessageContent MessageContent { get; set; }
    }

    public class MessageContent
    {
        [ConfigStudioTranslation("Temat", TranslationCulture.plPL)]
        [ConfigEditableText(DisplayName = "Subject", IsRequired = true)]
        public string MailSubject { get; set; }

        [ConfigStudioTranslation("Treść", TranslationCulture.plPL)]
        [ConfigEditableText(DisplayName = "Content", IsRequired = true, Multiline = true)]
        public string MailBody { get; set; }
    }

    public class ItemListConfig
    {
        [ConfigStudioTranslation("Lista pozycji z podpisującymi", "Podpisujący otrzymują dokument w kolejności wierszy listy", TranslationCulture.plPL)]
        [ConfigEditableItemList(DisplayName = "Signers Item List", Description = "The signers receive the document in the order of the rows of the list")]
        public SignersList SignersList { get; set; }

        [ConfigStudioTranslation("Kod kraju", "Numeryczny kod kierunkowy kraju (ISD) wymagany, gdy wybrano dodatkową weryfikację SMS", TranslationCulture.plPL)]
        [ConfigEditableText(DisplayName = "Country Code", Description = "The numeric country calling code (ISD code) required for the participant to view and sign the document if authentication type is PHONE")]
        public string CountryCode { get; set; }

        [ConfigStudioTranslation("Kod ISO kraju", "Dwuliterowy kod ISO kraju (ISO Alpha-2) wymagany, gdy wybrano dodatkową weryfikację SMS", TranslationCulture.plPL)]
        [ConfigEditableText(DisplayName = "Country ISO Code", Description = "The country ISO Alpha-2 code required for the participant to view and sign the document if authentication method is PHONE")]
        public string IsoCountryCode { get; set; }

        [ConfigStudioTranslation("Dodatkowa weryfikacja SMS", "Zaznacz, jeśli wymagana jest dodatkowa weryfikacja.", TranslationCulture.plPL)]
        [ConfigEditableBool(DisplayName = "Additional SMS verification", Description = "Mark this field if additional verification should be required.")]
        public bool PhoneAutorization { get; set; }
    }

    public class SignersList : IConfigEditableItemList
    {
        public int ItemListId { get; set; }

        [ConfigStudioTranslation("Imię i nazwisko", TranslationCulture.plPL)]
        [ConfigEditableItemListColumnID(DisplayName = "Name", IsRequired = true)]
        public int SignerNameColumnID { get; set; }

        [ConfigStudioTranslation("E-mail", TranslationCulture.plPL)]
        [ConfigEditableItemListColumnID(DisplayName = "E-mail", IsRequired = true)]
        public int SignerMailColumnID { get; set; }

        [ConfigStudioTranslation("Numer telefonu", "Wymagany tylko wtedy, gdy wybrano dodatkową weryfikację SMS", TranslationCulture.plPL)]
        [ConfigEditableItemListColumnID(DisplayName = "Phone Number", Description = "Required only if additional SMS verification is selected")]
        public int SignerPhoneNumberColumnID { get; set; }
    }
}

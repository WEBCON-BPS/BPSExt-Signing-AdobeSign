using WebCon.BpsExt.Signing.AdobeSign.CustomActions.Models.Configuration;
using WebCon.WorkFlow.SDK.Common;
using WebCon.WorkFlow.SDK.ConfigAttributes;

namespace WebCon.BpsExt.Signing.AdobeSign.CustomActions.SendAndSignEnvelope
{
    public class SendEnvelopeToEmbededSignConfig : PluginConfiguration
    {
        [ConfigStudioTranslation("Ustawienia API Adobe Acrobat Sign", TranslationCulture.plPL)]
        [ConfigGroupBox(DisplayName = "Adobe Acrobat Sign API settings")]
        public BaseConfiguration ApiConfig { get; set; }

        [ConfigStudioTranslation("Wybór załącznika", TranslationCulture.plPL)]
        [ConfigGroupBox(DisplayName = "Attachment selection")]
        public InputAttConfig AttConfig { get; set; }

        [ConfigStudioTranslation("Wybór odbiorcy", TranslationCulture.plPL)]
        [ConfigGroupBox(DisplayName = "Recipient selection")]
        public ItemListConfig Users { get; set; }

        [ConfigStudioTranslation("Treść wiadomości", TranslationCulture.plPL)]
        [ConfigGroupBox(DisplayName = "Message content")]
        public MessageContent MessageContent { get; set; }

        [ConfigStudioTranslation("Adres URL formularza", "Publicznie dostępny adres, na który podpisujący zostanie przekierowany po podpisaniu dokumentu", TranslationCulture.plPL)]
        [ConfigEditableText(DisplayName = "Url to the form", Description = "Publicly accessible address the signer is redirected to after signing the document", IsRequired = true)]
        public string RedirectUrl { get; set; }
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
        [ConfigStudioTranslation("Imię i nazwisko podpisującego", TranslationCulture.plPL)]
        [ConfigEditableText(DisplayName = "Signer Name", IsRequired = true)]
        public string SignerName { get; set; }

        [ConfigStudioTranslation("E-mail podpisującego", TranslationCulture.plPL)]
        [ConfigEditableText(DisplayName = "Signer Mail", IsRequired = true)]
        public string SignerMail { get; set; }

        [ConfigStudioTranslation("Numer telefonu podpisującego", "Wymagany tylko wtedy, gdy wybrano dodatkową weryfikację SMS", TranslationCulture.plPL)]
        [ConfigEditableText(DisplayName = "Signer phone number", Description = "Required only if additional SMS verification is selected")]
        public string SignerPhoneNumber { get; set; }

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
}

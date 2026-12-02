using System;
using WebCon.WorkFlow.SDK.ActionPlugins.Model;

namespace WebCon.BpsExt.Signing.AdobeSign.CustomActions.Helpers
{
    internal static class FormHelper
    {
        internal static string GetRequiredFieldValue(ActionContextInfo context, int fieldId)
        {
            var value = context.CurrentDocument.GetFieldValue(fieldId)?.ToString();
            if (string.IsNullOrWhiteSpace(value))
                throw new Exception($"The form field {context.CurrentDocument.Fields.GetByID(fieldId).DisplayName} is empty.");

            return value;
        }
    }
}

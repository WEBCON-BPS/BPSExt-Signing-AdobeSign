using System;
using System.Text;
using WebCon.WorkFlow.SDK.ActionPlugins;
using WebCon.WorkFlow.SDK.ActionPlugins.Model;
using WebCon.BpsExt.Signing.AdobeSign.CustomActions.Helpers;
using System.Threading.Tasks;

namespace WebCon.BpsExt.Signing.AdobeSign.CustomActions.Status
{
    public class CheckDocStatusAction : CustomAction<CheckDocStatusActionConfig>
    {
        private readonly StringBuilder _log = new StringBuilder();

        public override async Task RunAsync(RunCustomActionParams args)
        {
            try
            {
                var agreementId = FormHelper.GetRequiredFieldValue(args.Context, Configuration.DokFildId);
                using var api = AdobeSignHelper.Create(_log, args.Context, Configuration);
                var status = await api.GetStatusAsync(agreementId);
                await args.Context.CurrentDocument.SetFieldValueAsync(Configuration.StatusFildId, status);
            }
            catch (Exception e)
            {
                args.HasErrors = true;
                args.Message = e.Message;
                _log.AppendLine(e.ToString());
            }
            finally
            {
                args.LogMessage = _log.ToString();
                args.Context.PluginLogger?.AppendInfo(_log.ToString());
            }
        }
    }
}

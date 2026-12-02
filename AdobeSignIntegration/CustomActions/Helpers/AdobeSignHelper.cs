using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Mime;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using WebCon.BpsExt.Signing.AdobeSign.CustomActions.Models;
using WebCon.BpsExt.Signing.AdobeSign.CustomActions.Models.Configuration;
using WebCon.WorkFlow.SDK.Common.Model;
using WebCon.WorkFlow.SDK.Tools.Data;
using WebCon.WorkFlow.SDK.Tools.Data.Model;

namespace WebCon.BpsExt.Signing.AdobeSign.CustomActions.Helpers
{
    /// <summary>
    /// Client of the Acrobat Sign REST API v6: https://secure.na1.adobesign.com/public/docs/restapi/v6
    /// </summary>
    public sealed class AdobeSignHelper : IDisposable
    {
        // GET /baseUris returns the access point (shard) of the account. Every other call has to be made on that access point.
        private const string BaseUrisUrl = "https://api.na1.adobesign.com/api/rest/v6/baseUris";
        private const string InvalidAccessPointCode = "INVALID_API_ACCESS_POINT";
        private const string SignerRole = "SIGNER";
        private const string PhoneAuthentication = "PHONE";
        // Agreements are created asynchronously, so the signing URL is requested again after 1, 2, 4 and 8 seconds.
        private const int SigningUrlAttempts = 5;

        private static readonly TimeSpan ApiUrlCacheLifetime = TimeSpan.FromHours(1);
        private static readonly ConcurrentDictionary<string, (string Url, DateTime ExpiresUtc)> ApiUrlCache = new ConcurrentDictionary<string, (string Url, DateTime ExpiresUtc)>();
        private static readonly JsonSerializerOptions JsonOptions = new JsonSerializerOptions(JsonSerializerDefaults.Web)
        {
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
        };

        private readonly StringBuilder _log;
        private readonly string _token;
        private readonly Func<string, IWebProxy> _getProxy;
        private readonly Action<string> _debugLog;
        private HttpClient _client;

        /// <param name="getProxy">Returns the proxy for the given URL, or null when the request should not go through a configured proxy.</param>
        public AdobeSignHelper(StringBuilder log, string token, Func<string, IWebProxy> getProxy, Action<string> debugLog)
        {
            _log = log;
            _token = string.IsNullOrWhiteSpace(token)
                ? throw new Exception("The Acrobat Sign integration key is not configured. Select a connection to Acrobat Sign whose 'Client secret' field holds the integration key.")
                : token.Trim();
            _getProxy = getProxy;
            _debugLog = debugLog;
        }

        public static AdobeSignHelper Create(StringBuilder log, BaseContext context, BaseConfiguration config)
        {
            var connectionsHelper = new ConnectionsHelper(context);
            return new AdobeSignHelper(log, GetIntegrationKey(config, connectionsHelper),
                url => ProxyProvider.TryGetProxy(url, config.UseProxy, connectionsHelper),
                message => context.PluginLogger?.AppendDebug(message));
        }

        // The integration key is stored in the 'Client secret' field of the connection.
        private static string GetIntegrationKey(BaseConfiguration config, ConnectionsHelper connectionsHelper)
        {
            if (!config.ConnectionId.HasValue)
                throw new Exception("No connection to Acrobat Sign is selected. From WEBCON 2027 the integration key is no longer entered in the action. " +
                                    "Create a REST web service connection, save the integration key in its 'Client secret' field, and select the connection in the action.");

            return connectionsHelper.GetConnectionToWebService(new GetByConnectionParams(config.ConnectionId.Value)).ClientSecret;
        }

        public static ParticipantSet CreateSigner(int order, string name, string email, PhoneInfo phoneAuthentication = null)
        {
            return new ParticipantSet
            {
                Name = name,
                Role = SignerRole,
                Order = order,
                MemberInfos = new List<Participant>
                {
                    new Participant
                    {
                        Email = email,
                        SecurityOption = phoneAuthentication == null ? null : new ParticipantSecurityOption
                        {
                            AuthenticationMethod = PhoneAuthentication,
                            PhoneInfo = phoneAuthentication
                        }
                    }
                }
            };
        }

        public async Task<string> UploadDocumentAsync(byte[] content, string fileName)
        {
            using var file = new ByteArrayContent(content);
            // For other file types Acrobat Sign infers the MIME type from the file name extension.
            if (Path.GetExtension(fileName).Equals(".pdf", StringComparison.OrdinalIgnoreCase))
                file.Headers.ContentType = new MediaTypeHeaderValue(MediaTypeNames.Application.Pdf);

            using var form = new MultipartFormDataContent { { file, "File", fileName } };
            var document = await SendAsync<TransientDocumentResponse>(HttpMethod.Post, "transientDocuments", form);
            _log.AppendLine($"Transient document ID: {document.TransientDocumentId}");
            return document.TransientDocumentId;
        }

        /// <param name="embeddedSigningRedirectUrl">When set, the agreement is signed in the browser right away: Acrobat Sign sends no e-mails and redirects the signer to this URL.</param>
        public async Task<string> SendForSignatureAsync(string transientDocumentId, string name, string message, List<ParticipantSet> signers, string embeddedSigningRedirectUrl = null)
        {
            var isEmbeddedSigning = embeddedSigningRedirectUrl != null;
            var emails = isEmbeddedSigning ? "NONE" : "ALL";
            var request = new AgreementRequest
            {
                FileInfos = new List<AgreementFile> { new AgreementFile { TransientDocumentId = transientDocumentId } },
                Name = name,
                Message = message,
                SignatureType = "ESIGN",
                State = "IN_PROCESS",
                ParticipantSetsInfo = signers,
                EmailOption = new EmailOption
                {
                    SendOptions = new SendOptions { InitEmails = emails, InFlightEmails = emails, CompletionEmails = emails }
                },
                PostSignOption = isEmbeddedSigning ? new PostSignOption { RedirectDelay = 1, RedirectUrl = embeddedSigningRedirectUrl } : null
            };

            var agreement = await SendAsync<AgreementInfo>(HttpMethod.Post, "agreements", CreateJsonContent(request));
            _log.AppendLine($"Agreement ID: {agreement.Id}");
            return agreement.Id;
        }

        public async Task<string> GetSigningUrlAsync(string agreementId)
        {
            for (var attempt = 1; ; attempt++)
            {
                try
                {
                    var response = await SendAsync<SigningUrlResponse>(HttpMethod.Get, $"{GetAgreementPath(agreementId)}/signingUrls");
                    return response.SigningUrlSetInfos?.FirstOrDefault()?.SigningUrls?.FirstOrDefault()?.EsignUrl
                        ?? throw new Exception("Acrobat Sign returned no signing URL.");
                }
                catch (HttpRequestException e) when (e.StatusCode == HttpStatusCode.NotFound && attempt < SigningUrlAttempts)
                {
                    _log.AppendLine($"The signing URL is not available yet (attempt {attempt} of {SigningUrlAttempts}).");
                    await Task.Delay(TimeSpan.FromSeconds(Math.Pow(2, attempt - 1)));
                }
            }
        }

        public async Task<string> GetStatusAsync(string agreementId)
        {
            var agreement = await SendAsync<AgreementInfo>(HttpMethod.Get, GetAgreementPath(agreementId));
            _log.AppendLine($"Agreement status: {agreement.Status}");
            return agreement.Status;
        }

        /// <summary>
        /// Reads the statuses of the given agreements from the paged list of the user's agreements.
        /// Stops as soon as all of them are found. Agreements missing from the list are not returned.
        /// </summary>
        public async Task<Dictionary<string, string>> GetStatusesAsync(IEnumerable<string> agreementIds, Func<bool> isTimeUp)
        {
            var wantedIds = new HashSet<string>(agreementIds);
            var statuses = new Dictionary<string, string>();
            string cursor = null;
            do
            {
                var path = cursor == null ? "agreements" : $"agreements?cursor={Uri.EscapeDataString(cursor)}";
                var page = await SendAsync<AgreementsPage>(HttpMethod.Get, path);
                foreach (var agreement in page.UserAgreementList ?? new List<AgreementInfo>())
                {
                    if (wantedIds.Contains(agreement.Id))
                        statuses[agreement.Id] = agreement.Status;
                }

                cursor = page.Page?.NextCursor;
            }
            while (!string.IsNullOrEmpty(cursor) && statuses.Count < wantedIds.Count && !isTimeUp());

            return statuses;
        }

        public async Task<byte[]> GetSignedDocumentAsync(string agreementId)
        {
            using var response = await SendAsync(HttpMethod.Get, $"{GetAgreementPath(agreementId)}/combinedDocument");
            return await response.Content.ReadAsByteArrayAsync();
        }

        public async Task<List<ParticipantSetDetails>> GetParticipantSetsAsync(string agreementId)
        {
            var members = await SendAsync<MembersResponse>(HttpMethod.Get, $"{GetAgreementPath(agreementId)}/members");
            return members.ParticipantSets ?? new List<ParticipantSetDetails>();
        }

        public async Task SendReminderAsync(string agreementId, List<string> participantIds)
        {
            var request = new ReminderRequest { RecipientParticipantIds = participantIds, Status = "ACTIVE" };
            using var response = await SendAsync(HttpMethod.Post, $"{GetAgreementPath(agreementId)}/reminders", CreateJsonContent(request));
        }

        public async Task CancelAgreementAsync(string agreementId, bool notifyRecipients)
        {
            var request = new AgreementStateRequest
            {
                State = Statuses.Cancelled,
                AgreementCancellationInfo = new AgreementCancellationInfo { NotifyOthers = notifyRecipients }
            };
            using var response = await SendAsync(HttpMethod.Put, $"{GetAgreementPath(agreementId)}/state", CreateJsonContent(request));
        }

        public async Task DeleteDocumentsAsync(string agreementId)
        {
            using var response = await SendAsync(HttpMethod.Delete, $"{GetAgreementPath(agreementId)}/documents");
        }

        public void Dispose()
        {
            _client?.Dispose();
        }

        private static string GetAgreementPath(string agreementId)
        {
            return $"agreements/{Uri.EscapeDataString(agreementId)}";
        }

        private static StringContent CreateJsonContent(object body)
        {
            return new StringContent(JsonSerializer.Serialize(body, JsonOptions), Encoding.UTF8, MediaTypeNames.Application.Json);
        }

        private async Task<T> SendAsync<T>(HttpMethod method, string path, HttpContent content = null)
        {
            using var response = await SendAsync(method, path, content);
            return JsonSerializer.Deserialize<T>(await response.Content.ReadAsStringAsync(), JsonOptions);
        }

        private async Task<HttpResponseMessage> SendAsync(HttpMethod method, string path, HttpContent content = null)
        {
            _client ??= CreateClient(await GetApiUrlAsync());
            return await SendAsync(_client, method, path, content);
        }

        private async Task<HttpResponseMessage> SendAsync(HttpClient client, HttpMethod method, string url, HttpContent content = null)
        {
            using var request = new HttpRequestMessage(method, url) { Content = content };
            var response = await client.SendAsync(request);
            _debugLog($"{method} {url}: {(int)response.StatusCode}");
            if (response.IsSuccessStatusCode)
                return response;

            using (response)
            {
                var error = await response.Content.ReadAsStringAsync();
                if (error.Contains(InvalidAccessPointCode))
                    ApiUrlCache.TryRemove(_token, out _);

                throw new HttpRequestException($"Acrobat Sign API error {(int)response.StatusCode} ({response.StatusCode}): {error}", null, response.StatusCode);
            }
        }

        // Acrobat Sign recommends caching the access point instead of calling GET /baseUris before every request.
        private async Task<string> GetApiUrlAsync()
        {
            if (ApiUrlCache.TryGetValue(_token, out var cached) && cached.ExpiresUtc > DateTime.UtcNow)
                return cached.Url;

            using var client = CreateClient(BaseUrisUrl);
            using var response = await SendAsync(client, HttpMethod.Get, BaseUrisUrl);
            var baseUris = JsonSerializer.Deserialize<BaseUris>(await response.Content.ReadAsStringAsync(), JsonOptions);
            var apiUrl = $"{baseUris.ApiAccessPoint.TrimEnd('/')}/api/rest/v6/";
            ApiUrlCache[_token] = (apiUrl, DateTime.UtcNow.Add(ApiUrlCacheLifetime));
            return apiUrl;
        }

        // ponytail: one HttpClient per action run, because the proxy depends on the action configuration. Share clients per proxy if socket churn ever matters.
        private HttpClient CreateClient(string url)
        {
            var proxy = _getProxy(url);
            var client = proxy == null ? new HttpClient() : new HttpClient(new HttpClientHandler { Proxy = proxy });
            client.BaseAddress = new Uri(url);
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _token);
            return client;
        }
    }
}

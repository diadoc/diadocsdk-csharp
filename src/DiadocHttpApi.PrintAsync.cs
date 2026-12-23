using System;
using System.Text;
using System.Threading.Tasks;
using Diadoc.Api.Http;
using Diadoc.Api.Proto;
using Diadoc.Api.Proto.Documents;
using Diadoc.Api.Proto.Print;
using JetBrains.Annotations;
using DocumentType = Diadoc.Api.Proto.DocumentType;

namespace Diadoc.Api
{
	public partial class DiadocHttpApi
	{
		[Obsolete("Use GeneratePrintFormFromAttachmentAsync with string documentType parameter")]
		[ItemNotNull]
		public async Task<string> GeneratePrintFormFromAttachmentAsync(string authToken, DocumentType documentType, byte[] content, string fromBoxId = null)
		{
			return await GeneratePrintFormFromAttachmentAsync(authToken, documentType.ToString(), content, fromBoxId).ConfigureAwait(false);
		}

		[ItemNotNull]
		public async Task<string> GeneratePrintFormFromAttachmentAsync(string authToken, string documentType, byte[] content, string fromBoxId = null)
		{
			var qsb = new PathAndQueryBuilder("/GeneratePrintFormFromAttachment")
				.With("documentType", documentType);
			if (!string.IsNullOrEmpty(fromBoxId))
				qsb.AddParameter("fromBoxId", fromBoxId);
			var responseBytes = await PerformHttpRequestAsync(authToken, "POST", qsb.BuildPathAndQuery(), content).ConfigureAwait(false);
			return Encoding.UTF8.GetString(responseBytes);
		}

		[ItemNotNull]
		public Task<AsyncMethodResult> GeneratePrintFormPngFromAttachmentAsync(string authToken, string documentType, byte[] content, string boxId)
		{
			var queryString = new PathAndQueryBuilder("/GeneratePrintFormPngFromAttachment");
			queryString.AddParameter("boxId", boxId);
			queryString.AddParameter("documentType", documentType);
			return PerformHttpRequestAsync<AsyncMethodResult>(authToken, "POST", queryString.ToString(), content);
		}

		[ItemNotNull]
		public Task<PrintFormResult> GeneratePrintFormAsync(string authToken, string boxId, string messageId, string documentId)
		{
			var qsb = new PathAndQueryBuilder("/GeneratePrintForm")
				.With("boxId", boxId)
				.With("messageId", messageId)
				.With("documentId", documentId);
			return GetPrintFormResultAsync(authToken, qsb.BuildPathAndQuery());
		}

		[NotNull]
		public Task<AsyncMethodResult> GeneratePrintFormPngAsync(string authToken, string boxId, string messageId, string documentId)
		{
			var queryString = new PathAndQueryBuilder("/GeneratePrintFormPng");
			queryString.AddParameter("boxId", boxId);
			queryString.AddParameter("messageId", messageId);
			queryString.AddParameter("documentId", documentId);
			return PerformHttpRequestAsync<AsyncMethodResult>(authToken, "POST", queryString.BuildPathAndQuery());
		}	

		[ItemNotNull]
		[Obsolete("Use GetGeneratedPrintFormAsync without `documentType` parameter")]
		public Task<PrintFormResult> GetGeneratedPrintFormAsync(string authToken, DocumentType documentType, string printFormId)
		{
			var qsb = new PathAndQueryBuilder("/GetGeneratedPrintForm")
				.With("documentType", documentType.ToString())
				.With("printFormId", printFormId);
			return GetPrintFormResultAsync(authToken, qsb.BuildPathAndQuery());
		}

		[ItemNotNull]
		public Task<PrintFormResult> GetGeneratedPrintFormAsync(string authToken, string printFormId)
		{
			var qsb = new PathAndQueryBuilder("/GetGeneratedPrintForm")
				.With("printFormId", printFormId);
			return GetPrintFormResultAsync(authToken, qsb.BuildPathAndQuery());
		}

		[ItemNotNull]
		public Task<GeneratedPrintFormResult> GetGeneratedPrintFormResultAsync(string authToken, string boxId, string taskId)
		{
			var queryString = new PathAndQueryBuilder("/GetGeneratedPrintFormResult");
			queryString.AddParameter("boxId", boxId);
			queryString.AddParameter("taskId", taskId);
			return PerformHttpRequestAsync<GeneratedPrintFormResult>(authToken, "GET", queryString.BuildPathAndQuery());
		}

		[ItemNotNull]
		protected async Task<PrintFormResult> GetPrintFormResultAsync([CanBeNull] string authToken, [NotNull] string queryString)
		{
			var request = BuildHttpRequest(authToken, "GET", queryString, null);
			var response = await HttpClient.PerformHttpRequestAsync(request).ConfigureAwait(false);
			return response.RetryAfter.HasValue
				? new PrintFormResult(response.RetryAfter.Value)
				: new PrintFormResult(new PrintFormContent(response.ContentType, response.ContentDispositionFileName, response.Content));
		}

		[ItemNotNull]
		public Task<DocumentProtocolResult> GenerateDocumentProtocolAsync(string authToken, string boxId, string messageId, string documentId)
		{
			var qsb = new PathAndQueryBuilder("/GenerateDocumentProtocol")
				.With("boxId", boxId)
				.With("messageId", messageId)
				.With("documentId", documentId);
			var request = BuildHttpRequest(authToken, "GET", qsb.BuildPathAndQuery(), null);
			return GenerateDocumentProtocolAsync(request);
		}

		[ItemNotNull]
		protected async Task<DocumentProtocolResult> GenerateDocumentProtocolAsync([NotNull] HttpRequest request)
		{
			var response = await HttpClient.PerformHttpRequestAsync(request).ConfigureAwait(false);
			return response.RetryAfter.HasValue
				? new DocumentProtocolResult(response.RetryAfter.Value)
				: new DocumentProtocolResult(Deserialize<DocumentProtocol>(response.Content));
		}
	}
}

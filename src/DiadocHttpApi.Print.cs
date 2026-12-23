using System;
using System.Text;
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
		[Obsolete("Use GeneratePrintFormFromAttachment with string documentType parameter")]
		[NotNull]
		public string GeneratePrintFormFromAttachment(string authToken, DocumentType documentType, byte[] content, string fromBoxId = null)
		{
			return GeneratePrintFormFromAttachment(authToken, documentType.ToString(), content, fromBoxId);
		}

		[NotNull]
		public string GeneratePrintFormFromAttachment(string authToken, string documentType, byte[] content, string fromBoxId = null)
		{
			var queryString = new StringBuilder();
			queryString.AppendFormat("/GeneratePrintFormFromAttachment?documentType={0}", documentType);
			if (!string.IsNullOrEmpty(fromBoxId))
				queryString.AppendFormat("&fromBoxId={0}", fromBoxId);
			var responseBytes = PerformHttpRequest(authToken, "POST", queryString.ToString(), content);
			return Encoding.UTF8.GetString(responseBytes);
		}

		[NotNull]
		public AsyncMethodResult GeneratePrintFormPngFromAttachment(string authToken, string documentType, byte[] content, string boxId)
		{
			var queryString = new PathAndQueryBuilder("/GeneratePrintFormPngFromAttachment");
			queryString.AddParameter("boxId", boxId);
			queryString.AddParameter("documentType", documentType);
			return PerformHttpRequest<AsyncMethodResult>(authToken, "POST", queryString.ToString(), content);
		}

		[NotNull]
		public PrintFormResult GeneratePrintForm(string authToken, string boxId, string messageId, string documentId)
		{
			var queryString = string.Format("/GeneratePrintForm?boxId={0}&messageId={1}&documentId={2}", boxId, messageId, documentId);
			return GetPrintFormResult(authToken, queryString);
		}

		[NotNull]
		public AsyncMethodResult GeneratePrintFormPng(string authToken, string boxId, string messageId, string documentId)
		{
			var queryString = new PathAndQueryBuilder("/GeneratePrintFormPng");
			queryString.AddParameter("boxId", boxId);
			queryString.AddParameter("messageId", messageId);
			queryString.AddParameter("documentId", documentId);
			return PerformHttpRequest<AsyncMethodResult>(authToken, "POST", queryString.BuildPathAndQuery());
		}

		[NotNull]
		[Obsolete("Use GetGeneratedPrintForm without `documentType` parameter")]
		public PrintFormResult GetGeneratedPrintForm(string authToken, DocumentType documentType, string printFormId)
		{
			var queryString = string.Format("/GetGeneratedPrintForm?documentType={0}&printFormId={1}", documentType, printFormId);
			return GetPrintFormResult(authToken, queryString);
		}

		[NotNull]
		public PrintFormResult GetGeneratedPrintForm(string authToken, string printFormId)
		{
			var queryString = string.Format("/GetGeneratedPrintForm?printFormId={0}", printFormId);
			return GetPrintFormResult(authToken, queryString);
		}

		[NotNull]
		public GeneratedPrintFormResult GetGeneratedPrintFormResult(string authToken, string boxId, string taskId)
		{
			var queryString = new PathAndQueryBuilder("/GetGeneratedPrintFormResult");
			queryString.AddParameter("boxId", boxId);
			queryString.AddParameter("taskId", taskId);
			return PerformHttpRequest<GeneratedPrintFormResult>(authToken, "GET", queryString.BuildPathAndQuery());
		}

		[NotNull]
		protected PrintFormResult GetPrintFormResult([CanBeNull] string authToken, [NotNull] string queryString)
		{
			var request = BuildHttpRequest(authToken, "GET", queryString, null);
			var response = HttpClient.PerformHttpRequest(request);
			return response.RetryAfter.HasValue
				? new PrintFormResult(response.RetryAfter.Value)
				: new PrintFormResult(new PrintFormContent(response.ContentType, response.ContentDispositionFileName, response.Content));
		}

		[NotNull]
		public DocumentProtocolResult GenerateDocumentProtocol(string authToken, string boxId, string messageId, string documentId)
		{
			var queryString = string.Format("/GenerateDocumentProtocol?boxId={0}&messageId={1}&documentId={2}", boxId, messageId, documentId);
			var request = BuildHttpRequest(authToken, "GET", queryString, null);
			return GenerateDocumentProtocol(request);
		}

		[NotNull]
		protected DocumentProtocolResult GenerateDocumentProtocol([NotNull] HttpRequest request)
		{
			var response = HttpClient.PerformHttpRequest(request);
			return response.RetryAfter.HasValue
				? new DocumentProtocolResult(response.RetryAfter.Value)
				: new DocumentProtocolResult(Deserialize<DocumentProtocol>(response.Content));
		}
	}
}

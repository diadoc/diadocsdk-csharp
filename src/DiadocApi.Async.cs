using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Diadoc.Api.Constants;
using Diadoc.Api.Proto;
using Diadoc.Api.Proto.Certificates;
using Diadoc.Api.Proto.CounteragentGroups;
using Diadoc.Api.Proto.Docflow;
using Diadoc.Api.Proto.Documents;
using Diadoc.Api.Proto.Documents.Types;
using Diadoc.Api.Proto.Dss;
using Diadoc.Api.Proto.Employees;
using Diadoc.Api.Proto.Employees.PowersOfAttorney;
using Diadoc.Api.Proto.Employees.Subscriptions;
using Diadoc.Api.Proto.Events;
using Diadoc.Api.Proto.FnsParticipants;
using Diadoc.Api.Proto.Forwarding;
using Diadoc.Api.Proto.Invoicing;
using Diadoc.Api.Proto.Invoicing.Signers;
using Diadoc.Api.Proto.KeyValueStorage;
using Diadoc.Api.Proto.Organizations;
using Diadoc.Api.Proto.PowersOfAttorney;
using Diadoc.Api.Proto.Registration;
using Diadoc.Api.Proto.Workflows;
using Diadoc.Api.Proto.DocumentSigning;
using Diadoc.Api.Proto.Print;
using JetBrains.Annotations;
using DocumentType = Diadoc.Api.Proto.DocumentType;
using Employee = Diadoc.Api.Proto.Employees.Employee;
using Departments = Diadoc.Api.Proto.Departments;
using RevocationRequestInfo = Diadoc.Api.Proto.Invoicing.RevocationRequestInfo;
using DocumentHistory = Diadoc.Api.Proto.Documents.DocumentHistory.DocumentHistory;
using DocumentHistoryEmbed = Diadoc.Api.Proto.Documents.DocumentHistory.DocumentHistoryEmbed;

namespace Diadoc.Api
{
	public partial class DiadocApi
	{
		[Obsolete(ObsoleteReasons.UseOidcAuthenticationAsync)]
		public Task<string> AuthenticateAsync(string login, string password, string key = null, string id = null)
		{
			return diadocHttpApi.AuthenticateAsync(login, password, key, id);
		}

		[Obsolete(ObsoleteReasons.UseOidcAuthenticationAsync)]
		public Task<string> AuthenticateByKeyAsync([NotNull] string key, [NotNull] string id)
		{
			if (key == null) throw new ArgumentNullException("key");
			if (id == null) throw new ArgumentNullException("id");
			return diadocHttpApi.AuthenticateByKeyAsync(key, id);
		}

		[Obsolete(ObsoleteReasons.UseOidcAuthenticationAsync)]
		public Task<string> AuthenticateBySidAsync([NotNull] string sid)
		{
			if (sid == null) throw new ArgumentNullException("sid");
			return diadocHttpApi.AuthenticateBySidAsync(sid);
		}

		[Obsolete(ObsoleteReasons.UseOidcAuthenticationAsync)]
		public Task<string> AuthenticateAsync(byte[] certificateBytes, bool useLocalSystemStorage = false)
		{
			if (certificateBytes == null) throw new ArgumentNullException("certificateBytes");
			return diadocHttpApi.AuthenticateAsync(certificateBytes, useLocalSystemStorage);
		}

		[Obsolete(ObsoleteReasons.UseOidcAuthenticationAsync)]
		public Task<string> AuthenticateAsync(string thumbprint, bool useLocalSystemStorage = false)
		{
			if (thumbprint == null) throw new ArgumentNullException("thumbprint");
			return diadocHttpApi.AuthenticateAsync(thumbprint, useLocalSystemStorage);
		}

		[Obsolete(ObsoleteReasons.UseOidcAuthenticationAsync)]
		public Task<string> AuthenticateWithKeyAsync(string thumbprint, bool useLocalSystemStorage = false, string key = null, string id = null, bool autoConfirm = true)
		{
			if (thumbprint == null) throw new ArgumentNullException("thumbprint");
			return diadocHttpApi.AuthenticateWithKeyAsync(thumbprint, useLocalSystemStorage, key, id, autoConfirm);
		}

		[Obsolete(ObsoleteReasons.UseOidcAuthenticationAsync)]
		public Task<string> AuthenticateWithKeyAsync(byte[] certificateBytes, bool useLocalSystemStorage = false, string key = null, string id = null, bool autoConfirm = true)
		{
			if (certificateBytes == null) throw new ArgumentNullException("certificateBytes");
			return diadocHttpApi.AuthenticateWithKeyAsync(certificateBytes, useLocalSystemStorage, key, id, autoConfirm);
		}

		[Obsolete(ObsoleteReasons.UseOidcAuthenticationAsync)]
		public Task<string> AuthenticateWithKeyConfirmAsync(byte[] certificateBytes, string token, bool saveBinding = false)
		{
			if (certificateBytes == null) throw new ArgumentNullException("certificateBytes");
			if (string.IsNullOrEmpty(token)) throw new ArgumentNullException("token");
			return diadocHttpApi.AuthenticateWithKeyConfirmAsync(certificateBytes, token, saveBinding);
		}

		[Obsolete(ObsoleteReasons.UseOidcAuthenticationAsync)]
		public Task<string> AuthenticateWithKeyConfirmAsync(string thumbprint, string token, bool saveBinding = false)
		{
			if (thumbprint == null) throw new ArgumentNullException("thumbprint");
			if (string.IsNullOrEmpty(token)) throw new ArgumentNullException("token");
			return diadocHttpApi.AuthenticateWithKeyConfirmAsync(thumbprint, token, saveBinding);
		}

		public Task<string> AuthenticateWithOidcAsync(string refreshToken)
		{
			if (refreshToken == null) throw new ArgumentNullException("refreshToken");
			return diadocHttpApi.AuthenticateWithOidcAsync(refreshToken);
		}

		[Obsolete("Use GetMyEmployee()")]
		public Task<OrganizationUserPermissions> GetMyPermissionsAsync(string authToken, string orgId)
		{
			if (authToken == null) throw new ArgumentNullException("authToken");
			if (orgId == null) throw new ArgumentNullException("orgId");
			return diadocHttpApi.GetMyPermissionsAsync(authToken, orgId);
		}

		public Task<OrganizationList> GetMyOrganizationsAsync(string authToken, bool autoRegister = true)
		{
			if (authToken == null) throw new ArgumentNullException("authToken");
			return diadocHttpApi.GetMyOrganizationsAsync(authToken, autoRegister);
		}

		[Obsolete("Use GetMyUserV2Async()")]
		public Task<User> GetMyUserAsync(string authToken)
		{
			if (authToken == null) throw new ArgumentNullException("authToken");
			return diadocHttpApi.GetMyUserAsync(authToken);
		}

		public Task<UserV2> GetMyUserV2Async(string authToken)
		{
			if (authToken == null) throw new ArgumentNullException("authToken");
			return diadocHttpApi.GetMyUserV2Async(authToken);
		}

		public Task<CertificateList> GetMyCertificatesAsync(string authToken, string boxId, bool includeGoskeyCertificates = false)
		{
			if (authToken == null) throw new ArgumentNullException("authToken");
			if (boxId == null) throw new ArgumentNullException("boxId");
			return diadocHttpApi.GetMyCertificatesAsync(authToken, boxId, includeGoskeyCertificates);
		}

		public Task<OrganizationList> GetOrganizationsByInnKppAsync(string inn, string kpp, bool includeRelations = false)
		{
			if (inn == null) throw new ArgumentNullException("inn");
			return diadocHttpApi.GetOrganizationsByInnKppAsync(inn, kpp, includeRelations);
		}

		public Task<OrganizationList> GetOrganizationsByInnKppAsync(string authToken, string inn, string kpp, bool includeRelations = false)
		{
			if (authToken == null) throw new ArgumentNullException(nameof(authToken));
			if (inn == null) throw new ArgumentNullException(nameof(inn));
			return diadocHttpApi.GetOrganizationsByInnKppAsync(authToken, inn, kpp, includeRelations);
		}

		public Task<OrganizationList> GetOrganizationsByForeignTaxpayerCodeAsync(string foreignTaxpayerCode, bool includeRelations = false)
		{
			if (foreignTaxpayerCode == null) throw new ArgumentNullException(nameof(foreignTaxpayerCode));
			return diadocHttpApi.GetOrganizationsByForeignTaxpayerCodeAsync(foreignTaxpayerCode, includeRelations);
		}

		public Task<OrganizationList> GetOrganizationsByForeignTaxpayerCodeAsync(string authToken, string foreignTaxpayerCode, bool includeRelations = false)
		{
			if (authToken == null) throw new ArgumentNullException(nameof(authToken));
			if (foreignTaxpayerCode == null) throw new ArgumentNullException(nameof(foreignTaxpayerCode));
			return diadocHttpApi.GetOrganizationsByForeignTaxpayerCodeAsync(authToken, foreignTaxpayerCode, includeRelations);
		}

		public Task<Organization> GetOrganizationByIdAsync(string orgId)
		{
			if (orgId == null) throw new ArgumentNullException("orgId");
			return diadocHttpApi.GetOrganizationByIdAsync(orgId);
		}

		public Task<Organization> GetOrganizationByIdAsync(string authToken, string orgId)
		{
			if (authToken == null) throw new ArgumentNullException(nameof(authToken));
			if (orgId == null) throw new ArgumentNullException(nameof(orgId));
			return diadocHttpApi.GetOrganizationByIdAsync(authToken, orgId);
		}

		public Task<Organization> GetOrganizationByBoxIdAsync(string boxId)
		{
			if (boxId == null) throw new ArgumentNullException("boxId");
			return diadocHttpApi.GetOrganizationByBoxIdAsync(boxId);
		}

		public Task<Organization> GetOrganizationByBoxIdAsync(string authToken, string boxId)
		{
			if (authToken == null) throw new ArgumentNullException(nameof(authToken));
			if (boxId == null) throw new ArgumentNullException(nameof(boxId));
			return diadocHttpApi.GetOrganizationByBoxIdAsync(authToken, boxId);
		}

		public Task<Organization> GetOrganizationByFnsParticipantIdAsync(string fnsParticipantId)
		{
			if (fnsParticipantId == null) throw new ArgumentException("fnsParticipantId");
			return diadocHttpApi.GetOrganizationByFnsParticipantIdAsync(fnsParticipantId);
		}

		public Task<Organization> GetOrganizationByFnsParticipantIdAsync(string authToken, string fnsParticipantId)
		{
			if (authToken == null) throw new ArgumentNullException(nameof(authToken));
			if (fnsParticipantId == null) throw new ArgumentNullException(nameof(fnsParticipantId));
			return diadocHttpApi.GetOrganizationByFnsParticipantIdAsync(authToken, fnsParticipantId);
		}

		public Task<Organization> GetOrganizationByInnKppAsync(string inn, string kpp)
		{
			if (inn == null) throw new ArgumentException("inn");
			return diadocHttpApi.GetOrganizationByInnKppAsync(inn, kpp);
		}

		public Task<Organization> GetOrganizationByInnKppAsync(string authToken, string inn, string kpp)
		{
			if (authToken == null) throw new ArgumentNullException(nameof(authToken));
			if (inn == null) throw new ArgumentNullException(nameof(inn));
			return diadocHttpApi.GetOrganizationByInnKppAsync(authToken, inn, kpp);
		}

		public Task<Organization> GetOrganizationByForeignTaxpayerCodeAsync(string foreignTaxpayerCode)
		{
			if (foreignTaxpayerCode == null) throw new ArgumentNullException(nameof(foreignTaxpayerCode));
			return diadocHttpApi.GetOrganizationByForeignTaxpayerCodeAsync(foreignTaxpayerCode);
		}

		public Task<Organization> GetOrganizationByForeignTaxpayerCodeAsync(string authToken, string foreignTaxpayerCode)
		{
			if (authToken == null) throw new ArgumentNullException(nameof(authToken));
			if (foreignTaxpayerCode == null) throw new ArgumentNullException(nameof(foreignTaxpayerCode));
			return diadocHttpApi.GetOrganizationByForeignTaxpayerCodeAsync(authToken, foreignTaxpayerCode);
		}

		public Task<Organization> GetOrCreateRoamingOrganizationByFnsParticipantIdAsync(string authToken, string myBoxId,
			GetOrCreateRoamingOrganizationByFnsParticipantIdRequest request)
		{
			if (authToken == null) throw new ArgumentNullException(nameof(authToken));
			if (myBoxId == null) throw new ArgumentNullException(nameof(myBoxId));
			if (request == null) throw new ArgumentNullException(nameof(request));
			return diadocHttpApi.GetOrCreateRoamingOrganizationByFnsParticipantIdAsync(authToken, myBoxId, request);
		}

		public Task<SearchFnsParticipantsResponse> SearchFnsParticipantsAsync(string authToken, string myBoxId, SearchFnsParticipantsRequest request)
		{
			if (authToken == null) throw new ArgumentNullException(nameof(authToken));
			if (myBoxId == null) throw new ArgumentNullException(nameof(myBoxId));
			if (request == null) throw new ArgumentNullException(nameof(request));
			return diadocHttpApi.SearchFnsParticipantsAsync(authToken, myBoxId, request);
		}

		public Task<RoamingOperatorList> GetRoamingOperatorsAsync(string authToken, string boxId)
		{
			return diadocHttpApi.GetRoamingOperatorsAsync(authToken, boxId);
		}

		public Task<Box> GetBoxAsync(string boxId)
		{
			if (boxId == null) throw new ArgumentNullException("boxId");
			return diadocHttpApi.GetBoxAsync(boxId);
		}

		public Task<Box> GetBoxAsync(string authToken, string boxId)
		{
			if (authToken == null) throw new ArgumentNullException(nameof(authToken));
			if (boxId == null) throw new ArgumentNullException(nameof(boxId));
			return diadocHttpApi.GetBoxAsync(authToken, boxId);
		}

		[Obsolete("Use a similar method with boxId: GetDepartmentV2Async()")]
		public Task<Department> GetDepartmentAsync(string authToken, string orgId, string departmentId)
		{
			if (authToken == null) throw new ArgumentNullException("authToken");
			if (orgId == null) throw new ArgumentNullException("orgId");
			if (departmentId == null) throw new ArgumentNullException("departmentId");
			return diadocHttpApi.GetDepartmentAsync(authToken, orgId, departmentId);
		}

		public Task<Department> GetDepartmentV2Async(string authToken, string boxId, string departmentId)
		{
			if (authToken == null) throw new ArgumentNullException("authToken");
			if (boxId == null) throw new ArgumentNullException("boxId");
			if (departmentId == null) throw new ArgumentNullException("departmentId");
			return diadocHttpApi.GetDepartmentV2Async(authToken, boxId, departmentId);
		}

		public Task<OrganizationFeatures> GetOrganizationFeaturesAsync(string authToken, string boxId)
		{
			if (authToken == null) throw new ArgumentNullException("authToken");
			if (boxId == null) throw new ArgumentNullException("boxId");
			return diadocHttpApi.GetOrganizationFeaturesAsync(authToken, boxId);
		}

		[Obsolete("Use GetNewEventsV8Async()")]
		public Task<BoxEventList> GetNewEventsAsync(
			string authToken,
			string boxId,
			string afterEventId = null,
			string afterIndexKey = null,
			string departmentId = null,
			string[] messageTypes = null,
			string[] typeNamedIds = null,
			string[] documentDirections = null,
			long? timestampFromTicks = null,
			long? timestampToTicks = null,
			string counteragentBoxId = null,
			string orderBy = null,
			int? limit = null)
		{
			if (authToken == null) throw new ArgumentNullException("authToken");
			if (boxId == null) throw new ArgumentNullException("boxId");
			return diadocHttpApi.GetNewEventsAsync(authToken, boxId, afterEventId, afterIndexKey, departmentId, messageTypes, typeNamedIds, documentDirections, timestampFromTicks,
				timestampToTicks, counteragentBoxId, orderBy, limit);
		}

		public Task<BoxEventList> GetNewEventsV8Async(
			string authToken,
			string boxId,
			string afterEventId = null,
			string afterIndexKey = null,
			string departmentId = null,
			string[] messageTypes = null,
			string[] typeNamedIds = null,
			string[] documentDirections = null,
			long? timestampFromTicks = null,
			long? timestampToTicks = null,
			string counteragentBoxId = null,
			string orderBy = null,
			int? limit = null)
		{
			if (authToken == null) throw new ArgumentNullException("authToken");
			if (boxId == null) throw new ArgumentNullException("boxId");
			return diadocHttpApi.GetNewEventsV8Async(authToken, boxId, afterEventId, afterIndexKey, departmentId, messageTypes, typeNamedIds, documentDirections,
				timestampFromTicks, timestampToTicks, counteragentBoxId, orderBy, limit);
		}

		[Obsolete("Use GetEventV3Async()")]
		public Task<BoxEvent> GetEventAsync(string authToken, string boxId, string eventId)
		{
			if (authToken == null) throw new ArgumentNullException("authToken");
			if (boxId == null) throw new ArgumentNullException("boxId");
			if (eventId == null) throw new ArgumentNullException("eventId");
			return diadocHttpApi.GetEventAsync(authToken, boxId, eventId);
		}

		public Task<BoxEvent> GetEventV3Async(string authToken, string boxId, string eventId)
		{
			if (authToken == null) throw new ArgumentNullException("authToken");
			if (boxId == null) throw new ArgumentNullException("boxId");
			if (eventId == null) throw new ArgumentNullException("eventId");
			return diadocHttpApi.GetEventV3Async(authToken, boxId, eventId);
		}

		public Task<MessageValidationResult> CanPostMessageAsync(string authToken, MessageToPostPrototype prototype)
		{
			if (authToken == null) throw new ArgumentNullException("authToken");
			if (prototype == null) throw new ArgumentNullException("prototype");
			return diadocHttpApi.CanPostMessageAsync(authToken, prototype);
		}

		public Task<Message> PostMessageAsync(string authToken, MessageToPost msg, string operationId = null)
		{
			if (authToken == null) throw new ArgumentNullException("authToken");
			if (msg == null) throw new ArgumentNullException("msg");
			return diadocHttpApi.PostMessageAsync(authToken, msg, operationId);
		}

		public Task<Template> PostTemplateAsync(string authToken, TemplateToPost template, string operationId = null)
		{
			if (authToken == null) throw new ArgumentNullException("authToken");
			if (template == null) throw new ArgumentNullException("template");
			return diadocHttpApi.PostTemplateAsync(authToken, template, operationId);
		}

		public Task<SigningResponse> PostMessageToSignAsync(string authToken, MessageToPost msg)
		{
			if (authToken == null) throw new ArgumentNullException("authToken");
			if (msg == null) throw new ArgumentNullException("msg");
			return diadocHttpApi.PostMessageToSignAsync(authToken, msg);
		}

		public Task<Message> TransformTemplateToMessageAsync(string authToken, TemplateTransformationToPost templateTransformation, string operationId = null)
		{
			if (authToken == null) throw new ArgumentNullException("authToken");
			if (templateTransformation == null) throw new ArgumentNullException("templateTransformation");
			return diadocHttpApi.TransformTemplateToMessageAsync(authToken, templateTransformation, operationId);
		}

		[Obsolete("Use PostMessagePatchV4Async()")]
		public Task<MessagePatch> PostMessagePatchAsync(string authToken, MessagePatchToPost patch, string operationId = null)
		{
			if (authToken == null) throw new ArgumentNullException("authToken");
			if (patch == null) throw new ArgumentNullException("patch");
			return diadocHttpApi.PostMessagePatchAsync(authToken, patch, operationId);
		}

		public Task<MessagePatch> PostMessagePatchV4Async(string authToken, MessagePatchToPostV2 patch, string operationId = null)
		{
			if (authToken == null) throw new ArgumentNullException("authToken");
			if (patch == null) throw new ArgumentNullException("patch");
			return diadocHttpApi.PostMessagePatchV4Async(authToken, patch, operationId);
		}

		public Task<MessagePatch> PostTemplatePatchAsync(string authToken, string boxId, string templateId, TemplatePatchToPost patch, string operationId = null)
		{
			if (authToken == null) throw new ArgumentNullException("authToken");
			if (boxId == null) throw new ArgumentNullException("boxId");
			if (templateId == null) throw new ArgumentNullException("templateId");
			if (patch == null) throw new ArgumentNullException("patch");
			return diadocHttpApi.PostTemplatePatchAsync(authToken, boxId, templateId, patch, operationId);
		}

		public Task<SigningResponse> PostMessagePatchToSignAsync(string authToken, MessagePatchToPostV2 patch)
		{
			if (authToken == null) throw new ArgumentNullException("authToken");
			if (patch == null) throw new ArgumentNullException("patch");
			return diadocHttpApi.PostMessagePatchToSignAsync(authToken, patch);
		}

		public Task PostRoamingNotificationAsync(string authToken, RoamingNotificationToPost notification)
		{
			if (authToken == null) throw new ArgumentNullException("authToken");
			if (notification == null) throw new ArgumentNullException("notification");
			return diadocHttpApi.PostRoamingNotificationAsync(authToken, notification);
		}

		public Task DeleteAsync(string authToken, string boxId, string messageId, string documentId)
		{
			if (authToken == null) throw new ArgumentNullException("authToken");
			if (boxId == null) throw new ArgumentNullException("boxId");
			if (messageId == null) throw new ArgumentNullException("messageId");
			return diadocHttpApi.DeleteAsync(authToken, boxId, messageId, documentId);
		}

		public Task RestoreAsync(string authToken, string boxId, string messageId, string documentId)
		{
			if (authToken == null) throw new ArgumentNullException("authToken");
			if (boxId == null) throw new ArgumentNullException("boxId");
			if (messageId == null) throw new ArgumentNullException("messageId");
			return diadocHttpApi.RestoreAsync(authToken, boxId, messageId, documentId);
		}

		public Task MoveDocumentsAsync(string authToken, DocumentsMoveOperation query)
		{
			if (authToken == null) throw new ArgumentNullException("authToken");
			if (query == null) throw new ArgumentNullException("query");
			return diadocHttpApi.MoveDocumentsAsync(authToken, query);
		}

		public Task<byte[]> GetEntityContentAsync(string authToken, string boxId, string messageId, string entityId)
		{
			if (authToken == null) throw new ArgumentNullException("authToken");
			if (boxId == null) throw new ArgumentNullException("boxId");
			if (messageId == null) throw new ArgumentNullException("messageId");
			if (entityId == null) throw new ArgumentNullException("entityId");
			return diadocHttpApi.GetEntityContentAsync(authToken, boxId, messageId, entityId);
		}

		[Obsolete("Use GenerateReceiptXmlV2Async()")]
		public Task<GeneratedFile> GenerateDocumentReceiptXmlAsync(string authToken, string boxId, string messageId, string attachmentId, Signer signer)
		{
			if (boxId == null) throw new ArgumentNullException("boxId");
			if (messageId == null) throw new ArgumentNullException("messageId");
			if (attachmentId == null) throw new ArgumentNullException("attachmentId");
			if (signer == null) throw new ArgumentNullException("signer");
			return diadocHttpApi.GenerateReceiptXmlAsync(authToken, boxId, messageId, attachmentId, signer);
		}

		[Obsolete("Use GenerateReceiptXmlV2Async()")]
		public Task<GeneratedFile> GenerateInvoiceDocumentReceiptXmlAsync(string authToken, string boxId, string messageId, string attachmentId, Signer signer)
		{
			if (boxId == null) throw new ArgumentNullException("boxId");
			if (messageId == null) throw new ArgumentNullException("messageId");
			if (attachmentId == null) throw new ArgumentNullException("attachmentId");
			if (signer == null) throw new ArgumentNullException("signer");
			return diadocHttpApi.GenerateReceiptXmlAsync(authToken, boxId, messageId, attachmentId, signer);
		}

		[Obsolete("Use GenerateReceiptXmlV2Async()")]
		public Task<GeneratedFile> GenerateReceiptXmlAsync(string authToken, string boxId, string messageId, string attachmentId, Signer signer)
		{
			if (boxId == null) throw new ArgumentNullException("boxId");
			if (messageId == null) throw new ArgumentNullException("messageId");
			if (attachmentId == null) throw new ArgumentNullException("attachmentId");
			if (signer == null) throw new ArgumentNullException("signer");
			return diadocHttpApi.GenerateReceiptXmlAsync(authToken, boxId, messageId, attachmentId, signer);
		}

		public Task<GeneratedFile> GenerateReceiptXmlV2Async(string authToken, string boxId, ReceiptGenerationRequestV2 receiptGenerationRequest)
		{
			if (boxId == null) throw new ArgumentNullException("boxId");
			if (receiptGenerationRequest == null) throw new ArgumentNullException("receiptGenerationRequest");
			return diadocHttpApi.GenerateReceiptXmlV2Async(authToken, boxId, receiptGenerationRequest);
		}

		[Obsolete("Use GenerateInvoiceCorrectionRequestXmlV2Async()")]
		public Task<GeneratedFile> GenerateInvoiceCorrectionRequestXmlAsync(
			string authToken,
			string boxId,
			string messageId,
			string attachmentId,
			InvoiceCorrectionRequestInfo correctionInfo)
		{
			if (boxId == null) throw new ArgumentNullException("boxId");
			if (messageId == null) throw new ArgumentNullException("messageId");
			if (attachmentId == null) throw new ArgumentNullException("attachmentId");
			return diadocHttpApi.GenerateInvoiceCorrectionRequestXmlAsync(authToken, boxId, messageId, attachmentId, correctionInfo);
		}

		public Task<GeneratedFile> GenerateInvoiceCorrectionRequestXmlV2Async(
			string authToken,
			string boxId,
			InvoiceCorrectionRequestGenerationRequestV2 invoiceCorrectionRequestGenerationRequest)
		{
			if (boxId == null) throw new ArgumentNullException("boxId");
			return diadocHttpApi.GenerateInvoiceCorrectionRequestXmlV2Async(authToken, boxId, invoiceCorrectionRequestGenerationRequest);
		}

		public Task<GeneratedFile> GenerateRevocationRequestXmlAsync(string authToken, string boxId, string messageId,
			string attachmentId, RevocationRequestInfo revocationRequestInfo, string contentTypeId = null, string participantId = null)
		{
			if (boxId == null) throw new ArgumentNullException("boxId");
			if (messageId == null) throw new ArgumentNullException("messageId");
			if (attachmentId == null) throw new ArgumentNullException("attachmentId");
			return diadocHttpApi.GenerateRevocationRequestXmlAsync(authToken, boxId, messageId, attachmentId, revocationRequestInfo, contentTypeId, participantId);
		}

		[Obsolete("Use GenerateSignatureRejectionXmlV2Async()")]
		public Task<GeneratedFile> GenerateSignatureRejectionXmlAsync(
			string authToken,
			string boxId,
			string messageId,
			string attachmentId,
			SignatureRejectionInfo signatureRejectionInfo)
		{
			if (boxId == null) throw new ArgumentNullException("boxId");
			if (messageId == null) throw new ArgumentNullException("messageId");
			if (attachmentId == null) throw new ArgumentNullException("attachmentId");
			return diadocHttpApi.GenerateSignatureRejectionXmlAsync(authToken, boxId, messageId, attachmentId, signatureRejectionInfo);
		}

		public Task<GeneratedFile> GenerateSignatureRejectionXmlV2Async(string authToken, string boxId, SignatureRejectionGenerationRequestV2 signatureRejectionGenerationRequest)
		{
			if (boxId == null) throw new ArgumentNullException("boxId");
			return diadocHttpApi.GenerateSignatureRejectionXmlV2Async(authToken, boxId, signatureRejectionGenerationRequest);
		}

		public Task<InvoiceCorrectionRequestInfo> GetInvoiceCorrectionRequestInfoAsync(string authToken, string boxId, string messageId,
			string entityId)
		{
			if (boxId == null) throw new ArgumentNullException("boxId");
			if (messageId == null) throw new ArgumentNullException("messageId");
			if (entityId == null) throw new ArgumentNullException("entityId");
			return diadocHttpApi.GetInvoiceCorrectionRequestInfoAsync(authToken, boxId, messageId, entityId);
		}

		[Obsolete("Use GenerateTitleXmlAsync()")]
		public Task<GeneratedFile> GenerateInvoiceXmlAsync(string authToken, InvoiceInfo invoiceInfo, bool disableValidation = false)
		{
			if (invoiceInfo == null) throw new ArgumentNullException("invoiceInfo");
			return diadocHttpApi.GenerateInvoiceXmlAsync(authToken, invoiceInfo, disableValidation);
		}

		[Obsolete("Use GenerateTitleXmlAsync()")]
		public Task<GeneratedFile> GenerateInvoiceRevisionXmlAsync(string authToken, InvoiceInfo invoiceRevisionInfo,
			bool disableValidation = false)
		{
			if (invoiceRevisionInfo == null) throw new ArgumentNullException("invoiceRevisionInfo");
			return diadocHttpApi.GenerateInvoiceRevisionXmlAsync(authToken, invoiceRevisionInfo, disableValidation);
		}

		[Obsolete("Use GenerateTitleXmlAsync()")]
		public Task<GeneratedFile> GenerateInvoiceCorrectionXmlAsync(string authToken, InvoiceCorrectionInfo invoiceCorrectionInfo,
			bool disableValidation = false)
		{
			if (invoiceCorrectionInfo == null) throw new ArgumentNullException("invoiceCorrectionInfo");
			return diadocHttpApi.GenerateInvoiceCorrectionXmlAsync(authToken, invoiceCorrectionInfo, disableValidation);
		}

		[Obsolete("Use GenerateTitleXmlAsync()")]
		public Task<GeneratedFile> GenerateInvoiceCorrectionRevisionXmlAsync(string authToken,
			InvoiceCorrectionInfo invoiceCorrectionRevision, bool disableValidation = false)
		{
			if (invoiceCorrectionRevision == null) throw new ArgumentNullException("invoiceCorrectionRevision");
			return diadocHttpApi.GenerateInvoiceCorrectionRevisionXmlAsync(authToken, invoiceCorrectionRevision, disableValidation);
		}

		[Obsolete("Use GenerateTitleXmlAsync()")]
		public Task<GeneratedFile> GenerateTorg12XmlForSellerAsync(string authToken, Torg12SellerTitleInfo sellerInfo, bool disableValidation = false)
		{
			if (sellerInfo == null) throw new ArgumentNullException("sellerInfo");
			return diadocHttpApi.GenerateTorg12XmlForSellerAsync(authToken, sellerInfo, disableValidation);
		}

		[Obsolete("Use GenerateTitleXmlAsync()")]
		public Task<GeneratedFile> GenerateTovTorg551XmlForSellerAsync(string authToken, TovTorgSellerTitleInfo sellerInfo, bool disableValidation = false)
		{
			if (sellerInfo == null) throw new ArgumentNullException("sellerInfo");
			return diadocHttpApi.GenerateTovTorg551XmlForSellerAsync(authToken, sellerInfo, disableValidation);
		}

		[Obsolete("Use GenerateTitleXmlAsync()")]
		public Task<GeneratedFile> GenerateTorg12XmlForBuyerAsync(string authToken, Torg12BuyerTitleInfo buyerInfo, string boxId, string sellerTitleMessageId,
			string sellerTitleAttachmentId)
		{
			if (buyerInfo == null) throw new ArgumentNullException("buyerInfo");
			return diadocHttpApi.GenerateTorg12XmlForBuyerAsync(authToken, buyerInfo, boxId, sellerTitleMessageId, sellerTitleAttachmentId);
		}

		[Obsolete("Use GenerateTitleXmlAsync()")]
		public Task<GeneratedFile> GenerateTovTorg551XmlForBuyerAsync(string authToken, TovTorgBuyerTitleInfo buyerInfo, string boxId, string sellerTitleMessageId,
			string sellerTitleAttachmentId, string documentVersion = null)
		{
			if (buyerInfo == null) throw new ArgumentNullException("buyerInfo");
			return diadocHttpApi.GenerateTovTorg551XmlForBuyerAsync(authToken, buyerInfo, boxId, sellerTitleMessageId, sellerTitleAttachmentId, documentVersion);
		}

		[Obsolete("Use GenerateTitleXmlAsync()")]
		public Task<GeneratedFile> GenerateAcceptanceCertificateXmlForSellerAsync(string authToken,
			AcceptanceCertificateSellerTitleInfo sellerInfo, bool disableValidation = false)
		{
			if (sellerInfo == null) throw new ArgumentNullException("sellerInfo");
			return diadocHttpApi.GenerateAcceptanceCertificateXmlForSellerAsync(authToken, sellerInfo, disableValidation);
		}

		[Obsolete("Use GenerateTitleXmlAsync()")]
		public Task<GeneratedFile> GenerateAcceptanceCertificateXmlForBuyerAsync(string authToken,
			AcceptanceCertificateBuyerTitleInfo buyerInfo, string boxId, string sellerTitleMessageId,
			string sellerTitleAttachmentId)
		{
			if (buyerInfo == null) throw new ArgumentNullException("buyerInfo");
			return diadocHttpApi.GenerateAcceptanceCertificateXmlForBuyerAsync(authToken, buyerInfo, boxId, sellerTitleMessageId,
				sellerTitleAttachmentId);
		}

		[Obsolete("Use GenerateTitleXmlAsync()")]
		public Task<GeneratedFile> GenerateAcceptanceCertificate552XmlForSellerAsync(string authToken, AcceptanceCertificate552SellerTitleInfo sellerInfo,
			bool disableValidation = false)
		{
			if (sellerInfo == null) throw new ArgumentNullException("sellerInfo");
			return diadocHttpApi.GenerateAcceptanceCertificate552XmlForSellerAsync(authToken, sellerInfo, disableValidation);
		}

		[Obsolete("Use GenerateTitleXmlAsync()")]
		public Task<GeneratedFile> GenerateAcceptanceCertificate552XmlForBuyerAsync(string authToken, AcceptanceCertificate552BuyerTitleInfo buyerInfo, string boxId,
			string sellerTitleMessageId, string sellerTitleAttachmentId)
		{
			if (buyerInfo == null) throw new ArgumentNullException("buyerInfo");
			return diadocHttpApi.GenerateAcceptanceCertificate552XmlForBuyerAsync(authToken, buyerInfo, boxId, sellerTitleMessageId,
				sellerTitleAttachmentId);
		}

		[Obsolete("Use GenerateTitleXmlAsync()")]
		public Task<GeneratedFile> GenerateUniversalTransferDocumentXmlForSellerAsync(
			string authToken,
			UniversalTransferDocumentSellerTitleInfo sellerInfo,
			bool disableValidation = false,
			string documentVersion = null)
		{
			if (sellerInfo == null) throw new ArgumentNullException("sellerInfo");
			return diadocHttpApi.GenerateUniversalTransferDocumentXmlForSellerAsync(authToken, sellerInfo, disableValidation, documentVersion);
		}

		[Obsolete("Use GenerateTitleXmlAsync()")]
		public Task<GeneratedFile> GenerateUniversalCorrectionDocumentXmlForSellerAsync(
			string authToken,
			UniversalCorrectionDocumentSellerTitleInfo sellerInfo,
			bool disableValidation = false,
			string documentVersion = null)
		{
			if (sellerInfo == null) throw new ArgumentNullException("sellerInfo");
			return diadocHttpApi.GenerateUniversalCorrectionDocumentXmlForSellerAsync(authToken, sellerInfo, disableValidation, documentVersion);
		}

		[Obsolete("Use GenerateTitleXmlAsync()")]
		public Task<GeneratedFile> GenerateUniversalTransferDocumentXmlForBuyerAsync(string authToken, UniversalTransferDocumentBuyerTitleInfo buyerInfo,
			string boxId, string sellerTitleMessageId, string sellerTitleAttachmentId)
		{
			if (buyerInfo == null) throw new ArgumentNullException("buyerInfo");
			return diadocHttpApi.GenerateUniversalTransferDocumentXmlForBuyerAsync(authToken, buyerInfo, boxId, sellerTitleMessageId, sellerTitleAttachmentId);
		}

		public Task<GeneratedFile> GenerateTitleXmlAsync(string authToken, string boxId, string documentTypeNamedId, string documentFunction, string documentVersion,
			int titleIndex, byte[] userContractData, bool disableValidation = false, string editingSettingId = null,
			string letterId = null, string documentId = null)
		{
			if (authToken == null) throw new ArgumentNullException("authToken");
			if (boxId == null) throw new ArgumentNullException("boxId");
			if (documentTypeNamedId == null) throw new ArgumentNullException("documentTypeNamedId");
			if (documentFunction == null) throw new ArgumentNullException("documentFunction");
			if (documentVersion == null) throw new ArgumentNullException("documentVersion");
			if (userContractData == null) throw new ArgumentNullException("userContractData");

			return diadocHttpApi.GenerateTitleXmlAsync(
				authToken,
				boxId,
				documentTypeNamedId,
				documentFunction,
				documentVersion,
				titleIndex,
				userContractData,
				disableValidation,
				editingSettingId,
				letterId,
				documentId);
		}

		[Obsolete("Use GenerateTitleXmlAsync()")]
		public Task<GeneratedFile> GenerateSenderTitleXmlAsync(string authToken, string boxId, string documentTypeNamedId, string documentFunction, string documentVersion,
			byte[] userContractData, bool disableValidation = false, string editingSettingId = null)
		{
			if (authToken == null) throw new ArgumentNullException("authToken");
			if (boxId == null) throw new ArgumentNullException("boxId");
			if (documentTypeNamedId == null) throw new ArgumentNullException("documentTypeNamedId");
			if (documentFunction == null) throw new ArgumentNullException("documentFunction");
			if (documentVersion == null) throw new ArgumentNullException("documentVersion");
			if (userContractData == null) throw new ArgumentNullException("userContractData");
			return diadocHttpApi.GenerateSenderTitleXmlAsync(authToken, boxId, documentTypeNamedId, documentFunction, documentVersion, userContractData, disableValidation,
				editingSettingId);
		}

		[Obsolete("Use GenerateTitleXmlAsync()")]
		public Task<GeneratedFile> GenerateRecipientTitleXmlAsync(string authToken, string boxId, string senderTitleMessageId, string senderTitleAttachmentId,
			byte[] userContractData, string documentVersion = null)
		{
			if (userContractData == null) throw new ArgumentNullException("userContractData");
			if (senderTitleMessageId == null) throw new ArgumentNullException("senderTitleMessageId");
			if (senderTitleAttachmentId == null) throw new ArgumentNullException("senderTitleAttachmentId");
			return diadocHttpApi.GenerateRecipientTitleXmlAsync(authToken, boxId, senderTitleMessageId, senderTitleAttachmentId, userContractData);
		}

		public Task<GeneratedFile> GenerateUniversalMessageAsync(string authToken, string boxId, string messageId, string attachmentId, byte[] userContractData)
		{
			if (authToken == null) throw new ArgumentNullException(nameof(authToken));
			if (boxId == null) throw new ArgumentNullException(nameof(boxId));
			if (messageId == null) throw new ArgumentNullException(nameof(messageId));
			if (attachmentId == null) throw new ArgumentNullException(nameof(attachmentId));
			if (userContractData == null) throw new ArgumentNullException(nameof(userContractData));
			return diadocHttpApi.GenerateUniversalMessageAsync(authToken, boxId, messageId, attachmentId, userContractData);
		}

		public Task<byte[]> GenerateTtGisFixationCancellationRequestAsync(string authToken, string boxId, string messageId, string documentId)
		{
			if (authToken == null) throw new ArgumentNullException(nameof(authToken));
			if (boxId == null) throw new ArgumentNullException(nameof(boxId));
			if (messageId == null) throw new ArgumentNullException(nameof(messageId));
			if (documentId == null) throw new ArgumentNullException(nameof(documentId));
			return diadocHttpApi.GenerateTtGisFixationCancellationRequestAsync(authToken, boxId, messageId, documentId);
		}

		[Obsolete("Use GetMessageV6Async()")]
		public Task<Message> GetMessageAsync(string authToken, string boxId, string messageId, bool withOriginalSignature = false, bool injectEntityContent = false)
		{
			if (authToken == null) throw new ArgumentNullException("authToken");
			if (boxId == null) throw new ArgumentNullException("boxId");
			if (messageId == null) throw new ArgumentNullException("messageId");
			return diadocHttpApi.GetMessageAsync(authToken, boxId, messageId, withOriginalSignature, injectEntityContent);
		}

		public Task<Message> GetMessageV6Async(string authToken, string boxId, string messageId, bool withOriginalSignature = false, bool injectEntityContent = false)
		{
			if (authToken == null) throw new ArgumentNullException("authToken");
			if (boxId == null) throw new ArgumentNullException("boxId");
			if (messageId == null) throw new ArgumentNullException("messageId");
			return diadocHttpApi.GetMessageV6Async(authToken, boxId, messageId, withOriginalSignature, injectEntityContent);
		}

		[Obsolete("Use GetMessageV6Async()")]
		public Task<Message> GetMessageAsync(string authToken, string boxId, string messageId, string entityId, bool withOriginalSignature = false,
			bool injectEntityContent = false)
		{
			if (authToken == null) throw new ArgumentNullException("authToken");
			if (boxId == null) throw new ArgumentNullException("boxId");
			if (messageId == null) throw new ArgumentNullException("messageId");
			if (entityId == null) throw new ArgumentNullException("entityId");
			return diadocHttpApi.GetMessageAsync(authToken, boxId, messageId, entityId, withOriginalSignature, injectEntityContent);
		}

		public Task<Message> GetMessageV6Async(string authToken, string boxId, string messageId, string entityId, bool withOriginalSignature = false,
			bool injectEntityContent = false)
		{
			if (authToken == null) throw new ArgumentNullException("authToken");
			if (boxId == null) throw new ArgumentNullException("boxId");
			if (messageId == null) throw new ArgumentNullException("messageId");
			if (entityId == null) throw new ArgumentNullException("entityId");
			return diadocHttpApi.GetMessageV6Async(authToken, boxId, messageId, entityId, withOriginalSignature, injectEntityContent);
		}

		[Obsolete("Use GetMessageV6Async() for get template")]
		public Task<Template> GetTemplateAsync(string authToken, string boxId, string templateId, string entityId = null)
		{
			if (authToken == null) throw new ArgumentNullException("authToken");
			if (boxId == null) throw new ArgumentNullException("boxId");
			if (templateId == null) throw new ArgumentNullException("templateId");
			return diadocHttpApi.GetTemplateAsync(authToken, boxId, templateId, entityId);
		}

		public Task RecycleDraftAsync(string authToken, string boxId, string draftId)
		{
			return diadocHttpApi.RecycleDraftAsync(authToken, boxId, draftId);
		}

		public Task<Message> SendDraftAsync(string authToken, DraftToSend draftToSend, string operationId = null)
		{
			if (authToken == null) throw new ArgumentNullException("authToken");
			if (draftToSend == null) throw new ArgumentNullException("draftToSend");
			return diadocHttpApi.SendDraftAsync(authToken, draftToSend, operationId);
		}

		public Task<PrintFormResult> GeneratePrintFormAsync(string authToken, string boxId, string messageId, string documentId)
		{
			if (string.IsNullOrEmpty(boxId)) throw new ArgumentNullException("boxId");
			if (string.IsNullOrEmpty(messageId)) throw new ArgumentNullException("messageId");
			if (string.IsNullOrEmpty(documentId)) throw new ArgumentNullException("documentId");
			return diadocHttpApi.GeneratePrintFormAsync(authToken, boxId, messageId, documentId);
		}

		public Task<AsyncMethodResult> GeneratePrintFormPngAsync(string authToken, string boxId, string messageId, string documentId)
		{
			if (string.IsNullOrEmpty(boxId)) throw new ArgumentNullException("boxId");
			if (string.IsNullOrEmpty(messageId)) throw new ArgumentNullException("messageId");
			if (string.IsNullOrEmpty(documentId)) throw new ArgumentNullException("documentId");
			return diadocHttpApi.GeneratePrintFormPngAsync(authToken, boxId, messageId, documentId);
		}

		[Obsolete("Use GeneratePrintFormFromAttachmentAsync with string documentType parameter")]
		public Task<string> GeneratePrintFormFromAttachmentAsync(string authToken, DocumentType documentType, byte[] content,
			string fromBoxId = null)
		{
			return diadocHttpApi.GeneratePrintFormFromAttachmentAsync(authToken, documentType, content, fromBoxId);
		}

		public Task<string> GeneratePrintFormFromAttachmentAsync(string authToken, string documentType, byte[] content,
			string fromBoxId = null)
		{
			return diadocHttpApi.GeneratePrintFormFromAttachmentAsync(authToken, documentType, content, fromBoxId);
		}

		public Task<AsyncMethodResult> GeneratePrintFormPngFromAttachmentAsync(string authToken, string documentType, byte[] content, string boxId)
		{
			return diadocHttpApi.GeneratePrintFormPngFromAttachmentAsync(authToken, documentType, content, boxId);
		}

		[Obsolete("Use GetGeneratedPrintFormAsync without `documentType` parameter")]
		public Task<PrintFormResult> GetGeneratedPrintFormAsync(string authToken, DocumentType documentType, string printFormId)
		{
			if (string.IsNullOrEmpty(printFormId)) throw new ArgumentNullException("printFormId");
			return diadocHttpApi.GetGeneratedPrintFormAsync(authToken, documentType, printFormId);
		}

		public Task<PrintFormResult> GetGeneratedPrintFormAsync(string authToken, string printFormId)
		{
			if (string.IsNullOrEmpty(printFormId)) throw new ArgumentNullException("printFormId");
			return diadocHttpApi.GetGeneratedPrintFormAsync(authToken, printFormId);
		}

		public Task<GeneratedPrintFormResult> GetGeneratedPrintFormResultAsync(string authToken, string boxId, string taskId)
		{
			if (string.IsNullOrEmpty(boxId)) throw new ArgumentNullException("boxId");
			if (string.IsNullOrEmpty(taskId)) throw new ArgumentNullException("taskId");
			return diadocHttpApi.GetGeneratedPrintFormResultAsync(authToken, boxId, taskId);
		}

		public Task<DocumentList> GetDocumentsAsync(string authToken, string boxId, string filterCategory, string counteragentBoxId,
			DateTime? timestampFrom, DateTime? timestampTo, string fromDocumentDate, string toDocumentDate, string departmentId,
			bool excludeSubdepartments, string afterIndexKey, int? count = null)
		{
			return diadocHttpApi.GetDocumentsAsync(authToken, boxId, filterCategory, counteragentBoxId, timestampFrom, timestampTo,
				fromDocumentDate, toDocumentDate, departmentId, excludeSubdepartments, afterIndexKey, count);
		}

		public Task<DocumentList> GetDocumentsAsync(string authToken, DocumentsFilter filter)
		{
			return diadocHttpApi.GetDocumentsAsync(authToken, filter);
		}

		public Task<DocumentList> GetDocumentsV4Async(string authToken, string boxId, GetDocumentsV4Request request)
		{
			return diadocHttpApi.GetDocumentsV4Async(authToken, boxId, request);
		}

		public Task<Document> GetDocumentAsync(string authToken, string boxId, string messageId, string entityId)
		{
			return diadocHttpApi.GetDocumentAsync(authToken, boxId, messageId, entityId);
		}

		public Task<DocumentHistory> GetDocumentHistoryAsync(string authToken, string boxId, string messageId, string entityId, params DocumentHistoryEmbed[] embeds)
		{
			return diadocHttpApi.GetDocumentHistoryAsync(authToken, boxId, messageId, entityId, embeds);
		}

		public Task<DocumentActionList> GetDocumentActionsAsync(string authToken, string boxId, string messageId, string entityId)
		{
			return diadocHttpApi.GetDocumentActionsAsync(authToken, boxId, messageId, entityId);
		}

		public Task<SignatureInfo> GetSignatureInfoAsync(string authToken, string boxId, string messageId, string entityId)
		{
			return diadocHttpApi.GetSignatureInfoAsync(authToken, boxId, messageId, entityId);
		}

		public Task<ExtendedSignerDetails> GetExtendedSignerDetailsAsync(string token, string boxId, string thumbprint, DocumentTitleType documentTitleType)
		{
			return diadocHttpApi.GetExtendedSignerDetailsAsync(token, boxId, thumbprint, documentTitleType);
		}

		public Task<ExtendedSignerDetails> GetExtendedSignerDetailsAsync(string token, string boxId, byte[] certificateBytes, DocumentTitleType documentTitleType)
		{
			return diadocHttpApi.GetExtendedSignerDetailsAsync(token, boxId, certificateBytes, documentTitleType);
		}

		public Task<ExtendedSignerDetails> PostExtendedSignerDetailsAsync(string token, string boxId, string thumbprint, DocumentTitleType documentTitleType,
			ExtendedSignerDetailsToPost signerDetails)
		{
			return diadocHttpApi.PostExtendedSignerDetailsAsync(token, boxId, thumbprint, documentTitleType, signerDetails);
		}

		public Task<ExtendedSignerDetails> PostExtendedSignerDetailsAsync(string token, string boxId, byte[] certificateBytes, DocumentTitleType documentTitleType,
			ExtendedSignerDetailsToPost signerDetails)
		{
			return diadocHttpApi.PostExtendedSignerDetailsAsync(token, boxId, certificateBytes, documentTitleType, signerDetails);
		}

		[Obsolete("Use GetDocflowsV4Async() from property Docflow")]
		public Task<GetDocflowBatchResponse> GetDocflowsAsync(string authToken, string boxId, GetDocflowBatchRequest request)
		{
			if (string.IsNullOrEmpty(boxId)) throw new ArgumentNullException("boxId");
			return diadocHttpApi.GetDocflowsAsync(authToken, boxId, request);
		}

		[Obsolete("Use GetDocflowEventsV4Async() from property Docflow")]
		public Task<GetDocflowEventsResponse> GetDocflowEventsAsync(string authToken, string boxId, GetDocflowEventsRequest request)
		{
			if (string.IsNullOrEmpty(boxId)) throw new ArgumentNullException("boxId");
			return diadocHttpApi.GetDocflowEventsAsync(authToken, boxId, request);
		}

		[Obsolete("Use SearchDocflowsV4Async() from property Docflow")]
		public Task<SearchDocflowsResponse> SearchDocflowsAsync(string authToken, string boxId, SearchDocflowsRequest request)
		{
			if (string.IsNullOrEmpty(boxId)) throw new ArgumentNullException("boxId");
			return diadocHttpApi.SearchDocflowsAsync(authToken, boxId, request);
		}

		[Obsolete("Use GetDocflowsByPacketIdV4Async() from property Docflow")]
		public Task<GetDocflowsByPacketIdResponse> GetDocflowsByPacketIdAsync(string authToken, string boxId,
			GetDocflowsByPacketIdRequest request)
		{
			if (string.IsNullOrEmpty(boxId)) throw new ArgumentNullException("boxId");
			return diadocHttpApi.GetDocflowsByPacketIdAsync(authToken, boxId, request);
		}

		[Obsolete("Method ForwardDocumentAsync will be removed soon")]
		public Task<ForwardDocumentResponse> ForwardDocumentAsync(string authToken, string boxId, ForwardDocumentRequest request)
		{
			if (string.IsNullOrEmpty(boxId)) throw new ArgumentNullException("boxId");
			return diadocHttpApi.ForwardDocumentAsync(authToken, boxId, request);
		}

		[Obsolete("Method GetForwardedDocumentsAsync will be removed soon")]
		public Task<GetForwardedDocumentsResponse> GetForwardedDocumentsAsync(string authToken, string boxId,
			GetForwardedDocumentsRequest request)
		{
			if (string.IsNullOrEmpty(boxId)) throw new ArgumentNullException("boxId");
			return diadocHttpApi.GetForwardedDocumentsAsync(authToken, boxId, request);
		}

		[Obsolete("Method GetForwardedDocumentEventsAsync will be removed soon")]
		public Task<GetForwardedDocumentEventsResponse> GetForwardedDocumentEventsAsync(string authToken, string boxId,
			GetForwardedDocumentEventsRequest request)
		{
			if (string.IsNullOrEmpty(boxId)) throw new ArgumentNullException("boxId");
			return diadocHttpApi.GetForwardedDocumentEventsAsync(authToken, boxId, request);
		}

		[Obsolete("Method GetForwardedEntityContentAsync will be removed soon")]
		public Task<byte[]> GetForwardedEntityContentAsync(string authToken, string boxId, ForwardedDocumentId forwardedDocumentId,
			string entityId)
		{
			if (string.IsNullOrEmpty(boxId)) throw new ArgumentNullException("boxId");
			return diadocHttpApi.GetForwardedEntityContentAsync(authToken, boxId, forwardedDocumentId, entityId);
		}

		public Task<bool> CanSendInvoiceAsync(string authToken, string boxId, byte[] certificateBytes)
		{
			if (string.IsNullOrEmpty(boxId)) throw new ArgumentNullException("boxId");
			if (certificateBytes == null || certificateBytes.Length == 0) throw new ArgumentNullException("certificateBytes");
			return diadocHttpApi.CanSendInvoiceAsync(authToken, boxId, certificateBytes);
		}

		public Task SendFnsRegistrationMessageAsync(string authToken, string boxId,
			FnsRegistrationMessageInfo fnsRegistrationMessageInfo)
		{
			if (string.IsNullOrEmpty(boxId)) throw new ArgumentNullException("boxId");
			if (!fnsRegistrationMessageInfo.Certificates.Any()) throw new ArgumentException("fnsRegistrationMessageInfo");
			return diadocHttpApi.SendFnsRegistrationMessageAsync(authToken, boxId, fnsRegistrationMessageInfo);
		}

		[Obsolete("Use GetCounteragentV3Async()")]
		public Task<Counteragent> GetCounteragentAsync(string authToken, string myOrgId, string counteragentOrgId)
		{
			if (string.IsNullOrEmpty(authToken)) throw new ArgumentNullException("authToken");
			if (string.IsNullOrEmpty(myOrgId)) throw new ArgumentNullException("myOrgId");
			if (string.IsNullOrEmpty(counteragentOrgId)) throw new ArgumentNullException("counteragentOrgId");
			return diadocHttpApi.GetCounteragentAsync(authToken, myOrgId, counteragentOrgId);
		}

		public Task<Counteragent> GetCounteragentV3Async(string authToken, string myBoxId, string counteragentBoxId)
		{
			if (string.IsNullOrEmpty(authToken)) throw new ArgumentNullException("authToken");
			if (string.IsNullOrEmpty(myBoxId)) throw new ArgumentNullException("myBoxId");
			if (string.IsNullOrEmpty(counteragentBoxId)) throw new ArgumentNullException("counteragentBoxId");
			return diadocHttpApi.GetCounteragentV3Async(authToken, myBoxId, counteragentBoxId);
		}

		[Obsolete("Use GetCounteragentsV3Async()")]
		public Task<CounteragentList> GetCounteragentsAsync(string authToken, string myOrgId, string counteragentStatus, string afterIndexKey, string query = null,
			int? pageSize = null)
		{
			if (string.IsNullOrEmpty(authToken)) throw new ArgumentNullException("authToken");
			if (string.IsNullOrEmpty(myOrgId)) throw new ArgumentNullException("myOrgId");
			return diadocHttpApi.GetCounteragentsAsync(authToken, myOrgId, counteragentStatus, afterIndexKey, query, pageSize);
		}

		public Task<CounteragentList> GetCounteragentsV3Async(string authToken, string myBoxId, string counteragentStatus, string afterIndexKey, string query = null,
			int? pageSize = null)
		{
			if (string.IsNullOrEmpty(authToken)) throw new ArgumentNullException("authToken");
			if (string.IsNullOrEmpty(myBoxId)) throw new ArgumentNullException("myBoxId");
			return diadocHttpApi.GetCounteragentsV3Async(authToken, myBoxId, counteragentStatus, afterIndexKey, query, pageSize);
		}

		[Obsolete("Use GetCounteragentCertificatesV2Async()")]
		public Task<CounteragentCertificateList> GetCounteragentCertificatesAsync(string authToken, string myOrgId, string counteragentOrgId)
		{
			if (string.IsNullOrEmpty(authToken)) throw new ArgumentNullException("authToken");
			if (string.IsNullOrEmpty(myOrgId)) throw new ArgumentNullException("myOrgId");
			if (string.IsNullOrEmpty(counteragentOrgId)) throw new ArgumentNullException("counteragentOrgId");
			return diadocHttpApi.GetCounteragentCertificatesAsync(authToken, myOrgId, counteragentOrgId);
		}

		public Task<CounteragentCertificateList> GetCounteragentCertificatesV2Async(string authToken, string myBoxId, string counteragentBoxId)
		{
			if (string.IsNullOrEmpty(authToken)) throw new ArgumentNullException("authToken");
			if (string.IsNullOrEmpty(myBoxId)) throw new ArgumentNullException("myBoxId");
			if (string.IsNullOrEmpty(counteragentBoxId)) throw new ArgumentNullException("counteragentBoxId");
			return diadocHttpApi.GetCounteragentCertificatesV2Async(authToken, myBoxId, counteragentBoxId);
		}

		[Obsolete("Use BreakWithCounteragentV2Async()")]
		public Task BreakWithCounteragentAsync(string authToken, string myOrgId, string counteragentOrgId, string comment)
		{
			if (string.IsNullOrEmpty(authToken)) throw new ArgumentNullException("authToken");
			if (string.IsNullOrEmpty(myOrgId)) throw new ArgumentNullException("myOrgId");
			if (string.IsNullOrEmpty(counteragentOrgId)) throw new ArgumentNullException("counteragentOrgId");
			return diadocHttpApi.BreakWithCounteragentAsync(authToken, myOrgId, counteragentOrgId, comment);
		}

		public Task BreakWithCounteragentV2Async(string authToken, string myBoxId, string counteragentBoxId, string comment)
		{
			if (string.IsNullOrEmpty(authToken)) throw new ArgumentNullException("authToken");
			if (string.IsNullOrEmpty(myBoxId)) throw new ArgumentNullException("myBoxId");
			if (string.IsNullOrEmpty(counteragentBoxId)) throw new ArgumentNullException("counteragentBoxId");
			return diadocHttpApi.BreakWithCounteragentV2Async(authToken, myBoxId, counteragentBoxId, comment);
		}

		public Task<BoxCounteragentEventList> GetCounteragentEventsAsync(
			string authToken,
			string boxId,
			string afterIndexKey = null,
			long? timestampFromTicks = null,
			long? timestampToTicks = null,
			int? limit = null)
		{
			if (authToken == null) throw new ArgumentNullException("authToken");
			if (boxId == null) throw new ArgumentNullException("boxId");
			return diadocHttpApi.GetCounteragentEventsAsync(authToken, boxId, afterIndexKey, timestampFromTicks, timestampToTicks, limit);
		}

		[Obsolete("Use UploadFileToShelfV2Async or UploadLargeFileToShelfAsync")]
		public Task<string> UploadFileToShelfAsync(string authToken, byte[] data)
		{
			if (string.IsNullOrEmpty(authToken)) throw new ArgumentNullException("authToken");
			if (data == null) throw new ArgumentNullException("data");
			return diadocHttpApi.UploadFileToShelfAsync(authToken, data);
		}

		public Task<string> UploadFileToShelfV2Async(string authToken, byte[] content, [CanBeNull] string fileExtension)
		{
			if (string.IsNullOrEmpty(authToken)) throw new ArgumentNullException("authToken");
			if (content == null) throw new ArgumentNullException("content");
			return diadocHttpApi.UploadFileToShelfV2Async(authToken, content, fileExtension);
		}

		public Task<string> UploadLargeFileToShelfAsync(string authToken, byte[] content, [CanBeNull] string fileExtension)
		{
			if (string.IsNullOrEmpty(authToken)) throw new ArgumentNullException("authToken");
			if (content == null) throw new ArgumentNullException("content");
			return diadocHttpApi.UploadLargeFileToShelfAsync(authToken, content, fileExtension);
		}

		[Obsolete("Use GetFileFromShelfV2Async")]
		public Task<byte[]> GetFileFromShelfAsync(string authToken, string nameOnShelf)
		{
			if (string.IsNullOrEmpty(authToken)) throw new ArgumentNullException("authToken");
			if (string.IsNullOrEmpty(nameOnShelf)) throw new ArgumentNullException("nameOnShelf");
			return diadocHttpApi.GetFileFromShelfAsync(authToken, nameOnShelf);
		}

		public Task<byte[]> GetFileFromShelfV2Async(string authToken, string fileName)
		{
			if (string.IsNullOrEmpty(authToken)) throw new ArgumentNullException("authToken");
			if (string.IsNullOrEmpty(fileName)) throw new ArgumentNullException("fileName");
			return diadocHttpApi.GetFileFromShelfV2Async(authToken, fileName);
		}

		public Task<RussianAddress> ParseRussianAddressAsync(string address)
		{
			return diadocHttpApi.ParseRussianAddressAsync(address);
		}

		public Task<RussianAddress> ParseRussianAddressAsync(string authToken, string address)
		{
			if (authToken == null) throw new ArgumentNullException(nameof(authToken));
			return diadocHttpApi.ParseRussianAddressAsync(authToken, address);
		}

		public Task<GarAddress> ParseGarAddressAsync(string authToken, string address)
		{
			if (authToken == null) throw new ArgumentNullException(nameof(authToken));
			return diadocHttpApi.ParseGarAddressAsync(authToken, address);
		}

		[Obsolete("Use ParseTitleXmlAsync()")]
		public Task<InvoiceInfo> ParseInvoiceXmlAsync(byte[] invoiceXmlContent)
		{
			return diadocHttpApi.ParseInvoiceXmlAsync(invoiceXmlContent);
		}

		[Obsolete("Use ParseTitleXmlAsync()")]
		public Task<InvoiceInfo> ParseInvoiceXmlAsync(string authToken, byte[] invoiceXmlContent)
		{
			if (authToken == null) throw new ArgumentNullException(nameof(authToken));
			return diadocHttpApi.ParseInvoiceXmlAsync(authToken, invoiceXmlContent);
		}

		[Obsolete("Use ParseTitleXmlAsync()")]
		public Task<Torg12SellerTitleInfo> ParseTorg12SellerTitleXmlAsync(byte[] xmlContent)
		{
			return diadocHttpApi.ParseTorg12SellerTitleXmlAsync(xmlContent);
		}

		[Obsolete("Use ParseTitleXmlAsync()")]
		public Task<Torg12SellerTitleInfo> ParseTorg12SellerTitleXmlAsync(string authToken, byte[] xmlContent)
		{
			if (authToken == null) throw new ArgumentNullException(nameof(authToken));
			return diadocHttpApi.ParseTorg12SellerTitleXmlAsync(authToken, xmlContent);
		}

		[Obsolete("Use ParseTitleXmlAsync()")]
		public Task<Torg12BuyerTitleInfo> ParseTorg12BuyerTitleXmlAsync(byte[] xmlContent)
		{
			return diadocHttpApi.ParseTorg12BuyerTitleXmlAsync(xmlContent);
		}

		[Obsolete("Use ParseTitleXmlAsync()")]
		public Task<Torg12BuyerTitleInfo> ParseTorg12BuyerTitleXmlAsync(string authToken, byte[] xmlContent)
		{
			if (authToken == null) throw new ArgumentNullException(nameof(authToken));
			return diadocHttpApi.ParseTorg12BuyerTitleXmlAsync(authToken, xmlContent);
		}

		[Obsolete("Use ParseTitleXmlAsync()")]
		public Task<TovTorgSellerTitleInfo> ParseTovTorg551SellerTitleXmlAsync(byte[] xmlContent)
		{
			return diadocHttpApi.ParseTovTorg551SellerTitleXmlAsync(xmlContent);
		}

		[Obsolete("Use ParseTitleXmlAsync()")]
		public Task<TovTorgSellerTitleInfo> ParseTovTorg551SellerTitleXmlAsync(string authToken, byte[] xmlContent)
		{
			if (authToken == null) throw new ArgumentNullException(nameof(authToken));
			return diadocHttpApi.ParseTovTorg551SellerTitleXmlAsync(authToken, xmlContent);
		}

		[Obsolete("Use ParseTitleXmlAsync()")]
		public Task<TovTorgBuyerTitleInfo> ParseTovTorg551BuyerTitleXmlAsync(byte[] xmlContent)
		{
			return diadocHttpApi.ParseTovTorg551BuyerTitleXmlAsync(xmlContent);
		}

		[Obsolete("Use ParseTitleXmlAsync()")]
		public Task<TovTorgBuyerTitleInfo> ParseTovTorg551BuyerTitleXmlAsync(string authToken, byte[] xmlContent)
		{
			if (authToken == null) throw new ArgumentNullException(nameof(authToken));
			return diadocHttpApi.ParseTovTorg551BuyerTitleXmlAsync(authToken, xmlContent);
		}

		[Obsolete("Use ParseTitleXmlAsync()")]
		public Task<AcceptanceCertificateSellerTitleInfo> ParseAcceptanceCertificateSellerTitleXmlAsync(byte[] xmlContent)
		{
			return diadocHttpApi.ParseAcceptanceCertificateSellerTitleXmlAsync(xmlContent);
		}

		[Obsolete("Use ParseTitleXmlAsync()")]
		public Task<AcceptanceCertificateSellerTitleInfo> ParseAcceptanceCertificateSellerTitleXmlAsync(string authToken, byte[] xmlContent)
		{
			if (authToken == null) throw new ArgumentNullException(nameof(authToken));
			return diadocHttpApi.ParseAcceptanceCertificateSellerTitleXmlAsync(authToken, xmlContent);
		}

		[Obsolete("Use ParseTitleXmlAsync()")]
		public Task<AcceptanceCertificateBuyerTitleInfo> ParseAcceptanceCertificateBuyerTitleXmlAsync(byte[] xmlContent)
		{
			return diadocHttpApi.ParseAcceptanceCertificateBuyerTitleXmlAsync(xmlContent);
		}

		[Obsolete("Use ParseTitleXmlAsync()")]
		public Task<AcceptanceCertificateBuyerTitleInfo> ParseAcceptanceCertificateBuyerTitleXmlAsync(string authToken, byte[] xmlContent)
		{
			if (authToken == null) throw new ArgumentNullException(nameof(authToken));
			return diadocHttpApi.ParseAcceptanceCertificateBuyerTitleXmlAsync(authToken, xmlContent);
		}

		[Obsolete("Use ParseTitleXmlAsync()")]
		public Task<AcceptanceCertificate552SellerTitleInfo> ParseAcceptanceCertificate552SellerTitleXmlAsync(byte[] xmlContent)
		{
			return diadocHttpApi.ParseAcceptanceCertificate552SellerTitleXmlAsync(xmlContent);
		}

		[Obsolete("Use ParseTitleXmlAsync()")]
		public Task<AcceptanceCertificate552SellerTitleInfo> ParseAcceptanceCertificate552SellerTitleXmlAsync(string authToken, byte[] xmlContent)
		{
			if (authToken == null) throw new ArgumentNullException(nameof(authToken));
			return diadocHttpApi.ParseAcceptanceCertificate552SellerTitleXmlAsync(authToken, xmlContent);
		}

		[Obsolete("Use ParseTitleXmlAsync()")]
		public Task<AcceptanceCertificate552BuyerTitleInfo> ParseAcceptanceCertificate552BuyerTitleXmlAsync(byte[] xmlContent)
		{
			return diadocHttpApi.ParseAcceptanceCertificate552BuyerTitleXmlAsync(xmlContent);
		}

		[Obsolete("Use ParseTitleXmlAsync()")]
		public Task<AcceptanceCertificate552BuyerTitleInfo> ParseAcceptanceCertificate552BuyerTitleXmlAsync(string authToken, byte[] xmlContent)
		{
			if (authToken == null) throw new ArgumentNullException(nameof(authToken));
			return diadocHttpApi.ParseAcceptanceCertificate552BuyerTitleXmlAsync(authToken, xmlContent);
		}

		public Task<UniversalTransferDocumentSellerTitleInfo> ParseUniversalTransferDocumentSellerTitleXmlAsync(byte[] xmlContent,
			string documentVersion = DefaultDocumentVersions.Utd)
		{
			return diadocHttpApi.ParseUniversalTransferDocumentSellerTitleXmlAsync(xmlContent, documentVersion);
		}

		public Task<UniversalTransferDocumentSellerTitleInfo> ParseUniversalTransferDocumentSellerTitleXmlAsync(string authToken, byte[] xmlContent,
			string documentVersion = DefaultDocumentVersions.Utd)
		{
			if (authToken == null) throw new ArgumentNullException(nameof(authToken));
			return diadocHttpApi.ParseUniversalTransferDocumentSellerTitleXmlAsync(authToken, xmlContent, documentVersion);
		}

		public Task<UniversalTransferDocumentBuyerTitleInfo> ParseUniversalTransferDocumentBuyerTitleXmlAsync(byte[] xmlContent)
		{
			return diadocHttpApi.ParseUniversalTransferDocumentBuyerTitleXmlAsync(xmlContent);
		}

		public Task<UniversalTransferDocumentBuyerTitleInfo> ParseUniversalTransferDocumentBuyerTitleXmlAsync(string authToken, byte[] xmlContent)
		{
			if (authToken == null) throw new ArgumentNullException(nameof(authToken));
			return diadocHttpApi.ParseUniversalTransferDocumentBuyerTitleXmlAsync(authToken, xmlContent);
		}

		[Obsolete("Use ParseTitleXmlAsync()")]
		public Task<UniversalCorrectionDocumentSellerTitleInfo> ParseUniversalCorrectionDocumentSellerTitleXmlAsync(byte[] xmlContent,
			string documentVersion = DefaultDocumentVersions.Ucd)
		{
			return diadocHttpApi.ParseUniversalCorrectionDocumentSellerTitleXmlAsync(xmlContent, documentVersion);
		}

		[Obsolete("Use ParseTitleXmlAsync()")]
		public Task<UniversalCorrectionDocumentSellerTitleInfo> ParseUniversalCorrectionDocumentSellerTitleXmlAsync(string authToken, byte[] xmlContent,
			string documentVersion = DefaultDocumentVersions.Ucd)
		{
			if (authToken == null) throw new ArgumentNullException(nameof(authToken));
			return diadocHttpApi.ParseUniversalCorrectionDocumentSellerTitleXmlAsync(authToken, xmlContent, documentVersion);
		}

		[Obsolete("Use ParseTitleXmlAsync()")]
		public Task<UniversalTransferDocumentBuyerTitleInfo> ParseUniversalCorrectionDocumentBuyerTitleXmlAsync(byte[] xmlContent)
		{
			return diadocHttpApi.ParseUniversalCorrectionDocumentBuyerTitleXmlAsync(xmlContent);
		}

		[Obsolete("Use ParseTitleXmlAsync()")]
		public Task<UniversalTransferDocumentBuyerTitleInfo> ParseUniversalCorrectionDocumentBuyerTitleXmlAsync(string authToken, byte[] xmlContent)
		{
			if (authToken == null) throw new ArgumentNullException(nameof(authToken));
			return diadocHttpApi.ParseUniversalCorrectionDocumentBuyerTitleXmlAsync(authToken, xmlContent);
		}

		public Task<byte[]> ParseTitleXmlAsync(
			string authToken,
			string boxId,
			string documentTypeNamedId,
			string documentFunction,
			string documentVersion,
			int titleIndex,
			byte[] content)
		{
			if (string.IsNullOrEmpty(authToken)) throw new ArgumentNullException(nameof(authToken));
			if (string.IsNullOrEmpty(boxId)) throw new ArgumentNullException(nameof(boxId));
			if (string.IsNullOrEmpty(documentTypeNamedId)) throw new ArgumentNullException(nameof(documentTypeNamedId));
			if (string.IsNullOrEmpty(documentFunction)) throw new ArgumentNullException(nameof(documentFunction));
			if (string.IsNullOrEmpty(documentVersion)) throw new ArgumentNullException(nameof(documentVersion));
			if (content == null) throw new ArgumentNullException(nameof(content));

			return diadocHttpApi.ParseTitleXmlAsync(
				authToken,
				boxId,
				documentTypeNamedId,
				documentFunction,
				documentVersion,
				titleIndex,
				content);
		}

		[Obsolete("Use GetOrganizationUsersV2Async()")]
		public Task<OrganizationUsersList> GetOrganizationUsersAsync(string authToken, string orgId)
		{
			if (string.IsNullOrEmpty(authToken)) throw new ArgumentNullException("authToken");
			if (string.IsNullOrEmpty(orgId)) throw new ArgumentNullException("orgId");
			return diadocHttpApi.GetOrganizationUsersAsync(authToken, orgId);
		}

		public Task<OrganizationUsersList> GetOrganizationUsersV2Async(string authToken, string boxId)
		{
			if (string.IsNullOrEmpty(authToken)) throw new ArgumentNullException("authToken");
			if (string.IsNullOrEmpty(boxId)) throw new ArgumentNullException("boxId");
			return diadocHttpApi.GetOrganizationUsersV2Async(authToken, boxId);
		}

		[Obsolete(ObsoleteReasons.UseAuthTokenOverload)]
		public Task<List<Organization>> GetOrganizationsByInnListAsync(GetOrganizationsByInnListRequest innList)
		{
			if (innList == null)
				throw new ArgumentNullException("innList");
			return diadocHttpApi.GetOrganizationsByInnListAsync(innList);
		}

		[Obsolete("Use a similar method: GetOrganizationsByInnListV2Async()")]
		public Task<List<Organization>> GetOrganizationsByInnListAsync(string authToken, GetOrganizationsByInnListRequest innList)
		{
			if (authToken == null) throw new ArgumentNullException(nameof(authToken));
			if (innList == null) throw new ArgumentNullException(nameof(innList));
			return diadocHttpApi.GetOrganizationsByInnListAsync(authToken, innList);
		}

		[Obsolete("Use a similar method with boxId: GetOrganizationsByInnListV2Async()")]
		public Task<List<OrganizationWithCounteragentStatus>> GetOrganizationsByInnListAsync(string authToken, string myOrgId,
			GetOrganizationsByInnListRequest innList)
		{
			if (string.IsNullOrEmpty(authToken))
				throw new ArgumentNullException("authToken");
			if (string.IsNullOrEmpty(myOrgId))
				throw new ArgumentNullException("myOrgId");
			if (innList == null)
				throw new ArgumentNullException("innList");
			return diadocHttpApi.GetOrganizationsByInnListAsync(authToken, myOrgId, innList);
		}

		public Task<List<Organization>> GetOrganizationsByInnListV2Async(string authToken, GetOrganizationsByInnListRequest innList)
		{
			if (authToken == null) throw new ArgumentNullException(nameof(authToken));
			if (innList == null) throw new ArgumentNullException(nameof(innList));
			return diadocHttpApi.GetOrganizationsByInnListV2Async(authToken, innList);
		}

		public Task<List<OrganizationWithCounteragentStatus>> GetOrganizationsByInnListV2Async(
			string authToken,
			string myBoxId,
			GetOrganizationsByInnListRequest innList)
		{
			if (string.IsNullOrEmpty(authToken))
				throw new ArgumentNullException("authToken");
			if (string.IsNullOrEmpty(myBoxId))
				throw new ArgumentNullException("myBoxId");
			if (innList == null)
				throw new ArgumentNullException("innList");
			return diadocHttpApi.GetOrganizationsByInnListV2Async(authToken, myBoxId, innList);
		}

		public Task<RevocationRequestInfo> ParseRevocationRequestXmlAsync(byte[] revocationRequestXmlContent)
		{
			return diadocHttpApi.ParseRevocationRequestXmlAsync(revocationRequestXmlContent);
		}

		public Task<RevocationRequestInfo> ParseRevocationRequestXmlAsync(string authToken, byte[] revocationRequestXmlContent)
		{
			if (authToken == null) throw new ArgumentNullException(nameof(authToken));
			return diadocHttpApi.ParseRevocationRequestXmlAsync(authToken, revocationRequestXmlContent);
		}

		public Task<SignatureRejectionInfo> ParseSignatureRejectionXmlAsync(byte[] signatureRejectionXmlContent)
		{
			return diadocHttpApi.ParseSignatureRejectionXmlAsync(signatureRejectionXmlContent);
		}

		public Task<SignatureRejectionInfo> ParseSignatureRejectionXmlAsync(string authToken, byte[] signatureRejectionXmlContent)
		{
			if (authToken == null) throw new ArgumentNullException(nameof(authToken));
			return diadocHttpApi.ParseSignatureRejectionXmlAsync(authToken, signatureRejectionXmlContent);
		}

		public Task<byte[]> ParseUniversalMessageXmlAsync(string authToken, byte[] content)
		{
			if (authToken == null) throw new ArgumentNullException(nameof(authToken));
			return diadocHttpApi.ParseUniversalMessageXmlAsync(authToken, content);
		}

		public Task<byte[]> ParseUniversalMessageAsync(string authToken, string boxId, string messageId, string attachmentId)
		{
			if (authToken == null) throw new ArgumentNullException(nameof(authToken));
			if (boxId == null) throw new ArgumentNullException(nameof(boxId));
			if (messageId == null) throw new ArgumentNullException(nameof(messageId));
			if (attachmentId == null) throw new ArgumentNullException(nameof(attachmentId));

			return diadocHttpApi.ParseUniversalMessageAsync(authToken, boxId, messageId, attachmentId);
		}

		public Task<DocumentProtocolResult> GenerateDocumentProtocolAsync(string authToken, string boxId, string messageId,
			string documentId)
		{
			return diadocHttpApi.GenerateDocumentProtocolAsync(authToken, boxId, messageId, documentId);
		}

		public Task<DocumentZipGenerationResult> GenerateDocumentZipAsync(string authToken, string boxId, string messageId,
			string documentId, bool fullDocflow)
		{
			if (authToken == null) throw new ArgumentNullException("authToken");
			if (boxId == null) throw new ArgumentNullException("boxId");
			if (messageId == null) throw new ArgumentNullException("messageId");
			if (documentId == null) throw new ArgumentNullException("documentId");
			return diadocHttpApi.GenerateDocumentZipAsync(authToken, boxId, messageId, documentId, fullDocflow);
		}

		public Task<DocumentList> GetDocumentsByCustomIdAsync(string authToken, string boxId, string customDocumentId)
		{
			if (authToken == null) throw new ArgumentNullException("authToken");
			if (boxId == null) throw new ArgumentNullException("boxId");
			if (customDocumentId == null) throw new ArgumentNullException("customDocumentId");
			return diadocHttpApi.GetDocumentsByCustomIdAsync(authToken, boxId, customDocumentId);
		}

		public Task<PrepareDocumentsToSignResponse> PrepareDocumentsToSignAsync(string authToken, PrepareDocumentsToSignRequest request,
			bool excludeContent = false)
		{
			if (authToken == null) throw new ArgumentNullException("authToken");
			return diadocHttpApi.PrepareDocumentsToSignAsync(authToken, request, excludeContent);
		}

		public Task<AsyncMethodResult> CloudSignAsync(string authToken, CloudSignRequest request, string certificateThumbprint)
		{
			if (request == null) throw new ArgumentNullException("request");
			return diadocHttpApi.CloudSignAsync(authToken, request, certificateThumbprint);
		}

		public Task<CloudSignResult> WaitCloudSignResultAsync(string authToken, string taskId, TimeSpan? timeout = null)
		{
			if (string.IsNullOrEmpty(taskId)) throw new ArgumentNullException("taskId");
			return diadocHttpApi.WaitCloudSignResultAsync(authToken, taskId, timeout);
		}

		public Task<AsyncMethodResult> CloudSignConfirmAsync(string authToken, string cloudSignToken, string confirmationCode,
			ContentLocationPreference? locationPreference = null)
		{
			if (string.IsNullOrEmpty(cloudSignToken)) throw new ArgumentNullException("cloudSignToken");
			if (string.IsNullOrEmpty(confirmationCode)) throw new ArgumentNullException("confirmationCode");
			return diadocHttpApi.CloudSignConfirmAsync(authToken, cloudSignToken, confirmationCode, locationPreference);
		}

		public Task<CloudSignConfirmResult> WaitCloudSignConfirmResultAsync(string authToken, string taskId, TimeSpan? timeout = null)
		{
			if (string.IsNullOrEmpty(taskId)) throw new ArgumentNullException("taskId");
			return diadocHttpApi.WaitCloudSignConfirmResultAsync(authToken, taskId, timeout);
		}

		public Task<AsyncMethodResult> DssSignAsync(string authToken, string boxId, DssSignRequest request, string certificateThumbprint = null)
		{
			if (string.IsNullOrEmpty(boxId)) throw new ArgumentNullException("boxId");
			if (request == null) throw new ArgumentNullException("request");
			return diadocHttpApi.DssSignAsync(authToken, boxId, request, certificateThumbprint);
		}

		public Task<AsyncMethodResult> DssSignV2Async(string authToken, string boxId, DssSignRequestV2 request)
		{
			if (string.IsNullOrEmpty(boxId)) throw new ArgumentNullException("boxId");
			if (request == null) throw new ArgumentNullException("request");
			return diadocHttpApi.DssSignV2Async(authToken, boxId, request);
		}

		public Task<DssSignResult> DssSignResultAsync(string authToken, string boxId, string taskId)
		{
			if (string.IsNullOrEmpty(taskId)) throw new ArgumentNullException("taskId");
			if (string.IsNullOrEmpty(boxId)) throw new ArgumentNullException("boxId");
			return diadocHttpApi.DssSignResultAsync(authToken, boxId, taskId);
		}

		[Obsolete("Use AcquireCounteragentV3Async()")]
		public Task<AsyncMethodResult> AcquireCounteragentAsync(string authToken, string myOrgId, AcquireCounteragentRequest request,
			string myDepartmentId = null)
		{
			if (request == null) throw new ArgumentNullException("request");
			return diadocHttpApi.AcquireCounteragentAsync(authToken, myOrgId, request, myDepartmentId);
		}

		public Task<AsyncMethodResult> AcquireCounteragentV3Async(
			string authToken,
			string myBoxId,
			AcquireCounteragentRequest request,
			string myDepartmentId = null)
		{
			if (request == null) throw new ArgumentNullException("request");
			return diadocHttpApi.AcquireCounteragentV3Async(authToken, myBoxId, request, myDepartmentId);
		}

		[Obsolete("Use WaitAcquireCounteragentResultV3Async()")]
		public Task<AcquireCounteragentResult> WaitAcquireCounteragentResultAsync(string authToken, string taskId, TimeSpan? timeout = null, TimeSpan? delay = null)
		{
			if (string.IsNullOrEmpty(taskId)) throw new ArgumentNullException("taskId");
			return diadocHttpApi.WaitAcquireCounteragentResultAsync(authToken, taskId, timeout, delay);
		}

		[Obsolete("Use WaitAcquireCounteragentResultV3Async()")]
		public Task<AcquireCounteragentResultV2> WaitAcquireCounteragentResultV2Async(string authToken, string taskId, TimeSpan? timeout = null, TimeSpan? delay = null)
		{
			if (string.IsNullOrEmpty(taskId)) throw new ArgumentNullException("taskId");
			return diadocHttpApi.WaitAcquireCounteragentResultV2Async(authToken, taskId, timeout, delay);
		}

		public Task<AcquireCounteragentResultV2> WaitAcquireCounteragentResultV3Async(string authToken, string myBoxId, string taskId, TimeSpan? timeout = null, TimeSpan? delay = null)
		{
			if (string.IsNullOrEmpty(myBoxId)) throw new ArgumentNullException("myBoxId");
			if (string.IsNullOrEmpty(taskId)) throw new ArgumentNullException("taskId");
			return diadocHttpApi.WaitAcquireCounteragentResultV3Async(authToken, myBoxId, taskId, timeout, delay);
		}

		public Task<DocumentList> GetDocumentsByMessageIdAsync(string authToken, string boxId, string messageId)
		{
			if (string.IsNullOrEmpty(authToken))
				throw new ArgumentNullException("authToken");
			if (string.IsNullOrEmpty(boxId))
				throw new ArgumentNullException("boxId");
			if (string.IsNullOrEmpty(messageId))
				throw new ArgumentNullException("messageId");
			return diadocHttpApi.GetDocumentsByMessageIdAsync(authToken, boxId, messageId);
		}

		public Task<DocumentWorkflowSettingsListV2> GetWorkflowsSettingsAsync(string authToken, string boxId)
		{
			if (string.IsNullOrEmpty(authToken))
				throw new ArgumentNullException(nameof(authToken));
			if (string.IsNullOrEmpty(boxId))
				throw new ArgumentNullException(nameof(boxId));
			return diadocHttpApi.GetWorkflowsSettingsAsync(authToken, boxId);
		}

		public Task<DocumentWorkflowSettingsListV3> GetWorkflowsSettingsV3Async(string authToken, string boxId)
		{
			if (string.IsNullOrEmpty(authToken))
				throw new ArgumentNullException(nameof(authToken));
			if (string.IsNullOrEmpty(boxId))
				throw new ArgumentNullException(nameof(boxId));
			return diadocHttpApi.GetWorkflowsSettingsV3Async(authToken, boxId);
		}

		public Task<List<KeyValueStorageEntry>> GetOrganizationStorageEntriesAsync(string authToken, string boxId, IEnumerable<string> keys)
		{
			if (string.IsNullOrEmpty(authToken))
				throw new ArgumentNullException("authToken");
			if (string.IsNullOrEmpty(boxId))
				throw new ArgumentNullException("boxId");
			if (keys == null)
				throw new ArgumentNullException("keys");
			return diadocHttpApi.GetOrganizationStorageEntriesAsync(authToken, boxId, keys);
		}

		public Task PutOrganizationStorageEntriesAsync(string authToken, string boxId, IEnumerable<KeyValueStorageEntry> entries)
		{
			if (string.IsNullOrEmpty(authToken))
				throw new ArgumentNullException("authToken");
			if (string.IsNullOrEmpty(boxId))
				throw new ArgumentNullException("boxId");
			if (entries == null)
				throw new ArgumentNullException("entries");
			return diadocHttpApi.PutOrganizationStorageEntriesAsync(authToken, boxId, entries);
		}

		public Task<ExtendedSignerDetails> GetExtendedSignerDetailsAsync(string token, string boxId, string thumbprint, bool forBuyer, bool forCorrection)
		{
			if (string.IsNullOrEmpty(token))
				throw new ArgumentNullException("token");
			if (string.IsNullOrEmpty(boxId))
				throw new ArgumentNullException("boxId");
			if (string.IsNullOrEmpty(thumbprint))
				throw new ArgumentNullException("thumbprint");
			return diadocHttpApi.GetExtendedSignerDetailsAsync(token, boxId, thumbprint, forBuyer, forCorrection);
		}

		public Task<ExtendedSignerDetails> GetExtendedSignerDetailsAsync(string token, string boxId, byte[] certificateBytes, bool forBuyer, bool forCorrection)
		{
			if (string.IsNullOrEmpty(token))
				throw new ArgumentNullException("token");
			if (string.IsNullOrEmpty(boxId))
				throw new ArgumentNullException("boxId");
			if (certificateBytes == null)
				throw new ArgumentNullException("certificateBytes");
			return diadocHttpApi.GetExtendedSignerDetailsAsync(token, boxId, certificateBytes, forBuyer, forCorrection);
		}

		[Obsolete("Use overload with DocumentTitleType parameter. This overload will be removed soon")]
		public Task<ExtendedSignerDetails> PostExtendedSignerDetailsAsync(string token, string boxId, byte[] certificateBytes, bool forBuyer, bool forCorrection,
			ExtendedSignerDetailsToPost signerDetails)
		{
			if (string.IsNullOrEmpty(token))
				throw new ArgumentNullException("token");
			if (string.IsNullOrEmpty(boxId))
				throw new ArgumentNullException("boxId");
			if (certificateBytes == null)
				throw new ArgumentNullException("certificateBytes");
			if (signerDetails == null)
				throw new ArgumentNullException("signerDetails");
			return diadocHttpApi.PostExtendedSignerDetailsAsync(token, boxId, certificateBytes, forBuyer, forCorrection, signerDetails);
		}

		[Obsolete("Use overload with DocumentTitleType parameter. This overload will be removed soon")]
		public Task<ExtendedSignerDetails> PostExtendedSignerDetailsAsync(string token, string boxId, string thumbprint, bool forBuyer, bool forCorrection,
			ExtendedSignerDetailsToPost signerDetails)
		{
			if (string.IsNullOrEmpty(token))
				throw new ArgumentNullException("token");
			if (string.IsNullOrEmpty(boxId))
				throw new ArgumentNullException("boxId");
			if (string.IsNullOrEmpty(thumbprint))
				throw new ArgumentNullException("thumbprint");
			if (signerDetails == null)
				throw new ArgumentNullException("signerDetails");
			return diadocHttpApi.PostExtendedSignerDetailsAsync(token, boxId, thumbprint, forBuyer, forCorrection, signerDetails);
		}

		[Obsolete("Use GetResolutionRoutesAsync")]
		public Task<ResolutionRouteList> GetResolutionRoutesForOrganizationAsync(string authToken, string orgId)
		{
			if (string.IsNullOrEmpty(authToken))
				throw new ArgumentNullException("authToken");
			if (string.IsNullOrEmpty(orgId))
				throw new ArgumentNullException("orgId");
			return diadocHttpApi.GetResolutionRoutesForOrganizationAsync(authToken, orgId);
		}

		public Task<ResolutionRouteList> GetResolutionRoutesAsync(string authToken, string boxId)
		{
			if (string.IsNullOrEmpty(authToken))
				throw new ArgumentNullException(nameof(authToken));
			if (string.IsNullOrEmpty(boxId))
				throw new ArgumentNullException(nameof(boxId));
			return diadocHttpApi.GetResolutionRoutesAsync(authToken, boxId);
		}

		public Task<GetDocumentTypesResponseV2> GetDocumentTypesV2Async(string authToken, string boxId)
		{
			if (string.IsNullOrEmpty(authToken))
				throw new ArgumentNullException("authToken");
			if (string.IsNullOrEmpty(boxId))
				throw new ArgumentNullException("boxId");
			return diadocHttpApi.GetDocumentTypesV2Async(authToken, boxId);
		}

		public Task<GetDocumentTypesResponseV3> GetDocumentTypesV3Async(string authToken, string boxId)
		{
			if (string.IsNullOrEmpty(authToken))
				throw new ArgumentNullException("authToken");
			if (string.IsNullOrEmpty(boxId))
				throw new ArgumentNullException("boxId");
			return diadocHttpApi.GetDocumentTypesV3Async(authToken, boxId);
		}

		[Obsolete("Use DetectDocumentTitlesAsync")]
		public Task<DetectDocumentTypesResponse> DetectDocumentTypesAsync(string authToken, string boxId, string nameOnShelf)
		{
			if (string.IsNullOrEmpty(authToken))
				throw new ArgumentNullException("authToken");
			if (string.IsNullOrEmpty(boxId))
				throw new ArgumentNullException("boxId");
			if (string.IsNullOrEmpty(nameOnShelf))
				throw new ArgumentNullException("nameOnShelf");
			return diadocHttpApi.DetectDocumentTypesAsync(authToken, boxId, nameOnShelf);
		}

		[Obsolete("Use DetectDocumentTitlesAsync")]
		public Task<DetectDocumentTypesResponse> DetectDocumentTypesAsync(string authToken, string boxId, byte[] content)
		{
			if (string.IsNullOrEmpty(authToken))
				throw new ArgumentNullException("authToken");
			if (string.IsNullOrEmpty(boxId))
				throw new ArgumentNullException("boxId");
			return diadocHttpApi.DetectDocumentTypesAsync(authToken, boxId, content);
		}

		public Task<DetectTitleResponse> DetectDocumentTitlesAsync(string authToken, string boxId, string nameOnShelf)
		{
			if (string.IsNullOrEmpty(authToken))
				throw new ArgumentNullException("authToken");
			if (string.IsNullOrEmpty(boxId))
				throw new ArgumentNullException("boxId");
			if (string.IsNullOrEmpty(nameOnShelf))
				throw new ArgumentNullException("nameOnShelf");
			return diadocHttpApi.DetectDocumentTitlesAsync(authToken, boxId, nameOnShelf);
		}

		public Task<DetectTitleResponse> DetectDocumentTitlesAsync(string authToken, string boxId, byte[] content)
		{
			if (string.IsNullOrEmpty(authToken))
				throw new ArgumentNullException("authToken");
			if (string.IsNullOrEmpty(boxId))
				throw new ArgumentNullException("boxId");
			return diadocHttpApi.DetectDocumentTitlesAsync(authToken, boxId, content);
		}

		public Task<FileContent> GetContentAsync(string authToken, string typeNamedId, string function, string version, int titleIndex, XsdContentType contentType = default)
		{
			if (string.IsNullOrEmpty(authToken))
				throw new ArgumentNullException("authToken");
			if (string.IsNullOrEmpty(typeNamedId))
				throw new ArgumentNullException("typeNamedId");
			if (string.IsNullOrEmpty(function))
				throw new ArgumentNullException("function");
			if (string.IsNullOrEmpty(version))
				throw new ArgumentNullException("version");
			if (titleIndex < 0)
				throw new ArgumentOutOfRangeException("titleIndex", titleIndex, "Title index should be non-negative");
			return diadocHttpApi.GetContentAsync(authToken, typeNamedId, function, version, titleIndex, contentType);
		}

		public Task<Employee> GetEmployeeAsync(string authToken, string boxId, string userId)
		{
			if (authToken == null) throw new ArgumentNullException("authToken");
			if (boxId == null) throw new ArgumentNullException("boxId");
			if (userId == null) throw new ArgumentNullException("userId");
			return diadocHttpApi.GetEmployeeAsync(authToken, boxId, userId);
		}

		public Task<EmployeeList> GetEmployeesByExternalIdAsync(string authToken, string boxId, string externalId)
		{
			if (authToken == null) throw new ArgumentNullException("authToken");
			if (boxId == null) throw new ArgumentNullException("boxId");
			if (externalId == null) throw new ArgumentNullException("externalId");
			return diadocHttpApi.GetEmployeesByExternalIdAsync(authToken, boxId, externalId);
		}

		public Task<EmployeeList> GetEmployeesAsync(string authToken, string boxId, int? page, int? count)
		{
			if (authToken == null) throw new ArgumentNullException("authToken");
			if (boxId == null) throw new ArgumentNullException("boxId");
			if (page < 1)
				throw new ArgumentOutOfRangeException("page", page, "page must be 1 or greater");
			if (count < 1)
				throw new ArgumentOutOfRangeException("count", count, "count must be 1 or greater");
			return diadocHttpApi.GetEmployeesAsync(authToken, boxId, page, count);
		}

		public Task<Employee> CreateEmployeeAsync(string authToken, string boxId, EmployeeToCreate employeeToCreate)
		{
			if (authToken == null) throw new ArgumentNullException("authToken");
			if (boxId == null) throw new ArgumentNullException("boxId");
			if (employeeToCreate == null) throw new ArgumentNullException("employeeToCreate");
			return diadocHttpApi.CreateEmployeeAsync(authToken, boxId, employeeToCreate);
		}

		public Task<Employee> UpdateEmployeeAsync(string authToken, string boxId, string userId, EmployeeToUpdate employeeToUpdate)
		{
			if (authToken == null) throw new ArgumentNullException("authToken");
			if (boxId == null) throw new ArgumentNullException("boxId");
			if (userId == null) throw new ArgumentNullException("userId");
			if (employeeToUpdate == null) throw new ArgumentNullException("employeeToUpdate");
			return diadocHttpApi.UpdateEmployeeAsync(authToken, boxId, userId, employeeToUpdate);
		}

		public Task DeleteEmployeeAsync(string authToken, string boxId, string userId)
		{
			if (authToken == null) throw new ArgumentNullException("authToken");
			if (boxId == null) throw new ArgumentNullException("boxId");
			if (userId == null) throw new ArgumentNullException("userId");
			return diadocHttpApi.DeleteEmployeeAsync(authToken, boxId, userId);
		}

		public Task<Employee> GetMyEmployeeAsync(string authToken, string boxId)
		{
			if (authToken == null) throw new ArgumentNullException("authToken");
			if (boxId == null) throw new ArgumentNullException("boxId");
			return diadocHttpApi.GetMyEmployeeAsync(authToken, boxId);
		}

		public Task<EmployeeSubscriptions> GetSubscriptionsAsync(string authToken, string boxId, string userId)
		{
			if (authToken == null) throw new ArgumentNullException("authToken");
			if (boxId == null) throw new ArgumentNullException("boxId");
			if (userId == null) throw new ArgumentNullException("userId");
			return diadocHttpApi.GetSubscriptionsAsync(authToken, boxId, userId);
		}

		public Task<EmployeeSubscriptions> UpdateSubscriptionsAsync(string authToken, string boxId, string userId, SubscriptionsToUpdate subscriptionsToUpdate)
		{
			if (authToken == null) throw new ArgumentNullException("authToken");
			if (boxId == null) throw new ArgumentNullException("boxId");
			if (userId == null) throw new ArgumentNullException("userId");
			return diadocHttpApi.UpdateSubscriptionsAsync(authToken, boxId, userId, subscriptionsToUpdate);
		}

		public Task<EmployeePowerOfAttorneyList> GetEmployeePowersOfAttorneyAsync(string authToken, string boxId, [CanBeNull] string userId = null, bool onlyActual = false)
		{
			if (authToken == null) throw new ArgumentNullException("authToken");
			if (boxId == null) throw new ArgumentNullException("boxId");
			return diadocHttpApi.GetEmployeePowersOfAttorneyAsync(authToken, boxId, userId, onlyActual);
		}

		public Task<EmployeePowerOfAttorney> UpdateEmployeePowerOfAttorneyV2Async(
			string authToken,
			string boxId,
			[CanBeNull] string userId,
			EmployeePowerOfAttorneyToUpdateV2 powerOfAttorneyToUpdate)
		{
			if (authToken == null) throw new ArgumentNullException("authToken");
			if (boxId == null) throw new ArgumentNullException("boxId");
			if (powerOfAttorneyToUpdate == null) throw new ArgumentNullException("powerOfAttorneyToUpdate");
			return diadocHttpApi.UpdateEmployeePowerOfAttorneyV2Async(authToken, boxId, userId, powerOfAttorneyToUpdate);
		}

		public Task<EmployeePowerOfAttorney> AddEmployeePowerOfAttorneyV2Async(
			string authToken,
			string boxId,
			[CanBeNull] string userId,
			PowerOfAttorneyFullId fullId)
		{
			if (authToken == null) throw new ArgumentNullException("authToken");
			if (boxId == null) throw new ArgumentNullException("boxId");
			if (fullId == null) throw new ArgumentNullException("fullId");
			return diadocHttpApi.AddEmployeePowerOfAttorneyV2Async(authToken, boxId, userId, fullId);
		}

		public Task DeleteEmployeePowerOfAttorneyV2Async(
			string authToken,
			string boxId, [CanBeNull] string userId,
			PowerOfAttorneyFullId fullId)
		{
			if (authToken == null) throw new ArgumentNullException("authToken");
			if (boxId == null) throw new ArgumentNullException("boxId");
			if (fullId == null) throw new ArgumentNullException("fullId");
			return diadocHttpApi.DeleteEmployeePowerOfAttorneyV2Async(authToken, boxId, userId, fullId);
		}

		public Task<Departments.Department> GetDepartmentByFullIdAsync(string authToken, string boxId, string departmentId)
		{
			if (authToken == null) throw new ArgumentNullException("authToken");
			if (boxId == null) throw new ArgumentNullException("boxId");
			if (departmentId == null) throw new ArgumentNullException("departmentId");
			return diadocHttpApi.GetDepartmentByFullIdAsync(authToken, boxId, departmentId);
		}

		public Task<Departments.DepartmentList> GetDepartmentsAsync(string authToken, string boxId, int? page = null, int? count = null)
		{
			if (authToken == null) throw new ArgumentNullException("authToken");
			if (boxId == null) throw new ArgumentNullException("boxId");
			return diadocHttpApi.GetDepartmentsAsync(authToken, boxId, page, count);
		}

		public Task<Departments.Department> CreateDepartmentAsync(string authToken, string boxId, Departments.DepartmentToCreate departmentToCreate)
		{
			if (authToken == null) throw new ArgumentNullException("authToken");
			if (boxId == null) throw new ArgumentNullException("boxId");
			return diadocHttpApi.CreateDepartmentAsync(authToken, boxId, departmentToCreate);
		}

		public Task<Departments.Department> UpdateDepartmentAsync(string authToken, string boxId, string departmentId, Departments.DepartmentToUpdate departmentToUpdate)
		{
			if (authToken == null) throw new ArgumentNullException("authToken");
			if (boxId == null) throw new ArgumentNullException("boxId");
			if (departmentId == null) throw new ArgumentNullException("departmentId");
			return diadocHttpApi.UpdateDepartmentAsync(authToken, boxId, departmentId, departmentToUpdate);
		}

		public Task DeleteDepartmentAsync(string authToken, string boxId, string departmentId)
		{
			if (authToken == null) throw new ArgumentNullException("authToken");
			if (boxId == null) throw new ArgumentNullException("boxId");
			if (departmentId == null) throw new ArgumentNullException("departmentId");
			return diadocHttpApi.DeleteDepartmentAsync(authToken, boxId, departmentId);
		}

		public Task<RegistrationResponse> RegisterAsync(string authToken, RegistrationRequest registrationRequest)
		{
			if (authToken == null) throw new ArgumentNullException("authToken");
			if (registrationRequest == null) throw new ArgumentNullException("registrationRequest");
			return diadocHttpApi.RegisterAsync(authToken, registrationRequest);
		}

		public Task RegisterConfirmAsync(string authToken, RegistrationConfirmRequest registrationConfirmRequest)
		{
			if (authToken == null) throw new ArgumentNullException("authToken");
			if (registrationConfirmRequest == null) throw new ArgumentNullException("registrationConfirmRequest");
			return diadocHttpApi.RegisterConfirmAsync(authToken, registrationConfirmRequest);
		}

		public Task<CustomPrintFormDetectionResult> DetectCustomPrintFormsAsync(string authToken,
			string boxId,
			CustomPrintFormDetectionRequest request)
		{
			if (authToken == null) throw new ArgumentNullException("authToken");
			if (boxId == null) throw new ArgumentNullException("boxId");
			if (request == null) throw new ArgumentNullException("request");
			return diadocHttpApi.DetectCustomPrintFormsAsync(authToken, boxId, request);
		}

		[Obsolete("Use GetLastEventV2Async()")]
		public Task<BoxEvent> GetLastEventAsync(string authToken, string boxId)
		{
			if (authToken == null) throw new ArgumentNullException("authToken");
			if (boxId == null) throw new ArgumentNullException("boxId");
			return diadocHttpApi.GetLastEventAsync(authToken, boxId);
		}

		public Task<BoxEvent> GetLastEventV2Async(string authToken, string boxId)
		{
			if (authToken == null) throw new ArgumentNullException("authToken");
			if (boxId == null) throw new ArgumentNullException("boxId");
			return diadocHttpApi.GetLastEventV2Async(authToken, boxId);
		}

		public Task<AsyncMethodResult> RegisterPowerOfAttorneyAsync(string authToken, string boxId, PowerOfAttorneyToRegister powerOfAttorneyToRegister)
		{
			if (authToken == null) throw new ArgumentNullException("authToken");
			if (boxId == null) throw new ArgumentNullException("boxId");
			if (powerOfAttorneyToRegister == null) throw new ArgumentNullException("powerOfAttorneyToRegister");
			return diadocHttpApi.RegisterPowerOfAttorneyAsync(authToken, boxId, powerOfAttorneyToRegister);
		}

		public Task<PowerOfAttorneyRegisterResult> RegisterPowerOfAttorneyResultAsync(string authToken, string boxId, string taskId)
		{
			if (authToken == null) throw new ArgumentNullException("authToken");
			if (boxId == null) throw new ArgumentNullException("boxId");
			if (taskId == null) throw new ArgumentNullException("taskId");
			return diadocHttpApi.RegisterPowerOfAttorneyResultAsync(authToken, boxId, taskId);
		}

		public Task<PowerOfAttorneyPrevalidateResult> PrevalidatePowerOfAttorneyV2Async(
			string authToken,
			string boxId,
			PowerOfAttorneyPrevalidateRequestV2 request)
		{
			if (authToken == null) throw new ArgumentNullException("authToken");
			if (boxId == null) throw new ArgumentNullException("boxId");
			if (request == null) throw new ArgumentNullException("request");
			return diadocHttpApi.PrevalidatePowerOfAttorneyV2Async(authToken, boxId, request);
		}

		public Task<PowerOfAttorney> GetPowerOfAttorneyInfoAsync(string authToken, string boxId, string messageId, string entityId)
		{
			if (authToken == null) throw new ArgumentNullException("authToken");
			if (boxId == null) throw new ArgumentNullException("boxId");
			if (messageId == null) throw new ArgumentNullException("messageId");
			if (entityId == null) throw new ArgumentNullException("entityId");
			return diadocHttpApi.GetPowerOfAttorneyInfoAsync(authToken, boxId, messageId, entityId);
		}

		[Obsolete("Use GetPowerOfAttorneyContentV2Async")]
		public Task<PowerOfAttorneyContent> GetPowerOfAttorneyContentAsync(string authToken, string boxId, string messageId, string entityId)
		{
			if (authToken == null) throw new ArgumentNullException(nameof(authToken));
			if (boxId == null) throw new ArgumentNullException(nameof(boxId));
			if (messageId == null) throw new ArgumentNullException(nameof(messageId));
			if (entityId == null) throw new ArgumentNullException(nameof(entityId));
			return diadocHttpApi.GetPowerOfAttorneyContentAsync(authToken, boxId, messageId, entityId);
		}

		public Task<PowerOfAttorneyContentResponse> GetPowerOfAttorneyContentV2Async(string authToken, string boxId, string messageId, string entityId)
		{
			if (authToken == null) throw new ArgumentNullException(nameof(authToken));
			if (boxId == null) throw new ArgumentNullException(nameof(boxId));
			if (messageId == null) throw new ArgumentNullException(nameof(messageId));
			if (entityId == null) throw new ArgumentNullException(nameof(entityId));
			return diadocHttpApi.GetPowerOfAttorneyContentV2Async(authToken, boxId, messageId, entityId);
		}

		public Task<CounteragentGroup> CreateCounteragentGroupAsync(string authToken, string boxId, CounteragentGroupToCreate counteragentGroupToCreate)
		{
			if (authToken == null) throw new ArgumentNullException("authToken");
			if (boxId == null) throw new ArgumentNullException("boxId");
			return diadocHttpApi.CreateCounteragentGroupAsync(authToken, boxId, counteragentGroupToCreate);
		}

		public Task<CounteragentGroup> UpdateCounteragentGroupAsync(string authToken, string boxId, string counteragentGroupId, CounteragentGroupToUpdate counteragentGroupToUpdate)
		{
			if (authToken == null) throw new ArgumentNullException("authToken");
			if (boxId == null) throw new ArgumentNullException("boxId");
			if (counteragentGroupId == null) throw new ArgumentNullException("counteragentGroupId");
			return diadocHttpApi.UpdateCounteragentGroupAsync(authToken, boxId, counteragentGroupId, counteragentGroupToUpdate);
		}

		public Task DeleteCounteragentGroupAsync(string authToken, string boxId, string counteragentGroupId)
		{
			if (authToken == null) throw new ArgumentNullException("authToken");
			if (boxId == null) throw new ArgumentNullException("boxId");
			if (counteragentGroupId == null) throw new ArgumentNullException("counteragentGroupId");
			return diadocHttpApi.DeleteCounteragentGroupAsync(authToken, boxId, counteragentGroupId);
		}

		public Task<CounteragentGroup> GetCounteragentGroupAsync(string authToken, string boxId, string counteragentGroupId)
		{
			if (authToken == null) throw new ArgumentNullException("authToken");
			if (boxId == null) throw new ArgumentNullException("boxId");
			if (counteragentGroupId == null) throw new ArgumentNullException("counteragentGroupId");
			return diadocHttpApi.GetCounteragentGroupAsync(authToken, boxId, counteragentGroupId);
		}

		public Task<CounteragentGroupsList> GetCounteragentGroupsAsync(string authToken, string boxId, int? page = null, int? count = null)
		{
			if (authToken == null) throw new ArgumentNullException("authToken");
			if (boxId == null) throw new ArgumentNullException("boxId");
			return diadocHttpApi.GetCounteragentGroupsAsync(authToken, boxId, page, count);
		}

		public Task AddCounteragentToGroupAsync(string authToken, string boxId, string counteragentBoxId, string counteragentGroupId)
		{
			if (authToken == null) throw new ArgumentNullException("authToken");
			if (boxId == null) throw new ArgumentNullException("boxId");
			if (counteragentBoxId == null) throw new ArgumentNullException("counteragentBoxId");
			if (counteragentGroupId == null) throw new ArgumentNullException("counteragentGroupId");
			return diadocHttpApi.AddCounteragentToGroupAsync(authToken, boxId, counteragentBoxId, counteragentGroupId);
		}

		public Task<CounteragentFromGroupResponse> GetCounteragentsFromGroupAsync(string authToken, string boxId, string counteragentGroupId, int? count = null,
			string afterIndexKey = null)
		{
			if (authToken == null) throw new ArgumentNullException("authToken");
			if (boxId == null) throw new ArgumentNullException("boxId");
			if (counteragentGroupId == null) throw new ArgumentNullException("counteragentGroupId");
			return diadocHttpApi.GetCounteragentsFromGroupAsync(authToken, boxId, counteragentGroupId, count, afterIndexKey);
		}

		public Task<SecurityEventList> GetSecurityEventsAsync(string authToken, string boxId, string afterIndexKey = null, int? count = null)
		{
			if (authToken == null) throw new ArgumentNullException("authToken");
			if (boxId == null) throw new ArgumentNullException("boxId");
			return diadocHttpApi.GetSecurityEventsAsync(authToken, boxId, afterIndexKey, count);
		}
	}
}

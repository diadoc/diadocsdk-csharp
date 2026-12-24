using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Security;
using Diadoc.Api.Constants;
using Diadoc.Api.Cryptography;
using Diadoc.Api.Http;
using Diadoc.Api.Proto;
using Diadoc.Api.Proto.Certificates;
using Diadoc.Api.Proto.CounteragentGroups;
using Diadoc.Api.Proto.Docflow;
using Diadoc.Api.Proto.Documents;
using Diadoc.Api.Proto.Documents.Types;
using Diadoc.Api.Proto.DocumentSigning;
using Diadoc.Api.Proto.Dss;
using Diadoc.Api.Proto.Employees.Subscriptions;
using Diadoc.Api.Proto.Employees;
using Diadoc.Api.Proto.Employees.PowersOfAttorney;
using Diadoc.Api.Proto.Events;
using Diadoc.Api.Proto.FnsParticipants;
using Diadoc.Api.Proto.Forwarding;
using Diadoc.Api.Proto.Invoicing;
using Diadoc.Api.Proto.Invoicing.Signers;
using Diadoc.Api.Proto.KeyValueStorage;
using Diadoc.Api.Proto.Organizations;
using Diadoc.Api.Proto.PowersOfAttorney;
using Diadoc.Api.Proto.Print;
using Diadoc.Api.Proto.Registration;
using Diadoc.Api.Proto.Workflows;
using JetBrains.Annotations;
using Department = Diadoc.Api.Proto.Department;
using DocumentType = Diadoc.Api.Proto.DocumentType;
using Employee = Diadoc.Api.Proto.Employees.Employee;
using Departments = Diadoc.Api.Proto.Departments;
using RevocationRequestInfo = Diadoc.Api.Proto.Invoicing.RevocationRequestInfo;
using DocumentHistory = Diadoc.Api.Proto.Documents.DocumentHistory.DocumentHistory;
using DocumentHistoryEmbed = Diadoc.Api.Proto.Documents.DocumentHistory.DocumentHistoryEmbed;

namespace Diadoc.Api
{
	public partial class DiadocApi : IDiadocApi
	{
		private readonly DiadocHttpApi diadocHttpApi;

		public DiadocApi(string apiClientId, string diadocApiBaseUrl, ICrypt crypt)
			: this(new DiadocHttpApi(apiClientId, new HttpClient(diadocApiBaseUrl), crypt))
		{
		}

		public DiadocApi([NotNull] DiadocHttpApi diadocHttpApi)
		{
			if (diadocHttpApi == null) throw new ArgumentNullException("diadocHttpApi");
			this.diadocHttpApi = diadocHttpApi;
			Docflow = new DocflowApi(diadocHttpApi.Docflow);
		}

		public DiadocApi(string apiClientId, string serverUrl, ICrypt crypt, string oidcClientSecret, string oidcBaseUrl = null)
			: this(apiClientId, serverUrl, crypt)
		{
			diadocHttpApi = new DiadocHttpApi(
				apiClientId,
				new HttpClient(serverUrl),
				crypt,
				oidcClientSecret,
				oidcBaseUrl);
		}

		/// <summary>
		///     The default value is true
		/// </summary>
		public bool UsingSystemProxy
		{
			get { return diadocHttpApi.HttpClient.UseSystemProxy; }
		}

		public IDocflowApi Docflow { get; }

		public void SetProxyUri([CanBeNull] string uri)
		{
			diadocHttpApi.HttpClient.SetProxyUri(uri);
		}

		public void EnableSystemProxyUsage()
		{
			diadocHttpApi.HttpClient.UseSystemProxy = true;
		}

		public void DisableSystemProxyUsage()
		{
			diadocHttpApi.HttpClient.UseSystemProxy = false;
		}

		public void SetProxyCredentials([CanBeNull] NetworkCredential proxyCredentials)
		{
			diadocHttpApi.HttpClient.SetProxyCredentials(proxyCredentials);
		}

		public void SetProxyCredentials([NotNull] string user, [NotNull] string password)
		{
			diadocHttpApi.HttpClient.SetProxyCredentials(user, password);
		}

		public void SetProxyCredentials([NotNull] string user, [NotNull] SecureString password)
		{
			diadocHttpApi.HttpClient.SetProxyCredentials(user, password);
		}

		/// <summary>
		/// Установить информацию об интеграционном решении технологического партнера.
		/// </summary>
		public void SetSolutionInfo([NotNull] string solutionInfo)
		{
			diadocHttpApi.SolutionInfo = solutionInfo;
		}

		/// <summary>
		/// Использовать аутентификацию по протоколу OpenID Connect
		/// </summary>
		public void UseOidc()
		{
			diadocHttpApi.UseOidc = true;
		}

		[Obsolete(ObsoleteReasons.UseOidcAuthentication)]
		public string Authenticate(string login, string password, string key = null, string id = null)
		{
			return diadocHttpApi.Authenticate(login, password, key, id);
		}

		[Obsolete(ObsoleteReasons.UseOidcAuthentication)]
		public string AuthenticateByKey([NotNull] string key, [NotNull] string id)
		{
			if (key == null) throw new ArgumentNullException("key");
			if (id == null) throw new ArgumentNullException("id");
			return diadocHttpApi.AuthenticateByKey(key, id);
		}

		[Obsolete(ObsoleteReasons.UseOidcAuthentication)]
		public string AuthenticateBySid([NotNull] string sid)
		{
			if (sid == null) throw new ArgumentNullException("sid");
			return diadocHttpApi.AuthenticateBySid(sid);
		}

		[Obsolete(ObsoleteReasons.UseOidcAuthentication)]
		public string Authenticate(byte[] certificateBytes, bool useLocalSystemStorage = false)
		{
			if (certificateBytes == null) throw new ArgumentNullException("certificateBytes");
			return diadocHttpApi.Authenticate(certificateBytes, useLocalSystemStorage);
		}

		[Obsolete(ObsoleteReasons.UseOidcAuthentication)]
		public string Authenticate(string thumbprint, bool useLocalSystemStorage = false)
		{
			if (thumbprint == null) throw new ArgumentNullException("thumbprint");
			return diadocHttpApi.Authenticate(thumbprint, useLocalSystemStorage);
		}

		[Obsolete(ObsoleteReasons.UseOidcAuthentication)]
		public string AuthenticateWithKey(string thumbprint, bool useLocalSystemStorage = false, string key = null, string id = null, bool autoConfirm = true)
		{
			if (thumbprint == null) throw new ArgumentNullException("thumbprint");
			return diadocHttpApi.AuthenticateWithKey(thumbprint, useLocalSystemStorage, key, id, autoConfirm);
		}

		[Obsolete(ObsoleteReasons.UseOidcAuthentication)]
		public string AuthenticateWithKey(byte[] certificateBytes, bool useLocalSystemStorage = false, string key = null, string id = null, bool autoConfirm = true)
		{
			if (certificateBytes == null) throw new ArgumentNullException("certificateBytes");
			return diadocHttpApi.AuthenticateWithKey(certificateBytes, useLocalSystemStorage, key, id, autoConfirm);
		}

		[Obsolete(ObsoleteReasons.UseOidcAuthentication)]
		public string AuthenticateWithKeyConfirm(byte[] certificateBytes, string token, bool saveBinding = false)
		{
			if (certificateBytes == null) throw new ArgumentNullException("certificateBytes");
			if (string.IsNullOrEmpty(token)) throw new ArgumentNullException("token");
			return diadocHttpApi.AuthenticateWithKeyConfirm(certificateBytes, token, saveBinding);
		}

		[Obsolete(ObsoleteReasons.UseOidcAuthentication)]
		public string AuthenticateWithKeyConfirm(string thumbprint, string token, bool saveBinding = false)
		{
			if (thumbprint == null) throw new ArgumentNullException("thumbprint");
			if (string.IsNullOrEmpty(token)) throw new ArgumentNullException("token");
			return diadocHttpApi.AuthenticateWithKeyConfirm(thumbprint, token, saveBinding);
		}

		public string AuthenticateWithOidc(string refreshToken)
		{
			if (refreshToken == null) throw new ArgumentNullException("refreshToken");
			return diadocHttpApi.AuthenticateWithOidc(refreshToken);
		}

		[Obsolete("Use GetMyEmployee()")]
		public OrganizationUserPermissions GetMyPermissions(string authToken, string orgId)
		{
			if (authToken == null) throw new ArgumentNullException("authToken");
			if (orgId == null) throw new ArgumentNullException("orgId");
			return diadocHttpApi.GetMyPermissions(authToken, orgId);
		}

		public OrganizationList GetMyOrganizations(string authToken, bool autoRegister = true)
		{
			if (authToken == null) throw new ArgumentNullException("authToken");
			return diadocHttpApi.GetMyOrganizations(authToken, autoRegister);
		}

		[Obsolete("Use GetMyUserV2()")]
		public User GetMyUser(string authToken)
		{
			if (authToken == null) throw new ArgumentNullException("authToken");
			return diadocHttpApi.GetMyUser(authToken);
		}

		public UserV2 GetMyUserV2(string authToken)
		{
			if (authToken == null) throw new ArgumentNullException("authToken");
			return diadocHttpApi.GetMyUserV2(authToken);
		}

		public CertificateList GetMyCertificates(string authToken, string boxId, bool includeGoskeyCertificates = false)
		{
			if (authToken == null) throw new ArgumentNullException("authToken");
			if (boxId == null) throw new ArgumentNullException("boxId");
			return diadocHttpApi.GetMyCertificates(authToken, boxId, includeGoskeyCertificates);
		}

		public OrganizationList GetOrganizationsByInnKpp(string inn, string kpp, bool includeRelations = false)
		{
			if (inn == null) throw new ArgumentNullException("inn");
			return diadocHttpApi.GetOrganizationsByInnKpp(inn, kpp, includeRelations);
		}

		public OrganizationList GetOrganizationsByInnKpp(string authToken, string inn, string kpp, bool includeRelations = false)
		{
			if (authToken == null) throw new ArgumentNullException(nameof(authToken));
			if (inn == null) throw new ArgumentNullException(nameof(inn));
			return diadocHttpApi.GetOrganizationsByInnKpp(authToken, inn, kpp, includeRelations);
		}

		public OrganizationList GetOrganizationsByForeignTaxpayerCode(string foreignTaxpayerCode, bool includeRelations = false)
		{
			if (foreignTaxpayerCode == null) throw new ArgumentNullException(nameof(foreignTaxpayerCode));
			return diadocHttpApi.GetOrganizationsByForeignTaxpayerCode(foreignTaxpayerCode, includeRelations);
		}

		public OrganizationList GetOrganizationsByForeignTaxpayerCode(string authToken, string foreignTaxpayerCode, bool includeRelations = false)
		{
			if (authToken == null) throw new ArgumentNullException(nameof(authToken));
			if (foreignTaxpayerCode == null) throw new ArgumentNullException(nameof(foreignTaxpayerCode));
			return diadocHttpApi.GetOrganizationsByForeignTaxpayerCode(authToken, foreignTaxpayerCode, includeRelations);
		}

		public Organization GetOrganizationById(string orgId)
		{
			if (orgId == null) throw new ArgumentNullException("orgId");
			return diadocHttpApi.GetOrganizationById(orgId);
		}

		public Organization GetOrganizationById(string authToken, string orgId)
		{
			if (authToken == null) throw new ArgumentNullException(nameof(authToken));
			if (orgId == null) throw new ArgumentNullException(nameof(orgId));
			return diadocHttpApi.GetOrganizationById(authToken, orgId);
		}

		public Organization GetOrganizationByBoxId(string boxId)
		{
			if (boxId == null) throw new ArgumentNullException("boxId");
			return diadocHttpApi.GetOrganizationByBoxId(boxId);
		}

		public Organization GetOrganizationByBoxId(string authToken, string boxId)
		{
			if (authToken == null) throw new ArgumentNullException(nameof(authToken));
			if (boxId == null) throw new ArgumentNullException(nameof(boxId));
			return diadocHttpApi.GetOrganizationByBoxId(authToken, boxId);
		}

		public Organization GetOrganizationByFnsParticipantId(string fnsParticipantId)
		{
			if (fnsParticipantId == null) throw new ArgumentException("fnsParticipantId");
			return diadocHttpApi.GetOrganizationByFnsParticipantId(fnsParticipantId);
		}

		public Organization GetOrganizationByFnsParticipantId(string authToken, string fnsParticipantId)
		{
			if (authToken == null) throw new ArgumentNullException(nameof(authToken));
			if (fnsParticipantId == null) throw new ArgumentNullException(nameof(fnsParticipantId));
			return diadocHttpApi.GetOrganizationByFnsParticipantId(authToken, fnsParticipantId);
		}

		public Organization GetOrganizationByInnKpp(string inn, string kpp)
		{
			if (inn == null) throw new ArgumentException("inn");
			return diadocHttpApi.GetOrganizationByInnKpp(inn, kpp);
		}

		public Organization GetOrganizationByInnKpp(string authToken, string inn, string kpp)
		{
			if (authToken == null) throw new ArgumentNullException(nameof(authToken));
			if (inn == null) throw new ArgumentNullException(nameof(inn));
			return diadocHttpApi.GetOrganizationByInnKpp(authToken, inn, kpp);
		}

		public Organization GetOrganizationByForeignTaxpayerCode(string foreignTaxpayerCode)
		{
			if (foreignTaxpayerCode == null) throw new ArgumentNullException(nameof(foreignTaxpayerCode));
			return diadocHttpApi.GetOrganizationByForeignTaxpayerCode(foreignTaxpayerCode);
		}

		public Organization GetOrganizationByForeignTaxpayerCode(string authToken, string foreignTaxpayerCode)
		{
			if (authToken == null) throw new ArgumentNullException(nameof(authToken));
			if (foreignTaxpayerCode == null) throw new ArgumentNullException(nameof(foreignTaxpayerCode));
			return diadocHttpApi.GetOrganizationByForeignTaxpayerCode(authToken, foreignTaxpayerCode);
		}

		public Organization GetOrCreateRoamingOrganizationByFnsParticipantId(string authToken, string myBoxId, GetOrCreateRoamingOrganizationByFnsParticipantIdRequest request)
		{
			if (authToken == null) throw new ArgumentNullException(nameof(authToken));
			if (myBoxId == null) throw new ArgumentNullException(nameof(myBoxId));
			if (request == null) throw new ArgumentNullException(nameof(request));
			return diadocHttpApi.GetOrCreateRoamingOrganizationByFnsParticipantId(authToken, myBoxId, request);
		}

		public SearchFnsParticipantsResponse SearchFnsParticipants(string authToken, string myBoxId, SearchFnsParticipantsRequest request)
		{
			if (authToken == null) throw new ArgumentNullException(nameof(authToken));
			if (myBoxId == null) throw new ArgumentNullException(nameof(myBoxId));
			if (request == null) throw new ArgumentNullException(nameof(request));
			return diadocHttpApi.SearchFnsParticipants(authToken, myBoxId, request);
		}

		public RoamingOperatorList GetRoamingOperators(string authToken, string boxId)
		{
			return diadocHttpApi.GetRoamingOperators(authToken, boxId);
		}

		public Box GetBox(string boxId)
		{
			if (boxId == null) throw new ArgumentNullException("boxId");
			return diadocHttpApi.GetBox(boxId);
		}

		public Box GetBox(string authToken, string boxId)
		{
			if (authToken == null) throw new ArgumentNullException(nameof(authToken));
			if (boxId == null) throw new ArgumentNullException(nameof(boxId));
			return diadocHttpApi.GetBox(authToken, boxId);
		}

		[Obsolete("Use a similar method with boxId: GetDepartmentV2()")]
		public Department GetDepartment(string authToken, string orgId, string departmentId)
		{
			if (authToken == null) throw new ArgumentNullException("authToken");
			if (orgId == null) throw new ArgumentNullException("orgId");
			if (departmentId == null) throw new ArgumentNullException("departmentId");
			return diadocHttpApi.GetDepartment(authToken, orgId, departmentId);
		}

		public Department GetDepartmentV2(string authToken, string boxId, string departmentId)
		{
			if (authToken == null) throw new ArgumentNullException("authToken");
			if (boxId == null) throw new ArgumentNullException("boxId");
			if (departmentId == null) throw new ArgumentNullException("departmentId");
			return diadocHttpApi.GetDepartmentV2(authToken, boxId, departmentId);
		}

		public OrganizationFeatures GetOrganizationFeatures(string authToken, string boxId)
		{
			if (authToken == null) throw new ArgumentNullException("authToken");
			if (boxId == null) throw new ArgumentNullException("boxId");
			return diadocHttpApi.GetOrganizationFeatures(authToken, boxId);
		}

		[Obsolete("Use GetNewEventsV8()")]
		public BoxEventList GetNewEvents(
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
			return diadocHttpApi.GetNewEvents(authToken, boxId, afterEventId, afterIndexKey, departmentId, messageTypes, typeNamedIds, documentDirections, timestampFromTicks,
				timestampToTicks, counteragentBoxId, orderBy, limit);
		}

		public BoxEventList GetNewEventsV8(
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
			return diadocHttpApi.GetNewEventsV8(authToken, boxId, afterEventId, afterIndexKey, departmentId, messageTypes, typeNamedIds, documentDirections, timestampFromTicks,
				timestampToTicks, counteragentBoxId, orderBy, limit);
		}

		[Obsolete("Use GetEventV3()")]
		public BoxEvent GetEvent(string authToken, string boxId, string eventId)
		{
			if (authToken == null) throw new ArgumentNullException("authToken");
			if (boxId == null) throw new ArgumentNullException("boxId");
			if (eventId == null) throw new ArgumentNullException("eventId");
			return diadocHttpApi.GetEvent(authToken, boxId, eventId);
		}

		public BoxEvent GetEventV3(string authToken, string boxId, string eventId)
		{
			if (authToken == null) throw new ArgumentNullException("authToken");
			if (boxId == null) throw new ArgumentNullException("boxId");
			if (eventId == null) throw new ArgumentNullException("eventId");
			return diadocHttpApi.GetEventV3(authToken, boxId, eventId);
		}

		public MessageValidationResult CanPostMessage(string authToken, MessageToPostPrototype prototype)
		{
			if (authToken == null) throw new ArgumentNullException("authToken");
			if (prototype == null) throw new ArgumentNullException("prototype");
			return diadocHttpApi.CanPostMessage(authToken, prototype);
		}

		public Message PostMessage(string authToken, MessageToPost msg, string operationId = null)
		{
			if (authToken == null) throw new ArgumentNullException("authToken");
			if (msg == null) throw new ArgumentNullException("msg");
			return diadocHttpApi.PostMessage(authToken, msg, operationId);
		}

		public Template PostTemplate(string authToken, TemplateToPost template, string operationId = null)
		{
			if (authToken == null) throw new ArgumentNullException("authToken");
			if (template == null) throw new ArgumentNullException("template");
			return diadocHttpApi.PostTemplate(authToken, template, operationId);
		}

		public SigningResponse PostMessageToSign(string authToken, MessageToPost msg)
		{
			if (authToken == null) throw new ArgumentNullException("authToken");
			if (msg == null) throw new ArgumentNullException("msg");
			return diadocHttpApi.PostMessageToSign(authToken, msg);
		}

		public Message TransformTemplateToMessage(string authToken, TemplateTransformationToPost templateTransformation, string operationId = null)
		{
			if (authToken == null) throw new ArgumentNullException("authToken");
			if (templateTransformation == null) throw new ArgumentNullException("templateTransformation");
			return diadocHttpApi.TransformTemplateToMessage(authToken, templateTransformation, operationId);
		}

		[Obsolete("Use PostMessagePatchV4()")]
		public MessagePatch PostMessagePatch(string authToken, MessagePatchToPost patch, string operationId = null)
		{
			if (authToken == null) throw new ArgumentNullException("authToken");
			if (patch == null) throw new ArgumentNullException("patch");
			return diadocHttpApi.PostMessagePatch(authToken, patch, operationId);
		}

		public MessagePatch PostMessagePatchV4(string authToken, MessagePatchToPostV2 patch, string operationId = null)
		{
			if (authToken == null) throw new ArgumentNullException("authToken");
			if (patch == null) throw new ArgumentNullException("patch");
			return diadocHttpApi.PostMessagePatchV4(authToken, patch, operationId);
		}

		public MessagePatch PostTemplatePatch(string authToken, string boxId, string templateId, TemplatePatchToPost patch, string operationId = null)
		{
			if (authToken == null) throw new ArgumentNullException("authToken");
			if (boxId == null) throw new ArgumentNullException("boxId");
			if (templateId == null) throw new ArgumentNullException("templateId");
			if (patch == null) throw new ArgumentNullException("patch");
			return diadocHttpApi.PostTemplatePatch(authToken, boxId, templateId, patch, operationId);
		}

		public SigningResponse PostMessagePatchToSign(string authToken, MessagePatchToPostV2 patch)
		{
			if (authToken == null) throw new ArgumentNullException("authToken");
			if (patch == null) throw new ArgumentNullException("patch");
			return diadocHttpApi.PostMessagePatchToSign(authToken, patch);
		}

		public void PostRoamingNotification(string authToken, RoamingNotificationToPost notification)
		{
			if (authToken == null) throw new ArgumentNullException("authToken");
			if (notification == null) throw new ArgumentNullException("notification");
			diadocHttpApi.PostRoamingNotification(authToken, notification);
		}

		public void Delete(string authToken, string boxId, string messageId, string documentId)
		{
			if (authToken == null) throw new ArgumentNullException("authToken");
			if (boxId == null) throw new ArgumentNullException("boxId");
			if (messageId == null) throw new ArgumentNullException("messageId");
			diadocHttpApi.Delete(authToken, boxId, messageId, documentId);
		}

		public void Restore(string authToken, string boxId, string messageId, string documentId)
		{
			if (authToken == null) throw new ArgumentNullException("authToken");
			if (boxId == null) throw new ArgumentNullException("boxId");
			if (messageId == null) throw new ArgumentNullException("messageId");
			diadocHttpApi.Restore(authToken, boxId, messageId, documentId);
		}

		public void MoveDocuments(string authToken, DocumentsMoveOperation query)
		{
			if (authToken == null) throw new ArgumentNullException("authToken");
			if (query == null) throw new ArgumentNullException("query");
			diadocHttpApi.MoveDocuments(authToken, query);
		}

		public byte[] GetEntityContent(string authToken, string boxId, string messageId, string entityId)
		{
			if (authToken == null) throw new ArgumentNullException("authToken");
			if (boxId == null) throw new ArgumentNullException("boxId");
			if (messageId == null) throw new ArgumentNullException("messageId");
			if (entityId == null) throw new ArgumentNullException("entityId");
			return diadocHttpApi.GetEntityContent(authToken, boxId, messageId, entityId);
		}

		[Obsolete("Use GenerateReceiptXmlV2()")]
		public GeneratedFile GenerateDocumentReceiptXml(string authToken, string boxId, string messageId, string attachmentId, Signer signer)
		{
			if (boxId == null) throw new ArgumentNullException("boxId");
			if (messageId == null) throw new ArgumentNullException("messageId");
			if (attachmentId == null) throw new ArgumentNullException("attachmentId");
			if (signer == null) throw new ArgumentNullException("signer");
			return diadocHttpApi.GenerateReceiptXml(authToken, boxId, messageId, attachmentId, signer);
		}

		[Obsolete("Use GenerateReceiptXmlV2()")]
		public GeneratedFile GenerateInvoiceDocumentReceiptXml(string authToken, string boxId, string messageId, string attachmentId, Signer signer)
		{
			if (boxId == null) throw new ArgumentNullException("boxId");
			if (messageId == null) throw new ArgumentNullException("messageId");
			if (attachmentId == null) throw new ArgumentNullException("attachmentId");
			if (signer == null) throw new ArgumentNullException("signer");
			return diadocHttpApi.GenerateReceiptXml(authToken, boxId, messageId, attachmentId, signer);
		}

		[Obsolete("Use GenerateReceiptXmlV2()")]
		public GeneratedFile GenerateReceiptXml(string authToken, string boxId, string messageId, string attachmentId, Signer signer)
		{
			if (boxId == null) throw new ArgumentNullException("boxId");
			if (messageId == null) throw new ArgumentNullException("messageId");
			if (attachmentId == null) throw new ArgumentNullException("attachmentId");
			if (signer == null) throw new ArgumentNullException("signer");
			return diadocHttpApi.GenerateReceiptXml(authToken, boxId, messageId, attachmentId, signer);
		}

		public GeneratedFile GenerateReceiptXmlV2(string authToken, string boxId, ReceiptGenerationRequestV2 receiptGenerationRequestV2)
		{
			if (boxId == null) throw new ArgumentNullException("boxId");
			if (receiptGenerationRequestV2 == null) throw new ArgumentNullException("receiptGenerationRequestV2");
			return diadocHttpApi.GenerateReceiptXmlV2(authToken, boxId, receiptGenerationRequestV2);
		}

		[Obsolete("Use GenerateInvoiceCorrectionRequestXmlV2()")]
		public GeneratedFile GenerateInvoiceCorrectionRequestXml(
			string authToken,
			string boxId,
			string messageId,
			string attachmentId,
			InvoiceCorrectionRequestInfo correctionInfo)
		{
			if (boxId == null) throw new ArgumentNullException("boxId");
			if (messageId == null) throw new ArgumentNullException("messageId");
			if (attachmentId == null) throw new ArgumentNullException("attachmentId");
			return diadocHttpApi.GenerateInvoiceCorrectionRequestXml(authToken, boxId, messageId, attachmentId, correctionInfo);
		}

		public GeneratedFile GenerateInvoiceCorrectionRequestXmlV2(
			string authToken,
			string boxId,
			InvoiceCorrectionRequestGenerationRequestV2 invoiceCorrectionRequestGenerationRequest)
		{
			if (boxId == null) throw new ArgumentNullException("boxId");
			return diadocHttpApi.GenerateInvoiceCorrectionRequestXmlV2(authToken, boxId, invoiceCorrectionRequestGenerationRequest);
		}

		public GeneratedFile GenerateRevocationRequestXml(
			string authToken,
			string boxId,
			string messageId,
			string attachmentId,
			RevocationRequestInfo revocationRequestInfo,
			string contentTypeId = null,
			string participantId = null)
		{
			if (boxId == null) throw new ArgumentNullException("boxId");
			if (messageId == null) throw new ArgumentNullException("messageId");
			if (attachmentId == null) throw new ArgumentNullException("attachmentId");
			return diadocHttpApi.GenerateRevocationRequestXml(authToken, boxId, messageId, attachmentId, revocationRequestInfo, contentTypeId, participantId);
		}

		[Obsolete("Use GenerateSignatureRejectionXmlV2()")]
		public GeneratedFile GenerateSignatureRejectionXml(
			string authToken,
			string boxId,
			string messageId,
			string attachmentId,
			SignatureRejectionInfo signatureRejectionInfo)
		{
			if (boxId == null) throw new ArgumentNullException("boxId");
			if (messageId == null) throw new ArgumentNullException("messageId");
			if (attachmentId == null) throw new ArgumentNullException("attachmentId");
			return diadocHttpApi.GenerateSignatureRejectionXml(authToken, boxId, messageId, attachmentId, signatureRejectionInfo);
		}

		public GeneratedFile GenerateSignatureRejectionXmlV2(
			string authToken,
			string boxId,
			SignatureRejectionGenerationRequestV2 signatureRejectionGenerationRequest)
		{
			if (boxId == null) throw new ArgumentNullException("boxId");
			return diadocHttpApi.GenerateSignatureRejectionXmlV2(authToken, boxId, signatureRejectionGenerationRequest);
		}

		public InvoiceCorrectionRequestInfo GetInvoiceCorrectionRequestInfo(string authToken,
			string boxId,
			string messageId,
			string entityId)
		{
			if (boxId == null) throw new ArgumentNullException("boxId");
			if (messageId == null) throw new ArgumentNullException("messageId");
			if (entityId == null) throw new ArgumentNullException("entityId");
			return diadocHttpApi.GetInvoiceCorrectionRequestInfo(authToken, boxId, messageId, entityId);
		}

		[Obsolete("Use GenerateTitleXml()")]
		public GeneratedFile GenerateInvoiceXml(string authToken, InvoiceInfo invoiceInfo, bool disableValidation = false)
		{
			if (invoiceInfo == null) throw new ArgumentNullException("invoiceInfo");
			return diadocHttpApi.GenerateInvoiceXml(authToken, invoiceInfo, disableValidation);
		}

		[Obsolete("Use GenerateTitleXml()")]
		public GeneratedFile GenerateInvoiceRevisionXml(string authToken,
			InvoiceInfo invoiceRevisionInfo,
			bool disableValidation = false)
		{
			if (invoiceRevisionInfo == null) throw new ArgumentNullException("invoiceRevisionInfo");
			return diadocHttpApi.GenerateInvoiceRevisionXml(authToken, invoiceRevisionInfo, disableValidation);
		}

		[Obsolete("Use GenerateTitleXml()")]
		public GeneratedFile GenerateInvoiceCorrectionXml(string authToken,
			InvoiceCorrectionInfo invoiceCorrectionInfo,
			bool disableValidation = false)
		{
			if (invoiceCorrectionInfo == null) throw new ArgumentNullException("invoiceCorrectionInfo");
			return diadocHttpApi.GenerateInvoiceCorrectionXml(authToken, invoiceCorrectionInfo, disableValidation);
		}

		[Obsolete("Use GenerateTitleXml()")]
		public GeneratedFile GenerateInvoiceCorrectionRevisionXml(string authToken,
			InvoiceCorrectionInfo invoiceCorrectionRevision,
			bool disableValidation = false)
		{
			if (invoiceCorrectionRevision == null) throw new ArgumentNullException("invoiceCorrectionRevision");
			return diadocHttpApi.GenerateInvoiceCorrectionRevisionXml(authToken, invoiceCorrectionRevision, disableValidation);
		}

		[Obsolete("Use GenerateTitleXml()")]
		public GeneratedFile GenerateTorg12XmlForSeller(string authToken, Torg12SellerTitleInfo sellerInfo, bool disableValidation = false)
		{
			if (sellerInfo == null) throw new ArgumentNullException("sellerInfo");
			return diadocHttpApi.GenerateTorg12XmlForSeller(authToken, sellerInfo, disableValidation);
		}

		[Obsolete("Use GenerateTitleXml()")]
		public GeneratedFile GenerateTovTorg551XmlForSeller(string authToken, TovTorgSellerTitleInfo sellerInfo, bool disableValidation = false)
		{
			if (sellerInfo == null) throw new ArgumentNullException("sellerInfo");
			return diadocHttpApi.GenerateTovTorg551XmlForSeller(authToken, sellerInfo, disableValidation);
		}

		[Obsolete("Use GenerateTitleXml()")]
		public GeneratedFile GenerateTorg12XmlForBuyer(string authToken, Torg12BuyerTitleInfo buyerInfo, string boxId, string sellerTitleMessageId, string sellerTitleAttachmentId)
		{
			if (buyerInfo == null) throw new ArgumentNullException("buyerInfo");
			return diadocHttpApi.GenerateTorg12XmlForBuyer(authToken, buyerInfo, boxId, sellerTitleMessageId, sellerTitleAttachmentId);
		}

		[Obsolete("Use GenerateTitleXml()")]
		public GeneratedFile GenerateTovTorg551XmlForBuyer(string authToken, TovTorgBuyerTitleInfo buyerInfo, string boxId, string sellerTitleMessageId,
			string sellerTitleAttachmentId, string documentVersion = null)
		{
			if (buyerInfo == null) throw new ArgumentNullException("buyerInfo");
			return diadocHttpApi.GenerateTovTorg551XmlForBuyer(authToken, buyerInfo, boxId, sellerTitleMessageId, sellerTitleAttachmentId, documentVersion);
		}

		[Obsolete("Use GenerateTitleXml()")]
		public GeneratedFile GenerateAcceptanceCertificateXmlForSeller(string authToken,
			AcceptanceCertificateSellerTitleInfo sellerInfo,
			bool disableValidation = false)
		{
			if (sellerInfo == null) throw new ArgumentNullException("sellerInfo");
			return diadocHttpApi.GenerateAcceptanceCertificateXmlForSeller(authToken, sellerInfo, disableValidation);
		}

		[Obsolete("Use GenerateTitleXml()")]
		public GeneratedFile GenerateAcceptanceCertificateXmlForBuyer(string authToken,
			AcceptanceCertificateBuyerTitleInfo buyerInfo,
			string boxId,
			string sellerTitleMessageId,
			string sellerTitleAttachmentId)
		{
			if (buyerInfo == null) throw new ArgumentNullException("buyerInfo");
			return diadocHttpApi.GenerateAcceptanceCertificateXmlForBuyer(authToken, buyerInfo, boxId, sellerTitleMessageId,
				sellerTitleAttachmentId);
		}

		[Obsolete("Use GenerateTitleXml()")]
		public GeneratedFile GenerateAcceptanceCertificate552XmlForSeller(string authToken,
			AcceptanceCertificate552SellerTitleInfo sellerInfo,
			bool disableValidation = false)
		{
			if (sellerInfo == null) throw new ArgumentNullException("sellerInfo");
			return diadocHttpApi.GenerateAcceptanceCertificate552XmlForSeller(authToken, sellerInfo, disableValidation);
		}

		[Obsolete("Use GenerateTitleXml()")]
		public GeneratedFile GenerateAcceptanceCertificate552XmlForBuyer(string authToken,
			AcceptanceCertificate552BuyerTitleInfo buyerInfo,
			string boxId,
			string sellerTitleMessageId,
			string sellerTitleAttachmentId)
		{
			if (buyerInfo == null) throw new ArgumentNullException("buyerInfo");
			return diadocHttpApi.GenerateAcceptanceCertificate552XmlForBuyer(authToken, buyerInfo, boxId, sellerTitleMessageId,
				sellerTitleAttachmentId);
		}

		[Obsolete("Use GenerateTitleXml()")]
		public GeneratedFile GenerateUniversalTransferDocumentXmlForSeller(
			string authToken,
			UniversalTransferDocumentSellerTitleInfo sellerInfo,
			bool disableValidation = false,
			string documentVersion = null)
		{
			if (sellerInfo == null) throw new ArgumentNullException("sellerInfo");
			return diadocHttpApi.GenerateUniversalTransferDocumentXmlForSeller(authToken, sellerInfo, disableValidation, documentVersion);
		}

		[Obsolete("Use GenerateTitleXml()")]
		public GeneratedFile GenerateUniversalCorrectionDocumentXmlForSeller(
			string authToken,
			UniversalCorrectionDocumentSellerTitleInfo sellerInfo,
			bool disableValidation = false,
			string documentVersion = null)
		{
			if (sellerInfo == null) throw new ArgumentNullException("sellerInfo");
			return diadocHttpApi.GenerateUniversalCorrectionDocumentXmlForSeller(authToken, sellerInfo, disableValidation, documentVersion);
		}

		[Obsolete("Use GenerateTitleXml()")]
		public GeneratedFile GenerateUniversalTransferDocumentXmlForBuyer(string authToken,
			UniversalTransferDocumentBuyerTitleInfo buyerInfo,
			string boxId,
			string sellerTitleMessageId,
			string sellerTitleAttachmentId)
		{
			if (buyerInfo == null) throw new ArgumentNullException("buyerInfo");
			return diadocHttpApi.GenerateUniversalTransferDocumentXmlForBuyer(authToken, buyerInfo, boxId, sellerTitleMessageId, sellerTitleAttachmentId);
		}

		public GeneratedFile GenerateTitleXml(
			string authToken,
			string boxId,
			string documentTypeNamedId,
			string documentFunction,
			string documentVersion,
			int titleIndex,
			byte[] userContractData,
			bool disableValidation = false,
			string editingSettingId = null,
			string letterId = null,
			string documentId = null)
		{
			if (authToken == null) throw new ArgumentNullException("authToken");
			if (boxId == null) throw new ArgumentNullException("boxId");
			if (documentTypeNamedId == null) throw new ArgumentNullException("documentTypeNamedId");
			if (documentFunction == null) throw new ArgumentNullException("documentFunction");
			if (documentVersion == null) throw new ArgumentNullException("documentVersion");
			if (userContractData == null) throw new ArgumentNullException("userContractData");

			return diadocHttpApi.GenerateTitleXml(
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

		[Obsolete("Use GenerateTitleXml()")]
		public GeneratedFile GenerateSenderTitleXml(string authToken, string boxId, string documentTypeNamedId, string documentFunction, string documentVersion,
			byte[] userContractData, bool disableValidation = false, string editingSettingId = null)
		{
			if (authToken == null) throw new ArgumentNullException("authToken");
			if (boxId == null) throw new ArgumentNullException("boxId");
			if (documentTypeNamedId == null) throw new ArgumentNullException("documentTypeNamedId");
			if (documentFunction == null) throw new ArgumentNullException("documentFunction");
			if (documentVersion == null) throw new ArgumentNullException("documentVersion");
			if (userContractData == null) throw new ArgumentNullException("userContractData");
			return diadocHttpApi.GenerateSenderTitleXml(authToken, boxId, documentTypeNamedId, documentFunction, documentVersion, userContractData, disableValidation,
				editingSettingId);
		}

		[Obsolete("Use GenerateTitleXml()")]
		public GeneratedFile GenerateRecipientTitleXml(string authToken, string boxId, string senderTitleMessageId, string senderTitleAttachmentId, byte[] userContractData,
			string documentVersion = null)
		{
			if (authToken == null) throw new ArgumentNullException("authToken");
			if (boxId == null) throw new ArgumentNullException("boxId");
			if (senderTitleMessageId == null) throw new ArgumentNullException("senderTitleMessageId");
			if (senderTitleAttachmentId == null) throw new ArgumentNullException("senderTitleAttachmentId");
			if (userContractData == null) throw new ArgumentNullException("userContractData");
			return diadocHttpApi.GenerateRecipientTitleXml(authToken, boxId, senderTitleMessageId, senderTitleAttachmentId, userContractData, documentVersion);
		}

		public GeneratedFile GenerateUniversalMessage(string authToken, string boxId, string messageId, string attachmentId, byte[] userContractData)
		{
			if (authToken == null) throw new ArgumentNullException(nameof(authToken));
			if (boxId == null) throw new ArgumentNullException(nameof(boxId));
			if (messageId == null) throw new ArgumentNullException(nameof(messageId));
			if (attachmentId == null) throw new ArgumentNullException(nameof(attachmentId));
			if (userContractData == null) throw new ArgumentNullException(nameof(userContractData));
			return diadocHttpApi.GenerateUniversalMessage(authToken, boxId, messageId, attachmentId, userContractData);
		}

		public byte[] ParseUniversalMessage(string authToken, string boxId, string messageId, string attachmentId)
		{
			if (authToken == null) throw new ArgumentNullException(nameof(authToken));
			if (boxId == null) throw new ArgumentNullException(nameof(boxId));
			if (messageId == null) throw new ArgumentNullException(nameof(messageId));
			if (attachmentId == null) throw new ArgumentNullException(nameof(attachmentId));

			return diadocHttpApi.ParseUniversalMessage(authToken, boxId, messageId, attachmentId);
		}

		public byte[] ParseUniversalMessageXml(string authToken, byte[] content)
		{
			if (authToken == null) throw new ArgumentNullException(nameof(authToken));
			return diadocHttpApi.ParseUniversalMessageXml(authToken, content);
		}

		public byte[] GenerateTtGisFixationCancellationRequest(string authToken, string boxId, string messageId, string documentId)
		{
			if (authToken == null) throw new ArgumentNullException(nameof(authToken));
			if (boxId == null) throw new ArgumentNullException(nameof(boxId));
			if (messageId == null) throw new ArgumentNullException(nameof(messageId));
			if (documentId == null) throw new ArgumentNullException(nameof(documentId));
			return diadocHttpApi.GenerateTtGisFixationCancellationRequest(authToken, boxId, messageId, documentId);
		}

		[Obsolete("Use GetMessageV6()")]
		public Message GetMessage(string authToken, string boxId, string messageId, bool withOriginalSignature = false, bool injectEntityContent = false)
		{
			if (authToken == null) throw new ArgumentNullException("authToken");
			if (boxId == null) throw new ArgumentNullException("boxId");
			if (messageId == null) throw new ArgumentNullException("messageId");
			return diadocHttpApi.GetMessage(authToken, boxId, messageId, withOriginalSignature, injectEntityContent);
		}

		public Message GetMessageV6(string authToken, string boxId, string messageId, bool withOriginalSignature = false, bool injectEntityContent = false)
		{
			if (authToken == null) throw new ArgumentNullException("authToken");
			if (boxId == null) throw new ArgumentNullException("boxId");
			if (messageId == null) throw new ArgumentNullException("messageId");
			return diadocHttpApi.GetMessageV6(authToken, boxId, messageId, withOriginalSignature, injectEntityContent);
		}

		[Obsolete("Use GetMessageV6()")]
		public Message GetMessage(string authToken, string boxId, string messageId, string entityId, bool withOriginalSignature = false, bool injectEntityContent = false)
		{
			if (authToken == null) throw new ArgumentNullException("authToken");
			if (boxId == null) throw new ArgumentNullException("boxId");
			if (messageId == null) throw new ArgumentNullException("messageId");
			if (entityId == null) throw new ArgumentNullException("entityId");
			return diadocHttpApi.GetMessage(authToken, boxId, messageId, entityId, withOriginalSignature, injectEntityContent);
		}

		public Message GetMessageV6(string authToken, string boxId, string messageId, string entityId, bool withOriginalSignature = false, bool injectEntityContent = false)
		{
			if (authToken == null) throw new ArgumentNullException("authToken");
			if (boxId == null) throw new ArgumentNullException("boxId");
			if (messageId == null) throw new ArgumentNullException("messageId");
			if (entityId == null) throw new ArgumentNullException("entityId");
			return diadocHttpApi.GetMessageV6(authToken, boxId, messageId, entityId, withOriginalSignature, injectEntityContent);
		}

		[Obsolete("Use GetMessageV6() for get template")]
		public Template GetTemplate(string authToken, string boxId, string templateId, string entityId = null)
		{
			if (authToken == null) throw new ArgumentNullException("authToken");
			if (boxId == null) throw new ArgumentNullException("boxId");
			if (templateId == null) throw new ArgumentNullException("templateId");
			return diadocHttpApi.GetTemplate(authToken, boxId, templateId, entityId);
		}

		public void RecycleDraft(string authToken, string boxId, string draftId)
		{
			diadocHttpApi.RecycleDraft(authToken, boxId, draftId);
		}

		public Message SendDraft(string authToken, DraftToSend draftToSend, string operationId = null)
		{
			if (authToken == null) throw new ArgumentNullException("authToken");
			if (draftToSend == null) throw new ArgumentNullException("draftToSend");
			return diadocHttpApi.SendDraft(authToken, draftToSend, operationId);
		}

		public PrintFormResult GeneratePrintForm(string authToken, string boxId, string messageId, string documentId)
		{
			if (string.IsNullOrEmpty(boxId)) throw new ArgumentNullException("boxId");
			if (string.IsNullOrEmpty(messageId)) throw new ArgumentNullException("messageId");
			if (string.IsNullOrEmpty(documentId)) throw new ArgumentNullException("documentId");
			return diadocHttpApi.GeneratePrintForm(authToken, boxId, messageId, documentId);
		}

		public AsyncMethodResult GeneratePrintFormPng(string authToken, string boxId, string messageId, string documentId)
		{
			if (string.IsNullOrEmpty(boxId)) throw new ArgumentNullException("boxId");
			if (string.IsNullOrEmpty(messageId)) throw new ArgumentNullException("messageId");
			if (string.IsNullOrEmpty(documentId)) throw new ArgumentNullException("documentId");
			return diadocHttpApi.GeneratePrintFormPng(authToken, boxId, messageId, documentId);
		}

		[Obsolete("Use GeneratePrintFormFromAttachment with string documentType parameter")]
		public string GeneratePrintFormFromAttachment(string authToken,
			DocumentType documentType,
			byte[] content,
			string fromBoxId = null)
		{
			return diadocHttpApi.GeneratePrintFormFromAttachment(authToken, documentType, content, fromBoxId);
		}

		public string GeneratePrintFormFromAttachment(string authToken,
			string documentType,
			byte[] content,
			string fromBoxId = null)
		{
			return diadocHttpApi.GeneratePrintFormFromAttachment(authToken, documentType, content, fromBoxId);
		}

		public AsyncMethodResult GeneratePrintFormPngFromAttachment(string authToken, string documentType, byte[] content, string boxId)
		{
			return diadocHttpApi.GeneratePrintFormPngFromAttachment(authToken, documentType, content, boxId);
		}

		[Obsolete("Use GetGeneratedPrintForm without `documentType` parameter")]
		public PrintFormResult GetGeneratedPrintForm(string authToken, DocumentType documentType, string printFormId)
		{
			if (string.IsNullOrEmpty(printFormId)) throw new ArgumentNullException("printFormId");
			return diadocHttpApi.GetGeneratedPrintForm(authToken, documentType, printFormId);
		}

		public PrintFormResult GetGeneratedPrintForm(string authToken, string printFormId)
		{
			if (string.IsNullOrEmpty(printFormId)) throw new ArgumentNullException("printFormId");
			return diadocHttpApi.GetGeneratedPrintForm(authToken, printFormId);
		}

		public GeneratedPrintFormResult GetGeneratedPrintFormResult(string authToken, string boxId, string taskId)
		{
			if (string.IsNullOrEmpty(boxId)) throw new ArgumentNullException("boxId");
			if (string.IsNullOrEmpty(taskId)) throw new ArgumentNullException("taskId");
			return diadocHttpApi.GetGeneratedPrintFormResult(authToken, boxId, taskId);
		}

		public DocumentList GetDocuments(string authToken,
			string boxId,
			string filterCategory,
			string counteragentBoxId,
			DateTime? timestampFrom,
			DateTime? timestampTo,
			string fromDocumentDate,
			string toDocumentDate,
			string departmentId,
			bool excludeSubdepartments,
			string afterIndexKey,
			int? count = null)
		{
			return diadocHttpApi.GetDocuments(authToken, boxId, filterCategory, counteragentBoxId, timestampFrom, timestampTo,
				fromDocumentDate, toDocumentDate, departmentId, excludeSubdepartments, afterIndexKey, count);
		}

		public DocumentList GetDocumentsV4(string authToken, string boxId, GetDocumentsV4Request request)
		{
			return diadocHttpApi.GetDocumentsV4(authToken, boxId, request);
		}

		public DocumentList GetDocuments(string authToken, DocumentsFilter filter)
		{
			return diadocHttpApi.GetDocuments(authToken, filter);
		}

		public Document GetDocument(string authToken, string boxId, string messageId, string entityId)
		{
			return diadocHttpApi.GetDocument(authToken, boxId, messageId, entityId);
		}

		public DocumentHistory GetDocumentHistory(string authToken, string boxId, string messageId, string entityId, params DocumentHistoryEmbed[] embeds)
		{
			return diadocHttpApi.GetDocumentHistory(authToken, boxId, messageId, entityId, embeds);
		}

		public DocumentActionList GetDocumentActions(string authToken, string boxId, string messageId, string entityId)
		{
			return diadocHttpApi.GetDocumentActions(authToken, boxId, messageId, entityId);
		}

		public SignatureInfo GetSignatureInfo(string authToken, string boxId, string messageId, string entityId)
		{
			return diadocHttpApi.GetSignatureInfo(authToken, boxId, messageId, entityId);
		}

		public ExtendedSignerDetails GetExtendedSignerDetails(string token, string boxId, string thumbprint, DocumentTitleType documentTitleType)
		{
			return diadocHttpApi.GetExtendedSignerDetails(token, boxId, thumbprint, documentTitleType);
		}

		public ExtendedSignerDetails GetExtendedSignerDetails(string token, string boxId, byte[] certificateBytes, DocumentTitleType documentTitleType)
		{
			return diadocHttpApi.GetExtendedSignerDetails(token, boxId, certificateBytes, documentTitleType);
		}

		public ExtendedSignerDetails PostExtendedSignerDetails(string token, string boxId, string thumbprint, DocumentTitleType documentTitleType,
			ExtendedSignerDetailsToPost signerDetails)
		{
			return diadocHttpApi.PostExtendedSignerDetails(token, boxId, thumbprint, documentTitleType, signerDetails);
		}

		public ExtendedSignerDetails PostExtendedSignerDetails(string token, string boxId, byte[] certificateBytes, DocumentTitleType documentTitleType,
			ExtendedSignerDetailsToPost signerDetails)
		{
			return diadocHttpApi.PostExtendedSignerDetails(token, boxId, certificateBytes, documentTitleType, signerDetails);
		}

		[Obsolete("Use GetDocflowsV4() from Docflow property")]
		public GetDocflowBatchResponse GetDocflows(string authToken, string boxId, GetDocflowBatchRequest request)
		{
			if (string.IsNullOrEmpty(boxId)) throw new ArgumentNullException("boxId");
			return diadocHttpApi.GetDocflows(authToken, boxId, request);
		}

		[Obsolete("Use GetDocflowEventsV4() from Docflow property")]
		public GetDocflowEventsResponse GetDocflowEvents(string authToken, string boxId, GetDocflowEventsRequest request)
		{
			if (string.IsNullOrEmpty(boxId)) throw new ArgumentNullException("boxId");
			return diadocHttpApi.GetDocflowEvents(authToken, boxId, request);
		}

		[Obsolete("Use SearchDocflowsV4() from Docflow property")]
		public SearchDocflowsResponse SearchDocflows(string authToken, string boxId, SearchDocflowsRequest request)
		{
			if (string.IsNullOrEmpty(boxId)) throw new ArgumentNullException("boxId");
			return diadocHttpApi.SearchDocflows(authToken, boxId, request);
		}

		[Obsolete("Use GetDocflowsByPacketIdV4() from Docflow property")]
		public GetDocflowsByPacketIdResponse GetDocflowsByPacketId(string authToken,
			string boxId,
			GetDocflowsByPacketIdRequest request)
		{
			if (string.IsNullOrEmpty(boxId)) throw new ArgumentNullException("boxId");
			return diadocHttpApi.GetDocflowsByPacketId(authToken, boxId, request);
		}

		[Obsolete("Method ForwardDocument will be removed soon")]
		public ForwardDocumentResponse ForwardDocument(string authToken, string boxId, ForwardDocumentRequest request)
		{
			if (string.IsNullOrEmpty(boxId)) throw new ArgumentNullException("boxId");
			return diadocHttpApi.ForwardDocument(authToken, boxId, request);
		}

		[Obsolete("Method GetForwardedDocuments will be removed soon")]
		public GetForwardedDocumentsResponse GetForwardedDocuments(string authToken,
			string boxId,
			GetForwardedDocumentsRequest request)
		{
			if (string.IsNullOrEmpty(boxId)) throw new ArgumentNullException("boxId");
			return diadocHttpApi.GetForwardedDocuments(authToken, boxId, request);
		}

		[Obsolete("Method GetForwardedDocumentEvents will be removed soon")]
		public GetForwardedDocumentEventsResponse GetForwardedDocumentEvents(string authToken,
			string boxId,
			GetForwardedDocumentEventsRequest request)
		{
			if (string.IsNullOrEmpty(boxId)) throw new ArgumentNullException("boxId");
			return diadocHttpApi.GetForwardedDocumentEvents(authToken, boxId, request);
		}

		[Obsolete("Method GetForwardedEntityContent will be removed soon")]
		public byte[] GetForwardedEntityContent(string authToken,
			string boxId,
			ForwardedDocumentId forwardedDocumentId,
			string entityId)
		{
			if (string.IsNullOrEmpty(boxId)) throw new ArgumentNullException("boxId");
			return diadocHttpApi.GetForwardedEntityContent(authToken, boxId, forwardedDocumentId, entityId);
		}

		public bool CanSendInvoice(string authToken, string boxId, byte[] certificateBytes)
		{
			if (string.IsNullOrEmpty(boxId)) throw new ArgumentNullException("boxId");
			if (certificateBytes == null || certificateBytes.Length == 0) throw new ArgumentNullException("certificateBytes");
			return diadocHttpApi.CanSendInvoice(authToken, boxId, certificateBytes);
		}

		public void SendFnsRegistrationMessage(string authToken,
			string boxId,
			FnsRegistrationMessageInfo fnsRegistrationMessageInfo)
		{
			if (string.IsNullOrEmpty(boxId)) throw new ArgumentNullException("boxId");
			if (!fnsRegistrationMessageInfo.Certificates.Any()) throw new ArgumentException("fnsRegistrationMessageInfo");
			diadocHttpApi.SendFnsRegistrationMessage(authToken, boxId, fnsRegistrationMessageInfo);
		}

		[Obsolete("Use GetCounteragentV3()")]
		public Counteragent GetCounteragent(string authToken, string myOrgId, string counteragentOrgId)
		{
			if (string.IsNullOrEmpty(authToken)) throw new ArgumentNullException("authToken");
			if (string.IsNullOrEmpty(myOrgId)) throw new ArgumentNullException("myOrgId");
			if (string.IsNullOrEmpty(counteragentOrgId)) throw new ArgumentNullException("counteragentOrgId");
			return diadocHttpApi.GetCounteragent(authToken, myOrgId, counteragentOrgId);
		}

		public Counteragent GetCounteragentV3(string authToken, string myBoxId, string counteragentBoxId)
		{
			if (string.IsNullOrEmpty(authToken)) throw new ArgumentNullException("authToken");
			if (string.IsNullOrEmpty(myBoxId)) throw new ArgumentNullException("myBoxId");
			if (string.IsNullOrEmpty(counteragentBoxId)) throw new ArgumentNullException("counteragentBoxId");
			return diadocHttpApi.GetCounteragentV3(authToken, myBoxId, counteragentBoxId);
		}

		[Obsolete("Use GetCounteragentsV3()")]
		public CounteragentList GetCounteragents(string authToken, string myOrgId, string counteragentStatus, string afterIndexKey, string query = null, int? pageSize = null)
		{
			if (string.IsNullOrEmpty(authToken)) throw new ArgumentNullException("authToken");
			if (string.IsNullOrEmpty(myOrgId)) throw new ArgumentNullException("myOrgId");
			return diadocHttpApi.GetCounteragents(authToken, myOrgId, counteragentStatus, afterIndexKey, query, pageSize);
		}

		public CounteragentList GetCounteragentsV3(string authToken, string myBoxId, string counteragentStatus, string afterIndexKey, string query = null, int? pageSize = null)
		{
			if (string.IsNullOrEmpty(authToken)) throw new ArgumentNullException("authToken");
			if (string.IsNullOrEmpty(myBoxId)) throw new ArgumentNullException("myBoxId");
			return diadocHttpApi.GetCounteragentsV3(authToken, myBoxId, counteragentStatus, afterIndexKey, query, pageSize);
		}

		[Obsolete("Use GetCounteragentCertificatesV2()")]
		public CounteragentCertificateList GetCounteragentCertificates(
			string authToken,
			string myOrgId,
			string counteragentOrgId)
		{
			if (string.IsNullOrEmpty(authToken)) throw new ArgumentNullException("authToken");
			if (string.IsNullOrEmpty(myOrgId)) throw new ArgumentNullException("myOrgId");
			if (string.IsNullOrEmpty(counteragentOrgId)) throw new ArgumentNullException("counteragentOrgId");
			return diadocHttpApi.GetCounteragentCertificates(authToken, myOrgId, counteragentOrgId);
		}

		public CounteragentCertificateList GetCounteragentCertificatesV2(
			string authToken,
			string myBoxId,
			string counteragentBoxId)
		{
			if (string.IsNullOrEmpty(authToken)) throw new ArgumentNullException("authToken");
			if (string.IsNullOrEmpty(myBoxId)) throw new ArgumentNullException("myOrgId");
			if (string.IsNullOrEmpty(counteragentBoxId)) throw new ArgumentNullException("counteragentBoxId");
			return diadocHttpApi.GetCounteragentCertificatesV2(authToken, myBoxId, counteragentBoxId);
		}

		[Obsolete("Use BreakWithCounteragentV2()")]
		public void BreakWithCounteragent(string authToken, string myOrgId, string counteragentOrgId, string comment)
		{
			if (string.IsNullOrEmpty(authToken)) throw new ArgumentNullException("authToken");
			if (string.IsNullOrEmpty(myOrgId)) throw new ArgumentNullException("myOrgId");
			if (string.IsNullOrEmpty(counteragentOrgId)) throw new ArgumentNullException("counteragentOrgId");
			diadocHttpApi.BreakWithCounteragent(authToken, myOrgId, counteragentOrgId, comment);
		}

		public void BreakWithCounteragentV2(string authToken, string myBoxId, string counteragentBoxId, string comment)
		{
			if (string.IsNullOrEmpty(authToken)) throw new ArgumentNullException("authToken");
			if (string.IsNullOrEmpty(myBoxId)) throw new ArgumentNullException("myBoxId");
			if (string.IsNullOrEmpty(counteragentBoxId)) throw new ArgumentNullException("counteragentBoxId");
			diadocHttpApi.BreakWithCounteragentV2(authToken, myBoxId, counteragentBoxId, comment);
		}

		public BoxCounteragentEventList GetCounteragentEvents(
			string authToken,
			string boxId,
			string afterIndexKey = null,
			long? timestampFromTicks = null,
			long? timestampToTicks = null,
			int? limit = null)
		{
			if (authToken == null) throw new ArgumentNullException("authToken");
			if (boxId == null) throw new ArgumentNullException("boxId");
			return diadocHttpApi.GetCounteragentEvents(authToken, boxId, afterIndexKey, timestampFromTicks, timestampToTicks, limit);
		}

		[Obsolete("Use UploadFileToShelfV2 or UploadLargeFileToShelf")]
		public string UploadFileToShelf(string authToken, byte[] data)
		{
			if (string.IsNullOrEmpty(authToken)) throw new ArgumentNullException("authToken");
			if (data == null) throw new ArgumentNullException("data");
			return diadocHttpApi.UploadFileToShelf(authToken, data);
		}

		public string UploadFileToShelfV2(string authToken, byte[] content, [CanBeNull] string fileExtension)
		{
			if (string.IsNullOrEmpty(authToken)) throw new ArgumentNullException("authToken");
			if (content == null) throw new ArgumentNullException("content");
			return diadocHttpApi.UploadFileToShelfV2(authToken, content, fileExtension);
		}

		public string UploadLargeFileToShelf(string authToken, byte[] content, [CanBeNull] string fileExtension)
		{
			if (string.IsNullOrEmpty(authToken)) throw new ArgumentNullException("authToken");
			if (content == null) throw new ArgumentNullException("content");
			return diadocHttpApi.UploadLargeFileToShelf(authToken, content, fileExtension);
		}

		[Obsolete("Use GetFileFromShelfV2")]
		public byte[] GetFileFromShelf(string authToken, string nameOnShelf)
		{
			if (string.IsNullOrEmpty(authToken)) throw new ArgumentNullException("authToken");
			if (string.IsNullOrEmpty(nameOnShelf)) throw new ArgumentNullException("nameOnShelf");
			return diadocHttpApi.GetFileFromShelf(authToken, nameOnShelf);
		}

		public byte[] GetFileFromShelfV2(string authToken, string fileName)
		{
			if (string.IsNullOrEmpty(authToken)) throw new ArgumentNullException("authToken");
			if (string.IsNullOrEmpty(fileName)) throw new ArgumentNullException("fileName");
			return diadocHttpApi.GetFileFromShelfV2(authToken, fileName);
		}

		public RussianAddress ParseRussianAddress(string address)
		{
			return diadocHttpApi.ParseRussianAddress(address);
		}

		public RussianAddress ParseRussianAddress(string authToken, string address)
		{
			if (authToken == null) throw new ArgumentNullException(nameof(authToken));
			return diadocHttpApi.ParseRussianAddress(authToken, address);
		}

		public GarAddress ParseGarAddress(string authToken, string address)
		{
			if (authToken == null) throw new ArgumentNullException(nameof(authToken));
			return diadocHttpApi.ParseGarAddress(authToken, address);
		}

		[Obsolete("Use ParseTitleXml()")]
		public InvoiceInfo ParseInvoiceXml(byte[] invoiceXmlContent)
		{
			return diadocHttpApi.ParseInvoiceXml(invoiceXmlContent);
		}

		[Obsolete("Use ParseTitleXml()")]
		public InvoiceInfo ParseInvoiceXml(string authToken, byte[] invoiceXmlContent)
		{
			if (authToken == null) throw new ArgumentNullException(nameof(authToken));
			return diadocHttpApi.ParseInvoiceXml(authToken, invoiceXmlContent);
		}

		[Obsolete("Use ParseTitleXml()")]
		public Torg12SellerTitleInfo ParseTorg12SellerTitleXml(byte[] xmlContent)
		{
			return diadocHttpApi.ParseTorg12SellerTitleXml(xmlContent);
		}

		[Obsolete("Use ParseTitleXml()")]
		public Torg12SellerTitleInfo ParseTorg12SellerTitleXml(string authToken, byte[] xmlContent)
		{
			if (authToken == null) throw new ArgumentNullException(nameof(authToken));
			return diadocHttpApi.ParseTorg12SellerTitleXml(authToken, xmlContent);
		}

		[Obsolete("Use ParseTitleXml()")]
		public Torg12BuyerTitleInfo ParseTorg12BuyerTitleXml(byte[] xmlContent)
		{
			return diadocHttpApi.ParseTorg12BuyerTitleXml(xmlContent);
		}

		[Obsolete("Use ParseTitleXml()")]
		public Torg12BuyerTitleInfo ParseTorg12BuyerTitleXml(string authToken, byte[] xmlContent)
		{
			if (authToken == null) throw new ArgumentNullException(nameof(authToken));
			return diadocHttpApi.ParseTorg12BuyerTitleXml(authToken, xmlContent);
		}

		[Obsolete("Use ParseTitleXml()")]
		public TovTorgSellerTitleInfo ParseTovTorg551SellerTitleXml(byte[] xmlContent)
		{
			return diadocHttpApi.ParseTovTorg551SellerTitleXml(xmlContent);
		}

		[Obsolete("Use ParseTitleXml()")]
		public TovTorgSellerTitleInfo ParseTovTorg551SellerTitleXml(string authToken, byte[] xmlContent)
		{
			if (authToken == null) throw new ArgumentNullException(nameof(authToken));
			return diadocHttpApi.ParseTovTorg551SellerTitleXml(authToken, xmlContent);
		}

		[Obsolete("Use ParseTitleXml()")]
		public TovTorgBuyerTitleInfo ParseTovTorg551BuyerTitleXml(byte[] xmlContent)
		{
			return diadocHttpApi.ParseTovTorg551BuyerTitleXml(xmlContent);
		}

		[Obsolete("Use ParseTitleXml()")]
		public TovTorgBuyerTitleInfo ParseTovTorg551BuyerTitleXml(string authToken, byte[] xmlContent)
		{
			if (authToken == null) throw new ArgumentNullException(nameof(authToken));
			return diadocHttpApi.ParseTovTorg551BuyerTitleXml(authToken, xmlContent);
		}

		[Obsolete("Use ParseTitleXml()")]
		public AcceptanceCertificateSellerTitleInfo ParseAcceptanceCertificateSellerTitleXml(byte[] xmlContent)
		{
			return diadocHttpApi.ParseAcceptanceCertificateSellerTitleXml(xmlContent);
		}

		[Obsolete("Use ParseTitleXml()")]
		public AcceptanceCertificateSellerTitleInfo ParseAcceptanceCertificateSellerTitleXml(string authToken, byte[] xmlContent)
		{
			if (authToken == null) throw new ArgumentNullException(nameof(authToken));
			return diadocHttpApi.ParseAcceptanceCertificateSellerTitleXml(authToken, xmlContent);
		}

		[Obsolete("Use ParseTitleXml()")]
		public AcceptanceCertificateBuyerTitleInfo ParseAcceptanceCertificateBuyerTitleXml(byte[] xmlContent)
		{
			return diadocHttpApi.ParseAcceptanceCertificateBuyerTitleXml(xmlContent);
		}

		[Obsolete("Use ParseTitleXml()")]
		public AcceptanceCertificateBuyerTitleInfo ParseAcceptanceCertificateBuyerTitleXml(string authToken, byte[] xmlContent)
		{
			if (authToken == null) throw new ArgumentNullException(nameof(authToken));
			return diadocHttpApi.ParseAcceptanceCertificateBuyerTitleXml(authToken, xmlContent);
		}

		[Obsolete("Use ParseTitleXml()")]
		public AcceptanceCertificate552SellerTitleInfo ParseAcceptanceCertificate552SellerTitleXml(byte[] xmlContent)
		{
			return diadocHttpApi.ParseAcceptanceCertificate552SellerTitleXml(xmlContent);
		}

		[Obsolete("Use ParseTitleXml()")]
		public AcceptanceCertificate552SellerTitleInfo ParseAcceptanceCertificate552SellerTitleXml(string authToken, byte[] xmlContent)
		{
			if (authToken == null) throw new ArgumentNullException(nameof(authToken));
			return diadocHttpApi.ParseAcceptanceCertificate552SellerTitleXml(authToken, xmlContent);
		}

		[Obsolete("Use ParseTitleXml()")]
		public AcceptanceCertificate552BuyerTitleInfo ParseAcceptanceCertificate552BuyerTitleXml(byte[] xmlContent)
		{
			return diadocHttpApi.ParseAcceptanceCertificate552BuyerTitleXml(xmlContent);
		}

		[Obsolete("Use ParseTitleXml()")]
		public AcceptanceCertificate552BuyerTitleInfo ParseAcceptanceCertificate552BuyerTitleXml(string authToken, byte[] xmlContent)
		{
			if (authToken == null) throw new ArgumentNullException(nameof(authToken));
			return diadocHttpApi.ParseAcceptanceCertificate552BuyerTitleXml(authToken, xmlContent);
		}

		public UniversalTransferDocumentSellerTitleInfo ParseUniversalTransferDocumentSellerTitleXml(byte[] xmlContent, string documentVersion = DefaultDocumentVersions.Utd)
		{
			return diadocHttpApi.ParseUniversalTransferDocumentSellerTitleXml(xmlContent, documentVersion);
		}

		public UniversalTransferDocumentSellerTitleInfo ParseUniversalTransferDocumentSellerTitleXml(string authToken, byte[] xmlContent,
			string documentVersion = DefaultDocumentVersions.Utd)
		{
			if (authToken == null) throw new ArgumentNullException(nameof(authToken));
			return diadocHttpApi.ParseUniversalTransferDocumentSellerTitleXml(authToken, xmlContent, documentVersion);
		}

		public UniversalTransferDocumentBuyerTitleInfo ParseUniversalTransferDocumentBuyerTitleXml(byte[] xmlContent)
		{
			return diadocHttpApi.ParseUniversalTransferDocumentBuyerTitleXml(xmlContent);
		}

		public UniversalTransferDocumentBuyerTitleInfo ParseUniversalTransferDocumentBuyerTitleXml(string authToken, byte[] xmlContent)
		{
			if (authToken == null) throw new ArgumentNullException(nameof(authToken));
			return diadocHttpApi.ParseUniversalTransferDocumentBuyerTitleXml(authToken, xmlContent);
		}

		[Obsolete("Use ParseTitleXml()")]
		public UniversalCorrectionDocumentSellerTitleInfo ParseUniversalCorrectionDocumentSellerTitleXml(byte[] xmlContent, string documentVersion = DefaultDocumentVersions.Ucd)
		{
			return diadocHttpApi.ParseUniversalCorrectionDocumentSellerTitleXml(xmlContent, documentVersion);
		}

		[Obsolete("Use ParseTitleXml()")]
		public UniversalCorrectionDocumentSellerTitleInfo ParseUniversalCorrectionDocumentSellerTitleXml(string authToken, byte[] xmlContent,
			string documentVersion = DefaultDocumentVersions.Ucd)
		{
			if (authToken == null) throw new ArgumentNullException(nameof(authToken));
			return diadocHttpApi.ParseUniversalCorrectionDocumentSellerTitleXml(authToken, xmlContent, documentVersion);
		}

		[Obsolete("Use ParseTitleXml()")]
		public UniversalTransferDocumentBuyerTitleInfo ParseUniversalCorrectionDocumentBuyerTitleXml(byte[] xmlContent)
		{
			return diadocHttpApi.ParseUniversalCorrectionDocumentBuyerTitleXml(xmlContent);
		}

		[Obsolete("Use ParseTitleXml()")]
		public UniversalTransferDocumentBuyerTitleInfo ParseUniversalCorrectionDocumentBuyerTitleXml(string authToken, byte[] xmlContent)
		{
			if (authToken == null) throw new ArgumentNullException(nameof(authToken));
			return diadocHttpApi.ParseUniversalCorrectionDocumentBuyerTitleXml(authToken, xmlContent);
		}

		public byte[] ParseTitleXml(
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

			return diadocHttpApi.ParseTitleXml(
				authToken,
				boxId,
				documentTypeNamedId,
				documentFunction,
				documentVersion,
				titleIndex,
				content);
		}

		[Obsolete("Use GetOrganizationUsersV2()")]
		public OrganizationUsersList GetOrganizationUsers(string authToken, string orgId)
		{
			if (string.IsNullOrEmpty(authToken)) throw new ArgumentNullException("authToken");
			if (string.IsNullOrEmpty(orgId)) throw new ArgumentNullException("orgId");
			return diadocHttpApi.GetOrganizationUsers(authToken, orgId);
		}

		public OrganizationUsersList GetOrganizationUsersV2(string authToken, string boxId)
		{
			if (string.IsNullOrEmpty(authToken)) throw new ArgumentNullException("authToken");
			if (string.IsNullOrEmpty(boxId)) throw new ArgumentNullException("boxId");
			return diadocHttpApi.GetOrganizationUsersV2(authToken, boxId);
		}

		[Obsolete(ObsoleteReasons.UseAuthTokenOverload)]
		public List<Organization> GetOrganizationsByInnList(GetOrganizationsByInnListRequest innList)
		{
			if (innList == null)
				throw new ArgumentNullException("innList");
			return diadocHttpApi.GetOrganizationsByInnList(innList);
		}

		[Obsolete("Use a similar method: GetOrganizationsByInnListV2()")]
		public List<Organization> GetOrganizationsByInnList(string authToken, GetOrganizationsByInnListRequest innList)
		{
			if (authToken == null) throw new ArgumentNullException(nameof(authToken));
			if (innList == null) throw new ArgumentNullException(nameof(innList));
			return diadocHttpApi.GetOrganizationsByInnList(authToken, innList);
		}

		[Obsolete("Use a similar method with boxId: GetOrganizationsByInnListV2()")]
		public List<OrganizationWithCounteragentStatus> GetOrganizationsByInnList(string authToken,
			string myOrgId,
			GetOrganizationsByInnListRequest innList)
		{
			if (string.IsNullOrEmpty(authToken))
				throw new ArgumentNullException("authToken");
			if (string.IsNullOrEmpty(myOrgId))
				throw new ArgumentNullException("myOrgId");
			if (innList == null)
				throw new ArgumentNullException("innList");
			return diadocHttpApi.GetOrganizationsByInnList(authToken, myOrgId, innList);
		}

		public List<Organization> GetOrganizationsByInnListV2(string authToken, GetOrganizationsByInnListRequest innList)
		{
			if (authToken == null) throw new ArgumentNullException(nameof(authToken));
			if (innList == null) throw new ArgumentNullException(nameof(innList));
			return diadocHttpApi.GetOrganizationsByInnListV2(authToken, innList);
		}

		public List<OrganizationWithCounteragentStatus> GetOrganizationsByInnListV2(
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
			return diadocHttpApi.GetOrganizationsByInnListV2(authToken, myBoxId, innList);
		}

		public RevocationRequestInfo ParseRevocationRequestXml(byte[] revocationRequestXmlContent)
		{
			return diadocHttpApi.ParseRevocationRequestXml(revocationRequestXmlContent);
		}

		public RevocationRequestInfo ParseRevocationRequestXml(string authToken, byte[] revocationRequestXmlContent)
		{
			if (authToken == null) throw new ArgumentNullException(nameof(authToken));
			return diadocHttpApi.ParseRevocationRequestXml(authToken, revocationRequestXmlContent);
		}

		public SignatureRejectionInfo ParseSignatureRejectionXml(byte[] signatureRejectionXmlContent)
		{
			return diadocHttpApi.ParseSignatureRejectionXml(signatureRejectionXmlContent);
		}

		public SignatureRejectionInfo ParseSignatureRejectionXml(string authToken, byte[] signatureRejectionXmlContent)
		{
			if (authToken == null) throw new ArgumentNullException(nameof(authToken));
			return diadocHttpApi.ParseSignatureRejectionXml(authToken, signatureRejectionXmlContent);
		}

		public DocumentProtocolResult GenerateDocumentProtocol(string authToken,
			string boxId,
			string messageId,
			string documentId)
		{
			return diadocHttpApi.GenerateDocumentProtocol(authToken, boxId, messageId, documentId);
		}

		public DocumentZipGenerationResult GenerateDocumentZip(string authToken,
			string boxId,
			string messageId,
			string documentId,
			bool fullDocflow)
		{
			if (authToken == null) throw new ArgumentNullException("authToken");
			if (boxId == null) throw new ArgumentNullException("boxId");
			if (messageId == null) throw new ArgumentNullException("messageId");
			if (documentId == null) throw new ArgumentNullException("documentId");
			return diadocHttpApi.GenerateDocumentZip(authToken, boxId, messageId, documentId, fullDocflow);
		}

		public DocumentList GetDocumentsByCustomId(string authToken, string boxId, string customDocumentId)
		{
			if (authToken == null) throw new ArgumentNullException("authToken");
			if (boxId == null) throw new ArgumentNullException("boxId");
			if (customDocumentId == null) throw new ArgumentNullException("customDocumentId");
			return diadocHttpApi.GetDocumentsByCustomId(authToken, boxId, customDocumentId);
		}

		public PrepareDocumentsToSignResponse PrepareDocumentsToSign(string authToken,
			PrepareDocumentsToSignRequest request,
			bool excludeContent = false)
		{
			if (authToken == null) throw new ArgumentNullException("authToken");
			return diadocHttpApi.PrepareDocumentsToSign(authToken, request, excludeContent);
		}

		public AsyncMethodResult CloudSign(string authToken, CloudSignRequest request, string certificateThumbprint)
		{
			if (request == null) throw new ArgumentNullException("request");
			return diadocHttpApi.CloudSign(authToken, request, certificateThumbprint);
		}

		public CloudSignResult WaitCloudSignResult(string authToken, string taskId, TimeSpan? timeout = null)
		{
			if (string.IsNullOrEmpty(taskId)) throw new ArgumentNullException("taskId");
			return diadocHttpApi.WaitCloudSignResult(authToken, taskId, timeout);
		}

		public AsyncMethodResult CloudSignConfirm(string authToken,
			string cloudSignToken,
			string confirmationCode,
			ContentLocationPreference? locationPreference = null)
		{
			if (string.IsNullOrEmpty(cloudSignToken)) throw new ArgumentNullException("cloudSignToken");
			if (string.IsNullOrEmpty(confirmationCode)) throw new ArgumentNullException("confirmationCode");
			return diadocHttpApi.CloudSignConfirm(authToken, cloudSignToken, confirmationCode, locationPreference);
		}

		public CloudSignConfirmResult WaitCloudSignConfirmResult(string authToken, string taskId, TimeSpan? timeout = null)
		{
			if (string.IsNullOrEmpty(taskId)) throw new ArgumentNullException("taskId");
			return diadocHttpApi.WaitCloudSignConfirmResult(authToken, taskId, timeout);
		}

		public AsyncMethodResult DssSign(string authToken, string boxId, DssSignRequest request, string certificateThumbprint = null)
		{
			if (string.IsNullOrEmpty(boxId)) throw new ArgumentNullException("boxId");
			if (request == null) throw new ArgumentNullException("request");
			return diadocHttpApi.DssSign(authToken, boxId, request, certificateThumbprint);
		}

		public AsyncMethodResult DssSignV2(string authToken, string boxId, DssSignRequestV2 request)
		{
			if (string.IsNullOrEmpty(boxId)) throw new ArgumentNullException("boxId");
			if (request == null) throw new ArgumentNullException("request");
			return diadocHttpApi.DssSignV2(authToken, boxId, request);
		}

		public DssSignResult DssSignResult(string authToken, string boxId, string taskId)
		{
			if (string.IsNullOrEmpty(taskId)) throw new ArgumentNullException("taskId");
			if (string.IsNullOrEmpty(boxId)) throw new ArgumentNullException("boxId");
			return diadocHttpApi.DssSignResult(authToken, boxId, taskId);
		}

		[Obsolete("Use AcquireCounteragentV3()")]
		public AsyncMethodResult AcquireCounteragent(string authToken,
			string myOrgId,
			AcquireCounteragentRequest request,
			string myDepartmentId = null)
		{
			if (request == null) throw new ArgumentNullException("request");
			return diadocHttpApi.AcquireCounteragent(authToken, myOrgId, request, myDepartmentId);
		}

		public AsyncMethodResult AcquireCounteragentV3(
			string authToken,
			string myBoxId,
			AcquireCounteragentRequest request,
			string myDepartmentId = null)
		{
			if (request == null) throw new ArgumentNullException("request");
			return diadocHttpApi.AcquireCounteragentV3(authToken, myBoxId, request, myDepartmentId);
		}

		[Obsolete("Use WaitAcquireCounteragentResultV3()")]
		public AcquireCounteragentResult WaitAcquireCounteragentResult(string authToken, string taskId, TimeSpan? timeout = null, TimeSpan? delay = null)
		{
			if (string.IsNullOrEmpty(taskId)) throw new ArgumentNullException("taskId");
			return diadocHttpApi.WaitAcquireCounteragentResult(authToken, taskId, timeout, delay);
		}

		[Obsolete("Use WaitAcquireCounteragentResultV3()")]
		public AcquireCounteragentResultV2 WaitAcquireCounteragentResultV2(string authToken, string taskId, TimeSpan? timeout = null, TimeSpan? delay = null)
		{
			if (string.IsNullOrEmpty(taskId)) throw new ArgumentNullException("taskId");
			return diadocHttpApi.WaitAcquireCounteragentResultV2(authToken, taskId, timeout, delay);
		}

		public AcquireCounteragentResultV2 WaitAcquireCounteragentResultV3(string authToken, string myBoxId, string taskId, TimeSpan? timeout = null, TimeSpan? delay = null)
		{
			if (string.IsNullOrEmpty(myBoxId)) throw new ArgumentNullException("myBoxId");
			if (string.IsNullOrEmpty(taskId)) throw new ArgumentNullException("taskId");
			return diadocHttpApi.WaitAcquireCounteragentResultV3(authToken, myBoxId, taskId, timeout, delay);
		}

		public DocumentList GetDocumentsByMessageId(string authToken, string boxId, string messageId)
		{
			if (string.IsNullOrEmpty(authToken))
				throw new ArgumentNullException("authToken");
			if (string.IsNullOrEmpty(boxId))
				throw new ArgumentNullException("boxId");
			if (string.IsNullOrEmpty(messageId))
				throw new ArgumentNullException("messageId");
			return diadocHttpApi.GetDocumentsByMessageId(authToken, boxId, messageId);
		}

		public DocumentWorkflowSettingsListV2 GetWorkflowsSettings(string authToken, string boxId)
		{
			if (string.IsNullOrEmpty(authToken))
				throw new ArgumentNullException(nameof(authToken));
			if (string.IsNullOrEmpty(boxId))
				throw new ArgumentNullException(nameof(boxId));
			return diadocHttpApi.GetWorkflowsSettings(authToken, boxId);
		}

		public DocumentWorkflowSettingsListV3 GetWorkflowsSettingsV3(string authToken, string boxId)
		{
			if (string.IsNullOrEmpty(authToken))
				throw new ArgumentNullException(nameof(authToken));
			if (string.IsNullOrEmpty(boxId))
				throw new ArgumentNullException(nameof(boxId));
			return diadocHttpApi.GetWorkflowsSettingsV3(authToken, boxId);
		}

		public List<KeyValueStorageEntry> GetOrganizationStorageEntries(
			string authToken,
			string boxId,
			IEnumerable<string> keys)
		{
			if (string.IsNullOrEmpty(authToken))
				throw new ArgumentNullException("authToken");
			if (string.IsNullOrEmpty(boxId))
				throw new ArgumentNullException("boxId");
			if (keys == null)
				throw new ArgumentNullException("keys");
			return diadocHttpApi.GetOrganizationStorageEntries(authToken, boxId, keys);
		}

		public void PutOrganizationStorageEntries(
			string authToken,
			string boxId,
			IEnumerable<KeyValueStorageEntry> entries)
		{
			if (string.IsNullOrEmpty(authToken))
				throw new ArgumentNullException("authToken");
			if (string.IsNullOrEmpty(boxId))
				throw new ArgumentNullException("boxId");
			if (entries == null)
				throw new ArgumentNullException("entries");
			diadocHttpApi.PutOrganizationStorageEntries(authToken, boxId, entries);
		}

		public ExtendedSignerDetails GetExtendedSignerDetails(string token, string boxId, string thumbprint, bool forBuyer, bool forCorrection)
		{
			if (string.IsNullOrEmpty(token))
				throw new ArgumentNullException("token");
			if (string.IsNullOrEmpty(boxId))
				throw new ArgumentNullException("boxId");
			if (string.IsNullOrEmpty(thumbprint))
				throw new ArgumentNullException("thumbprint");
			return diadocHttpApi.GetExtendedSignerDetails(token, boxId, thumbprint, forBuyer, forCorrection);
		}

		public ExtendedSignerDetails GetExtendedSignerDetails(string token, string boxId, byte[] certificateBytes, bool forBuyer, bool forCorrection)
		{
			if (string.IsNullOrEmpty(token))
				throw new ArgumentNullException("token");
			if (string.IsNullOrEmpty(boxId))
				throw new ArgumentNullException("boxId");
			if (certificateBytes == null)
				throw new ArgumentNullException("certificateBytes");
			return diadocHttpApi.GetExtendedSignerDetails(token, boxId, certificateBytes, forBuyer, forCorrection);
		}

		[Obsolete("Use overload with DocumentTitleType parameter. This overload will be removed soon")]
		public ExtendedSignerDetails PostExtendedSignerDetails(string token, string boxId, byte[] certificateBytes, bool forBuyer, bool forCorrection,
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
			return diadocHttpApi.PostExtendedSignerDetails(token, boxId, certificateBytes, forBuyer, forCorrection, signerDetails);
		}

		[Obsolete("Use overload with DocumentTitleType parameter. This overload will be removed soon")]
		public ExtendedSignerDetails PostExtendedSignerDetails(string token, string boxId, string thumbprint, bool forBuyer, bool forCorrection,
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
			return diadocHttpApi.PostExtendedSignerDetails(token, boxId, thumbprint, forBuyer, forCorrection, signerDetails);
		}

		[Obsolete("Use GetResolutionRoutes")]
		public ResolutionRouteList GetResolutionRoutesForOrganization(string authToken, string orgId)
		{
			if (string.IsNullOrEmpty(authToken))
				throw new ArgumentNullException("authToken");
			if (string.IsNullOrEmpty(orgId))
				throw new ArgumentNullException("orgId");
			return diadocHttpApi.GetResolutionRoutesForOrganization(authToken, orgId);
		}

		public ResolutionRouteList GetResolutionRoutes(string authToken, string boxId)
		{
			if (string.IsNullOrEmpty(authToken))
				throw new ArgumentNullException(nameof(authToken));
			if (string.IsNullOrEmpty(boxId))
				throw new ArgumentNullException(nameof(boxId));
			return diadocHttpApi.GetResolutionRoutes(authToken, boxId);
		}

		public GetDocumentTypesResponseV2 GetDocumentTypesV2(string authToken, string boxId)
		{
			if (string.IsNullOrEmpty(authToken))
				throw new ArgumentNullException("authToken");
			if (string.IsNullOrEmpty(boxId))
				throw new ArgumentNullException("boxId");
			return diadocHttpApi.GetDocumentTypesV2(authToken, boxId);
		}

		public GetDocumentTypesResponseV3 GetDocumentTypesV3(string authToken, string boxId)
		{
			if (string.IsNullOrEmpty(authToken))
				throw new ArgumentNullException("authToken");
			if (string.IsNullOrEmpty(boxId))
				throw new ArgumentNullException("boxId");
			return diadocHttpApi.GetDocumentTypesV3(authToken, boxId);
		}

		[Obsolete("Use DetectDocumentTitles")]
		public DetectDocumentTypesResponse DetectDocumentTypes(string authToken, string boxId, string nameOnShelf)
		{
			if (string.IsNullOrEmpty(authToken))
				throw new ArgumentNullException("authToken");
			if (string.IsNullOrEmpty(boxId))
				throw new ArgumentNullException("boxId");
			if (string.IsNullOrEmpty(nameOnShelf))
				throw new ArgumentNullException("nameOnShelf");
			return diadocHttpApi.DetectDocumentTypes(authToken, boxId, nameOnShelf);
		}

		[Obsolete("Use DetectDocumentTitles")]
		public DetectDocumentTypesResponse DetectDocumentTypes(string authToken, string boxId, byte[] content)
		{
			if (string.IsNullOrEmpty(authToken))
				throw new ArgumentNullException("authToken");
			if (string.IsNullOrEmpty(boxId))
				throw new ArgumentNullException("boxId");
			return diadocHttpApi.DetectDocumentTypes(authToken, boxId, content);
		}

		public DetectTitleResponse DetectDocumentTitles(string authToken, string boxId, string nameOnShelf)
		{
			if (string.IsNullOrEmpty(authToken))
				throw new ArgumentNullException("authToken");
			if (string.IsNullOrEmpty(boxId))
				throw new ArgumentNullException("boxId");
			if (string.IsNullOrEmpty(nameOnShelf))
				throw new ArgumentNullException("nameOnShelf");
			return diadocHttpApi.DetectDocumentTitles(authToken, boxId, nameOnShelf);
		}

		public DetectTitleResponse DetectDocumentTitles(string authToken, string boxId, byte[] content)
		{
			if (string.IsNullOrEmpty(authToken))
				throw new ArgumentNullException("authToken");
			if (string.IsNullOrEmpty(boxId))
				throw new ArgumentNullException("boxId");
			return diadocHttpApi.DetectDocumentTitles(authToken, boxId, content);
		}

		public FileContent GetContent(string authToken, string typeNamedId, string function, string version, int titleIndex, XsdContentType contentType = default(XsdContentType))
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
			return diadocHttpApi.GetContent(authToken, typeNamedId, function, version, titleIndex, contentType);
		}

		public Employee GetEmployee(string authToken, string boxId, string userId)
		{
			if (authToken == null) throw new ArgumentNullException("authToken");
			if (boxId == null) throw new ArgumentNullException("boxId");
			if (userId == null) throw new ArgumentNullException("userId");
			return diadocHttpApi.GetEmployee(authToken, boxId, userId);
		}

		public EmployeeList GetEmployeesByExternalId(string authToken, string boxId, string externalId)
		{
			if (authToken == null) throw new ArgumentNullException("authToken");
			if (boxId == null) throw new ArgumentNullException("boxId");
			if (externalId == null) throw new ArgumentNullException("externalId");
			return diadocHttpApi.GetEmployeesByExternalId(authToken, boxId, externalId);
		}

		public EmployeeList GetEmployees(string authToken, string boxId, int? page, int? count)
		{
			if (authToken == null) throw new ArgumentNullException("authToken");
			if (boxId == null) throw new ArgumentNullException("boxId");
			if (page < 1)
				throw new ArgumentOutOfRangeException("page", page, "page must be 1 or greater");
			if (count < 1)
				throw new ArgumentOutOfRangeException("count", count, "count must be 1 or greater");
			return diadocHttpApi.GetEmployees(authToken, boxId, page, count);
		}

		public Employee CreateEmployee(string authToken, string boxId, EmployeeToCreate employeeToCreate)
		{
			if (authToken == null) throw new ArgumentNullException("authToken");
			if (boxId == null) throw new ArgumentNullException("boxId");
			if (employeeToCreate == null) throw new ArgumentNullException("employeeToCreate");
			return diadocHttpApi.CreateEmployee(authToken, boxId, employeeToCreate);
		}

		public Employee UpdateEmployee(string authToken, string boxId, string userId, EmployeeToUpdate employeeToUpdate)
		{
			if (authToken == null) throw new ArgumentNullException("authToken");
			if (boxId == null) throw new ArgumentNullException("boxId");
			if (userId == null) throw new ArgumentNullException("userId");
			if (employeeToUpdate == null) throw new ArgumentNullException("employeeToUpdate");
			return diadocHttpApi.UpdateEmployee(authToken, boxId, userId, employeeToUpdate);
		}

		public void DeleteEmployee(string authToken, string boxId, string userId)
		{
			if (authToken == null) throw new ArgumentNullException("authToken");
			if (boxId == null) throw new ArgumentNullException("boxId");
			if (userId == null) throw new ArgumentNullException("userId");
			diadocHttpApi.DeleteEmployee(authToken, boxId, userId);
		}

		public Employee GetMyEmployee(string authToken, string boxId)
		{
			if (authToken == null) throw new ArgumentNullException("authToken");
			if (boxId == null) throw new ArgumentNullException("boxId");
			return diadocHttpApi.GetMyEmployee(authToken, boxId);
		}

		public EmployeeSubscriptions GetSubscriptions(string authToken, string boxId, string userId)
		{
			if (authToken == null) throw new ArgumentNullException("authToken");
			if (boxId == null) throw new ArgumentNullException("boxId");
			if (userId == null) throw new ArgumentNullException("userId");
			return diadocHttpApi.GetSubscriptions(authToken, boxId, userId);
		}

		public EmployeeSubscriptions UpdateSubscriptions(string authToken, string boxId, string userId, SubscriptionsToUpdate subscriptionsToUpdate)
		{
			if (authToken == null) throw new ArgumentNullException("authToken");
			if (boxId == null) throw new ArgumentNullException("boxId");
			if (userId == null) throw new ArgumentNullException("userId");
			return diadocHttpApi.UpdateSubscriptions(authToken, boxId, userId, subscriptionsToUpdate);
		}

		public EmployeePowerOfAttorneyList GetEmployeePowersOfAttorney(string authToken, string boxId, [CanBeNull] string userId = null, bool onlyActual = false)
		{
			if (authToken == null) throw new ArgumentNullException("authToken");
			if (boxId == null) throw new ArgumentNullException("boxId");
			return diadocHttpApi.GetEmployeePowersOfAttorney(authToken, boxId, userId, onlyActual);
		}

		public EmployeePowerOfAttorney UpdateEmployeePowerOfAttorneyV2(
			string authToken,
			string boxId,
			[CanBeNull] string userId,
			EmployeePowerOfAttorneyToUpdateV2 powerOfAttorneyToUpdate)
		{
			if (authToken == null) throw new ArgumentNullException("authToken");
			if (boxId == null) throw new ArgumentNullException("boxId");
			if (powerOfAttorneyToUpdate == null) throw new ArgumentNullException("powerOfAttorneyToUpdate");
			return diadocHttpApi.UpdateEmployeePowerOfAttorneyV2(authToken, boxId, userId, powerOfAttorneyToUpdate);
		}

		public EmployeePowerOfAttorney AddEmployeePowerOfAttorneyV2(string authToken, string boxId, [CanBeNull] string userId, PowerOfAttorneyFullId fullId)
		{
			if (authToken == null) throw new ArgumentNullException("authToken");
			if (boxId == null) throw new ArgumentNullException("boxId");
			if (fullId == null) throw new ArgumentNullException("fullId");
			return diadocHttpApi.AddEmployeePowerOfAttorneyV2(authToken, boxId, userId, fullId);
		}

		public void DeleteEmployeePowerOfAttorneyV2(string authToken, string boxId, [CanBeNull] string userId, PowerOfAttorneyFullId fullId)
		{
			if (authToken == null) throw new ArgumentNullException("authToken");
			if (boxId == null) throw new ArgumentNullException("boxId");
			if (fullId == null) throw new ArgumentNullException("fullId");
			diadocHttpApi.DeleteEmployeePowerOfAttorneyV2(authToken, boxId, userId, fullId);
		}

		public Departments.Department GetDepartmentByFullId(string authToken, string boxId, string departmentId)
		{
			if (authToken == null) throw new ArgumentNullException("authToken");
			if (boxId == null) throw new ArgumentNullException("boxId");
			if (departmentId == null) throw new ArgumentNullException("departmentId");
			return diadocHttpApi.GetDepartmentByFullId(authToken, boxId, departmentId);
		}

		public Departments.DepartmentList GetDepartments(string authToken, string boxId, int? page = null, int? count = null)
		{
			if (authToken == null) throw new ArgumentNullException("authToken");
			if (boxId == null) throw new ArgumentNullException("boxId");
			return diadocHttpApi.GetDepartments(authToken, boxId, page, count);
		}

		public Departments.Department CreateDepartment(string authToken, string boxId, Departments.DepartmentToCreate departmentToCreate)
		{
			if (authToken == null) throw new ArgumentNullException("authToken");
			if (boxId == null) throw new ArgumentNullException("boxId");
			return diadocHttpApi.CreateDepartment(authToken, boxId, departmentToCreate);
		}

		public Departments.Department UpdateDepartment(string authToken, string boxId, string departmentId, Departments.DepartmentToUpdate departmentToUpdate)
		{
			if (authToken == null) throw new ArgumentNullException("authToken");
			if (boxId == null) throw new ArgumentNullException("boxId");
			if (departmentId == null) throw new ArgumentNullException("departmentId");
			return diadocHttpApi.UpdateDepartment(authToken, boxId, departmentId, departmentToUpdate);
		}

		public void DeleteDepartment(string authToken, string boxId, string departmentId)
		{
			if (authToken == null) throw new ArgumentNullException("authToken");
			if (boxId == null) throw new ArgumentNullException("boxId");
			if (departmentId == null) throw new ArgumentNullException("departmentId");
			diadocHttpApi.DeleteDepartment(authToken, boxId, departmentId);
		}

		public RegistrationResponse Register(string authToken, RegistrationRequest registrationRequest)
		{
			if (authToken == null) throw new ArgumentNullException("authToken");
			if (registrationRequest == null) throw new ArgumentNullException("registrationRequest");
			return diadocHttpApi.Register(authToken, registrationRequest);
		}

		public void RegisterConfirm(string authToken, RegistrationConfirmRequest registrationConfirmRequest)
		{
			if (authToken == null) throw new ArgumentNullException("authToken");
			if (registrationConfirmRequest == null) throw new ArgumentNullException("registrationConfirmRequest");
			diadocHttpApi.RegisterConfirm(authToken, registrationConfirmRequest);
		}

		public CustomPrintFormDetectionResult DetectCustomPrintForms(
			string authToken,
			string boxId,
			CustomPrintFormDetectionRequest request)
		{
			if (authToken == null) throw new ArgumentNullException("authToken");
			if (boxId == null) throw new ArgumentNullException("boxId");
			if (request == null) throw new ArgumentNullException("request");
			return diadocHttpApi.DetectCustomPrintForms(authToken, boxId, request);
		}

		[Obsolete("Use GetLastEventV2()")]
		public BoxEvent GetLastEvent(string authToken, string boxId)
		{
			if (authToken == null) throw new ArgumentNullException("authToken");
			if (boxId == null) throw new ArgumentNullException("boxId");
			return diadocHttpApi.GetLastEvent(authToken, boxId);
		}

		public BoxEvent GetLastEventV2(string authToken, string boxId)
		{
			if (authToken == null) throw new ArgumentNullException("authToken");
			if (boxId == null) throw new ArgumentNullException("boxId");
			return diadocHttpApi.GetLastEventV2(authToken, boxId);
		}

		public AsyncMethodResult RegisterPowerOfAttorney(string authToken, string boxId, PowerOfAttorneyToRegister powerOfAttorneyToRegister)
		{
			if (authToken == null) throw new ArgumentNullException("authToken");
			if (boxId == null) throw new ArgumentNullException("boxId");
			if (powerOfAttorneyToRegister == null) throw new ArgumentNullException("powerOfAttorneyToRegister");
			return diadocHttpApi.RegisterPowerOfAttorney(authToken, boxId, powerOfAttorneyToRegister);
		}

		public PowerOfAttorneyRegisterResult RegisterPowerOfAttorneyResult(string authToken, string boxId, string taskId)
		{
			if (authToken == null) throw new ArgumentNullException("authToken");
			if (boxId == null) throw new ArgumentNullException("boxId");
			if (taskId == null) throw new ArgumentNullException("taskId");
			return diadocHttpApi.RegisterPowerOfAttorneyResult(authToken, boxId, taskId);
		}

		public PowerOfAttorneyPrevalidateResult PrevalidatePowerOfAttorneyV2(
			string authToken,
			string boxId,
			PowerOfAttorneyPrevalidateRequestV2 request)
		{
			if (authToken == null) throw new ArgumentNullException("authToken");
			if (boxId == null) throw new ArgumentNullException("boxId");
			if (request == null) throw new ArgumentNullException("request");
			return diadocHttpApi.PrevalidatePowerOfAttorneyV2(authToken, boxId, request);
		}

		public PowerOfAttorney GetPowerOfAttorneyInfo(string authToken, string boxId, string messageId, string entityId)
		{
			if (authToken == null) throw new ArgumentNullException("authToken");
			if (boxId == null) throw new ArgumentNullException("boxId");
			if (messageId == null) throw new ArgumentNullException("messageId");
			if (entityId == null) throw new ArgumentNullException("entityId");
			return diadocHttpApi.GetPowerOfAttorneyInfo(authToken, boxId, messageId, entityId);
		}

		[Obsolete("Use GetPowerOfAttorneyContentV2")]
		public PowerOfAttorneyContent GetPowerOfAttorneyContent(string authToken, string boxId, string messageId, string entityId)
		{
			if (authToken == null) throw new ArgumentNullException(nameof(authToken));
			if (boxId == null) throw new ArgumentNullException(nameof(boxId));
			if (messageId == null) throw new ArgumentNullException(nameof(messageId));
			if (entityId == null) throw new ArgumentNullException(nameof(entityId));
			return diadocHttpApi.GetPowerOfAttorneyContent(authToken, boxId, messageId, entityId);
		}

		public PowerOfAttorneyContentResponse GetPowerOfAttorneyContentV2(string authToken, string boxId, string messageId, string entityId)
		{
			if (authToken == null) throw new ArgumentNullException(nameof(authToken));
			if (boxId == null) throw new ArgumentNullException(nameof(boxId));
			if (messageId == null) throw new ArgumentNullException(nameof(messageId));
			if (entityId == null) throw new ArgumentNullException(nameof(entityId));
			return diadocHttpApi.GetPowerOfAttorneyContentV2(authToken, boxId, messageId, entityId);
		}

		public CounteragentGroup CreateCounteragentGroup(string authToken, string boxId, CounteragentGroupToCreate counteragentGroupToCreate)
		{
			if (authToken == null) throw new ArgumentNullException("authToken");
			if (boxId == null) throw new ArgumentNullException("boxId");
			return diadocHttpApi.CreateCounteragentGroup(authToken, boxId, counteragentGroupToCreate);
		}

		public CounteragentGroup UpdateCounteragentGroup(string authToken, string boxId, string counteragentGroupId, CounteragentGroupToUpdate counteragentGroupToUpdate)
		{
			if (authToken == null) throw new ArgumentNullException("authToken");
			if (boxId == null) throw new ArgumentNullException("boxId");
			if (counteragentGroupId == null) throw new ArgumentNullException("counteragentGroupId");
			return diadocHttpApi.UpdateCounteragentGroup(authToken, boxId, counteragentGroupId, counteragentGroupToUpdate);
		}

		public void DeleteCounteragentGroup(string authToken, string boxId, string counteragentGroupId)
		{
			if (authToken == null) throw new ArgumentNullException("authToken");
			if (boxId == null) throw new ArgumentNullException("boxId");
			if (counteragentGroupId == null) throw new ArgumentNullException("counteragentGroupId");
			diadocHttpApi.DeleteCounteragentGroup(authToken, boxId, counteragentGroupId);
		}

		public CounteragentGroup GetCounteragentGroup(string authToken, string boxId, string counteragentGroupId)
		{
			if (authToken == null) throw new ArgumentNullException("authToken");
			if (boxId == null) throw new ArgumentNullException("boxId");
			if (counteragentGroupId == null) throw new ArgumentNullException("counteragentGroupId");
			return diadocHttpApi.GetCounteragentGroup(authToken, boxId, counteragentGroupId);
		}

		public CounteragentGroupsList GetCounteragentGroups(string authToken, string boxId, int? page = null, int? count = null)
		{
			if (authToken == null) throw new ArgumentNullException("authToken");
			if (boxId == null) throw new ArgumentNullException("boxId");
			return diadocHttpApi.GetCounteragentGroups(authToken, boxId, page, count);
		}

		public void AddCounteragentToGroup(string authToken, string boxId, string counteragentBoxId, string counteragentGroupId)
		{
			if (authToken == null) throw new ArgumentNullException("authToken");
			if (boxId == null) throw new ArgumentNullException("boxId");
			if (counteragentBoxId == null) throw new ArgumentNullException("counteragentBoxId");
			if (counteragentGroupId == null) throw new ArgumentNullException("counteragentGroupId");
			diadocHttpApi.AddCounteragentToGroup(authToken, boxId, counteragentBoxId, counteragentGroupId);
		}

		public CounteragentFromGroupResponse GetCounteragentsFromGroup(string authToken, string boxId, string counteragentGroupId, int? count = null, string afterIndexKey = null)
		{
			if (authToken == null) throw new ArgumentNullException("authToken");
			if (boxId == null) throw new ArgumentNullException("boxId");
			if (counteragentGroupId == null) throw new ArgumentNullException("counteragentGroupId");
			return diadocHttpApi.GetCounteragentsFromGroup(authToken, boxId, counteragentGroupId, count, afterIndexKey);
		}

		public SecurityEventList GetSecurityEvents(string authToken, string boxId, string afterIndexKey = null, int? count = null)
		{
			if (authToken == null) throw new ArgumentNullException("authToken");
			if (boxId == null) throw new ArgumentNullException("boxId");
			return diadocHttpApi.GetSecurityEvents(authToken, boxId, afterIndexKey, count);
		}
	}
}

namespace Diadoc.Api.Constants
{
	internal static class ObsoleteReasons
	{
		public const string UseOidcAuthentication = "Use AuthenticateWithOidc(...) and UseOidc() instead. See https://developer.kontur.ru/doc/diadoc-api/howtostart/authMigration";
		public const string UseOidcAuthenticationAsync = "Use AuthenticateWithOidcAsync(...) and UseOidc() instead. See https://developer.kontur.ru/doc/diadoc-api/howtostart/authMigration";
		public const string UseOidcComAuthentication = "Use AuthenticateWithOidc(...) instead. See https://developer.kontur.ru/doc/diadoc-api/howtostart/authMigration";
		public const string UseAuthTokenOverload = "Use overload with authToken argument";
	}
}

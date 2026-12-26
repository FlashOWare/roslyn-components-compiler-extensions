namespace FlashOWare.Analyzers.CSharp.Roslyn.Common;

/// <summary>
/// <see cref="Diagnostic"/> IDs.
/// </summary>
/// <remarks>
/// Mind the guide on how to <see href="https://learn.microsoft.com/dotnet/csharp/roslyn-sdk/choosing-diagnostic-ids">Choose diagnostic IDs</see>.
/// </remarks>
internal static class DiagnosticIds
{
	internal static class Analyzers
	{
		internal const string FLASHOWARE0001 = nameof(FLASHOWARE0001); //Intercepted method invocation
	}
}

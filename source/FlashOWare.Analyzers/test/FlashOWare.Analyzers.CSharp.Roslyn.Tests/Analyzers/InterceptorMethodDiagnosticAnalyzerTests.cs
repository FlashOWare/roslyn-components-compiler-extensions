using System.Globalization;
using FlashOWare.Analyzers.CSharp.Roslyn.Tests.Generators;

namespace FlashOWare.Analyzers.CSharp.Roslyn.Tests;

/// <summary>
/// Tests for <see cref="InterceptorMethodDiagnosticAnalyzer"/>.
/// </summary>
[TestClass]
public sealed class InterceptorMethodDiagnosticAnalyzerTests : CSharpDiagnosticAnalyzerFixture<InterceptorMethodDiagnosticAnalyzer>
{
	[TestMethod]
	public async Task NoInterceptor_NoDiagnostic()
	{
		await CreateTest()
			.AddSource("""
				using System;

				public static class Class
				{
					public static void Method()
					{
						Console.WriteLine();
						Console.Out.WriteLine();
						Console.Error.WriteLine();
						Console.In.WriteLine<object>();

						Console.WriteLine("Hello, World!");
						Console.Out.WriteLine("Hello, World!");
						Console.Error.WriteLine("Hello, World!");
						Console.In.WriteLine<object>("Hello, World!");

						Console.WriteLine("{0}, {1}!", ["Hello", "World"]);
						Console.Out.WriteLine("{0}, {1}!", ["Hello", "World"]);
						Console.Error.WriteLine("{0}, {1}!", ["Hello", "World"]);
						Console.In.WriteLine<object>("{0}, {1}!", ["Hello", "World"]);
					}
				}
				""")
			.RunAsync(TestContext.CancellationToken);
	}

	[TestMethod]
	public async Task WithInterceptor_ReportDiagnostic()
	{
		await CreateTest()
			.AddSource("""
				using System;

				public static class Class
				{
					public static void Method()
					{
						Console.WriteLine();
						Console.Out.WriteLine();
						Console.Error.WriteLine();
						Console.In.WriteLine<object>();

						{|#0:Console.WriteLine|#0}("Hello, World!");
						{|#1:Console.Out.WriteLine|#1}("Hello, World!");
						{|#2:Console.Error.WriteLine|#2}("Hello, World!");
						{|#3:Console.In.WriteLine<object>|#3}("Hello, World!");

						Console.WriteLine("{0}, {1}!", ["Hello", "World"]);
						Console.Out.WriteLine("{0}, {1}!", ["Hello", "World"]);
						Console.Error.WriteLine("{0}, {1}!", ["Hello", "World"]);
						Console.In.WriteLine<object>("{0}, {1}!", ["Hello", "World"]);
					}
				}
				""")
			.AddExpectedDiagnostics(CreateDiagnostic(0, "Console.WriteLine(string?)", "Interceptors.Interceptor0(string?)"))
			.AddExpectedDiagnostics(CreateDiagnostic(1, "TextWriter.WriteLine(string?)", "Interceptors.Interceptor1(TextWriter, string?)"))
			.AddExpectedDiagnostics(CreateDiagnostic(2, "TextWriter.WriteLine(string?)", "Interceptors.Interceptor2(TextWriter, string?)"))
			.AddExpectedDiagnostics(CreateDiagnostic(3, "Extensions.WriteLine<object>(TextReader, string?)", "Interceptors.Interceptor3(TextReader, string?)"))
			.AddFeature("InterceptorsNamespaces", "FlashOWare.Generated")
			.AddAnalyzerReference(new InterceptorMethodGenerator())
			.RunAsync(TestContext.CancellationToken);
	}

	protected override CSharpDiagnosticAnalyzerTest<InterceptorMethodDiagnosticAnalyzer> CreateTest()
	{
		return base.CreateTest()
			.WithReferenceAssemblies(ReferenceAssemblies.Net.Net90)
			.AddSource("""
				global using Namespace;

				using System;
				using System.IO;

				namespace Namespace;

				internal static class Extensions
				{
					internal static void WriteLine<T>(this TextReader @in)
					{
					}

					internal static void WriteLine<T>(this TextReader @in, string? value)
					{
					}

					internal static void WriteLine<T>(this TextReader @in, string value, params ReadOnlySpan<object?> args)
					{
					}
				}
				""");
	}

	private static DiagnosticResult CreateDiagnostic(int markupKey, params object[] arguments)
	{
		string message = String.Format(CultureInfo.InvariantCulture, "Invoked method '{0}' is intercepted by method '{1}'", arguments);
		return CreateDiagnostic("FLASHOWARE0001", DiagnosticSeverity.Info, message, markupKey);
	}
}
